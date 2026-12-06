using Business;
using System.Windows.Input;

namespace Main.ViewModels
{
    public class DeclarationItemLineViewModel : BaseViewModel, IDeclarationViewModel
    {
        public ICommand ClickEditAmount => new Command<DeclarationItemLineViewModel>(OnEdit);

        public int Id => Item.Id;

        public string Declaration { get; }

        public string Reference => Item.Reference;

        public string Description { get; private set; }

        public double Amount { get; private set; }

        public int Ordre { get; private set; }

        private readonly TaxDeclaration Item;

        public DeclarationItemLineViewModel(TaxDeclaration item, int ordre)
        {
            Item = item;
            Declaration = Item.Declaration;
            Amount = Item.Amount;
            Description = Item.Description;
            Ordre = ordre;
        }

        private async void OnEdit(DeclarationItemLineViewModel line)
        {
            await Shell.Current.GoToAsync($"{nameof(EditLineDeclarationPage)}", new Dictionary<string, object>
            {
                [App.Key] = line.Id
            });
        }
    }
}
