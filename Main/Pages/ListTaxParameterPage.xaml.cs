using Main.ViewModels;

namespace Main.Pages;

public partial class ListTaxParameterPage : ContentPage
{
	public ListTaxParameterPage()
	{
		InitializeComponent();
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ListTaxParameterViewModel vm)
        {
            vm.Init();
        }
    }
}