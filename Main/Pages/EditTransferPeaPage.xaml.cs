using Main.ViewModels;

namespace Main.Pages;

public partial class EditTransferPeaPage : ContentPage, IQueryAttributable
{
    /// <summary>
    /// Appel avec un plan epargne entreprise en paramètre pour pré-remplir les champs de la page
    /// </summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (BindingContext is EditTransferPeaViewModel vm)
        {
            if (query.TryGetValue(App.BankAccountId, out var objId) && objId is int bankAccountId && query.TryGetValue(App.EffectiveOn, out var objDate) && objDate is DateTime effectiveOn)
            {
                if (query.TryGetValue(App.Key, out var objkey) && objkey is int key)
                {
                    vm.Init(bankAccountId, effectiveOn, key);
                }
                else
                {
                    vm.Init(bankAccountId, effectiveOn);
                }
            }
        }
    }

    public EditTransferPeaPage()
	{
		InitializeComponent();
	}
}