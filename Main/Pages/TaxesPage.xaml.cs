using Main.ViewModels;

namespace Main.Pages;

public partial class TaxesPage : ContentPage
{
	public TaxesPage()
	{
		InitializeComponent();
		BindingContext = new TaxesViewModel();
	}
}