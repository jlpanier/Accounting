using Common;
using Repository.Dbo;
using Repository.Entities;
using static Business.BaseAccount;

namespace Business
{
    /// <summary>
    /// Gestion de la définition des lignes des déclarations des revenus
    /// </summary>
    public class TaxLineDefinition
    {
        /// <summary>
        /// Création d'une nouvelle ligne de la déclaration des revenus
        /// </summary>
        public static void Create(string declaration, string reference, string description, IEnumerable<AccountType> accounttypes)
        {
            if (All.Any(_=>_.Reference == reference && _.Declaration==declaration))
            {
                throw new Exception($"Référence {reference} existe déjà");
            }
            var item = new TaxLineDefinitionEntity()
            {
                Declaration= declaration,
                Reference = reference,
                Account = GetAccountTypesString(accounttypes),
                DateMaj = DateTime.Now,
                Description = description,
                Order = 0,
            };
            var newitem = new TaxLineDefinition(item);
            All.Add(newitem);
            DatabaseAccess.Instance.Add(item);
        }

        public static void Init()
        {
            TaxLineDefinition.All.ForEach(_=> DatabaseAccess.Instance.Remove(_.Item));
            TaxLineDefinition.All.Clear();
            TaxLineDefinition.Create("2042", "1AG", "Salaires", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "1GH", "Revenus d'heures supplémentaires et jours RTT exonérés", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "2TS", "Autres revenus distribués et assimilés (12,8% ou option)", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "2TR", "Produits de placement à revenu fixe sans abattement", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "2BG", "Revenus des lignes 2DC, 2CH, 2TS, 2TR, 2TT déjà soumis aux  Prélèvements sociaux avec CSG déductible", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "2BH1", "Revenus déjà soumis aux prélèvements sociaux avec CSG déductible si option barème", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "2CK", "Prélèvement forfaitaire non libératoire déjà versé", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "2CG", "Revenus déjà soumis aux prélèvements sociaux sans CSG déductible", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "2BH2", "Revenus financiers / Revenus déjà soumis aux prélèvements sociaux avec CSG déductible", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "???", "Plus-values imposables sur cessions d'immeubles ou de biens meubles", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "3VZ", "Plus-values nettes de cession d’immeubles ou de biens meubles déjà imposées à 19%", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "4BA", "Revenus fonciers imposables REELS", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "4BL", "dont revenus de source étrangère ouvrant droit à un crédit d’impôt égal à l’impôt français", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "4EA", "Revenus exonérés retenus pour le calcul du taux effectif", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "4EB", "Charges déductibles", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "6DE", "Montant de la CSG déductible prérenseigné", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "6NS", "Cotisations versées sur les nouveaux plans d'épargne retraite", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "8TK", "Revenus de source étrangère ouvrant droit à un crédit d’impôt égal à l’impôt français", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "8TI", "Revenus exonérés retenus pour le calcul du taux effectif autres que les salaires et pensions", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "8HV", "Prélèvement à la source sur salaires et pensions", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "8HW", "Acomptes d'impôt sur le revenu déjà payés", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2042", "8HX", "Acomptes de prélèvements sociaux déjà payés", new[] { Business.BankAccount.AccountType.Cheque });

            TaxLineDefinition.Create("2044", "111", "Revenus bruts", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "112", "Frais et charges (sauf intérêts d'emprunt)", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "113", "Intérêts d'emprunt", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "114", "Bénéfice (+) ou déficit (-) (lignes 111-112-113)", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "211", "Loyers (ou fermages) bruts encaissés", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "212", "Dépenses mises par convention à la charge des locataires", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "213", "Recettes brutes diverses (y compris subventions ANAH et indemnités d'assurance)", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "214", "Valeur locative réelle des propriétés dont vous vous réservez la jouissance", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "215", "Total des recettes : lignes 211 à 214", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "221", "Frais d'administration et de gestion", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "222", "Autres frais de gestion", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "223", "Primes d'assurance", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "224-1", "Dépenses de réparation, d’entretien et d’amélioration", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "224-2", "En cas d’option : dépenses de travaux de rénovation énergétique", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "225", "Charges récupérables non récupérées au départ du locataire", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "226", "Indemnités d'éviction, frais de relogement", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "227", "Taxes foncières, taxes annexes de N-1", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "228", "Déductions spécifiques", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "229", "Provisions pour charges payées en N-1", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "230", "Régularisation des provisions pour charges déduites au titre de N-2", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "240", "Total des frais et charges : lignes 221 à 229 - ligne 230", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "250", "Intérêts d'emprunt (remplir également la rubrique 410)", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "260", "REVENUS FONCIERS TAXABLES", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "261", "Ligne 215 - ligne 240 - ligne 250", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "262", "Réintégration du supplément de déduction", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2044", "263", "Bénéfice (+) ou déficit (-) : ligne 261 + ligne 262", new[] { Business.BankAccount.AccountType.Cheque });

            TaxLineDefinition.Create("2047", "Rubrique 4", "Revenus fonciers imposables en France", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2047", "232", "Intérêts - Pays d'encaissement ou d'origine des revenus", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2047", "233", "Intérêts - Montant net encaissé", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2047", "237", "Intérêts - Crédit d'impôt retenu", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2047", "238", "Intérêts Crédit d'impôt inclus", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2047", "250", "Intérêts n'ouvrant pas droit à crédit d'impôt", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2047", "251", "Total des intérêts imposables / dont intérêts et autre produits de placement à revenu fixe", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2047", "252", "Total des intérêts imposables / dont intérêts et autre produits de placement à revenu fixe", new[] { Business.BankAccount.AccountType.Cheque });
            TaxLineDefinition.Create("2047", "Rubrique 6", "Revenus imposables ouvrant droit à un crédit d'impôt égal au montant de l'impôt français", new[] { Business.BankAccount.AccountType.Cheque });

        }

        /// <summary>
        /// Liste de toutes les lignes de la déclaration des revenus
        /// </summary>
        public static List<TaxLineDefinition> All
        {
            get
            {
                if (_all==null)
                {
                    _all = new List<TaxLineDefinition>();
                    var entities = DatabaseAccess.Instance.GetTaxLineDefinition();
                    foreach (var entity in entities)
                    {
                        _all.Add(new TaxLineDefinition(entity));
                    }
                }
                return _all;
            }
        }
        private static List<TaxLineDefinition>? _all;

        /// <summary>
        /// Référence de la ligne de la déclaration des revenus
        /// </summary>
        public string Declaration => Item.Declaration;

        /// <summary>
        /// Référence de la ligne de la déclaration des revenus
        /// </summary>
        public string Reference => Item.Reference;

        /// <summary>
        /// Référence de la ligne de la déclaration des revenus
        /// </summary>
        public int Id => Item.Id;

        /// <summary>
        /// Description de la ligne de la déclaration des revenus
        /// </summary>
        public string Desc => Item.Description;

        /// <summary>
        /// Types de comptes impactés par la ligne de la déclaration des revenus
        /// </summary>
        public List<AccountType> AccountType
        {
            get
            {
                    _accountType = new List<AccountType>();
                    if (!string.IsNullOrWhiteSpace(Item.Account))
                    {
                        var codes = Item.Account.Split("|");
                        foreach(var code in codes)
                        {
                            foreach (AccountType type in Enum.GetValues(typeof(AccountType)))
                            {
                                if (code == type.GetCodeValue())
                                {
                                    _accountType.Add(type);
                                }
                            }
                        }
                }
                return _accountType;
            }
        }
        private List<AccountType>? _accountType;

        /// <summary>
        /// Order de la ligne de la déclaration des revenus
        /// </summary>
        public int Order => Item.Order;

        /// <summary>
        /// Référence à l'entité
        /// </summary>
        public readonly TaxLineDefinitionEntity Item;
        
        private TaxLineDefinition(TaxLineDefinitionEntity entity)
        {
            Item = entity;
        }

        public void Save(string declaration, string reference, string description, IEnumerable<AccountType> accounttypes)
        {
            Item.Declaration = declaration;
            Item.Reference = reference;
            Item.Description = description;
            Item.Account = GetAccountTypesString(accounttypes);
            Item.DateMaj = DateTime.Now;
            DatabaseAccess.Instance.Update(Item);
        }

        public void Delete()
        {
            DatabaseAccess.Instance.Remove(Item);
        }

        private static string GetAccountTypesString(IEnumerable<AccountType> accounttypes)
        {
            var accounttypestr = "";
            foreach (var accounttype in accounttypes)
            {
                if (string.IsNullOrWhiteSpace(accounttypestr))
                {
                    accounttypestr = accounttype.GetCodeValue();
                }
                else
                {
                    accounttypestr += "|" + accounttype.GetCodeValue();
                }
            }
            return accounttypestr;
        }
    }
}
