using Business;
using System.Collections.ObjectModel;

namespace Main.ViewModels
{
    public class LigneDeclarationViewModel : BaseViewModel
    {
        public static LigneDeclarationViewModel From(DefinitionTaxLine item) => new LigneDeclarationViewModel()
        {
            Amount = 0,
            Declaration = item.Declaration,
            Desc = item.Description,
            Reference = item.Reference
        };

        public string Declaration { get; set; } = "";
        public string Reference { get; set; } = "";

        public string Desc { get; set; } = "";

        public double Amount { get; set; }
    }
}
