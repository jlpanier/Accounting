using Business;
using FFImageLoading.Helpers;
using System.Windows.Input;

namespace Main.ViewModels
{
    /// <summary>
    /// Saisie d'un montant de la 
    /// </summary>
    internal class EditLineDeclarationViewModel:BaseViewModel
    {
        /// <summary>
        /// Evènement de sauvegarde des données
        /// </summary>
        public ICommand ClickSave => new Command(OnSave);

        /// <summary>
        /// Evènement de sauvegarde des données
        /// </summary>
        public ICommand ClickCancel => new Command(OnCancel);

        /// <summary>
        /// Année de saisie de la déclaration des revenus d'impôt
        /// </summary>
        public int Year
        {
            get => _year;
            set
            {
                if (_year != value)
                {
                    _year = value;
                    NotifyPropertyChanged(nameof(Year));
                }
            }
        }
        private int _year = DateTime.Now.Year;

        /// <summary>
        /// Titre de la page
        /// </summary>
        public string Header => $"Déclaration des revenus {Year}";

        /// <summary>
        /// Sous-titre de la page
        /// </summary>
        public string SubHeader => $"Du 1er janvier {Year - 1} au 31 décembre {Year - 1}";

        /// <summary>
        /// Feuille de la déclaration des revenus d'impôt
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
        /// Référence de la ligne de la déclaration des revenus d'impôt
        /// </summary>
        public string Reference
        {
            get => _reference;
            set
            {
                if (_reference != value)
                {
                    _reference = value;
                    NotifyPropertyChanged(nameof(Reference));
                }
            }
        }
        private string _reference = "";

        /// <summary>
        /// Intitulé de la ligne de la déclaration des revenus d'impôt
        /// </summary>
        public string Desc
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    NotifyPropertyChanged(nameof(Desc));
                }
            }
        }
        private string _description = "";

        /// <summary>
        /// Prix unitaire de l'action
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
        /// Compte impacté de la déclaration des revenus d'impôt
        /// </summary>
        public string Account
        {
            get => _account;
            set
            {
                if (_account != value)
                {
                    _account = value;
                    NotifyPropertyChanged(nameof(Account));
                }
            }
        }
        private string _account = "";

        /// <summary>
        /// Note associée à cette déclaration des revenus d'impôt
        /// </summary>
        public string Note
        {
            get => _note;
            set
            {
                if (_note != value)
                {
                    _note = value;
                    NotifyPropertyChanged(nameof(Note));
                }
            }
        }
        private string _note = "";


        /// <summary>
        /// Prix unitaire de l'action
        /// </summary>
        public string Amount
        {
            get => _amount;
            set
            {
                if (_amount != value)
                {
                    _amount = value;
                    NotifyPropertyChanged(nameof(Amount));
                }
            }
        }
        private string _amount = "";

        /// <summary>
        /// Visibilité du compte impacté de la déclaration des revenus d'impôt
        /// </summary>
        public bool IsVisibleSupport
        {
            get => _isvisibleSupport;
            set
            {
                if (_isvisibleSupport != value)
                {
                    _isvisibleSupport = value;
                    NotifyPropertyChanged(nameof(IsVisibleSupport));
                }
            }   
        }
        private bool _isvisibleSupport;

        /// <summary>
        /// Visibilité de la ligne du compte impacté de la déclaration des revenus d'impôt
        /// </summary>
        public bool IsVisibleAccount
        {
            get => _isvisibleAccount;
            set
            {
                if (_isvisibleAccount != value)
                {
                    _isvisibleAccount = value;
                    NotifyPropertyChanged(nameof(IsVisibleAccount));
                }
            }
        }
        private bool _isvisibleAccount = false;

        /// <summary>
        /// Ligne de la tax concernée
        /// </summary>
        private TaxDeclaration? Item;

        /// <summary>
        /// Initialisation / Chargement
        /// </summary>
        public void Init(int id)
        {
            Item = TaxDeclaration.All.First(_ => _.Id == id);
            System.Diagnostics.Debug.Assert(Item != null);
            Year = Item.Year;
            Declaration = Item.Declaration;
            Reference = Item.Reference;
            var definition = DefinitionTaxLine.All.FirstOrDefault(_=>_.Reference==Reference && _.Declaration==Declaration);
            Desc = definition == null ? string.Empty : definition.Description;
            Support = definition == null ? string.Empty : definition.Support;
            Note = Item.Note;

            var bankAccount = BankAccount.Accounts.FirstOrDefault(_ => _.BankAccountId == Item.BankAccountId && _.BankAccountId>0);
            if(bankAccount!=null)
            {
                Account = bankAccount.Name;
                Amount = Item.Amount.ToString();

            }
            IsVisibleAccount = !string.IsNullOrWhiteSpace(Account);
            IsVisibleSupport= !string.IsNullOrWhiteSpace(Support);
        }

        /// <summary>
        /// Sauvegarde
        /// </summary>
        private async void OnSave()
        {
            try
            {
                double amount = 0;
                if (!double.TryParse(Amount.Replace(".", ","), out amount))
                {
                    throw new Exception("Le montant saisi n'est pas valide");
                }

                if (Item == null)
                {
                    // dead code
                    TaxDeclaration.Create(Year, Declaration, Reference, Note, 0, amount);
                }
                else
                {
                    Item.Save(Note, amount);
                }

                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        /// <summary>
        /// Annuler
        /// </summary>
        private async void OnCancel()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
