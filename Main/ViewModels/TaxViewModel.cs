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
        /// Affichage de la déclaration des impôts de l'année précédante
        /// </summary>
        public ICommand ClickPreviousYear => new Command(OnClickPreviousYear);

        /// <summary>
        /// Affichage de la déclaration des impôts de l'année précédante
        /// </summary>
        private async void OnClickPreviousYear()
        {
            try
            {
                if (Tax.Year > 2000)
                {
                    Tax = new Tax(Tax.Year-1);
                    Tax.Load();
                    Declarations = new ObservableCollection<IDeclarationViewModel>(From(Tax.Declarations));
                    Documents = new ObservableCollection<Document>(Document.All.Where(_ => _.Year == Tax.Year));
                    CurrentTabPage = TabPage.Declaration;
                    NotifyPropertyChanged(nameof(Header));
                    NotifyPropertyChanged(nameof(SubHeader));
                }
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        /// <summary>
        /// Affichage de la déclaration des impôts de l'année précédante
        /// </summary>
        public ICommand ClickNextYear => new Command(OnClickNextYear);

        /// <summary>
        /// Affichage de la déclaration des impôts de l'année précédante
        /// </summary>
        private async void OnClickNextYear()
        {
            try
            {
                if (Tax.Year <= DateTime.Now.Year)
                {
                    Tax = new Tax(Tax.Year+1);
                    Tax.Load();
                    Declarations = new ObservableCollection<IDeclarationViewModel>(From(Tax.Declarations));
                    Documents = new ObservableCollection<Document>(Document.All.Where(_ => _.Year == Tax.Year));
                    CurrentTabPage = TabPage.Declaration;
                    NotifyPropertyChanged(nameof(Header));
                    NotifyPropertyChanged(nameof(SubHeader));
                }
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        /// <summary>
        /// Affichage de la déclaration des impôts
        /// </summary>
        public ICommand ClickAddDocument => new Command(OnClickAddDocument);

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
        /// Affichage de la déclaration des impôts
        /// </summary>
        public ICommand ClickEditDocument => new Command<Document>(OnClickEditDocument);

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

        /// <summary>
        /// Affichage de la déclaration des impôts
        /// </summary>
        public ICommand ClickDeclaration => new Command(OnViewDeclaration);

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
        /// Affichage des documents liés à la taxes des impôts
        /// </summary>
        public ICommand ClickDocument => new Command(OnViewDocument);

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
        /// Affichage de l'avis de déclaration liés à la taxes des impôts
        /// </summary>
        public ICommand ClickImposition => new Command(OnViewImposition);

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
        /// Affichage des lignes de déclaration des revenus d'impôt
        /// </summary>
        public ICommand ClickTaxDefinition => new Command(OnViewTaxDefinition);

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
        /// Affichage des paramètres utilisés pour le calcul de la tax
        /// </summary>
        public ICommand ClickTaxParameters => new Command(OnClickTaxParameters);


        /// <summary>
        /// Affichage des paramètres utilisés pour le calcul de la tax
        /// </summary>
        private async void OnClickTaxParameters()
        {
            try
            {
                await Shell.Current.GoToAsync(nameof(ListTaxParameterPage));
            }
            catch (Exception ex)
            {
                await ServiceHelper.GetService<IAlertService>()!.ShowAlertAsync(ex);
            }
        }

        #endregion

        #region Propriétés

        /// <summary>
        /// Objet de la tax de déclaration des revenus d'impôt
        /// </summary>
        public Tax Tax;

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
        /// Lignes des documents liés à la déclaration des revenus d'impôt
        /// </summary>
        public ObservableCollection<TaxImpositionViewModel> Impositions
        {
            get => _impositions;
            private set
            {
                _impositions = value;
                NotifyPropertyChanged(nameof(Impositions));
            }
        }
        private ObservableCollection<TaxImpositionViewModel> _impositions = new ObservableCollection<TaxImpositionViewModel>();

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
                    Compute();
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

        /// <summary>
        /// Initialise la liste des lignes de l'avis d'imposition
        /// </summary>
        private void Compute()
        {
            List<TaxImpositionViewModel> impositions = new List<TaxImpositionViewModel>();
            var declaration = Tax.Declarations.FirstOrDefault(_ => _.Declaration == "2042");
            if (declaration!=null)
            {
                string reference = "1AG";
                int amount1AG = (int)Math.Round(declaration.GetTaxAmount(reference));
                string desc = declaration.GetTaxDescription(reference);
                impositions.Add(new TaxImpositionViewModel(reference, desc, amount1AG));
                
                var taux = TaxParameter.Select(Tax.Year,TaxParameterDefinition.TaxParameterCode.Abattement, 10.0);
                var abattement = (int)(amount1AG * taux / 100);
                impositions.Add(new TaxImpositionViewModel($"Déduction {taux:N1}% ou frais réels", -abattement));
                impositions.Add(new TaxImpositionViewModel("Salaires, pensions, rentes nets", amount1AG-abattement, true));


                reference = "4BA";
                desc = declaration.GetTaxDescription(reference);
                int amount4BA = (int)Math.Round(declaration.GetTaxAmount(reference));
                impositions.Add(new TaxImpositionViewModel(reference, desc, amount4BA));

                impositions.Add(new TaxImpositionViewModel("Revenu brut global", amount1AG - abattement + amount4BA));

                reference = "6DE";
                desc = declaration.GetTaxDescription(reference);
                int amount6DE = (int)Math.Round(declaration.GetTaxAmount(reference));
                impositions.Add(new TaxImpositionViewModel(reference, desc, -amount6DE));

                reference = "6NS";
                desc = declaration.GetTaxDescription(reference);
                int amount6NS = (int)Math.Round(declaration.GetTaxAmount(reference));
                impositions.Add(new TaxImpositionViewModel(reference, desc, -amount6NS));


                int amountimpossable = amount1AG - abattement + amount4BA - amount6DE - amount6NS;
                impositions.Add(new TaxImpositionViewModel($"Revenu imposable", amountimpossable, true));

                reference = "4EA";
                int amount4EA = (int)Math.Round(declaration.GetTaxAmount(reference));
                desc = declaration.GetTaxDescription(reference);
                impositions.Add(new TaxImpositionViewModel(reference, desc, amount4EA));
                int amountmondiaux = amountimpossable + amount4EA;
                impositions.Add(new TaxImpositionViewModel($"Taux effectif (revenu total ou mondial)", amountmondiaux));


                // Nous ne sommes pas à l'abri que l'on soit taxé dès le 1er euro
                var amountmaxtranche1 = TaxParameter.Select(Tax.Year, TaxParameterDefinition.TaxParameterCode.AmountMaxTranche1, 0);
                var tauximposition = TaxParameter.Select(Tax.Year, TaxParameterDefinition.TaxParameterCode.TauxImposition1, 0);
                double amounttranche = amountmondiaux > amountmaxtranche1 ? amountmaxtranche1 : amountmondiaux;
                double impositiontranche1 = tauximposition * amounttranche / 100.0;
                impositions.Add(new TaxImpositionViewModel($"Tranche 1 de 0.00€ à  {amountmaxtranche1:N0}€ soit {tauximposition:N2}% de {amounttranche}€", impositiontranche1));

                var amountmaxtranche2 = TaxParameter.Select(Tax.Year, TaxParameterDefinition.TaxParameterCode.AmountMaxTranche2, 0);
                tauximposition = TaxParameter.Select(Tax.Year, TaxParameterDefinition.TaxParameterCode.TauxImposition2, 0);
                amounttranche = amountmondiaux > amountmaxtranche2 ? amountmaxtranche2 - amountmaxtranche1 : amountmondiaux-amountmaxtranche1;
                double impositiontranche2 = tauximposition * amounttranche / 100.0;
                impositions.Add(new TaxImpositionViewModel($"Tranche 2 de{amountmaxtranche1+1:N0}€ à {amountmaxtranche2:N0}€ soit {tauximposition:N2}% de {amounttranche}€", impositiontranche2));

                var amountmaxtranche3 = TaxParameter.Select(Tax.Year, TaxParameterDefinition.TaxParameterCode.AmountMaxTranche3, 0);
                tauximposition = TaxParameter.Select(Tax.Year, TaxParameterDefinition.TaxParameterCode.TauxImposition3, 0);
                amounttranche = amountmondiaux > amountmaxtranche3 ? amountmaxtranche3 - amountmaxtranche2 : amountmondiaux - amountmaxtranche2;
                double impositiontranche3 = tauximposition * amounttranche / 100.0;
                impositions.Add(new TaxImpositionViewModel($"Tranche 3 de{amountmaxtranche2 + 1:N0}€ à {amountmaxtranche3:N0}€ soit {tauximposition:N2}% de {amounttranche}€", impositiontranche3));

                var impositiontheorique = impositiontranche1 + impositiontranche2 + impositiontranche3;
                impositions.Add(new TaxImpositionViewModel("Impôt théorique avant application du taux effectif", impositiontheorique));

                var tauxeffectif = 100 * impositiontheorique / amountmondiaux;
                impositions.Add(new TaxImpositionViewModel($"Calcule du taux effectif - 100 x {impositiontheorique:N0} / {amountmondiaux:N0} soit {tauxeffectif:N2}%", tauxeffectif));
                var amountimpossablefinal = tauxeffectif * amountimpossable / 100.0;
                impositions.Add(new TaxImpositionViewModel($"Impôt après application du taux effectif : {tauxeffectif:N2}% x {amountimpossable:N0}", amountimpossablefinal));
                impositions.Add(new TaxImpositionViewModel($"Impôt avant réductions d'impôt", amountimpossablefinal, true));

                reference = "8TK";
                int amount8TK = (int)Math.Round(declaration.GetTaxAmount(reference));
                desc = declaration.GetTaxDescription(reference);
                impositions.Add(new TaxImpositionViewModel(reference, desc, amount8TK));
                int creditimpots = (int)(amount8TK * amountimpossablefinal/ amountimpossable);
                impositions.Add(new TaxImpositionViewModel($"Crédit d'impôt sur rev. étrangers : {amount8TK:N0} x {amountimpossablefinal:N0} / {amountimpossable:N0}", -creditimpots));


                reference = "2TS";
                int amount2TS = (int)Math.Round(declaration.GetTaxAmount(reference));
                desc = declaration.GetTaxDescription(reference);
                impositions.Add(new TaxImpositionViewModel(reference, desc, amount2TS));

                reference = "2TR";
                int amount2TR = (int)Math.Round(declaration.GetTaxAmount(reference));
                desc = declaration.GetTaxDescription(reference);
                impositions.Add(new TaxImpositionViewModel(reference, desc, amount2TR));
                impositions.Add(new TaxImpositionViewModel($"Revenus au taux forfaitaire", amount2TR + amount2TS));
                var tauxforfaitaire = TaxParameter.Select(Tax.Year, TaxParameterDefinition.TaxParameterCode.TauxForfaitaire, 0);
                var impotforfaitaire = tauxforfaitaire * (amount2TR + amount2TS) / 100.0;
                impositions.Add(new TaxImpositionViewModel($"Impôt proportionnel {tauxforfaitaire:N2}% de {amount2TR + amount2TS:N0}", impotforfaitaire));

                reference = "2CK";
                int amount2CK = (int)Math.Round(declaration.GetTaxAmount(reference));
                desc = declaration.GetTaxDescription(reference);
                impositions.Add(new TaxImpositionViewModel(reference, desc, -amount2CK));
                var totalnet = amountimpossablefinal - creditimpots + impotforfaitaire - amount2CK;
                impositions.Add(new TaxImpositionViewModel("Total de l'impôt sur le revenu net", totalnet, true));

                reference = "8HV";
                int amount8HV = (int)Math.Round(declaration.GetTaxAmount(reference));
                desc = declaration.GetTaxDescription(reference);
                impositions.Add(new TaxImpositionViewModel(reference, desc, -amount8HV));

                reference = "8HW";
                int amount8HW = (int)Math.Round(declaration.GetTaxAmount(reference));
                desc = declaration.GetTaxDescription(reference);
                impositions.Add(new TaxImpositionViewModel(reference, desc, -amount8HW));
                impositions.Add(new TaxImpositionViewModel($"Solde d'impôt sur les revenus {Tax.Year-1}", totalnet - amount8HW - amount8HV, true));

                reference = "4BA";
                desc = declaration.GetTaxDescription(reference);
                impositions.Add(new TaxImpositionViewModel(reference, desc, amount4BA));


                tauximposition = TaxParameter.Select(Tax.Year, TaxParameterDefinition.TaxParameterCode.TauxImpositionCSGRDS, 0);
                var amountCsgCrds = tauximposition * amount4BA / 100.0;
                impositions.Add(new TaxImpositionViewModel($"Montant de l'imposition CSG-CRDS au taux de {tauximposition:N2}%", amountCsgCrds));

                reference = "2CG";
                double amountCsgCrdsBh = 0.0;
                int amount2CG = (int)Math.Round(declaration.GetTaxAmount(reference));
                if (amount2TR + amount2TS > amount2CG)
                {
                    tauximposition = TaxParameter.Select(Tax.Year, TaxParameterDefinition.TaxParameterCode.TauxImpositionCSGCRDS_BH, 0);
                    var amount = amount2TR + amount2TS - amount2CG;
                    amountCsgCrdsBh = tauximposition * amount / 100.0;
                    impositions.Add(new TaxImpositionViewModel($"Montant de l'imposition CSG-CRDS BH+ au taux de {tauximposition:N2}% de {amount}", amountCsgCrdsBh));
                }

                tauximposition = TaxParameter.Select(Tax.Year, TaxParameterDefinition.TaxParameterCode.TauxImpositionPRESOL, 0);
                var amountPrelSol = tauximposition * amount4BA / 100.0;
                impositions.Add(new TaxImpositionViewModel($"Montant de l'imposition PRE SOL au taux de {tauximposition:N2}%", amountPrelSol));
                impositions.Add(new TaxImpositionViewModel($"Crédit d'impôt sur rev. étrangers : {amount8TK:N0} x {amountimpossablefinal:N0} / {amountimpossable:N0}", -creditimpots));

                var amountprelevementsociaux = amountCsgCrds + amountCsgCrdsBh + amountPrelSol - creditimpots;
                impositions.Add(new TaxImpositionViewModel($"Total des prélèvements sociaux nets", amountprelevementsociaux));

                reference = "8HX";
                int amount8HX = (int)Math.Round(declaration.GetTaxAmount(reference));
                desc = declaration.GetTaxDescription(reference);
                impositions.Add(new TaxImpositionViewModel(reference, desc, -amount8HX));
                impositions.Add(new TaxImpositionViewModel($"Solde des prélèvements sociaux {Tax.Year - 1}", amountprelevementsociaux - amount8HX));
                impositions.Add(new TaxImpositionViewModel($"Solde d'impôt sur les revenus {Tax.Year - 1}", totalnet - amount8HW - amount8HV, true));
                impositions.Add(new TaxImpositionViewModel($"TOTAL DE VOTRE IMPOSITION NETTE RESTANT A PAYER", totalnet - amount8HW - amount8HV + amountprelevementsociaux - amount8HX, true));
                impositions.Add(new TaxImpositionViewModel("", 0));
            }
            Impositions = new ObservableCollection<TaxImpositionViewModel>(impositions);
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


    }
}