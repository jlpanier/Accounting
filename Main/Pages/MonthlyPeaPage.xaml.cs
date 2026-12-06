using Main.ViewModels;

namespace Main.Pages;

public partial class MonthlyPeaPage : ContentPage, IQueryAttributable
{
    /// <summary>
    /// Appel avec un plan epargne entreprise en paramètre pour pré-remplir les champs de la page
    /// </summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (BindingContext is MonthlyPeaViewModel vm)
        {
            if (query.TryGetValue(App.BankAccountId, out var objId) && objId is int bankAccountId)
            {
                if (query.TryGetValue(App.EffectiveOn, out var objDate) && objDate is DateTime dt)
                {
                    vm.Init(bankAccountId, dt);
                }
            }
        }
    }

    public MonthlyPeaPage()
	{
		InitializeComponent();
	}
}