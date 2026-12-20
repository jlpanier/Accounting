using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using Main.ViewModels;
using Font = Microsoft.Maui.Font;

namespace Main 
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            var currentTheme = Application.Current!.RequestedTheme;
            ThemeSegmentedControl.SelectedIndex = currentTheme == AppTheme.Light ? 0 : 1;

            Routing.RegisterRoute(nameof(EditAccountPage), typeof(EditAccountPage));
            Routing.RegisterRoute(nameof(EditBalancePage), typeof(EditBalancePage));
            Routing.RegisterRoute(nameof(SelectTypeAccountPage), typeof(SelectTypeAccountPage));
            Routing.RegisterRoute(nameof(EditPeePage), typeof(EditPeePage));
            Routing.RegisterRoute(nameof(EditScpiPage), typeof(EditScpiPage));
            Routing.RegisterRoute(nameof(EditTransferPeaPage), typeof(EditTransferPeaPage));
            Routing.RegisterRoute(nameof(MonthlyPeaPage), typeof(MonthlyPeaPage));
            Routing.RegisterRoute(nameof(EditPurchasePeaPage), typeof(EditPurchasePeaPage));
            Routing.RegisterRoute(nameof(SharePage), typeof(SharePage));
            Routing.RegisterRoute(nameof(EditSellPeaPage), typeof(EditSellPeaPage));
            Routing.RegisterRoute(nameof(EditDividendePeaPage), typeof(EditDividendePeaPage));
            Routing.RegisterRoute(nameof(EditMonthSharePricePage), typeof(EditMonthSharePricePage));
            Routing.RegisterRoute(nameof(EditRentPage), typeof(EditRentPage));
            Routing.RegisterRoute(nameof(HistoricAppartmentPage), typeof(HistoricAppartmentPage));
            Routing.RegisterRoute(nameof(HistoricPeePage), typeof(HistoricPeePage));
            Routing.RegisterRoute(nameof(HistoricScpiPage), typeof(HistoricScpiPage));
            Routing.RegisterRoute(nameof(HistoricBalancePage), typeof(HistoricBalancePage));
            Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));
            Routing.RegisterRoute(nameof(EditSettingPage), typeof(EditSettingPage));
            Routing.RegisterRoute(nameof(DefinitionTaxLinesPage), typeof(DefinitionTaxLinesPage));
            Routing.RegisterRoute(nameof(TaxPage), typeof(TaxPage));
            Routing.RegisterRoute(nameof(EditDefinitionTaxLinePage), typeof(EditDefinitionTaxLinePage));
            Routing.RegisterRoute(nameof(EditLineDeclarationPage), typeof(EditLineDeclarationPage));
            Routing.RegisterRoute(nameof(ListOrganismPage), typeof(ListOrganismPage));
            Routing.RegisterRoute(nameof(EditOrganismPage), typeof(EditOrganismPage));
            Routing.RegisterRoute(nameof(EditDocumentFiscalPage), typeof(EditDocumentFiscalPage));
            Routing.RegisterRoute(nameof(ListTaxParameterPage), typeof(ListTaxParameterPage));
            Routing.RegisterRoute(nameof(EditTaxParameterPage), typeof(EditTaxParameterPage));
         }

        public static async Task DisplaySnackbarAsync(string message)
        {
            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

            var snackbarOptions = new SnackbarOptions
            {
                BackgroundColor = Color.FromArgb("#FF3300"),
                TextColor = Colors.White,
                ActionButtonTextColor = Colors.Yellow,
                CornerRadius = new CornerRadius(0),
                Font = Font.SystemFontOfSize(18),
                ActionButtonFont = Font.SystemFontOfSize(14)
            };

            var snackbar = Snackbar.Make(message, visualOptions: snackbarOptions);

            await snackbar.Show(cancellationTokenSource.Token);
        }

        public static async Task DisplayToastAsync(string message)
        {
            // Toast is currently not working in MCT on Windows
            if (OperatingSystem.IsWindows())
                return;

            var toast = Toast.Make(message, textSize: 18);

            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await toast.Show(cts.Token);
        }

        private void SfSegmentedControl_SelectionChanged(object sender, Syncfusion.Maui.Toolkit.SegmentedControl.SelectionChangedEventArgs e)
        {
            Application.Current!.UserAppTheme = e.NewIndex == 0 ? AppTheme.Light : AppTheme.Dark;
        }
    }
}
