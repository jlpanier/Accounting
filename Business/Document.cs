using Common;

namespace Business
{
    public class Document
    {
        /// <summary>
        /// Natrure du document
        /// </summary>
        public enum DocumentTypes 
        {
            [StringValue("Aide à la déclaration des revenus")]
            [CodeValue("ADR")]
            Aide,
            [StringValue("Information liée à la déclaration des revenus")]
            [CodeValue("INF")]
            Info,
            [StringValue("Fiche de salaire")]
            [CodeValue("SAL")]
            Salaire,
            [StringValue("Document fiscale banquaire")]
            [CodeValue("DFB")]
            DocumentFiscal,
            [StringValue("Compte rendu de gestion")]
            [CodeValue("CRG")]
            CompteRendu,
            [StringValue("Déclaration en ligne des revenus 2042")]
            [CodeValue("DLR2042")]
            Declaration2042,
            [StringValue("Déclaration en ligne des revenus 2044")]
            [CodeValue("DLR2044")]
            Declaration2044,
            [StringValue("Déclaration en ligne des revenus 2047")]
            [CodeValue("DLR2047")]
            Declaration2047,
            [StringValue("Avis d'imposition sur les revenus et prélèvements")]
            [CodeValue("AIR")]
            Avis,
            [StringValue("Avis de taxe foncière")]
            [CodeValue("ATF")]
            TaxFonciere,
            [StringValue("Décompte de charges")]
            [CodeValue("SYN")]
            Syndic,
        }

        /// <summary>
        /// Recherche de tous les documents
        /// </summary>
        public static List<Document> All
        {
            get
            {
                if (_all==null)
                {
                    _all = new List<Document>();
                    foreach(DocumentTypes nature in Enum.GetValues(typeof(DocumentTypes)))
                    {
                        var files = Directory.GetFiles(Appli.Instance.FilePath, $"{nature.GetCodeValue()}.*.pdf");
                        foreach (var file in files)
                        {
                            var filename = Path.GetFileName(file);
                            var parts = filename.Split('.');
                            // parts[0] = nature du document
                            // parts[1] = Organism.Name
                            // parts[2] = Year
                            // parts[3] = index
                            // parts[4] = pdf
                            if (parts.Length == 5)
                            {
                                var organism = Organism.All.FirstOrDefault(_ => _.Name == parts[1]);
                                if (organism != null)
                                {
                                    if (int.TryParse(parts[2], out int year) && int.TryParse(parts[3], out int index))
                                    {
                                        _all.Add(new Document(organism, year, nature, file));
                                    }
                                }
                            }
                        }
                    }
                }
                return _all;
            }
        }
        private static List<Document>? _all;

        /// <summary>
        /// Recherche de tous les documents
        /// </summary>
        public static Document Create(Organism organism, int year, DocumentTypes nature, string sourcefile)
        {
            if (year < DateTime.Now.AddYears(-11).Year)
            {
                throw new Exception($"Année d'imposition {year} incorrecte!");
            }
            var destfile = GetNewName(organism, nature, year);
            File.Copy(sourcefile, destfile, true);
            var doc = new Document(organism, year, nature, destfile);
            All.Add(doc);
            return doc;
        }

        /// <summary>
        /// Organisme à l'origine de cet aide en ligne
        /// </summary>
        public Organism Organism;

        /// <summary>
        /// Nom de l'organisme à l'origine de cet aide en ligne
        /// </summary>
        public string Name => Organism == null ? string.Empty : Organism.Name;

        /// <summary>
        /// Année d'imposition
        /// </summary>
        public int Year { get; private set; }

        /// <summary>
        /// Nom du fichier
        /// </summary>
        public string FileName => System.IO.Path.GetFileName(FilePath);

        /// <summary>
        /// Type du document
        /// </summary>
        public DocumentTypes DocumentType { get; private set; }

        /// <summary>
        /// DocumentType du document
        /// </summary>
        public string Description => DocumentType.GetStringValue();

        /// <summary>
        /// Chemin du document
        /// </summary>
        public string FilePath;

        private Document(Organism organism, int year, DocumentTypes nature, string file)
        {
            Organism = organism;
            Year = year;
            FilePath = file;
            DocumentType = nature;
        }

        /// <summary>
        /// Modification du document
        /// </summary>
        public void Save(Organism organism, int year, DocumentTypes nature, string sourcefile)
        {
            if (year < DateTime.Now.AddYears(11).Year)
            {
                throw new Exception($"Année d'imposition {year} incorrecte!");
            }
            if (sourcefile != FilePath)
            {
                FilePath = GetNewName(organism, nature, year);
                DocumentType = nature;
                Organism = organism;
                Year = year;
                File.Copy(sourcefile, FilePath, true);
            }
        }

        /// <summary>
        /// Suppression du document
        /// </summary>
        public void Delete()
        {
            if (File.Exists(FilePath))
            {
                File.Delete(FilePath);
            }
            All.Remove(this);
        }

        /// <summary>
        /// Retourne un nom de fichier unique pour un document fiscal
        /// </summary>
        /// <param name="organism"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        private static string GetNewName(Organism organism, DocumentTypes nature, int year)
        {
            int index = 0;
            var filename = $"{nature.GetCodeValue()}.{organism.Name}.{year}.{index}.pdf";
            var destfile = Path.Combine(Appli.Instance.FilePath, filename);
            while (File.Exists(destfile))
            {
                index++;
                filename = $"{nature.GetCodeValue()}.{organism.Name.Replace(" ", "_")}.{year}.{index}.pdf";
                destfile = Path.Combine(Appli.Instance.FilePath, filename);
            }
            return destfile;
        }

    }
}
