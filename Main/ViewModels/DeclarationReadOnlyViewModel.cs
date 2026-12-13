using Business;
using System.Windows.Input;

namespace Main.ViewModels
{
    public class DeclarationReadOnlyViewModel : BaseViewModel, IDeclarationViewModel
    {
        public ICommand ClickEditAmount => new Command<DeclarationReadOnlyViewModel>(OnEdit);

        public int Id => Item.Id;

        public string Reference => Item.Reference;

        public string Description { get; private set; }

        public double Amount { get; private set; }

        public int Ordre { get; private set; }

        private readonly TaxItem Item;

        public DeclarationReadOnlyViewModel(TaxItem item, int ordre)
        {
            Item = item;
            Amount = Item.Amount;
            Description = Item.Description;
            Ordre = ordre;
        }

        private async void OnEdit(DeclarationReadOnlyViewModel line)
        {
            if (!Item.IsReadonly)
            {
                await Shell.Current.GoToAsync($"{nameof(EditLineDeclarationPage)}", new Dictionary<string, object>
                {
                    [App.Key] = line.Id
                });
            }
        }
    }
}
