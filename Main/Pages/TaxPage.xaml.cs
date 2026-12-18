using Main.ViewModels;

namespace Main.Pages;

public partial class TaxPage : ContentPage
{
	public TaxPage()
	{
		InitializeComponent();
		BindingContext = new TaxViewModel();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is TaxViewModel vm)
        {
            vm.Init();
        }
    }
}