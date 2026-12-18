using Main.ViewModels;

namespace Main.Pages;

/// <summary>
/// Gestion de la définition des lignes de la déclaration des revenus d'impôt
/// </summary>
public partial class DefinitionTaxLinesPage : ContentPage
{
	public DefinitionTaxLinesPage()
	{
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is DefinitionTaxLinesViewModel vm)
        {
            vm.Init();
        }
    }
}