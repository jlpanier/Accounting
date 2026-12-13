using Business;
using FFImageLoading.Helpers;
using System.Collections.ObjectModel;
using System.Windows.Input;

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
        public TaxViewModel()
        {
            Tax = new Tax(DateTime.Now.Year);
        }

        /// <summary>
        /// Initialisation de la liste des lignes de la déclaration des revenus d'impôt
        /// </summary>
        public void Init()
        {
            Tax.Load();
            Declarations = new ObservableCollection<IDeclarationViewModel>(From(Tax.Declarations));
        }

        private static List<IDeclarationViewModel> From(List<TaxDeclaration> declarations)
        {
            int ordre = 0;
            var result = new List<IDeclarationViewModel>();
            foreach (var declaration in declarations)
            {
                //
                // Viewmodel de la feuille de déclaration: 2042 / 2044 / 2047
                //
                result.Add(new DeclarationHeaderViewModel(declaration.Declaration, ordre++));

                //
                // Viewmodel pour chaque item de la feuille de déclaration: 2042 / 2044 / 2047
                //
                foreach (var taxitem in declaration.Items.OrderBy(_=>_.Reference).ThenBy(_ => _.OrganismId).ThenBy(_ => _.BankAccountId))
                {
                    switch (taxitem.Type)
                    {
                        case TaxDefinition.LineType.Default:
                            result.Add(new DeclarationReadOnlyViewModel(taxitem, ordre++));
                            break;
                        case TaxDefinition.LineType.Organism:
                            if (taxitem.BankAccountId == 0 && taxitem.OrganismId == 0)
                            {
                                result.Add(new DeclarationReadOnlyViewModel(taxitem, ordre++));
                            }
                            else
                            {
                                result.Add(new DeclarationOrganismLineViewModel(taxitem, ordre++));
                            }
                            break;
                        case TaxDefinition.LineType.Country:
                            if (taxitem.BankAccountId == 0 && taxitem.OrganismId == 0)
                            {
                                result.Add(new DeclarationReadOnlyViewModel(taxitem, ordre++));
                            }
                            else
                            {
                                result.Add(new DeclarationOrganismLineViewModel(taxitem, ordre++));
                            }
                            break;
                    }
                }
            }
            return result;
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