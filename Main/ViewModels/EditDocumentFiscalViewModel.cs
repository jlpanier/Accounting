using Business;
using FFImageLoading.Helpers;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Main.ViewModels
{
    public class EditDocumentFiscalViewModel:BaseViewModel
    {
        #region évènements

        /// <summary>
        /// Evenement pour sauvegarde
        /// </summary>
        public ICommand ClickSave => new Command(OnSave);

        /// <summary>
        /// Evenement pour annuler l'adition
        /// </summary>
        public ICommand ClickCancel => new Command(OnCancel);

        /// <summary>
        /// Pour supprimer cette action
        /// </summary>
        public ICommand ClickDelete => new Command(OnDelete);

        /// <summary>
        /// Pour supprimer cette action
        /// </summary>
        public ICommand ClickNew => new Command(OnNew);

        /// <summary>
        /// Visualisation de l'aide en ligne
        /// </summary>
        public ICommand ClickView => new Command(OnView);

        #endregion

        #region Propriétés

        /// <summary>
        /// Ensembles des organismes
        /// </summary>
        public ObservableCollection<Organism> Organisms
        {
            get 
            {
                if (_organisms == null)
                {
                    _organisms = new ObservableCollection<Organism>(Business.Organism.All);
                }
                return _organisms;
            }
        }
        private ObservableCollection<Organism>? _organisms;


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
        /// Ensembles des organismes
        /// </summary>
        public List<DocumentTypeViewModel> DocumentTypes { get => DocumentTypeViewModel.All; }

        /// <summary>
        /// Organisme sélectionné pour ce compte
        /// </summary>
        public DocumentTypeViewModel? SelectedDocumentType
        {
            get => _selectedDocumentType;
            set
            {
                if (_selectedDocumentType != value)
                {
                    _selectedDocumentType = value;
                    NotifyPropertyChanged(nameof(SelectedDocumentType));
                }
            }
        }
        private DocumentTypeViewModel? _selectedDocumentType;


        /// <summary>
        /// VRAI si l'aide en ligne peut être visualisée
        /// </summary>
        public bool CanView { get => File.Exists(FilePath); }

        /// <summary>
        /// VRAI si l'aide en ligne peut être supprimée
        /// </summary>
        public bool CanDelete { get => string.IsNullOrEmpty(FilePath); }

        /// <summary>
        /// chemin physique de l'aide en ligne
        /// </summary>
        public string FilePath
        {
            get { return _filePath; }
            set
            {
                if (_filePath != value)
                {
                    _filePath = value;
                    NotifyPropertyChanged(nameof(FilePath));
                }
            }
        }
        private string _filePath = string.Empty;

        #endregion

        public EditDocumentFiscalViewModel()
        {
        }

        /// <summary>
        /// Référence de l'organisme
        /// </summary>
        private string Origin = "";

        /// <summary>
        /// Référence de l'organisme
        /// </summary>
        private int Year;

        /// <summary>
        /// Initialisation des données
        /// </summary>
        public void Init(int year)
        {
            Year = year;
        }

        /// <summary>
        /// Initialisation des données
        /// </summary>
        public void Init(string origin)
        {
            Origin = origin;
            var doc = Document.All.FirstOrDefault(_=>_.FilePath == origin);
            if (doc!=null)
            {
                SelectedOrganism = doc.Organism;
                FilePath = doc.FilePath;
                NotifyPropertyChanged(nameof(CanView));
            }
        }

        /// <summary>
        /// Sauvegarde des données
        /// </summary>
        public async void OnSave()
        {
            try
            {
                if (SelectedOrganism == null)
                {
                    throw new Exception("Sélection d'un organism");
                }
                if (!CanView)
                {
                    throw new Exception("Sélection d'un PDF aide en ligne");
                }
                if (SelectedDocumentType == null)
                {
                    throw new Exception("Sélection d'un type de document");
                }

                var doc = Document.All.FirstOrDefault(_=>_.FilePath == Origin);
                if (doc==null)
                {
                    Document.Create(SelectedOrganism, Year, SelectedDocumentType.DocumentType, FilePath);
                }
                else
                {
                    doc.Save(SelectedOrganism, Year, SelectedDocumentType.DocumentType, FilePath);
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
                var doc = Document.All.First(_ => _.FilePath == Origin);
                if (doc != null)
                {
                    doc.Delete();
                }
                await Shell.Current.GoToAsync(".."); // Retour à la page précédente
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        /// <summary>
        /// Sélection d'une nouvelle aide en ligne
        /// </summary>
        public async void OnNew()
        {
            try
            {
                var result = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Choisir une aide à la déclaration fiscale au format PDF",
                    FileTypes = FilePickerFileType.Pdf
                });

                if (result != null)
                {
                    FilePath = result.FullPath;
                    NotifyPropertyChanged(nameof(CanView));
                }
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        /// <summary>
        /// Visualisation de l'aide en ligne
        /// </summary>
        public async void OnView()
        {
            try
            {
                PdfOpener.OpenPdf(FilePath);
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }
    }
}
