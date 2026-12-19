using Main.ViewModels;

namespace Main.Pages;

public partial class ListOrganismPage : ContentPage
{
	public ListOrganismPage()
	{
		InitializeComponent();
	}

    protected override void OnAppearing()
	{
		base.OnAppearing();
        if(BindingContext is ListOrganismViewModel vm)
		{
			vm.Init();
		}
    }
}