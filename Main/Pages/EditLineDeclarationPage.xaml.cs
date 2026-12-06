using Main.ViewModels;

namespace Main.Pages;

public partial class EditLineDeclarationPage : ContentPage, IQueryAttributable
{
    /// <summary>
    /// Appel avec un compte bancaire en paramètre pour pré-remplir les champs de la page
    /// </summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (BindingContext is EditLineDeclarationViewModel vm)
        {
            if (query.TryGetValue(App.Key, out var objId) && objId is int id)
            {
                vm.Init(id);
            }
        }
    }
    public EditLineDeclarationPage()
	{
		InitializeComponent();
	}
}