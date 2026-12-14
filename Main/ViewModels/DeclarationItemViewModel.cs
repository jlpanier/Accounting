using Business;
using System.Windows.Input;

namespace Main.ViewModels
{
    public class DeclarationItemViewModel : BaseViewModel, IDeclarationViewModel
    {
        public ICommand ClickEditAmount => new Command<DeclarationItemViewModel>(OnEdit);

        public int Id => Item.Id;

        public string Reference => Item.Reference;

        public string Description => Item.Description;

        public string Support => Item.Support;

        public double Amount => Item.Amount;

        public int Ordre { get; private set; }

        private readonly TaxItem Item;

        public DeclarationItemViewModel(TaxItem item, int ordre)
        {
            Item = item;
            Ordre = ordre;
        }

        private async void OnEdit(DeclarationItemViewModel line)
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
