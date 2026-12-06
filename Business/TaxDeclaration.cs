using Business;
using Repository.Dbo;
using Repository.Entities;

namespace Business
{
    /// <summary>
    /// Lignes de la déclaration des revenus
    /// </summary>
    public class TaxDeclaration
    {
        /// <summary>
        /// Liste de toutes les lignes de la déclaration des revenus
        /// </summary>
        public static List<TaxDeclaration> All
        {
            get
            {
                if (_all == null)
                {
                    _all = new List<TaxDeclaration>();
                    var entities = DatabaseAccess.Instance.GetTaxes();
                    foreach (var entity in entities)
                    {
                        _all.Add(new TaxDeclaration(entity));
                    }
                }
                return _all;
            }
        }
        private static List<TaxDeclaration>? _all;

        /// <summary>
        /// Création d'une ligne de la déclaration des revenus
        /// </summary>
        public static TaxDeclaration Create(int year, string declaration, string reference, string note, int bankAccountId = 0, double amount = 0)
        {
            var line = All.FirstOrDefault(_=>_.Year == year && _.Declaration == declaration && _.Reference == reference && _.BankAccountId == bankAccountId);
            if (line == null)
            {
                var item = new DeclarationEntity()
                {
                    Year = year,
                    Declaration = declaration,
                    Reference = reference,
                    BankAccountId = bankAccountId,
                    Amount = amount,
                    Note = note,
                    DateMaj = DateTime.Now,
                };
                DatabaseAccess.Instance.Insert(item);
                line = new TaxDeclaration(item);
                All.Add(line);
            }
            else
            {
                // Dead code
                line.Item.Year = year;
                line.Item.Declaration = declaration;
                line.Item.Reference = reference;
                line.Item.Note= note;
                line.Item.BankAccountId = bankAccountId;
                line.Item.Amount = amount;
                line.Item.DateMaj = DateTime.Now;
                DatabaseAccess.Instance.Update(line.Item);
            }
            return line;
        }

        /// <summary>
        /// Sélection ou création d'une ligne de la déclaration des revenus
        /// </summary>
        public static TaxDeclaration SelectOrCreate(int year, string declaration, string reference, int bankAccountId = 0) => Select(year, declaration, reference, bankAccountId) ?? Create(year, declaration, reference, string.Empty, bankAccountId);

        /// <summary>
        /// Sélection d'une ligne de la déclaration des revenus
        /// </summary>
        public static TaxDeclaration? Select(int year, string declaration, string reference, int bankAccountId = 0) => All.FirstOrDefault(_ => _.Year == year && _.Declaration == declaration && _.Reference == reference && _.BankAccountId == bankAccountId);

        /// <summary>
        /// Référence de la clef
        /// </summary>
        public int Id => Item.Id;

        /// <summary>
        /// Année fiscale de la déclaration des revenus
        /// </summary>
        public int Year => Item.Year;

        /// <summary>
        /// Feuille fiscale de la déclaration des revenus
        /// </summary>
        public string Declaration => Item.Declaration;

        /// <summary>
        /// Description de la déclaration des revenus
        /// </summary>
        public string Description => DefinitionLine.Description;

        /// <summary>
        /// Ligne de référence de la déclaration des revenus
        /// </summary>
        public string Reference => Item.Reference;

        /// <summary>
        /// Commentaire de référence de la déclaration des revenus
        /// </summary>
        public string Note => Item.Note;

        /// <summary>
        /// Compte impactée de la déclaration des revenus
        /// </summary>
        public int BankAccountId => Item.BankAccountId;

        /// <summary>
        /// Montant de la déclaration des revenus
        /// </summary>
        public double Amount => Item.Amount;

        /// <summary>
        /// Entité de la ligne de la déclaration des revenus
        /// </summary>
        private readonly DeclarationEntity Item;

        /// <summary>
        /// Définition la ligne de la déclaration des revenus
        /// </summary>
        private DefinitionTaxLine DefinitionLine
        {
            get
            {
                if (_definitionLine == null)
                {
                    _definitionLine = DefinitionTaxLine.All.FirstOrDefault(_ => _.Declaration == Declaration && _.Reference == Reference);
                }
                System.Diagnostics.Debug.Assert(_definitionLine != null, $"La ligne de définition de la déclaration des revenus {Declaration} {Reference} n'existe pas");
                return _definitionLine;
            }
        }
        private DefinitionTaxLine? _definitionLine = null;

        /// <summary>
        /// Constructeur
        /// </summary>
        private TaxDeclaration(DeclarationEntity item)
        {
            Item = item;
        }

        /// <summary>
        /// Sauvegarde d'une ligne de la déclaration des revenus
        /// </summary>
        public void Save(string note, double amount = 0)
        {
            Item.Note = note;
            Item.Amount = amount;
            Item.DateMaj = DateTime.Now;
            DatabaseAccess.Instance.Update(Item);
        }
    }
}
