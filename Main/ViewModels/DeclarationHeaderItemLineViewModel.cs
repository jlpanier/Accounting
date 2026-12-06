using Business;
using System.Windows.Input;
using static Business.BaseAccount;

namespace Main.ViewModels
{
    public class DeclarationHeaderItemLineViewModel : BaseViewModel, IDeclarationViewModel
    {
        public string Reference => Item.Reference;

        public string Description => Item.Description;

        public int Ordre { get; private set; }

        private readonly DefinitionTaxLine Item;


        public DeclarationHeaderItemLineViewModel(DefinitionTaxLine item, int ordre)
        {
            Item = item;
            Ordre = ordre;
        }

    }
}
