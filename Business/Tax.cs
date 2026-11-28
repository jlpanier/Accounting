using System;
using System.Collections.Generic;
using System.Text;

namespace Business
{
    public class Tax
    {
        public readonly int Year;

        public Tax(int year)
        {
            Year = year;
        }

        public string Header=> $"Déclaration des revenus {Year}";

        public string SubHeader => $"Du 1er janvier {Year-1} au 31 décembre {Year-1}";
    }
}
