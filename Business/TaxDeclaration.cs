namespace Business
{
    /// <summary>
    /// Gestion pour une déclaration: feuilles fiscales 2044, 2042, 2047, 2042C
    /// </summary>
    public class TaxDeclaration
    {
        /// <summary>
        /// Année de déclaration
        /// </summary>
        public readonly int Year;

        /// <summary>
        /// Déclaration: feuilles fiscales 2044, 2042, 2047, 2042C
        /// </summary>
        public readonly string Declaration;

        /// <summary>
        /// Déclaration de chaque ligne de la déclaration des feuilles fiscales 2044, 2042, 2047, 2042C
        /// </summary>
        public readonly List<TaxItem> Items;

        public TaxDeclaration(string declaration, int year)
        {
            Declaration = declaration;
            Year = year;
            Items = new List<TaxItem>();
        }

        /// <summary>
        /// Charge les éléments de la déclaration
        /// </summary>
        public void Load()
        {
            var taxdefinitions = TaxDefinition.All.Where(_ => _.Declaration == Declaration);
            foreach (var taxdefinition in taxdefinitions.OrderBy(_=>_.Reference))
            {
                Items.AddRange(TaxItem.GetTaxItems(Year, taxdefinition));
            }
        }

        /// <summary>
        /// Retourne la tax appliquée à la ligne de la déclaration
        /// </summary>
        /// <param name="reference"></param>
        /// <returns></returns>
        public double GetTaxAmount(string reference, int bankaccountid = 0, int organismid = 0)
        {
            var item = Items.FirstOrDefault(_ => _.Reference == reference && _.BankAccountId == bankaccountid && _.OrganismId == organismid);
            return item == null ? 0.0 : item.Amount;
        }

        /// <summary>
        /// Retourne la description appliquée à la ligne de la déclaration
        /// </summary>
        /// <param name="reference"></param>
        /// <returns></returns>
        public string GetTaxDescription(string reference, int bankaccountid = 0, int organismid = 0)
        {
            var item = Items.FirstOrDefault(_ => _.Reference == reference && _.BankAccountId==bankaccountid && _.OrganismId==organismid);
            return item == null ? string.Empty : item.Description;
        }
    }
}
