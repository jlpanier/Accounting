using Repository.Dbo;
using Repository.Entities;

namespace Business
{
    /// <summary>
    /// Gestion des organismes financiers de gestion de comptes
    /// </summary>
    public class Organism
    {
        /// <summary>
        /// Liste de tous les organismes de gestion de comptes
        /// </summary>
        public static List<Organism> All
        {
            get
            {
                if (_all == null)
                {
                    _all = new List<Organism>();
                    var entities = DatabaseAccess.Instance.GetOrganisms();
                    foreach (var entity in entities)
                    {
                        _all.Add(new Organism(entity));
                    }
                }
                return _all;
            }
        }
        private static List<Organism>? _all;

        /// <summary>
        /// Création d'un organisme de gestion de comptes
        /// </summary>
        public static Organism Create(string name, string address, string city, string country)
        {
            var item = Select(name);
            if (item == null)
            {
                var entity = new OrganismEntity()
                {
                    Address=address,
                    City=city,
                    Country=country,
                    Name=name,
                    DateMaj = DateTime.Now,
                };
                DatabaseAccess.Instance.Insert(entity);
                item = new Organism(entity);
                All.Add(item);
            }
            else
            {
                item.Item.Name = name;
                item.Item.Address = address;
                item.Item.City = city;
                item.Item.Country = country;
                item.Item.DateMaj = DateTime.Now;
                DatabaseAccess.Instance.Update(item.Item);
            }
            return item;
        }

        /// <summary>
        /// Sélection d'un organisme de gestion de comptes
        /// </summary>
        public static Organism? Select(string name) => All.FirstOrDefault(_ => _.Name == name);

        /// <summary>
        /// Référence de la clef
        /// </summary>
        public int Id => Item.Id;

        /// <summary>
        /// Nom de l'organisme de gestion de comptes
        /// </summary>
        public string Name => Item.Name;

        /// <summary>
        /// Adresse de l'organisme de gestion de comptes
        /// </summary>
        public string Address => Item.Address;

        /// <summary>
        /// Ville de l'organisme de gestion de comptes
        /// </summary>
        public string City => Item.City;

        /// <summary>
        /// Pays de l'organisme de gestion de comptes
        /// </summary>
        public string Country => Item.Country;

        /// <summary>
        /// Entité de l'organisme de gestion de comptes
        /// </summary>
        private readonly OrganismEntity Item;

        /// <summary>
        /// Constructeur
        /// </summary>
        private Organism(OrganismEntity item)
        {
            Item = item;
        }

        /// <summary>
        /// Sauvegarde de l'organisme de gestion de comptes
        /// </summary>
        public void Save(string name, string address, string city, string country)
        {
            Item.Name = name;
            Item.Address = address;
            Item.City = city;
            Item.Country = country;
            Item.DateMaj = DateTime.Now;
            DatabaseAccess.Instance.Update(Item);
        }

        /// <summary>
        /// Suppression de l'organisme de gestion de comptes
        /// </summary>
        public void Delete()
        {
            DatabaseAccess.Instance.Delete(Item);
            All.Remove(this);
        }
    }
}
