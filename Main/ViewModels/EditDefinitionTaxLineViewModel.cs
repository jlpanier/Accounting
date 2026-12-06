using Business;
using Common;
using FFImageLoading.Helpers;
using System.Collections.ObjectModel;
using System.Windows.Input;
using static Business.BaseAccount;

namespace Main.ViewModels
{
    public class EditDefinitionTaxLineViewModel:BaseViewModel
    {
        /// <summary>
        /// Sauvegarde des données
        /// </summary>
        public ICommand ClickSave => new Command(OnSave);

        /// <summary>
        /// Sauvegarde des données
        /// </summary>
        public ICommand ClickCancel => new Command(OnCancel);

        /// <summary>
        /// Sauvegarde des données
        /// </summary>
        public ICommand ClickDelete => new Command(OnDelete);

        /// <summary>
        /// Titre de l'écran
        /// </summary>
        public string Header => $"Ligne de déclaration des revenus";

        /// <summary>
        /// Sous-titre de l'écran
        /// </summary>
        public string SubHeader => $"-";

        /// <summary>
        /// Feuille de la declaration de la ligne
        /// </summary>
        public string Declaration
        {
            get => _declaration;
            set
            {
                if (_declaration != value)
                {
                    _declaration = value;
                    NotifyPropertyChanged(nameof(Declaration));
                }
            }
        }
        private string _declaration = "";

        /// <summary>
        /// Référence de la ligne
        /// </summary>
        public string Reference
        {
            get => _reference;
            set
            {
                if (_reference!=value)
                {
                    _reference = value;
                    NotifyPropertyChanged(nameof(Reference));
                }
            }
        }
        private string _reference = "";

        /// <summary>
        /// Amount de la ligne
        /// </summary>
        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    NotifyPropertyChanged(nameof(Description));
                }
            }
        }
        private string _description = "";

        /// <summary>
        /// Support / aide à la saisie
        /// </summary>
        public string Support
        {
            get => _support;
            set
            {
                if (_support != value)
                {
                    _support = value;
                    NotifyPropertyChanged(nameof(Support));
                }
            }
        }
        private string _support = "";

        /// <summary>
        /// Types des comptes impactés
        /// </summary>
        public ObservableCollection<AccountTypeItem> AccountTypes { get; }

        public EditDefinitionTaxLineViewModel()
        {
            AccountTypes = new ObservableCollection<AccountTypeItem>();
            foreach (AccountType type in Enum.GetValues(typeof(AccountType)))
            {
                switch (type)
                {
                    case AccountType.Cheque:
                    case AccountType.Saving:
                    case AccountType.Overview:
                        break;
                    default:
                        AccountTypes.Add(new AccountTypeItem((AccountType)type));
                        break;
                }
            }
        }

        private int _lineTaxId;

        /// <summary>
        /// Initialisation des données
        /// </summary>
        public void Init(int linetaxid)
        {
            _lineTaxId = linetaxid;
            var line = DefinitionTaxLine.All.FirstOrDefault(_=>_.Id == _lineTaxId);
            if (line !=null)
            {
                Declaration = line.Declaration;
                Reference = line.Reference;
                Description = line.Description;
                Support = line.Support;
                
                foreach(var accounttype in AccountTypes)
                {
                    if (line.AccountTypes.Any(_ => _.GetCodeValue() == accounttype.Code))
                    {
                        accounttype.IsSelected = true;
                    }
                }
            }
        }

        /// <summary>
        /// Sauvegarde des données
        /// </summary>
        public async void OnSave()
        {
            try
            {
                var line = DefinitionTaxLine.All.FirstOrDefault(_ => _.Id == _lineTaxId);
                if (line != null)
                {
                    line.Save(Declaration, Reference, Description, AccountTypes.Where(_ => _.IsSelected).Select(_ => _.Type));
                }
                else
                {
                    DefinitionTaxLine.Create(Declaration, Reference, Description, AccountTypes.Where(_ => _.IsSelected).Select(_=>_.Type));
                }
                await Shell.Current.GoToAsync(".."); // Retour à la page précédente
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        /// <summary>
        /// Annuler 
        /// </summary>
        public async void OnCancel()
        {
            await Shell.Current.GoToAsync(".."); // Retour à la page précédente
        }

        /// <summary>
        /// Suppression
        /// </summary>
        public async void OnDelete()
        {
            try
            {
                var line = DefinitionTaxLine.All.FirstOrDefault(_ => _.Id == _lineTaxId);
                if (line != null)
                {
                    line.Delete();
                }
                await Shell.Current.GoToAsync(".."); // Retour à la page précédente
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }

        }
    }
}

