using Common;


namespace Main.ViewModels
{
    public class DocumentTypeViewModel
    {
        public static List<DocumentTypeViewModel> All => Enum.GetValues<Business.Document.DocumentTypes>().Select(_ => new DocumentTypeViewModel(_)).ToList();

        public string Name => DocumentType.GetStringValue();

        public readonly Business.Document.DocumentTypes DocumentType;
        
        private DocumentTypeViewModel(Business.Document.DocumentTypes type)
        {
            DocumentType = type;
        }
    }
}
