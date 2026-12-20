namespace Main.ViewModels
{
    public class TaxImpositionViewModel:BaseViewModel
    {
        /// <summary>
        /// Description de la ligne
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
        /// Description de la ligne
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
        /// Montant en cours
        /// </summary>
        public double Amount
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
        private double _amount;

        public bool IsTaxCredit => Amount >= 0.0;

        public bool IsImportant { get; private set; }

        public bool IsNotImportant => !IsImportant;

        public TaxImpositionViewModel(string description, double amount, bool isImportant=false)
        {
            Reference = string.Empty;
            Description = description;
            Amount = amount;
            IsImportant = isImportant;
        }

        public TaxImpositionViewModel(string reference, string description, double amount, bool isImportant = false)
        {
            Reference = reference;
            Description = description;
            Amount = amount;
            IsImportant = isImportant;
        }
    }
}
