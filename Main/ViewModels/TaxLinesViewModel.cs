using Business;
using FFImageLoading.Helpers;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Main.ViewModels
{
    /// <summary>
    /// Liste des lignes de la déclaration des revenus
    /// </summary>
    public class TaxLinesViewModel : BaseViewModel
    {
        /// <summary>
        /// Clic sur le bouton des définitions des lignes de déclaration
        /// </summary>
        public ICommand ClicAdd => new Command(OnAdd);

        /// <summary>
        /// Clic sur une des lignes de déclaration
        /// </summary>
        public ICommand ClickLine => new Command<TaxLineDefinition>(OnEdit);
        
        /// <summary>
        /// Titre de la page
        /// </summary>
        public string Header => $"Ligne déclaration des revenus";

        /// <summary>
        /// Sous-titre de la page
        /// </summary>
        public string SubHeader => "-";

        /// <summary>   
        /// Lignes de déclarations des revenus
        /// </summary>
        public ObservableCollection<TaxLineDefinition> Lines 
        { 
            get => _lines; 
            private set
            {
                _lines = value;
                NotifyPropertyChanged(nameof(Lines));
            }
        }
        private ObservableCollection<TaxLineDefinition> _lines = new ObservableCollection<TaxLineDefinition>();

        public TaxLinesViewModel()
        {
            Lines = new ObservableCollection<TaxLineDefinition>(Business.TaxLineDefinition.All);
        }

        /// <summary>
        /// Initialisation d'une ligne de la déclaration des revenus d'impôt
        /// </summary>
        public async void Init()
        {
            try
            {
                Lines = new ObservableCollection<TaxLineDefinition>(Business.TaxLineDefinition.All.OrderBy(x => x.Declaration).ThenBy(x => x.Reference));
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }


        /// <summary>
        /// Ajout d'une ligne de la déclaration des revenus d'impôt
        /// </summary>
        private async void OnAdd()
        {
            try
            {
                await Shell.Current.GoToAsync(nameof(EditTaxLinePage));
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        /// <summary>
        /// Edition d'une ligne de la déclaration des revenus d'impôt
        /// </summary>
        private async void OnEdit(TaxLineDefinition item)
        {
            try
            {
                await Shell.Current.GoToAsync(nameof(EditTaxLinePage), new Dictionary<string, object>
                {
                    ["Id"] = item.Id,
                });
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }
    }
}
