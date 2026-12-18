using Business;
using System.Windows.Input;
using FFImageLoading.Helpers;

namespace Main.ViewModels
{
    /// <summary>
    /// View modele pour l'édition des organismes financiés
    /// </summary>
    public class EditOrganismViewModel : BaseViewModel
    {
        /// <summary>
        /// Evènement de sauvegarde de l'organisme financié
        /// </summary>
        public ICommand ClickSave => new Command(OnSave);

        /// <summary>
        /// Evènement annulé
        /// </summary>
        public ICommand ClickCancel => new Command(OnCancel);

        /// <summary>
        /// Evènement de suppression de l'organisme financié
        /// </summary>
        public ICommand ClickDelete  => new Command(OnDelete);

        /// <summary>
        /// Titre de la page
        /// </summary>
        public string Header => "Edition organisme de gestion de comptes";

        /// <summary>
        /// Sous-titre de la page
        /// </summary>
        public string SubHeader => "-";

        /// <summary>
        /// Nom de l'organisme
        /// </summary>
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    NotifyPropertyChanged(nameof(Name));
                }
            }
        }
        public string _name = "";

        /// <summary>
        /// Adresse de l'organisme
        /// </summary>
        public string Address
        {
            get => _address;
            set
            {
                if (_address != value)
                {
                    _address = value;
                    NotifyPropertyChanged(nameof(Address));
                }
            }
        }
        public string _address = "";

        /// <summary>
        /// Ville de l'organisme
        /// </summary>
        public string City
        {
            get => _city;
            set
            {
                if (_city != value)
                {
                    _city = value;
                    NotifyPropertyChanged(nameof(City));
                }
            }
        }
        public string _city = "";

        /// <summary>
        /// Pays de l'organisme
        /// </summary>
        public string Country
        {
            get => _country;
            set
            {
                if (_country != value)
                {
                    _country = value;
                    NotifyPropertyChanged(nameof(Country));
                }
            }
        }
        private string _country = "";


        /// <summary>
        /// Initialisation des données
        /// </summary>
        public void Init(int id)
        {
            var item = Organism.All.FirstOrDefault(_=>_.Id == id);
            if (item==null)
            {
                Name = "";
                Address = "";
                City = "";
                Country = "";
            }
            else
            {
                Name = item.Name;
                Address = item.Address;
                City = item.City;
                Country = item.Country;
            }
        }

        /// <summary>
        /// Sauvegarde de l'organisme
        /// </summary>
        private async void OnSave()
        {
            try
            {
                var item = Organism.All.FirstOrDefault(_ => _.Name == Name);
                if (item == null)
                {
                    item = Organism.Create(Name, Address, City, Country);
                }
                else
                {
                    item.Save(Name, Address, City, Country);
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
        /// Suppression de l'organisme
        /// </summary>
        public async void OnDelete()
        {
            try
            {
                var item = Organism.All.FirstOrDefault(_ => _.Name == Name);
                if (item != null)
                {
                    item.Delete();
                }
                await Shell.Current.GoToAsync(".."); // Retour à la page précédente
            }
            catch(Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }
    }
}
