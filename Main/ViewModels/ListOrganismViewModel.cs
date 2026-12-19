using Business;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Main.ViewModels
{
    /// <summary>
    /// Liste des organismes financiés
    /// </summary>
    public class ListOrganismViewModel : BaseViewModel
    {
        /// <summary>
        /// Ajout d'un organisme financié
        /// </summary>
        public ICommand ClickAdd => new Command(OnAdd);

        /// <summary>
        /// Ajout d'un organisme financié
        /// </summary>
        public ICommand ClickEdit => new Command<Organism>(OnEdit);

        /// <summary>
        /// Annuler 
        /// </summary>
        public ICommand ClickCancel => new Command<Organism>(OnCancel);

        /// <summary>
        /// Titre de la page
        /// </summary>
        public string Header => "Liste des organismes de gestion de comptes";

        /// <summary>
        /// Sous-titre de la page
        /// </summary>
        public string SubHeader => "Gestion des comptes";

        /// <summary>
        /// Liste des organismes de gestion de comptes
        /// </summary>
        public ObservableCollection<Organism> Items 
        { 
            get => _items;
            private set
            {
                _items = value;
                NotifyPropertyChanged(nameof(Items));
            }
        } 
        private ObservableCollection<Organism> _items  = new ObservableCollection<Organism>();

        /// <summary>
        /// Constructeur 
        /// </summary>
        public ListOrganismViewModel()
        {
        }

        /// <summary>
        /// Constructeur 
        /// </summary>
        public void Init()
        {
            Items = new ObservableCollection<Organism>(Business.Organism.All);
        }

        /// <summary>
        /// Ajout d'un organisme de gestion de comptes
        /// </summary>
        public async void OnAdd()
        {
            await Shell.Current.GoToAsync($"{nameof(EditOrganismPage)}");
        }

        /// <summary>
        /// Edition d'un organisme de gestion de comptes
        /// </summary>
        public async void OnEdit(Organism item)
        {
            await Shell.Current.GoToAsync($"{nameof(EditOrganismPage)}", new Dictionary<string, object>
            {
                [App.Key] = item.Id,
            });
        }

        /// <summary>
        /// Annuler l'édition   
        /// </summary>
        public async void OnCancel(Organism item)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
