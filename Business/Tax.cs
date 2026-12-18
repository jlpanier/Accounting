
namespace Business
{
    /// <summary>
    /// Gestion des déclarations des revenus d'impôt
    /// </summary>
    public class Tax
    {
        /// <summary>
        /// Année de déclarations
        /// </summary>
        public readonly int Year;

        /// <summary>
        /// Liste des déclarations: feuilles fiscales 2044, 2042, 2047, 2042C
        /// </summary>
        public List<TaxDeclaration> Declarations;

        /// <summary>
        /// constructeur
        /// </summary>
        public Tax(int year)
        {
            Year = year;
            Declarations = new List<TaxDeclaration>();
        }

        /// <summary>
        /// Initialisation / Récupération des déclarations de revenus pour l'année fiscale
        /// </summary>
        public void Load()
        {
            Declarations = new List<TaxDeclaration>();
            var declarations = TaxDefinition.All.Where(_ => !string.IsNullOrWhiteSpace(_.Declaration)).Select(_ => _.Declaration).Distinct();
            foreach (var declaration in declarations)
            {
                var item = new TaxDeclaration(declaration, Year);
                item.Load();
                Declarations.Add(item);
            }
        }
    }
}
