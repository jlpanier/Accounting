using Repository.Dbo;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business
{
    /// <summary>
    /// Gestion des déclarations des revenus d'impôt
    /// </summary>
    public class Tax
    {





        /// <summary>
        /// Année de déclarations
        /// </summary>
        public readonly int Year;
        
        public Tax(int year)
        {
            Year = year;
        }



    }
}
