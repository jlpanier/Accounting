using Common;
using Repository.Dbo;
using Repository.Entities;

namespace Business
{
    /// <summary>
    /// Gestion de la définition des lignes des déclarations des revenus
    /// </summary>
    public class TaxDefinition
    {
        /// <summary>
        /// Type de déclaration de la ligne
        /// </summary>
        public enum LineType
        {
            /// <summary>
            /// Ligne de déclaration des revenus d'impôt par défaut (sans sous-total ni total)
            /// </summary>
            [StringValue("Default")]
            [CodeValue("Default")]
            Default,
            /// <summary>
            /// Ligne de déclaration des revenus d'impôt pour chaque organisme SCPI (ex: 2CG, 2CK, 2TR, 2TS)
            /// </summary>
            [StringValue("SCPI")]
            [CodeValue("SCPI")]
            Organism,
            /// <summary>
            /// Ligne de déclaration des revenus d'impôt ppar pays
            /// </summary>
            [StringValue("Pays")]
            [CodeValue("Pays")]
            Country
        }

        #region static 

        /// <summary>
        /// Création d'une nouvelle ligne de la déclaration des revenus
        /// </summary>
        public static void Create(string declaration, string reference, string description, LineType linetype, bool isreadonly = true, string support="")
        {
           var item = new TaxLineDefinitionEntity()
            {
                Declaration= declaration,
                Reference = reference,
                LineType = (int)linetype,
                ReadOnly=isreadonly,
                DateMaj = DateTime.Now,
                Description = description,
                Order = 0,
                Support=support
            };
            var newitem = new TaxDefinition(item);
            All.Add(newitem);
            DatabaseAccess.Instance.Add(item);
        }

        /// <summary>
        /// Sélection d'une ligne de la déclaration des revenus
        /// </summary>
        public static TaxDefinition Select(string declaration, string reference) => All.FirstOrDefault(_ => _.Reference == reference && _.Declaration == declaration) ?? All.First(_ => _.Declaration == declaration);

        /// <summary>
        /// Liste de toutes les lignes de la déclaration des revenus
        /// </summary>
        public static List<TaxDefinition> All
        {
            get
            {
                if (_all==null)
                {
                    _all = new List<TaxDefinition>();
                    var entities = DatabaseAccess.Instance.GetTaxLineDefinition();
                    foreach (var entity in entities)
                    {
                        _all.Add(new TaxDefinition(entity));
                    }
                }
                return _all;
            }
        }
        private static List<TaxDefinition>? _all;

        /// <summary>
        /// Réinitialisation de toutes ces lignes
        /// </summary>
        public static void Reinitialisation()
        {
            All.ForEach(_ => DatabaseAccess.Instance.Remove(_.Item));
            All.Clear();
            Create("2042", "1AG", "Traitements, salaires", LineType.Default, false, "Dernier bulletin de salaire de l'année");
            Create("2042", "1GH", "Revenus d'heures supplémentaires et jours RTT exonérés", LineType.Default, false, "Dernier bulletin de salaire de l'année");
            Create("2042", "2TS", "Autres revenus distribués et assimilés (12,8% ou option)", LineType.Organism, false, "Relevé fiscal SCPI" );
            Create("2042", "2TR", "Produits de placement à revenu fixe sans abattement", LineType.Organism, false, "Relevé fiscal SCPI");
            Create("2042", "2BG", "Revenus des lignes 2DC, 2CH, 2TS, 2TR, 2TT déjà soumis aux  Prélèvements sociaux avec CSG déductible", LineType.Default, true);
            Create("2042", "2BH1", "Revenus déjà soumis aux prélèvements sociaux avec CSG déductible si option barème", LineType.Default, true);
            Create("2042", "2CK", "Prélèvement forfaitaire non libératoire déjà versé", LineType.Organism, false);
            Create("2042", "2CG", "Revenus déjà soumis aux prélèvements sociaux sans CSG déductible",  LineType.Organism, false);
            Create("2042", "2BH2", "Revenus financiers / Revenus déjà soumis aux prélèvements sociaux avec CSG déductible", LineType.Default, true);
            Create("2042", "3VZ", "Plus-values nettes de cession d’immeubles ou de biens meubles déjà imposées à 19%",  LineType.Organism, false);
            Create("2042", "4BA", "Revenus fonciers imposables REELS",  LineType.Default, true, "Report 2044 ligne 114 + ligne 263");
            Create("2042", "4BL", "dont revenus de source étrangère ouvrant droit à un crédit d’impôt égal à l’impôt français",  LineType.Default, true, "Report Rubrique 6");
            Create("2042", "4EA", "Revenus exonérés retenus pour le calcul du taux effectif",  LineType.Organism, true, "Report de la déclaration 2047 ligne 114");
            Create("2042", "4EB", "Charges déductibles", LineType.Default, true);
            Create("2042", "6DE", "Montant de la CSG déductible prérenseigné", LineType.Default, false);
            Create("2042", "6NS", "Cotisations versées sur les nouveaux plans d'épargne retraite", LineType.Default, true, "PER / Assurance vie");
            Create("2042", "8TK", "Revenus de source étrangère ouvrant droit à un crédit d’impôt égal à l’impôt français",  LineType.Organism, true, "Report déclaration 2047 - Rubrique 006");
            Create("2042", "8TI", "Revenus exonérés retenus pour le calcul du taux effectif autres que les salaires et pensions", LineType.Default, true);
            Create("2042", "8HV", "Prélèvement à la source sur salaires et pensions", LineType.Default, false, "Dernier bulletin de salaire de l'année - Impôt sur le revenu prélevé à la source");
            Create("2042", "8HW", "Acomptes d'impôt sur le revenu déjà payés", LineType.Default, false, "Acompte - Direction Générale des Finances Publiques : Revenus fonciers");
            Create("2042", "8HX", "Acomptes de prélèvements sociaux déjà payés", LineType.Default, false, "Acompte - Direction Générale des Finances Publiques : Prélèvements sociaux sur revenus fonciers");

            Create("2044", "111", "Revenus bruts",  LineType.Organism, false);
            Create("2044", "112", "Frais et charges (sauf intérêts d'emprunt)",  LineType.Organism, false);
            Create("2044", "113", "Intérêts d'emprunt", LineType.Organism, false, "Appartement somme des loyers brut - Compte rendu de gestion"); 
            Create("2044", "114", "Bénéfice (+) ou déficit (-) (lignes 111-112-113)",  LineType.Organism, false);
            Create("2044", "211", "Loyers (ou fermages) bruts encaissés", LineType.Default, true, "Loyer provenant des appartements");
            Create("2044", "212", "Dépenses mises par convention à la charge des locataires", LineType.Default, false);
            Create("2044", "213", "Recettes brutes diverses (y compris subventions ANAH et indemnités d'assurance)", LineType.Default, false);
            Create("2044", "214", "Valeur locative réelle des propriétés dont vous vous réservez la jouissance", LineType.Default, false);
            Create("2044", "215", "Total des recettes : lignes 211 à 214", LineType.Default, true, "Total des recettes");
            Create("2044", "221", "Frais d'administration et de gestion", LineType.Default, true, "Somme des frais de gestion et de garantie");
            Create("2044", "222", "Autres frais de gestion", LineType.Default, true, "20.00 € par appartement");
            Create("2044", "223", "Primes d'assurance", LineType.Default, true);
            Create("2044", "224", "Dépenses de réparation, d’entretien et d’amélioration", LineType.Default, true);
            Create("2044", "224bis", "En cas d’option : dépenses de travaux de rénovation énergétique", LineType.Default, true);
            Create("2044", "225", "Charges récupérables non récupérées au départ du locataire", LineType.Default, true);
            Create("2044", "226", "Indemnités d'éviction, frais de relogement", LineType.Default, true);
            Create("2044", "227", "Taxes foncières, taxes annexes de N-1", LineType.Default, false, "Total taxe foncière - taxe ordures ménagères");
            Create("2044", "228", "Déductions spécifiques", LineType.Default, true);
            Create("2044", "229", "Provisions pour charges payées en N-1", LineType.Default, false, "Charge de l'immeuble - cabinet Damoiseau");
            Create("2044", "230", "Régularisation des provisions pour charges déduites au titre de N-2", LineType.Default, false, "Décomptes des charges cabinet Damoiseau (Locatif)");
            Create("2044", "240", "Total des frais et charges : lignes 221 à 229 - ligne 230", LineType.Default, true, "Total des frais");
            Create("2044", "250", "Intérêts d'emprunt (remplir également la rubrique 410)", LineType.Default, true);
            Create("2044", "260", "REVENUS FONCIERS TAXABLES", LineType.Default, true);
            Create("2044", "261", "Ligne 215 - ligne 240 - ligne 250", LineType.Default, true, "Gain du revenu foncier");
            Create("2044", "262", "Réintégration du supplément de déduction", LineType.Default, true);
            Create("2044", "263", "Bénéfice (+) ou déficit (-) : ligne 261 + ligne 262", LineType.Default, true);
            Create("2044", "420", " Résultat : bénéfice ou déficit total - ligne 114 + ligne 263", LineType.Default, true);

            Create("2047", "004", "Revenus fonciers imposables en France", LineType.Organism, false);
            Create("2047", "006", "Revenus imposables ouvrant droit à un crédit d'impôt égal au montant de l'impôt français", LineType.Country, false);
            Create("2047", "232", "Intérêts - Pays d'encaissement ou d'origine des revenus", LineType.Default, true);
            Create("2047", "233", "Intérêts - Montant net encaissé", LineType.Default, true);
            Create("2047", "237", "Intérêts - Crédit d'impôt retenu", LineType.Default, true);
            Create("2047", "238", "Intérêts Crédit d'impôt inclus", LineType.Default, true);
            Create("2047", "250", "Intérêts n'ouvrant pas droit à crédit d'impôt", LineType.Default, false);
            Create("2047", "251", "Total des intérêts imposables / dont intérêts et autre produits de placement à revenu fixe", LineType.Default, false, "Relevé fiscal SCPI");
            Create("2047", "252", "Total des intérêts imposables / dont intérêts et autre produits de placement à revenu fixe", LineType.Default, false, "Relevé fiscal SCPI");

        }

        #endregion

        #region Propriétés

        /// <summary>
        /// Référence de la ligne de la déclaration des revenus
        /// </summary>
        public string Declaration => Item.Declaration;

        /// <summary>
        /// Référence unique de cette déclaration des revenus
        /// </summary>
        public string UniqueId => $"{Declaration}-{Reference}";

        /// <summary>
        /// Référence de la ligne de la déclaration des revenus
        /// </summary>
        public string Reference => Item.Reference;

        /// <summary>
        /// Référence de la ligne de la déclaration des revenus
        /// </summary>
        public int Id => Item.Id;

        /// <summary>
        /// Amount de la ligne de la déclaration des revenus
        /// </summary>
        public string Description => Item.Description;

        /// <summary>
        /// Amount de la ligne de la déclaration des revenus
        /// </summary>
        public string Support => Item.Support;

        /// <summary>
        /// Year de la ligne de la déclaration des revenus
        /// </summary>
        public int Order => Item.Order;

        /// <summary>
        /// Référence à l'entité
        /// </summary>
        public readonly TaxLineDefinitionEntity Item;

        /// <summary>
        /// VRAI, si cette ligne de déclaration des revenus est en readonly
        /// </summary>
        public bool ReadOnly => Item.ReadOnly;

        /// <summary>
        /// Type de la ligne de la déclaration des revenus
        /// </summary>
        public LineType Type => (LineType)Item.LineType;

        #endregion

        #region constructeur

        /// <summary>
        /// Constructeur
        /// </summary>
        private TaxDefinition(TaxLineDefinitionEntity entity)
        {
            Item = entity;
        }

        #endregion

        /// <summary>
        /// Mise à jour de la définition de la ligne de la déclaration des revenus
        /// </summary>
        public void Save(string declaration, string reference, string description, LineType linetype, bool isreadonly)
        {
            Item.Declaration = declaration;
            Item.Reference = reference;
            Item.Description = description;
            Item.Support = Support;
            Item.LineType = (int)linetype;
            Item.ReadOnly = isreadonly;
            Item.DateMaj = DateTime.Now;
            DatabaseAccess.Instance.Update(Item);
        }

        /// <summary>
        /// Suppression de la définition de la ligne de la déclaration des revenus
        /// </summary>
        public void Delete()
        {
            DatabaseAccess.Instance.Remove(Item);
        }
    }
}
