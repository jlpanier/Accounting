using Main.ViewModels;

namespace Main.Templates
{
    /// <summary>
    /// Selection du template en fonction du viewmodel (type de compte)
    /// </summary>
    public class DeclarationTemplateSelector : DataTemplateSelector
    {
        /// <summary>
        /// Line de la déclaration des revenus
        /// </summary>
        public required DataTemplate DeclarationHeaderTemplate { get; set; }

        /// <summary>
        /// Ligne de la déclaration des revenus en lecture seule
        /// </summary>
        public required DataTemplate DeclarationItemTemplate { get; set; }

        /// <summary>
        /// Line de la déclaration des revenus
        /// </summary>
        public required DataTemplate DeclarationSubItemTemplate { get; set; }

        protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
        {
            return item switch
            {
                DeclarationHeaderViewModel => DeclarationHeaderTemplate,
                DeclarationReadOnlyViewModel => DeclarationItemTemplate,
                DeclarationOrganismLineViewModel => DeclarationSubItemTemplate,
                _ => DeclarationItemTemplate
            };
        }
    }

}
