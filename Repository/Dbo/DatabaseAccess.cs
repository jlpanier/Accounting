using Repository.Entities;

namespace Repository.Dbo
{
    /// <summary>
    /// Gestion de la base de données SQLite
    /// </summary>
    public class DatabaseAccess: BaseDbo
    {
        /// <summary>
        /// Instance de la base de données SQLite
        /// </summary>
        public static DatabaseAccess Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null) _instance = new DatabaseAccess();
                    }
                }
                return _instance;
            }
        }
        private static DatabaseAccess? _instance;

        /// <summary>
        /// Lock
        /// </summary>
        private static readonly object _lock = new();

        public DatabaseAccess() : base()
        {
        }

        /// <summary>
        /// Tous les comptes bancaires  
        /// </summary>
        public IEnumerable<AccountEntity> GetAccounts()
        {
            lock (dbLock)
            {
                return Db.Query<AccountEntity>("SELECT * FROM ACCOUNT ");
            }
        }

        /// <summary>
        /// Toutes les actions
        /// </summary>
        public IEnumerable<ShareEntity> GetShares()
        {
            lock (dbLock)
            {
                return Db.Query<ShareEntity>("SELECT * FROM SHARES ");
            }
        }

        /// <summary>
        /// Balances mensuelles d'un compte bancaire
        /// </summary>
        public IEnumerable<AccountBalanceEntity> GetMonthlyBalances(int id)
        {
            lock (dbLock)
            {
                return Db.Query<AccountBalanceEntity>("SELECT * FROM ACCOUNT_BALANCE WHERE BankAccountId = ?", id);
            }
        }

        /// <summary>
        /// Obtenir les transferts bancaires
        /// </summary>
        public IEnumerable<TranferEntity> GetTransfers(int id)
        {
            lock (dbLock)
            {
                return Db.Query<TranferEntity>("SELECT * FROM TRANSFER WHERE BankAccountId = ? ", id);
            }
        }

        /// <summary>
        /// Obtenir les ordres d'achat et de vente d'actions
        /// </summary>
        public IEnumerable<OrderEntity> GetOrders(int id)
        {
            lock (dbLock)
            {
                return Db.Query<OrderEntity>("SELECT * FROM ORDERS WHERE BankAccountId = ? ", id);
            }
        }

        /// <summary>
        /// Obtenir les ordres d'achat et de vente d'actions
        /// </summary>
        public IEnumerable<DividendeEntity> GetDividentes(int id)
        {
            lock (dbLock)
            {
                return Db.Query<DividendeEntity>("SELECT * FROM DIVIDENDES WHERE BankAccountId = ? ", id);
            }
        }
        /// <summary>
        /// Balances mensuelles d'un plan epargne entreprise
        /// </summary>
        public IEnumerable<PeeEntity> GetMonthlyPee(int id)
        {
            lock (dbLock)
            {
                return Db.Query<PeeEntity>("SELECT * FROM PEE WHERE BankAccountId = ?", id);
            }
        }

        /// <summary>
        /// Balances mensuelles d'un plan epargne entreprise
        /// </summary>
        public IEnumerable<PeaEntity> GetMonthlyPea(int id)
        {
            lock (dbLock)
            {
                return Db.Query<PeaEntity>("SELECT * FROM PEA WHERE BankAccountId = ?", id);
            }
        }

        /// <summary>
        /// Balances mensuelles d'un bien SCPI
        /// </summary>
        public IEnumerable<ScpiEntity> GetMonthlyScpi(int id)
        {
            lock (dbLock)
            {
                return Db.Query<ScpiEntity>("SELECT * FROM SCPI WHERE BankAccountId = ?", id);
            }
        }

        /// <summary>
        /// Prix de l'action  
        /// </summary>
        public IEnumerable<PriceShareEntity> GetPriceShareById(int id)
        {
            lock (dbLock)
            {
                return Db.Query<PriceShareEntity>("SELECT * FROM PRICESHARES WHERE ShareId = ?", id);
            }
        }

        /// <summary>
        /// Montant des loyers d'un bien d'appartement
        /// </summary>
        public IEnumerable<MonthlyRentEntity> GetMonthlyRent(int id)
        {
            lock (dbLock)
            {
                return Db.Query<MonthlyRentEntity>("SELECT * FROM RENT WHERE AppartmentId = ?", id);
            }
        }

        /// <summary>
        /// Chargement de la configuration
        /// </summary>
        public IEnumerable<SettingsEntity> GetSettings()
        {
            lock (dbLock)
            {
                return Db.Query<SettingsEntity>("SELECT * FROM SETTINGS");
            }
        }

        /// <summary>
        /// Définitions des lignes de la déclaration des revenus d'impôt
        /// </summary>
        public IEnumerable<TaxLineDefinitionEntity> GetTaxLineDefinition()
        {
            lock (dbLock)
            {
                return Db.Query<TaxLineDefinitionEntity>("SELECT * FROM TAXDEFINITIONS");
            }
        }

        /// <summary>
        /// Lignes des déclarations des revenus d'impôt
        /// </summary>
        public IEnumerable<DeclarationEntity> GetTaxes()
        {
            lock (dbLock)
            {
                return Db.Query<DeclarationEntity>("SELECT * FROM DECLARATIONS");
            }
        }

        /// <summary>
        /// Lignes des organismes financiers
        /// </summary>
        public IEnumerable<OrganismEntity> GetOrganisms()
        {
            lock (dbLock)
            {
                return Db.Query<OrganismEntity>("SELECT * FROM ORGANISMS");
            }
        }

        /// <summary>
        /// Définition des paramètres fiscaux pour le calcul de l'imposition
        /// </summary>
        public IEnumerable<TaxParameterDefinitionEntity> GetTaxParameterDefinition()
        {
            lock (dbLock)
            {
                return Db.Query<TaxParameterDefinitionEntity>("SELECT * FROM TAX_PARAMETERS_DEFINITION");
            }
        }

        /// <summary>
        /// Définition des paramètres fiscaux pour le calcul de l'imposition
        /// </summary>
        public IEnumerable<TaxParameterEntity> GetTaxParameter()
        {
            lock (dbLock)
            {
                return Db.Query<TaxParameterEntity>("SELECT * FROM TAX_PARAMETERS");
            }
        }
    }
}
