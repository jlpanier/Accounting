using Business;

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

        public TaxImpositionViewModel(string description, double amount)
        {
            Description = description;
            Amount = amount;
        }

        public TaxImpositionViewModel(string reference, string description, double amount)
        {
            Description = $"[{reference}] → {description}";
            Amount = amount;
        }
    }
}
