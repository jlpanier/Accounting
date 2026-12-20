using Repository.Dbo;
using Repository.Entities;
using Common;

namespace Business
{
    /// <summary>
    /// Gestion des paramètres fiscaux pour le calcul de l'imposition
    /// </summary>
    public class TaxParameter
    {
        #region static 

        /// <summary>
        /// Obtenir le paramètre fiscal pour le calcul de l'imposition
        /// </summary>
        public static TaxParameter GetRate(int year, TaxParameterDefinition.TaxParameterCode code)
        {
            return Select(year, code) ?? Create(year, code, 0.0);
        }

        /// <summary>
        /// Création d'une nouvelle ligne de la déclaration des revenus
        /// </summary>
        public static TaxParameter Create(int year, TaxParameterDefinition.TaxParameterCode code, double valeur)
        {
            var item = new TaxParameterEntity()
            {
                DateMaj = DateTime.Now,
                Valeur = valeur,
                Year= year,
                Code = code.GetCodeValue(),
            };
            DatabaseAccess.Instance.Add(item);
            var newitem = new TaxParameter(item);
            All.Add(newitem);
            return newitem;
        }

        /// <summary>
        /// Définition du paramètre fiscal pour le calcul de l'imposition
        /// </summary>
        public static TaxParameter? Select(int year, TaxParameterDefinition.TaxParameterCode code) => Select(year, code.GetCodeValue());

        /// <summary>
        /// Définition du paramètre fiscal pour le calcul de l'imposition
        /// </summary>
        public static double Select(int year, TaxParameterDefinition.TaxParameterCode code, double defaultvalue=0.0)
        {
            var item = Select(year, code.GetCodeValue());
            return item == null ? defaultvalue : item.Valeur;
        }

        /// <summary>
        /// Définition du paramètre fiscal pour le calcul de l'imposition
        /// </summary>
        public static TaxParameter? Select(int year, string code) => All.FirstOrDefault(_ => _.Year == year && _.Code == code);

        /// <summary>
        /// Liste de toutes les définitions des paramètres fiscaux pour le calcul de l'imposition
        /// </summary>
        public static List<TaxParameter> All
        {
            get
            {
                if (_all == null)
                {
                    _all = new List<TaxParameter>();
                    var entities = DatabaseAccess.Instance.GetTaxParameter();
                    foreach (var entity in entities)
                    {
                        _all.Add(new TaxParameter(entity));
                    }
                }
                return _all;
            }
        }
        private static List<TaxParameter>? _all;

        #endregion

        #region Propriétés

        /// <summary>
        /// Code de la définition des paramètres fiscaux pour le calcul de l'imposition
        /// </summary>
        public string Code => Item.Code;

        /// <summary>
        /// Année du paramètres fiscaux pour le calcul de l'imposition
        /// </summary>
        public int Year => Item.Year;

        /// <summary>
        /// Valkeur du paramètre fiscaux pour le calcul de l'imposition
        /// </summary>
        public double Valeur => Item.Valeur;

        /// <summary>
        /// Référence à l'entité
        /// </summary>
        public readonly TaxParameterEntity Item;

        #endregion

        #region constructeur

        /// <summary>
        /// Constructeur
        /// </summary>
        private TaxParameter(TaxParameterEntity entity)
        {
            Item = entity;
        }

        #endregion

        /// <summary>
        /// Mise à jour de la définition du paramètre fiscal pour le calcul de l'imposition
        /// </summary>
        public void Save(int year, TaxParameterDefinition.TaxParameterCode code, double valeur)
        {
            Item.Code = code.GetCodeValue();
            Item.Year = year;
            Item.Valeur = valeur;
            Item.DateMaj = DateTime.Now;
            DatabaseAccess.Instance.Update(Item);
        }

        /// <summary>
        /// Suppression de la définition des paramètres fiscaux pour le calcul de l'imposition
        /// </summary>
        public void Delete()
        {
            DatabaseAccess.Instance.Remove(Item);
        }
    }

}
