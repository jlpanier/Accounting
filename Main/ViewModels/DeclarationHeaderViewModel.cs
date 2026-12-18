namespace Main.ViewModels
{
    public class DeclarationHeaderViewModel : BaseViewModel, IDeclarationViewModel
    {
        public string Declaration { get; private set; }

        public int Ordre { get; private set; }
        public DeclarationHeaderViewModel(string declaration, int ordre)
        {
            Declaration = declaration;
            Ordre = ordre;
        }
    }
}
