using Business;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace Main.ViewModels
{
    /// <summary>
    /// Liste des paramètres fiscaux pour le calcul de l'imposition
    /// </summary>
    public class ListTaxParameterViewModel : BaseViewModel
    {
        #region evenements

        /// <summary>
        /// Ajout d'un organisme financié
        /// </summary>
        public ICommand ClickEdit => new Command<TaxParameterViewModel>(OnEdit);

        /// <summary>
        /// Edition d'un organisme de gestion de comptes
        /// </summary>
        public async void OnEdit(TaxParameterViewModel item)
        {
            await Shell.Current.GoToAsync($"{nameof(EditTaxParameterPage)}", new Dictionary<string, object>
            {
                [App.Year] = item.Year,
            });
        }

        /// <summary>
        /// Annuler 
        /// </summary>
        public ICommand ClickCancel => new Command(OnCancel);

        /// <summary>
        /// Annuler l'édition   
        /// </summary>
        public async void OnCancel()
        {
            await Shell.Current.GoToAsync("..");
        }

        #endregion

        /// <summary>
        /// Titre de la page
        /// </summary>
        public string Header => "Liste des paramètres fiscaux pour le calcul de l'imposition";

        /// <summary>
        /// Sous-titre de la page
        /// </summary>
        public string SubHeader => "-";

        /// <summary>
        /// Liste des organismes de gestion de comptes
        /// </summary>
        public ObservableCollection<TaxParameterViewModel> Items
        {
            get => _items;
            private set
            {
                _items = value;
                NotifyPropertyChanged(nameof(Items));
            }
        }
        private ObservableCollection<TaxParameterViewModel> _items = new ObservableCollection<TaxParameterViewModel>();

        /// <summary>
        /// Constructeur 
        /// </summary>
        public ListTaxParameterViewModel()
        {
        }

        /// <summary>
        /// Initialisation de la liste des paramètres fiscaux pour le calcul de l'imposition
        /// </summary>
        public void Init()
        {
            var items = new List<TaxParameterViewModel>();
            for (int year=DateTime.Now.Year+1; year >= DateTime.Now.Year - 10; year--)
            {
                items.Add(new TaxParameterViewModel(year));
            }
            Items = new ObservableCollection<TaxParameterViewModel>(items);
        }

    }

}
