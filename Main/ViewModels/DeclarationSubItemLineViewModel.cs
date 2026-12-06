using Business;
using Common;
using System.Windows.Input;
using static Business.BaseAccount;

namespace Main.ViewModels
{
    public class DeclarationSubItemLineViewModel : BaseViewModel, IDeclarationViewModel
    {
        public ICommand ClickEditAmount => new Command<DeclarationSubItemLineViewModel>(OnEdit);

        public int Id => Item.Id;

        public string Label => BankAccount.Accounts.First(_=>_.BankAccountId == Item.BankAccountId).Label;

        public string Reference => Item.Reference;

        public int BankAccountId => Item.BankAccountId;

        public string Description { get; private set; }

        public double Amount => Item.Amount;

        public int Ordre { get; private set; }

        private readonly TaxDeclaration Item;

        public DeclarationSubItemLineViewModel(TaxDeclaration item, int ordre)
        {
            var account = BankAccount.Accounts.First(_ => _.BankAccountId == item.BankAccountId);
            Item = item;
            Ordre = ordre;
            Description = string.IsNullOrWhiteSpace(Item.Note)
                ? account.Type.GetStringValue() + " - " + account.Label
                : account.Type.GetStringValue() + " - " + account.Label + " : " + Item.Note;
        }

        private async void OnEdit(DeclarationSubItemLineViewModel line)
        {
            await Shell.Current.GoToAsync($"{nameof(EditLineDeclarationPage)}", new Dictionary<string, object>
            {
                [App.Key] = line.Id
            });
        }
    }
}
