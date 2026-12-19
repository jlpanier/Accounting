using Main.ViewModels;

namespace Main.Pages;

public partial class EditDocumentFiscalPage : ContentPage, IQueryAttributable
{

    /// <summary>
    /// Appel avec un compte bancaire en paramètre pour pré-remplir les champs de la page
    /// </summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (BindingContext is EditDocumentFiscalViewModel vm)
        {
            if (query.TryGetValue(App.Year, out var objYear) && objYear is int year)
            {
                vm.Init(year);
            }

            if (query.TryGetValue(App.FilePath, out var objfile) && objfile is string filepath)
            {
                vm.Init(filepath);
            }
        }
    }

    public EditDocumentFiscalPage()
	{
		InitializeComponent();
	}
}