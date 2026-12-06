using Business;
using Main.ViewModels;

namespace Main.Pages;

public partial class TaxPage : ContentPage
{
	public TaxPage()
	{
		InitializeComponent();
		BindingContext = new TaxViewModel(new Tax(DateTime.Now.Year));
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