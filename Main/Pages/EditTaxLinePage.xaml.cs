using Main.ViewModels;

namespace Main.Pages;

public partial class EditTaxLinePage : ContentPage, IQueryAttributable
{

    /// <summary>
    /// Appel avec la clef en paramètre pour pré-remplir les champs de la page
    /// </summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (BindingContext is EditTaxLineViewModel vm)
        {
            if (query.TryGetValue("Id", out var objId) && objId is int taxid)
            {
                vm.Init(taxid);
            }
        }
    }

    public EditTaxLinePage()
	{
		InitializeComponent();
	}
}