using Business;
using FFImageLoading.Helpers;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Main.ViewModels
{
    /// <summary>
    /// Gestion des déclarations de revenus d'impôt
    /// </summary>
    public class TaxesViewModel : BaseViewModel
    {
        /// <summary>
        /// Clic sur le bouton des définitions des lignes de déclaration
        /// </summary>
        public ICommand ClicInit => new Command(OnInit);

        public ObservableCollection<TaxViewModel> Taxes { get; }

        public TaxesViewModel()
        {
            Taxes = new ObservableCollection<TaxViewModel>();
            for (int year=DateTime.Now.Year; year>DateTime.Now.Year-12; year--)
            {
                Taxes.Add(new TaxViewModel(new Tax(year)));
            }
        }

        /// <summary>
        /// Définitions des lignes de la déclaration des revenus d'impôt
        /// </summary>
        private async void OnInit()
        {
            try
            {
                TaxLineDefinition.Init();
                await Shell.Current.GoToAsync(nameof(TaxLinesPage));
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }
    }
}
