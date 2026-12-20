using Common;
using Repository.Dbo;
using Repository.Entities;
using static Business.BaseAccount;
using static Business.TaxDefinition;


namespace Business
{
    /// <summary>
    /// Déclaration de chaque item de la feuille fiscales 2044, 2042, 2047, 2042C
    /// </summary>
    public class TaxItem
    {
        /// <summary>
        /// Liste des pays pour la déclaration des revenus 2047 - Rubrique 4 & 6
        /// </summary>
        public enum Countries
        {
            [StringValue("")]
            [CodeValue("")]
            None,
            [StringValue("France")]
            [CodeValue("FR")]
            France,
            [StringValue("Allemagne")]
            [CodeValue("DE")]
            Allemagne,
            [StringValue("Belgique")]
            [CodeValue("BE")]
            Belgique,
            [StringValue("Espagne")]
            [CodeValue("ES")]
            Espagne,
            [StringValue("Irlande")]
            [CodeValue("EI")]
            Irlande,
            [StringValue("Italie")]
            [CodeValue("IT")]
            Italie,
            [StringValue("Quebec")]
            [CodeValue("CA")]
            Quebec,
            [StringValue("Pays-Bas")]
            [CodeValue("NL")]
            PaysBas,
            [StringValue("Royaume-Uni")]
            [CodeValue("GB")]
            RoyaumeUni,
        }

        #region static

        /// <summary>
        /// Liste de toutes les lignes de la déclaration des revenus
        /// </summary>
        public static List<TaxItem> All
        {
            get
            {
                if (_all == null)
                {
                    _all = new List<TaxItem>();
                    var entities = DatabaseAccess.Instance.GetTaxes();
                    foreach (var entity in entities)
                    {
                        _all.Add(new TaxItem(entity));
                    }
                }
                return _all;
            }
        }
        private static List<TaxItem>? _all;

        /// <summary>
        /// Création d'une ligne de la déclaration des revenus
        /// </summary>
        public static TaxItem Create(int year, string declaration, string reference, string note, Countries country, int organismId = 0, int bankAccountId = 0, double amount = 0)
        {
            var line = Select(year, declaration, reference, organismId, bankAccountId);
            if (line == null)
            {
                var item = new DeclarationEntity()
                {
                    Year = year,
                    Declaration = declaration,
                    Reference = reference,
                    BankAccountId = bankAccountId,
                    OrganismId = organismId,
                    CodeCountry = country.GetCodeValue(),
                    Amount = amount,
                    Note = note,
                    DateMaj = DateTime.Now,
                };
                DatabaseAccess.Instance.Insert(item);
                line = new TaxItem(item);
                All.Add(line);
                if (reference=="2TS" && bankAccountId == 5)
                {
                    // Do something
                }
            }
            else
            {
                // Dead code
                line.Item.Year = year;
                line.Item.Declaration = declaration;
                line.Item.Reference = reference;
                line.Item.Note = note;
                line.Item.CodeCountry = country.GetCodeValue();
                line.Item.OrganismId = organismId;
                line.Item.BankAccountId = bankAccountId;
                line.Item.Amount = amount;
                line.Item.DateMaj = DateTime.Now;
                DatabaseAccess.Instance.Update(line.Item);
            }
            return line;
        }

        /// <summary>
        /// Sélection d'une ligne de la déclaration des revenus
        /// </summary>
        public static TaxItem? Select(int year, string declaration, string reference, int organismId = 0, int bankAccountId = 0, Countries country= Countries.None) => All.FirstOrDefault(_ => _.Year == year && _.Declaration == declaration && _.Reference == reference && _.OrganismId == organismId && _.BankAccountId == bankAccountId && _.CodeCountry == country.GetCodeValue());

        /// <summary>
        /// Récupère les éléments de la déclaration fiscale
        /// </summary>
        /// <param name="year"></param>
        /// <param name="definition"></param>
        /// <returns></returns>
        public static List<TaxItem> GetTaxItems(int year, TaxDefinition definition)
        {
            var result = new List<TaxItem>();
            switch (definition.Reference) // Défini le type d'item
            {
                case "4EA":
                case "006":
                    result = TaxItemOrganism(year, definition);
                    break;
                case "004":
                case "2CG":
                case "2CK":
                case "2TR":
                case "3VZ":
                case "111":
                case "112":
                case "113":
                    result = TaxItemScpi(year, definition);
                    break;
                case "2TS":
                    result = TaxItemScpi(year, definition);
                    break;
                case "211":
                    if (definition.Declaration=="2044")
                    {
                        result = TaxItemAppartment(year);
                    }
                    break;
                case "215":
                case "221":
                case "222":
                case "224":
                case "229":
                case "240":
                case "261":
                case "263":
                case "420":
                    break;
                case "6NS":
                    result = TaxItemAssuranceVie(year);
                    break;
                default:
                    result = new List<TaxItem>() { Default(year, definition) };
                    break;
            }
            return result;
        }

        #endregion

        #region Propriétés


        /// <summary>
        /// Référence de la clef
        /// </summary>
        public int Id => Item.Id;

        /// <summary>
        /// Année fiscale de la déclaration des revenus
        /// </summary>
        public int Year => Item.Year;

        /// <summary>
        /// Feuille fiscale de la déclaration des revenus
        /// </summary>
        public string Declaration => Item.Declaration;

        /// <summary>
        /// Description de la déclaration des revenus
        /// </summary>
        public string Description => Definition.Description;

        /// <summary>
        /// Ligne de référence de la déclaration des revenus
        /// </summary>
        public string Reference => Item.Reference;

        /// <summary>
        /// Commentaire de référence de la déclaration des revenus
        /// </summary>
        public string Note => Item.Note;

        /// <summary>
        /// Organisme impliquée de la déclaration des revenus
        /// </summary>
        public string CodeCountry => Item.CodeCountry;

        /// <summary>
        /// Pays pour la déclaration des revenus 2047 - Rubrique 4 & 6
        /// </summary>
        public Countries Country
        {
            get
            {
                if (_country == null)
                {
                    _country = Countries.None;
                    if (!string.IsNullOrWhiteSpace(CodeCountry))
                    {
                        foreach(Countries country in Enum.GetValues(typeof(Countries)))
                        {
                            if (country.GetCodeValue() == CodeCountry)
                            {
                                _country = country;
                                break;
                            }
                        }
                    }
                }
                return _country ?? Countries.None;
            }
        }
        private Countries? _country;

        /// <summary>
        /// Organisme impliquée de la déclaration des revenus
        /// </summary>
        public int OrganismId => Item.OrganismId;

        /// <summary>
        /// Compte impactée de la déclaration des revenus
        /// </summary>
        public int BankAccountId => Item.BankAccountId;

        /// <summary>
        /// Montant de la déclaration des revenus
        /// </summary>
        public double Amount => Item.Amount;

        /// <summary>
        /// VRAI, si cette ligne de déclaration des revenus est en readonly
        /// </summary>
        public bool IsReadonly => Definition.ReadOnly;

        /// <summary>
        /// Type de ligne de déclaration des revenus 
        /// </summary>
        public LineType Type => Definition.Type;

        /// <summary>
        /// Entité de la ligne de la déclaration des revenus
        /// </summary>
        private readonly DeclarationEntity Item;

        /// <summary>
        /// Définition la ligne de la déclaration des revenus
        /// </summary>
        public TaxDefinition Definition
        {
            get
            {
                if (_definitionLine == null)
                {
                    _definitionLine = TaxDefinition.Select(Declaration, Reference);
                }
                System.Diagnostics.Debug.Assert(_definitionLine != null, $"La ligne de définition de la déclaration des revenus {Declaration} {Reference} n'existe pas");
                return _definitionLine;
            }
        }
        private TaxDefinition? _definitionLine = null;

        /// <summary>
        /// Aide à la déclaration en ligne
        /// </summary>
        public string Support => Definition.Support;

        #endregion

        #region constructeur

        /// <summary>
        /// Constructeur
        /// </summary>
        private TaxItem(DeclarationEntity item)
        {
            Item = item;
        }

        #endregion

        /// <summary>
        /// Sauvegarde d'une ligne de la déclaration des revenus
        /// </summary>
        public void Save(string note, double amount = 0)
        {
            Item.Note = note;
            Item.Amount = amount;
            Item.DateMaj = DateTime.Now;
            DatabaseAccess.Instance.Update(Item);

            if (BankAccountId > 0 || OrganismId > 0 || !string.IsNullOrWhiteSpace(CodeCountry))
            {
                Compute();
            }
            switch (Item.Reference)
            {
                case "212":
                case "213":
                case "214":
                case "227":
                case "230":
                    TaxItemAppartment(Year);
                    break;
            }
        }

        /// <summary>
        /// Suite à la modification d'une ligne de la déclaration des revenus, recalculer des lignes dépendates 
        /// </summary>
        private void Compute()
        {
            double total;
            TaxItem? item;
            switch (Reference)
            {
                case "006":
                    total = TaxItem.All.Where(_ => _.Year == Year && _.Declaration == Declaration && _.Reference == Reference && _.OrganismId > 0 && !string.IsNullOrWhiteSpace(_.CodeCountry)).Select(_ => _.Amount).Sum();
                    SetAmount(Year, Declaration, Reference, "", total);
                    SetAmount(Year, "2042", "8TK", "", total);
                    SetAmount(Year, "2042", "4BL", "", total);

                    break;
                case "4BA":
                case "215":
                case "221":
                case "222":
                case "229":
                case "240":
                case "261":
                case "263":
                case "420":
                    break;
                case "004":
                case "2TR":
                case "2TS":
                case "2CG":
                case "2CK":
                case "3VZ":
                    total = TaxItem.All.Where(_ => _.Year == Year && _.Declaration == Declaration && _.Reference == Reference && _.OrganismId > 0 && _.BankAccountId > 0).Select(_ => _.Amount).Sum();
                    item = TaxItem.All.Where(_ => _.Year == Year && _.Declaration == Declaration && _.Reference == Reference && _.OrganismId == 0 && _.BankAccountId == 0).FirstOrDefault();
                    if (item == null)
                    {
                        TaxItem.Create(Year, Declaration, Reference, "", Countries.None, 0, 0, total);
                    }
                    else
                    {
                        item.Save(item.Note, total);
                    }
                    break;
                case "4EA":
                    total = TaxItem.All.Where(_ => _.Year == Year && _.Declaration == Declaration && _.Reference == Reference && _.OrganismId > 0 && !string.IsNullOrWhiteSpace(_.CodeCountry)).Select(_ => _.Amount).Sum();
                    item = TaxItem.All.Where(_ => _.Year == Year && _.Declaration == Declaration && _.Reference == Reference && _.OrganismId == 0 && _.BankAccountId == 0).FirstOrDefault();
                    if (item == null)
                    {
                        TaxItem.Create(Year, Declaration, Reference, "", Countries.None, 0, 0, total);
                    }
                    else
                    {
                        item.Save(item.Note, total);
                    }
                    break;
                case "111":
                case "112":
                case "113":
                    total = TaxItem.All.Where(_ => _.Year == Year && _.Declaration == Declaration && _.Reference == Reference && _.OrganismId > 0 && _.BankAccountId > 0).Select(_ => _.Amount).Sum();
                    item = TaxItem.All.Where(_ => _.Year == Year && _.Declaration == Declaration && _.Reference == Reference && _.OrganismId == 0 && _.BankAccountId == 0).FirstOrDefault();
                    if (item == null)
                    {
                        TaxItem.Create(Year, Declaration, Reference, "", Countries.None, 0, 0, total);
                    }
                    else
                    {
                        item.Save(item.Note, total);
                    }

                    total = 0;
                    item = TaxItem.All.Where(_ => _.Year == Year && _.Declaration == Declaration && _.Reference == "111" && _.OrganismId == 0 && _.BankAccountId == 0).FirstOrDefault();
                    if (item!=null)
                    {
                        total += item.Amount;
                    }
                    item = TaxItem.All.Where(_ => _.Year == Year && _.Declaration == Declaration && _.Reference == "112" && _.OrganismId == 0 && _.BankAccountId == 0).FirstOrDefault();
                    if (item != null)
                    {
                        total -= item.Amount;
                    }
                    item = TaxItem.All.Where(_ => _.Year == Year && _.Declaration == Declaration && _.Reference == "113" && _.OrganismId == 0 && _.BankAccountId == 0).FirstOrDefault();
                    if (item != null)
                    {
                        total -= item.Amount;
                    }
                    item = TaxItem.All.Where(_ => _.Year == Year && _.Declaration == Declaration && _.Reference == "114" && _.OrganismId == 0 && _.BankAccountId == 0).FirstOrDefault();
                    if (item == null)
                    {
                        TaxItem.Create(Year, Declaration, "114", "", Countries.None, 0, 0, total);
                    }
                    else
                    {
                        item.Save(item.Note, total);
                    }
                    break;
                case "212":
                case "213":
                case "214":
                case "223":
                case "224":
                case "225":
                case "226":
                case "227":
                case "230":
                    break;
            }
        }

        /// <summary>
        /// Création d'une ligne de la déclaration des revenus par défaut - ex. 1G
        /// </summary>
        /// <param name="year"></param>
        /// <param name="definition"></param>
        /// <returns></returns>
        private static TaxItem Default(int year, TaxDefinition definition) => TaxItem.Select(year, definition.Declaration, definition.Reference)
                ?? TaxItem.Create(year, definition.Declaration, definition.Reference, "", Countries.None, 0, 0, 0);

        /// <summary>
        /// Création d'une ligne de la déclaration des revenus dépendante des SCPI - ex. 2CG, 2CK, 2TR, 3VZ, 111, 112, 113
        /// </summary>
        /// <param name="year"></param>
        /// <param name="taxdefinition"></param>
        /// <returns></returns>
        private static List<TaxItem> TaxItemScpi(int year, TaxDefinition taxdefinition)
        {
            var result = new List<TaxItem>();
            var accounts = BankAccount.Accounts.Where(_ => _.Type == AccountType.SCPI);
            var amount = 0.0;
            foreach (var account in accounts)
            {
                var item = TaxItem.Select(year, taxdefinition.Declaration, taxdefinition.Reference, account.OrganismId, account.BankAccountId, Countries.None);
                if (item==null)
                {
                    item = TaxItem.Create(year, taxdefinition.Declaration, taxdefinition.Reference, "", Countries.None, account.OrganismId, account.BankAccountId, 0);
                }
                amount += item.Amount;
                result.Add(item);
            }
            result.Add(TaxItem.Select(year, taxdefinition.Declaration, taxdefinition.Reference, 0, 0)
                ?? TaxItem.Create(year, taxdefinition.Declaration, taxdefinition.Reference, "", Countries.None, 0, 0, amount));

            return result;
        }

        /// <summary>
        /// Création d'une ligne de la déclaration des revenus dépendante des SCPI lié avec des pays - ex. 4EA
        /// </summary>
        /// <param name="year"></param>
        /// <param name="taxdefinition"></param>
        /// <returns></returns>
        private static List<TaxItem> TaxItemOrganism(int year, TaxDefinition taxdefinition)
        {
            var result = new List<TaxItem>();
            var accounts = BankAccount.Accounts.Where(_ => _.Type == AccountType.SCPI);
            var amount = 0.0;
            foreach (var organismId in accounts.Where(_=>_.OrganismId>0).Select(_=>_.OrganismId).Distinct())
            {
                foreach (Countries country in Enum.GetValues(typeof(Countries)))
                {
                    if (country != Countries.None)
                    {
                        var item = TaxItem.Select(year, taxdefinition.Declaration, taxdefinition.Reference, organismId, 0, country);
                        if (item == null)
                        {
                            item = TaxItem.Create(year, taxdefinition.Declaration, taxdefinition.Reference, "", country, organismId, 0, 0.0);
                        }
                        amount += item.Amount;
                        result.Add(item);
                    }
                }
            }
            result.Add(TaxItem.Select(year, taxdefinition.Declaration, taxdefinition.Reference, 0, 0)
                ?? TaxItem.Create(year, taxdefinition.Declaration, taxdefinition.Reference, "", Countries.None, 0, 0, amount));

            return result;
        }

        private static List<TaxItem> TaxItemAppartment(int year)
        {
            var result = new List<TaxItem>();
            var starton = new DateTime(year - 1, 1, 1);
            var endon = new DateTime(year, 1, 1);
            string note = string.Empty;
            var amount211 = 0.0;
            var amount221 = 0.0;
            var amount229 = 0.0;
            int nbrappartment = 0;
            var items = BankAccount.Accounts.Where(_ => _.Type == AccountType.Appartment);
            foreach (var item in items)
            {
                if (item is Appartement appartment)
                {
                    nbrappartment++;
                    note += appartment.Name;
                    amount211 += appartment.Balances.Where(_ => _.EffectiveOn > starton && _.EffectiveOn <= endon).Select(_ => _.Rent).Sum();
                    amount221 += appartment.Balances.Where(_ => _.EffectiveOn > starton && _.EffectiveOn <= endon).Select(_ => _.Gestion + _.Garantee).Sum();
                    amount229 += appartment.Balances.Where(_ => _.EffectiveOn > starton && _.EffectiveOn <= endon).Select(_ => _.Syndic).Sum();
                }
            }

            var taxitem = SetAmount(year, "2044", "211", "", amount211);
            result.Add(taxitem);

            var references = new string[] { "211", "212", "213", "214" };
            var amount215 = TaxItem.All.Where(_ => _.Year == year && _.Declaration == "2044" && references.Contains(_.Reference) && _.OrganismId == 0 && _.BankAccountId == 0).Select(_ => _.Amount).Sum();
            taxitem = SetAmount(year, "2044", "215", "", amount215);
            result.Add(taxitem);

            taxitem = SetAmount(year, "2044", "221", "", amount221);
            result.Add(taxitem);

            var amount = TaxParameter.Select(year, TaxParameterDefinition.TaxParameterCode.AmountGestionAppartement, Settings.Instance.Taxe2047Ligne222);
            double amount222 = amount * nbrappartment;
            taxitem = SetAmount(year, "2044", "222", "", amount222);
            result.Add(taxitem);

            taxitem = SetAmount(year, "2044", "229", "Charge Damoiseau", amount229);
            result.Add(taxitem);

            references = new string[] { "221", "222", "223", "224", "224bis", "225", "226", "227", "228", "229" };
            var amount240 = TaxItem.All.Where(_ => _.Year == year && _.Declaration == "2044" && references.Contains(_.Reference) && _.OrganismId == 0 && _.BankAccountId == 0).Select(_ => _.Amount).Sum()
                - TaxItem.All.Where(_ => _.Year == year && _.Declaration == "2044" && _.Reference == "230" && _.OrganismId == 0 && _.BankAccountId == 0).Select(_ => _.Amount).Sum();
            taxitem = SetAmount(year, "2044", "240", "Total des frais", amount240);
            result.Add(taxitem);

            var amount261 = amount215 - amount240; // -amount250
            taxitem = SetAmount(year, "2044", "261", "", amount261);
            result.Add(taxitem);

            var amount262 = TaxItem.Select(year, "2044", "262", 0, 0)?.Amount ?? 0.0;
            var amount263 = amount261 + amount262; 
            taxitem = SetAmount(year, "2044", "263", "Bénéfice", amount263);
            result.Add(taxitem);

            var amount114 = TaxItem.Select(year, "2044", "114", 0, 0)?.Amount ?? 0.0; // case D
            taxitem = SetAmount(year, "2044", "420", "", amount263 + amount114);
            taxitem = SetAmount(year, "2042", "4BA", "", amount263 + amount114);

            return result;
        }

        private static List<TaxItem> TaxItemAssuranceVie(int year)
        {
            var result = new List<TaxItem>();
            var starton = new DateTime(year - 1, 1, 1);
            var endon = new DateTime(year, 1, 1);
            string note = string.Empty;
            var startAmount = 0.0;
            var endAmount = 0.0;
            var items = BankAccount.Accounts.Where(_ => _.Type == AccountType.AssuranceVie);
            foreach (var item in items)
            {
                if (item is AssuranceVie account)
                {
                    note += account.Name;
                    var balances = account.Balances.Where(_ => _.EffectiveOn < starton);
                    if (balances.Any())
                    {
                        var effectiveOn = balances.Select(_ => _.EffectiveOn).Max();
                        startAmount = account.Balances.First(_ => _.EffectiveOn == effectiveOn).Balance;
                    }
                    balances = account.Balances.Where(_ => _.EffectiveOn < endon);
                    if (balances.Any())
                    {
                        var effectiveOn = balances.Select(_ => _.EffectiveOn).Max();
                        endAmount = account.Balances.First(_ => _.EffectiveOn == effectiveOn).Balance;
                    }
                }
            }
            var amount= endAmount>startAmount ? endAmount - startAmount : 0.0;
            var taxitem = SetAmount(year, "2042", "6NS", note, amount);
            result.Add(taxitem);


            return result;
        }


        private static TaxItem SetAmount(int year, string declaration, string reference, string note, double amount)
        {
            var taxitem = TaxItem.Select(year, declaration, reference, 0, 0);
            if (taxitem == null)
            {
                taxitem = TaxItem.Create(year, declaration, reference, note, Countries.None, 0, 0, amount);
            }
            else
            {
                taxitem.Save(note, amount);
            }
            return taxitem;
        }
    }
}
