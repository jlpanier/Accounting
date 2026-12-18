using Business;
using FFImageLoading.Helpers;
using System.Windows.Input;

namespace Main.ViewModels
{
    public class EditScpiViewModel: BaseEditViewModel
    {
        /// <summary>
        /// Enregistrer 
        /// </summary>
        public ICommand ClickSaveCommand => new Command(OnSave);

        /// <summary>
        /// Annuler 
        /// </summary>
        public ICommand ClickCancelCommand => new Command(OnCancel);

        /// <summary>
        /// Annuler 
        /// </summary>
        public ICommand ClickHistoricCommand => new Command(OnHistory);

        /// <summary>
        /// Nombre de parts détenue
        /// </summary>
        public int NumberOfShares
        {
            get => _numberOfShares;
            set
            {
                if (_numberOfShares != value)
                {
                    _numberOfShares = value;
                    NotifyPropertyChanged(nameof(NumberOfShares));
                    UpdateTotalPrice();
                }
            }
        }
        private int _numberOfShares;

        /// <summary>
        /// Prix unitaire 
        /// </summary>
        public string UnitPrice
        {
            get => _unitPrice;
            set
            {
                if (_unitPrice != value)
                {
                    _unitPrice = value;
                    NotifyPropertyChanged(nameof(UnitPrice));
                    UpdateTotalPrice();
                }
            }
        }
        private string _unitPrice = "";

        /// <summary>
        /// Somme totale investie
        /// </summary>
        public double TotalPrice
        {
            get => _totalPrice;
            set
            {
                if (_totalPrice != value)
                {
                    _totalPrice = value;
                    NotifyPropertyChanged(nameof(TotalPrice));
                }
            }
        }
        private double _totalPrice = 0.0;

        /// <summary>
        /// Loyer mensuelle
        /// </summary>
        public string Rent
        {
            get => _rent;
            set
            {
                if (_rent != value)
                {
                    _rent = value;
                    NotifyPropertyChanged(nameof(Rent));
                }
            }
        }
        private string _rent = "0";

        public EditScpiViewModel()
        {
        }

        /// <summary>
        /// Initialisation des données
        /// </summary>
        public void Init(int bankAccountId, DateTime effectiveOn)
        {
            BankAccountId = bankAccountId;
            EffectiveOn = effectiveOn;
            var account = BaseAccount.GetById(BankAccountId);
            if (account is SCPI item)
            {
                Label = item.Label;
                AccountNo = item.AccountNo;
                EffectiveOn = effectiveOn;
                var balance = item.GetBalance(effectiveOn);
                if (balance != null)
                {
                    NumberOfShares = balance.NumberOfShares;
                    UnitPrice = balance.UnitPrice.ToString();
                    Rent = balance.Rent.ToString();
                }

            }
        }

        private void UpdateTotalPrice()
        {
            if (double.TryParse(UnitPrice, out double unitprice))
            {
                TotalPrice = NumberOfShares * unitprice;
            }
        }

        /// <summary>
        /// Sauvegarde de la balance mensuelle
        /// </summary>
        private async void OnSave()
        {
            try
            {
                var effectiveOn = new DateTime(EffectiveOn.Year, EffectiveOn.Month, 1);
                var item = SCPI.GetById(BankAccountId);
                if (item is SCPI account)
                {
                    var balance = account.GetBalance(effectiveOn);
                    if (double.TryParse(UnitPrice.Replace(".", ","), out double unitprice) && double.TryParse(Rent.Replace(".", ","), out double rent))
                    {
                        if (balance != null)
                        {
                            balance.Save(effectiveOn, NumberOfShares, unitprice, rent);
                        }
                        else
                        {
                            account.AddBalance(effectiveOn, NumberOfShares, unitprice, rent);
                        }
                    }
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
        /// Appel à l'historique du compte 
        /// </summary>
        public async void OnHistory()
        {
            await Shell.Current.GoToAsync($"{nameof(HistoricScpiPage)}", new Dictionary<string, object>
            {
                [App.BankAccountId] = BankAccountId,
                [App.EffectiveOn] = EffectiveOn,
            });
        }
    }
}
