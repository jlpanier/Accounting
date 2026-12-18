using Main.ViewModels;

namespace Main.Pages;

public partial class EditDefinitionTaxLinePage : ContentPage, IQueryAttributable
{

    /// <summary>
    /// Appel avec la clef en paramètre pour pré-remplir les champs de la page
    /// </summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (BindingContext is EditDefinitionTaxLineViewModel vm)
        {
            if (query.TryGetValue(App.Key, out var objId) && objId is int taxid)
            {
                vm.Init(taxid);
            }
        }
    }

    public EditDefinitionTaxLinePage()
	{
		InitializeComponent();
	}
}