namespace Main.ViewModels
{
    public class DeclarationSubTotalLineViewModel : BaseViewModel, IDeclarationViewModel
    {
        public double Amount { get; private set; }

        public int Ordre { get; private set; }

        public DeclarationSubTotalLineViewModel(double amount, int ordre)
        {
            Amount = amount;
            Ordre = ordre;
        }
    }
}
