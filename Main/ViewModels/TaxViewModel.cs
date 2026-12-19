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
        public enum TabPage { Declaration, Document, Imposition }

        #region Evenements

        /// <summary>
        /// Affichage de la déclaration des impôts
        /// </summary>
        public ICommand ClickAddDocument => new Command(OnClickAddDocument);

        /// <summary>
        /// Affichage de la déclaration des impôts
        /// </summary>
        public ICommand ClickEditDocument => new Command<Document>(OnClickEditDocument);

        /// <summary>
        /// Affichage de la déclaration des impôts
        /// </summary>
        public ICommand ClickDeclaration => new Command(OnViewDeclaration);

        /// <summary>
        /// Affichage des documents liés à la taxes des impôts
        /// </summary>
        public ICommand ClickDocument => new Command(OnViewDocument);

        /// <summary>
        /// Affichage de l'avis de déclaration liés à la taxes des impôts
        /// </summary>
        public ICommand ClickImposition => new Command(OnViewImposition);

        /// <summary>
        /// Affichage des lignes de déclaration des revenus d'impôt
        /// </summary>
        public ICommand ClickTaxDefinition => new Command(OnViewTaxDefinition);

        #endregion

        #region Propriétés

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
        /// Lignes des documents liés à la déclaration des revenus d'impôt
        /// </summary>
        public ObservableCollection<Document> Documents
        {
            get => _documents;
            private set
            {
                _documents = value;
                NotifyPropertyChanged(nameof(Documents));
            }
        }
        private ObservableCollection<Document> _documents = new ObservableCollection<Document>();

        /// <summary>
        /// VRAI si la page tab de déclaration est visible
        /// </summary>
        public bool IsDeclarationVisible 
        { 
            get => _isDeclarationVisible;
            set
            {
                if (_isDeclarationVisible!=value)
                {
                    _isDeclarationVisible = value;
                    NotifyPropertyChanged(nameof(IsDeclarationVisible));
                }
            }
        }
        private bool _isDeclarationVisible;

        /// <summary>
        /// VRAI si la page tab des documents est visible
        /// </summary>
        public bool IsDocumentVisible
        {
            get => _isDocumentVisible;
            set
            {
                if (_isDocumentVisible != value)
                {
                    _isDocumentVisible = value;
                    NotifyPropertyChanged(nameof(IsDocumentVisible));
                }
            }
        }
        private bool _isDocumentVisible;

        /// <summary>
        /// VRAI si la page tab de l'imposition est visible
        /// </summary>
        public bool IsImpositionVisible
        {
            get => _isImpositionVisible;
            set
            {
                if (_isImpositionVisible != value)
                {
                    _isImpositionVisible = value;
                    NotifyPropertyChanged(nameof(IsImpositionVisible));
                }
            }
        }
        private bool _isImpositionVisible;

        /// <summary>
        /// Tab affiché
        /// </summary>
        private TabPage CurrentTabPage
        {
            get => _currentTabPage;
            set
            {
                if (value!= _currentTabPage)
                {
                    _currentTabPage = value;
                    IsDeclarationVisible = _currentTabPage == TabPage.Declaration;
                    IsDocumentVisible = _currentTabPage == TabPage.Document;
                    IsImpositionVisible = _currentTabPage == TabPage.Imposition;
                }
            }
        }
        private TabPage _currentTabPage = TabPage.Imposition;

        #endregion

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
            Documents = new ObservableCollection<Document>(Document.All.Where(_ => _.Year == Tax.Year));
            CurrentTabPage = TabPage.Declaration;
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
                            result.Add(new DeclarationItemViewModel(taxitem, ordre++));
                            break;
                        case TaxDefinition.LineType.Organism:
                            if (taxitem.BankAccountId == 0 && taxitem.OrganismId == 0)
                            {
                                result.Add(new DeclarationItemViewModel(taxitem, ordre++));
                            }
                            else
                            {
                                result.Add(new DeclarationOrganismLineViewModel(taxitem, ordre++));
                            }
                            break;
                        case TaxDefinition.LineType.Country:
                            if (taxitem.BankAccountId == 0 && taxitem.OrganismId == 0)
                            {
                                result.Add(new DeclarationItemViewModel(taxitem, ordre++));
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

        /// <summary>
        /// Visualisation des lignes de la déclaration des revenus d'impôt 
        /// </summary>
        private async void OnViewDeclaration()
        {
            try
            {
                CurrentTabPage = TabPage.Declaration;
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        /// <summary>
        /// Visualisation des documents liés à la déclaration des revenus d'impôt 
        /// </summary>
        private async void OnViewDocument()
        {
            try
            {
                CurrentTabPage = TabPage.Document;
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        /// <summary>
        /// Visualisation du calcul d'imposition liés à la déclaration des revenus d'impôt 
        /// </summary>
        private async void OnViewImposition()
        {
            try
            {
                CurrentTabPage = TabPage.Imposition;
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        /// <summary>
        /// Visualisation du calcul d'imposition liés à la déclaration des revenus d'impôt 
        /// </summary>
        private async void OnClickAddDocument()
        {
            try
            {
                await Shell.Current.GoToAsync(nameof(EditDocumentFiscalPage), new Dictionary<string, object>
                {
                    { App.Year, Tax.Year }
                });

            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        /// <summary>
        /// Visualisation du calcul d'imposition liés à la déclaration des revenus d'impôt 
        /// </summary>
        private async void OnClickEditDocument(Document doc)
        {
            try
            {
                await Shell.Current.GoToAsync(nameof(EditDocumentFiscalPage), new Dictionary<string, object>
                {
                    { App.FilePath, doc.FilePath }
                });

            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }
    }
}