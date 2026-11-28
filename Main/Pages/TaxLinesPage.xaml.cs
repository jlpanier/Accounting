using Main.ViewModels;

namespace Main.Pages;

public partial class TaxLinesPage : ContentPage
{
	public TaxLinesPage()
	{
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is TaxLinesViewModel vm)
        {
            vm.Init();
        }
    }
}