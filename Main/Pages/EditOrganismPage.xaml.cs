using Main.ViewModels;

namespace Main.Pages;

public partial class EditOrganismPage : ContentPage, IQueryAttributable
{
	public EditOrganismPage()
	{
		InitializeComponent();
	}

    /// <summary>
    /// Appel avec un compte bancaire en paramètre pour pré-remplir les champs de la page
    /// </summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (BindingContext is EditOrganismViewModel vm)
        {
            if (query.TryGetValue(App.Key, out var objid) && objid is int id)
            {
                vm.Init(id);
            }
        }
    }
}