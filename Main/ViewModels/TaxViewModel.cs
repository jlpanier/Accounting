using Business;
using FFImageLoading.Helpers;
using System.Collections.ObjectModel;
using System.Windows.Input;
using static Business.BaseAccount;

namespace Main.ViewModels
{
    /// <summary>
    /// Visualisation et saisie de la déclaration des revenus d'impôt
    /// </summary>
    public class TaxViewModel : BaseViewModel
    {
        /// <summary>
        /// Affichage des lignes de déclaration des revenus d'impôt
        /// </summary>
        public ICommand ClickTaxDefinition => new Command(OnViewTaxDefinition);

        /// <summary>
        /// Objet de la tax de déclaration des revenus d'impôt
        /// </summary>
        public readonly Tax Tax;

        /// <summary>
        /// Titre de la page
        /// </summary>
        public string Header => $"Déclaration des revenus {Tax.Year}";

        /// <summary>
        /// Sous-titre de la page
        /// </summary>
        public string SubHeader => $"Du 1er janvier {Tax.Year - 1} au 31 décembre {Tax.Year - 1}";

        /// <summary>
        /// Lignes de déclaration des revenus d'impôt
        /// </summary>
        public ObservableCollection<IDeclarationViewModel> Declarations 
        {
            get => _declarations;
            private set
            {
                _declarations = value;
                NotifyPropertyChanged(nameof(Declarations));
            }
        }
        private ObservableCollection<IDeclarationViewModel> _declarations = new ObservableCollection<IDeclarationViewModel>();

        /// <summary>
        /// Constructeur
        /// </summary>
        public TaxViewModel(Tax tax)
        {
            Tax = tax;
            Init();
        }

        /// <summary>
        /// Constructeur
        /// </summary>
        public TaxViewModel()
        {
            Tax = new Tax(DateTime.Now.Year);
            Init();
        }

        /// <summary>
        /// Initialisation de la liste des lignes de la déclaration des revenus d'impôt
        /// </summary>
        public void Init()
        {
            int ordre = 0;
            var items = new List<IDeclarationViewModel>();
            var declarations = DefinitionTaxLine.All.Select(_ => _.Declaration).Distinct().OrderBy(_ => _);
            foreach (var declaration in declarations)
            {
                if (!string.IsNullOrWhiteSpace(declaration))
                {
                    items.Add(new DeclarationLineViewModel(declaration, ordre++));
                    var lines = DefinitionTaxLine.All.Where(_ => _.Declaration == declaration).OrderBy(_=>_.Reference);
                    foreach (var line in lines)
                    {
                        switch (line.Reference)
                        {
                            case "4BA":
                                var item4BA = TaxDeclaration.SelectOrCreate(Tax.Year, line.Declaration, line.Reference, 0);

                                var amount4BA = TaxDeclaration.All.Where(_ => _.Year == Tax.Year && _.Declaration == "2044" && _.Reference == "114").Select(_=>_.Amount).Sum();

                                item4BA.Save(" total de la ligne 114 de l’annexe n°2044", amount4BA);
                                items.Add(new DeclarationItemLineViewModel(item4BA, ordre++));
                                break;
                            default:
                                if (line.AccountTypes.Any())
                                {
                                    items.Add(new DeclarationHeaderItemLineViewModel(line, ordre++));

                                    double amount = 0.0;
                                    foreach (var accountType in line.AccountTypes)
                                    {
                                        switch (accountType)
                                        {
                                            case AccountType.Saving:
                                                break;
                                            case AccountType.PEA:
                                                break;
                                            case AccountType.PEE:
                                                break;
                                            case AccountType.AssuranceVie:
                                                break;
                                            case AccountType.SCPI:
                                                var accounts = BankAccount.Accounts.Where(_ => _.Type == AccountType.SCPI);
                                                foreach (var account in accounts)
                                                {
                                                    var taxitem = TaxDeclaration.SelectOrCreate(Tax.Year, line.Declaration, line.Reference, account.BankAccountId);
                                                    items.Add(new DeclarationSubItemLineViewModel(taxitem, ordre++));
                                                    amount += taxitem.Amount;
                                                }
                                                break;
                                            case AccountType.Appartment:
                                                break;
                                            case AccountType.Overview:
                                            case AccountType.Cheque:
                                                break;
                                        }
                                    }
                                    items.Add(new DeclarationSubTotalLineViewModel(amount, ordre++));
                                }
                                else
                                {
                                    var taxitem = TaxDeclaration.SelectOrCreate(Tax.Year, line.Declaration, line.Reference, 0);
                                    items.Add(new DeclarationItemLineViewModel(taxitem, ordre++));
                                }
                                break;
                        }
                    }
                }
            }
            Declarations = new ObservableCollection<IDeclarationViewModel>(items.OrderBy(_ => _.Ordre));
        }

        /// <summary>
        /// Visualisation des lignes de la déclaration des revenus d'impôt 
        /// </summary>
        private async void OnViewTaxDefinition()
        {
            try
            {
                await Shell.Current.GoToAsync(nameof(DefinitionTaxLinesPage));
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }
    }
}