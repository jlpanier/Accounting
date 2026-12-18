using Business;
using FFImageLoading.Helpers;
using System.Collections.ObjectModel;
using System.Windows.Input;
using static Business.BaseAccount;

namespace Main.ViewModels
{
    /// <summary>
    /// Gestion des comptes bancaires
    /// </summary>
    public class EditAccountViewModel : BaseViewModel
    {
        /// <summary>
        /// Appel pour sélection du type de compte
        /// </summary>
        public ICommand TypeAccountCommand => new Command(OnTypeAccount);

        /// <summary>
        /// Appel pour sélection du type de compte
        /// </summary>
        public ICommand ClickOrganism => new Command(OnOrganism);

        /// <summary>
        /// Sauvegarde des données
        /// </summary>
        public ICommand SaveCommand => new Command(OnSave);

        /// <summary>
        /// Sauvegarde des données
        /// </summary>
        public ICommand CancelCommand => new Command(OnCancel);

        /// <summary>
        /// Sauvegarde des données
        /// </summary>
        public ICommand DeleteCommand => new Command(OnDelete);

        /// <summary>
        /// Operation de compte
        /// </summary>
        public AccountType SelectedAccountType
        {
            get => _selectedAccountType;
            set
            {
                if (_selectedAccountType != value)
                {
                    _selectedAccountType = value;
                    NotifyPropertyChanged(nameof(SelectedAccountType));
                }
            }
        }
        private AccountType _selectedAccountType = AccountType.Cheque;

        /// <summary>
        /// Libellé du compte
        /// </summary>
        public string Label
        {
            get => _label;
            set 
            {
                if (_label != value)
                {
                    _label = value;
                    NotifyPropertyChanged(nameof(Label));
                }
            }
        }
        private string _label = "";

        /// <summary>
        /// Référence bancaire
        /// </summary>
        public string AccountNo
        {
            get => _accountNo;
            set
            {
                if (_accountNo != value)
                {
                    _accountNo = value;
                    NotifyPropertyChanged(nameof(AccountNo));
                }
            }
        }
        private string _accountNo = "";

        /// <summary>
        /// Ensembles des organismes
        /// </summary>
        public ObservableCollection<Organism> Organisms
        {
            get => _organisms;
            set
            {
                _organisms = value;
                NotifyPropertyChanged(nameof(Organisms));
            }
        }
        private ObservableCollection<Organism> _organisms = new ObservableCollection<Organism>();

        /// <summary>
        /// Organisme sélectionné pour ce compte
        /// </summary>
        public Organism? SelectedOrganism
        {
            get => _selectedOrganism;
            set
            {
                if (_selectedOrganism != value)
                {
                    _selectedOrganism = value;
                    NotifyPropertyChanged(nameof(SelectedOrganism));
                }
            }
        }
        private Organism? _selectedOrganism;

        /// <summary>
        /// Companie
        /// </summary>
        public string Organism
        {
            get => _organism;
            set
            {
                if (_organism != value)
                {
                    _organism = value;
                    NotifyPropertyChanged(nameof(Organism));
                }
            }
        }
        private string _organism = "";

        /// <summary>
        /// Date de début validation du compte
        /// </summary>
        public DateTime StartDate
        {
            get => _startDate;
            set
            {
                if (_startDate != value)
                {
                    _startDate = value;
                    NotifyPropertyChanged(nameof(StartDate));
                }
            }
        }
        private DateTime _startDate = DateTime.Today;

        /// <summary>
        /// Date de fin validation du compte
        /// </summary>
        public DateTime EndDate
        {
            get => _endDate;
            set
            {
                if (_endDate != value)
                {
                    NotifyPropertyChanged(nameof(EndDate));
                    _endDate = value;
                }
            }
        }
        private DateTime _endDate = DateTime.Today;

        /// <summary>
        /// Référence du compte
        /// </summary>
        private int BankAccountId;
        
        public EditAccountViewModel()
        {
        }

        /// <summary>
        /// Initialisation des données
        /// </summary>
        public void Init(int bankAccountId)
        {
            Organisms =new ObservableCollection<Organism>(Business.Organism.All);
            BankAccountId = bankAccountId;
            var account = BankAccount.GetById(BankAccountId);
            if (account is IBaseAccounts item)
            {
                SelectedOrganism = Organisms.FirstOrDefault(_ => _.Id == item.OrganismId);
                Label = item.Label;
                AccountNo = item.AccountNo;
                StartDate = item.StartOn;
                EndDate = item.EndOn;
                SelectedAccountType = item.Type;
            }
        }

        /// <summary>
        /// Initialisation des données
        /// </summary>
        public void Init(Business.BaseAccount.AccountType accountType)
        {
            SelectedAccountType = accountType;
        }

        /// <summary>
        /// Sauvegarde des données
        /// </summary>
        public async void OnTypeAccount()
        {
            try
            {
                await Shell.Current.GoToAsync(nameof(SelectTypeAccountPage), new Dictionary<string, object>
                {
                    { App.AccountTypes, SelectedAccountType }
                });
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        /// <summary>
        /// Sauvegarde des données
        /// </summary>
        public async void OnOrganism()
        {
            try
            {
                await Shell.Current.GoToAsync(nameof(ListOrganismPage), new Dictionary<string, object>
                {
                    { App.BankAccountId, BankAccountId }
                });
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        /// <summary>
        /// Sauvegarde des données
        /// </summary>
        public async void OnSave()
        {
            try
            {
                var account = BankAccount.GetById(BankAccountId);
                if (account is IBaseAccounts item)
                {
                    item.Save(AccountNo, Label, SelectedOrganism?.Id ?? 0, StartDate, EndDate, SelectedAccountType);
                }
                else
                {
                    BankAccount.Create(AccountNo, Label, SelectedOrganism?.Id ?? 0, StartDate, EndDate, SelectedAccountType);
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
                var account = BankAccount.GetById(BankAccountId);
                if (account is IBaseAccounts item)
                {
                    item.Delete();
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
