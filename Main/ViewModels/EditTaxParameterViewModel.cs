using Business;
using Common;
using FFImageLoading.Helpers;
using System.Windows.Input;

namespace Main.ViewModels
{
    /// <summary>
    /// Edition des 
    /// </summary>
    public class EditTaxParameterViewModel : BaseViewModel
    {
        #region évènements

        /// <summary>
        /// Evènement de sauvegarde 
        /// </summary>
        public ICommand ClickSave => new Command(OnSave);

        /// <summary>
        /// Sauvegarde de l'organisme
        /// </summary>
        private async void OnSave()
        {
            try
            {
                double amount;
                if (double.TryParse(Abattement.Replace(".", ","), out amount))
                {
                    SetAmount(TaxParameterDefinition.TaxParameterCode.Abattement, amount);
                }
                if (double.TryParse(TauxForfaitaire.Replace(".", ","), out amount))
                {
                    SetAmount(TaxParameterDefinition.TaxParameterCode.TauxForfaitaire, amount);
                }
                if (double.TryParse(TauxImposition1.Replace(".", ","), out amount))
                {
                    SetAmount(TaxParameterDefinition.TaxParameterCode.TauxImposition1, amount);
                }
                if (double.TryParse(TauxImposition2.Replace(".", ","), out amount))
                {
                    SetAmount(TaxParameterDefinition.TaxParameterCode.TauxImposition2, amount);
                }
                if (double.TryParse(TauxImposition3.Replace(".", ","), out amount))
                {
                    SetAmount(TaxParameterDefinition.TaxParameterCode.TauxImposition3, amount);
                }
                if (double.TryParse(AmountMaxTranche1.Replace(".", ","), out amount))
                {
                    SetAmount(TaxParameterDefinition.TaxParameterCode.AmountMaxTranche1, amount);
                }
                if (double.TryParse(AmountMaxTranche2.Replace(".", ","), out amount))
                {
                    SetAmount(TaxParameterDefinition.TaxParameterCode.AmountMaxTranche2, amount);
                }
                if (double.TryParse(AmountMaxTranche3.Replace(".", ","), out amount))
                {
                    SetAmount(TaxParameterDefinition.TaxParameterCode.AmountMaxTranche3, amount);
                }
                if (double.TryParse(AmountGestionAppartement.Replace(".", ","), out amount))
                {
                    SetAmount(TaxParameterDefinition.TaxParameterCode.AmountGestionAppartement, amount);
                }
                if (double.TryParse(TauxImpositionCSGRDS.Replace(".", ","), out amount))
                {
                    SetAmount(TaxParameterDefinition.TaxParameterCode.TauxImpositionCSGRDS, amount);
                }
                if (double.TryParse(TauxImpositionPRESOL.Replace(".", ","), out amount))
                {
                    SetAmount(TaxParameterDefinition.TaxParameterCode.TauxImpositionPRESOL, amount);
                }
                if (double.TryParse(TauxImpositionCSGCRDS_BH.Replace(".", ","), out amount))
                {
                    SetAmount(TaxParameterDefinition.TaxParameterCode.TauxImpositionCSGCRDS_BH, amount);
                }


                await Shell.Current.GoToAsync(".."); // Retour à la page précédente
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        /// <summary>
        /// Assignation du paramètre fiscal pour le calcul de l'imposition
        /// </summary>
        /// <param name="code"></param>
        /// <param name="amount"></param>
        private void SetAmount(TaxParameterDefinition.TaxParameterCode code, double amount)
        {
            var item = TaxParameter.Select(Year, code);
            if (item == null)
            {
                item = TaxParameter.Create(Year, code, amount);
            }
            else
            {
                item.Save(Year, code, amount);
            }
        }

        /// <summary>
        /// Evènement annulé
        /// </summary>
        public ICommand ClickCancel => new Command(OnCancel);

        /// <summary>
        /// Annuler 
        /// </summary>
        public async void OnCancel()
        {
            await Shell.Current.GoToAsync(".."); // Retour à la page précédente
        }

        #endregion

        #region Propriétés

        /// <summary>
        /// Titre de la page
        /// </summary>
        public string Header => "Edition des paramètres fiscaux pour le calcul de l'imposition";

        /// <summary>
        /// Sous-titre de la page
        /// </summary>
        public string SubHeader
        {
            get => _subheader
                ;
            set
            {
                if (_subheader != value)
                {
                    _subheader = value;
                    NotifyPropertyChanged(nameof(SubHeader));
                }
            }
        }
        private string _subheader = "";

        /// <summary>
        /// Abattement ou frais réels sur les salaires, pensions, rentes
        /// </summary>
        public string Abattement
        {
            get => _abattement;
            set
            {
                if (_abattement!=value)
                {
                    _abattement = value;
                    NotifyPropertyChanged(nameof(Abattement));
                }
            }
        }
        private string _abattement = "";
        public string AbatementDesc { get; } = TaxParameterDefinition.TaxParameterCode.Abattement.GetStringValue();

        /// <summary>
        /// Taux forfaitaire sur les revenus imposables
        /// </summary>
        public string TauxForfaitaire
        {
            get => _tauxForfaitaire;
            set
            {
                if (_tauxForfaitaire != value)
                {
                    _tauxForfaitaire = value;
                    NotifyPropertyChanged(nameof(TauxForfaitaire));
                }
            }
        }
        private string _tauxForfaitaire = "";

        public string TauxForfaitaireDesc { get; } = TaxParameterDefinition.TaxParameterCode.TauxForfaitaire.GetStringValue();

        /// <summary>
        /// Imposition de la 1ere tranche
        /// </summary>
        public string TauxImposition1
        {
            get => _TauxImposition1;
            set
            {
                if (_TauxImposition1 != value)
                {
                    _TauxImposition1 = value;
                    NotifyPropertyChanged(nameof(TauxImposition1));
                }
            }
        }
        private string _TauxImposition1 = "";
        
        public string TauxImposition1Desc { get; } = TaxParameterDefinition.TaxParameterCode.TauxImposition1.GetStringValue();

        /// <summary>
        /// Imposition de la 2eme tranche
        /// </summary>
        public string TauxImposition2
        {
            get => _TauxImposition2;
            set
            {
                if (_TauxImposition2 != value)
                {
                    _TauxImposition2 = value;
                    NotifyPropertyChanged(nameof(TauxImposition2));
                }
            }
        }
        private string _TauxImposition2 = "";
        
        public string TauxImposition2Desc { get; } = TaxParameterDefinition.TaxParameterCode.TauxImposition2.GetStringValue();

        /// <summary>
        /// Imposition de la 3eme tranche
        /// </summary>
        public string TauxImposition3
        {
            get => _TauxImposition3;
            set
            {
                if (_TauxImposition3 != value)
                {
                    _TauxImposition3 = value;
                    NotifyPropertyChanged(nameof(TauxImposition3));
                }
            }
        }
        private string _TauxImposition3 = "";

        public string TauxImposition3Desc { get; } = TaxParameterDefinition.TaxParameterCode.TauxImposition3.GetStringValue();

        /// <summary>
        /// Montant max de la 1ere tranche
        /// </summary>
        public string AmountMaxTranche1
        {
            get => _AmountMaxTranche1;
            set
            {
                if (_AmountMaxTranche1 != value)
                {
                    _AmountMaxTranche1 = value;
                    NotifyPropertyChanged(nameof(AmountMaxTranche1));
                }
            }
        }
        private string _AmountMaxTranche1 = "";
        
        public string AmountMaxTranche1Desc { get; } = TaxParameterDefinition.TaxParameterCode.AmountMaxTranche1.GetStringValue();


        /// <summary>
        /// Montant max de la 2eme tranche
        /// </summary>
        public string AmountMaxTranche2
        {
            get => _AmountMaxTranche2;
            set
            {
                if (_AmountMaxTranche2 != value)
                {
                    _AmountMaxTranche2 = value;
                    NotifyPropertyChanged(nameof(AmountMaxTranche2));
                }
            }
        }
        private string _AmountMaxTranche2 = "";

        public string AmountMaxTranche2Desc { get; } = TaxParameterDefinition.TaxParameterCode.AmountMaxTranche2.GetStringValue();

        /// <summary>
        /// Montant max de la 3eme tranche
        /// </summary>
        public string AmountMaxTranche3
        {
            get => _AmountMaxTranche3;
            set
            {
                if (_AmountMaxTranche3 != value)
                {
                    _AmountMaxTranche3 = value;
                    NotifyPropertyChanged(nameof(AmountMaxTranche3));
                }
            }
        }
        private string _AmountMaxTranche3 = "";
        
        public string AmountMaxTranche3Desc { get; } = TaxParameterDefinition.TaxParameterCode.AmountMaxTranche3.GetStringValue();

        /// <summary>
        /// Montant frais de gestion appartement (2044 - ligne 222)
        /// </summary>
        public string AmountGestionAppartement
        {
            get => _AmountGestionAppartement;
            set
            {
                if (_AmountGestionAppartement != value)
                {
                    _AmountGestionAppartement = value;
                    NotifyPropertyChanged(nameof(AmountGestionAppartement));
                }
            }
        }
        private string _AmountGestionAppartement = "";

        public string AmountGestionAppartementDesc { get; } = TaxParameterDefinition.TaxParameterCode.AmountGestionAppartement.GetStringValue();

        /// <summary>
        /// Taux d'imposition CSG-CRDS
        /// </summary>
        public string TauxImpositionCSGRDS
        {
            get => _TauxImpositionCSGRDS;
            set
            {
                if (_TauxImpositionCSGRDS != value)
                {
                    _TauxImpositionCSGRDS = value;
                    NotifyPropertyChanged(nameof(TauxImpositionCSGRDS));
                }
            }
        }
        private string _TauxImpositionCSGRDS = "";

        public string TauxImpositionCSGRDS_Desc { get; } = TaxParameterDefinition.TaxParameterCode.TauxImpositionCSGRDS.GetStringValue();

        /// <summary>
        /// TTaux d'imposition PRE-SOL [BH]
        /// </summary>
        public string TauxImpositionCSGCRDS_BH
        {
            get => _TauxImpositionCSGCRDS_BH;
            set
            {
                if (_TauxImpositionCSGCRDS_BH != value)
                {
                    _TauxImpositionCSGCRDS_BH = value;
                    NotifyPropertyChanged(nameof(TauxImpositionCSGCRDS_BH));
                }
            }
        }
        private string _TauxImpositionCSGCRDS_BH = "";

        public string TauxImpositionCSGCRDS_BH_Desc { get; } = TaxParameterDefinition.TaxParameterCode.TauxImpositionCSGCRDS_BH.GetStringValue();

        /// <summary>
        /// TTaux d'imposition PRE-SOL [BH]
        /// </summary>
        public string TauxImpositionPRESOL
        {
            get => _TauxImpositionPRESOL;
            set
            {
                if (_TauxImpositionPRESOL != value)
                {
                    _TauxImpositionPRESOL = value;
                    NotifyPropertyChanged(nameof(TauxImpositionPRESOL));
                }
            }
        }
        private string _TauxImpositionPRESOL = "";

        public string TauxImpositionPRESOL_Desc { get; } = TaxParameterDefinition.TaxParameterCode.TauxImpositionPRESOL.GetStringValue();


        /// <summary>
        /// Pays de l'organisme
        /// </summary>
        public int Year;

        #endregion

        public EditTaxParameterViewModel()
        {

        }

        /// <summary>
        /// Initialisation des données
        /// </summary>
        public void Init(int year)
        {
            Year = year;
            SubHeader= $"Année {Year}";
            Abattement = TaxParameter.Select(Year, TaxParameterDefinition.TaxParameterCode.Abattement, 10.0).ToString();
            TauxForfaitaire = TaxParameter.Select(Year, TaxParameterDefinition.TaxParameterCode.TauxForfaitaire, 12.8).ToString();
            TauxImposition1 = TaxParameter.Select(Year, TaxParameterDefinition.TaxParameterCode.TauxImposition1, 0.0).ToString();
            TauxImposition2 = TaxParameter.Select(Year, TaxParameterDefinition.TaxParameterCode.TauxImposition2, 11.0).ToString();
            TauxImposition3 = TaxParameter.Select(Year, TaxParameterDefinition.TaxParameterCode.TauxImposition3, 30.0).ToString();
            AmountMaxTranche1 = TaxParameter.Select(Year, TaxParameterDefinition.TaxParameterCode.AmountMaxTranche1, 11600).ToString();
            AmountMaxTranche2 = TaxParameter.Select(Year, TaxParameterDefinition.TaxParameterCode.AmountMaxTranche2, 29579.0).ToString();
            AmountMaxTranche3 = TaxParameter.Select(Year, TaxParameterDefinition.TaxParameterCode.AmountMaxTranche3, 84577.0).ToString();
            AmountGestionAppartement = TaxParameter.Select(Year, TaxParameterDefinition.TaxParameterCode.AmountGestionAppartement, 20.0).ToString();

            TauxImpositionCSGRDS = TaxParameter.Select(Year, TaxParameterDefinition.TaxParameterCode.TauxImpositionCSGRDS, 9.7).ToString();
            TauxImpositionPRESOL = TaxParameter.Select(Year, TaxParameterDefinition.TaxParameterCode.TauxImpositionPRESOL, 7.50).ToString();
            TauxImpositionCSGCRDS_BH = TaxParameter.Select(Year, TaxParameterDefinition.TaxParameterCode.TauxImpositionCSGCRDS_BH, 11.10).ToString();
        }
    }
}
