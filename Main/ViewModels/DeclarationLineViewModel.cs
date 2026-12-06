using Business;
using System.Windows.Input;
using static Business.BaseAccount;

namespace Main.ViewModels
{
    public class DeclarationLineViewModel : BaseViewModel, IDeclarationViewModel
    {
        public string Declaration { get; private set; }

        public int Ordre { get; private set; }
        public DeclarationLineViewModel(string declaration, int ordre)
        {
            Declaration = declaration;
            Ordre = ordre;
        }
    }
}
