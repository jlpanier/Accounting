using Business;
using FFImageLoading.Helpers;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Main.ViewModels
{
    /// <summary>
    /// Gestion de la définition des lignes de la déclaration des revenus
    /// </summary>
    public class DefinitionTaxLinesViewModel : BaseViewModel
    {
        /// <summary>
        /// Clic sur le bouton des définitions des lignes de déclaration
        /// </summary>
        public ICommand ClickAdd => new Command(OnAdd);

        /// <summary>
        /// Clic sur une des lignes de déclaration
        /// </summary>
        public ICommand ClickLine => new Command<DefinitionTaxLine>(OnEdit);

        /// <summary>
        /// Clic sur une des lignes de déclaration
        /// </summary>
        public ICommand ClickInit => new Command(OnInit);

        /// <summary>
        /// Titre de la page
        /// </summary>
        public string Header => $"Définition des Lignes pour la déclaration des revenus";

        /// <summary>
        /// Sous-titre de la page
        /// </summary>
        public string SubHeader => "-";

        /// <summary>   
        /// Lignes de déclarations des revenus
        /// </summary>
        public ObservableCollection<DefinitionTaxLine> Lines 
        { 
            get => _lines; 
            private set
            {
                _lines = value;
                NotifyPropertyChanged(nameof(Lines));
            }
        }
        private ObservableCollection<DefinitionTaxLine> _lines = new ObservableCollection<DefinitionTaxLine>();

        /// <summary>   
        /// Constructeur
        /// </summary>
        public DefinitionTaxLinesViewModel()
        {
            Lines = new ObservableCollection<DefinitionTaxLine>(Business.DefinitionTaxLine.All);
        }

        /// <summary>
        /// Initialisation d'une ligne de la déclaration des revenus d'impôt
        /// </summary>
        public async void Init()
        {
            try
            {
                Lines = new ObservableCollection<DefinitionTaxLine>(Business.DefinitionTaxLine.All.OrderBy(x => x.Declaration).ThenBy(x => x.Reference));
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
                await Shell.Current.GoToAsync(nameof(EditDefinitionTaxLinePage));
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        /// <summary>
        /// Edition d'une ligne de la déclaration des revenus d'impôt
        /// </summary>
        private async void OnEdit(DefinitionTaxLine item)
        {
            try
            {
                await Shell.Current.GoToAsync(nameof(EditDefinitionTaxLinePage), new Dictionary<string, object>
                {
                    [App.Key] = item.Id,
                });
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        /// <summary>
        /// Réinitialisation des lignes de la déclaration des revenus d'impôt
        /// </summary>
        private async void OnInit()
        {
            try
            {
                DefinitionTaxLine.Reinitialisation();
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync( "Les lignes ont été réinitialisées");
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }
    }
}
