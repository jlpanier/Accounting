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
    }
}
