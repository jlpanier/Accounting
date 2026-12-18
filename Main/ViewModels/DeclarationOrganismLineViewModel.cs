using Business;
using Common;
using System.Windows.Input;

namespace Main.ViewModels
{
    public class DeclarationOrganismLineViewModel : BaseViewModel, IDeclarationViewModel
    {
        public ICommand ClickEditAmount => new Command<DeclarationOrganismLineViewModel>(OnEdit);

        public int Id => Item.Id;

        public string Label => BankAccount.Accounts.First(_=>_.BankAccountId == Item.BankAccountId).Label;

        public string Reference => Item.Reference;

        public int BankAccountId => Item.BankAccountId;

        public string Description { get; private set; }

        public double Amount => Item.Amount;

        public int Ordre { get; private set; }

        private readonly TaxItem Item;

        public DeclarationOrganismLineViewModel(TaxItem item, int ordre)
        {
            var organism = Organism.All.FirstOrDefault(_ => _.Id == item.OrganismId);
            if (organism==null)
            {
                throw new Exception($"Organisme inconnu ({item.OrganismId})!");
            }
            var account = BankAccount.Accounts.FirstOrDefault(_ => _.BankAccountId == item.BankAccountId);
            if (account == null)
            {
                Item = item;
                Ordre = ordre;
                if (Item.Country != TaxItem.Countries.None)
                {
                    Description = organism.Name + " - " + Item.Country.GetStringValue() + " " + Item.Note;
                }
                else
                {
                    Description = organism.Name + " - " + Item.Note;
                }
            }
            else
            {
                Item = item;
                Ordre = ordre;
                Description = string.IsNullOrWhiteSpace(Item.Note)
                    ? account.Label + " - " + organism.FullAddress
                    : account.Label + " - " + organism.FullAddress + " → " + Item.Note;
            }
        }

        private async void OnEdit(DeclarationOrganismLineViewModel line)
        {
            await Shell.Current.GoToAsync($"{nameof(EditLineDeclarationPage)}", new Dictionary<string, object>
            {
                [App.Key] = line.Id
            });
        }
    }
}
