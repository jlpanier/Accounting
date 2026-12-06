using System;
using System.Collections.Generic;
using System.Text;

namespace Main.ViewModels
{
    public class OrganismViewModel
    {
        public string Name => Item.Name;
        public string Address => Item.Address;
        public string City => Item.City;
        public string Country => Item.Country;

        public readonly Business.Organism Item;

        public static OrganismViewModel From(Business.Organism organism) => new OrganismViewModel(organism);

        public OrganismViewModel(Business.Organism item)
        {
            Item = item;
        }

    }
}
