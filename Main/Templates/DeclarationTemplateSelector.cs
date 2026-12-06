using Main.ViewModels;

namespace Main.Templates
{
    /// <summary>
    /// Selection du template en fonction du viewmodel (type de compte)
    /// </summary>
    public class DeclarationTemplateSelector : DataTemplateSelector
    {
        /// <summary>
        /// Titre de la déclaration des revenus
        /// </summary>
        public required DataTemplate DeclarationTemplate { get; set; }

        /// <summary>
        /// Line de la déclaration des revenus
        /// </summary>
        public required DataTemplate DeclarationHeaderItemTemplate { get; set; }

        /// <summary>
        /// Line de la déclaration des revenus
        /// </summary>
        public required DataTemplate DeclarationItemTemplate { get; set; }

        /// <summary>
        /// Line de la déclaration des revenus
        /// </summary>
        public required DataTemplate DeclarationSubItemTemplate { get; set; }

        /// <summary>
        /// Line de la déclaration des revenus
        /// </summary>
        public required DataTemplate DeclarationSubTotalTemplate { get; set; }

        protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
        {
            return item switch
            {
                DeclarationLineViewModel => DeclarationTemplate,
                DeclarationHeaderItemLineViewModel => DeclarationHeaderItemTemplate,
                DeclarationItemLineViewModel => DeclarationItemTemplate,
                DeclarationSubItemLineViewModel => DeclarationSubItemTemplate,
                DeclarationSubTotalLineViewModel => DeclarationSubTotalTemplate,
                _ => DeclarationItemTemplate
            };
        }
    }

}
