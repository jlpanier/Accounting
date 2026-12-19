using Business;
using FFImageLoading.Helpers;
using Repository.Dbo;

namespace Main
{
    public partial class App : Application
    {
        public const string BankAccountId = "BankAccountId";

        public const string OrganismId = "KeyId²";

        public const string EffectiveOn = "EffectiveOn";

        public const string AccountTypes = "AccountTypes";

        public const string Year = "Year";

        public const string Key = "Key";

        public const string ShareId = "ShareId";

        public const string FilePath = "FilePath";

        public App()
        {
            InitializeComponent();
        }

        protected async Task InitialiseAsync()
        {
            try
            {
                _ = Appli.Instance.InitialiseAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur d'initialisation de la base de données : " + ex.Message);
                if (!DatabaseAccess.Instance.IsReady())
                {
                    var asset = ServiceHelper.GetService<IAssetService>();
                    await asset.CopyAssetAsync(BaseDbo.DatabaseName, Appli.Instance.DbPath);
                }
            }
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell());
            _ = InitialiseAsync();
            return window;
        }
    }
}
