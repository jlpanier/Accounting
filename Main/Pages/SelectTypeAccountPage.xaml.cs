using Main.ViewModels;
using static Business.BaseAccount;

namespace Main.Pages;

public partial class SelectTypeAccountPage : ContentPage, IQueryAttributable
{
    /// <summary>
    /// Appel avec un type de compte bancaire en paramètre pour pré-remplir les champs de la page
    /// </summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (BindingContext is SelectTypeAccountViewModel vm && query.TryGetValue(App.AccountTypes, out var obj) && obj is AccountType item)
        {
            vm.Init(item);
        }
    }

    public SelectTypeAccountPage()
	{
		InitializeComponent();
        BindingContext = new SelectTypeAccountViewModel();
    }

}