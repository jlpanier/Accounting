using Business;
using Microsoft.Maui.Controls.Shapes;
using System.Collections.ObjectModel;

namespace Main.ViewModels
{
    public class TaxViewModel : BaseViewModel
    {
        public readonly Tax Tax;

        public TaxViewModel(Tax tax)
        {
            Tax = tax;
            Declarations = new ObservableCollection<LigneDeclarationViewModel>(TaxLineDefinition.All.Select(_ => LigneDeclarationViewModel.From(_)));
        }

        public string Header => $"Déclaration des revenus {Tax.Year}";
        
        public string SubHeader => $"Du 1er janvier {Tax.Year - 1} au 31 décembre {Tax.Year - 1}";

        public ObservableCollection<LigneDeclarationViewModel> Declarations { get; private set; } 

    }
}
