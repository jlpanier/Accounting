using Common;
using Repository.Dbo;
using Repository.Entities;

namespace Business
{
    /// <summary>
    /// Gestion de la définition des paramètres fiscaux pour le calcul de l'imposition
    /// </summary>
    public class TaxParameterDefinition
    {
        public enum TaxParameterCode
        {
            [StringValue("Abattement ou frais réels sur les salaires, pensions, rentes")]
            [CodeValue("abattement")]
            Abattement,
            [StringValue("Taux forfaitaire sur les revenus imposables")]
            [CodeValue("taux.forfaitaire")]
            TauxForfaitaire,
            [StringValue("Imposition de la 1ere tranche")]
            [CodeValue("taux.imposition.tranche.1")]
            TauxImposition1,
            [StringValue("Imposition de la 2eme tranche")]
            [CodeValue("taux.imposition.tranche.2")]
            TauxImposition2,
            [StringValue("Imposition de la 3eme tranche")]
            [CodeValue("taux.imposition.tranche.3")]
            TauxImposition3,
            [StringValue("Montant max de la 1ere tranche")]
            [CodeValue("montant.max.tranche.1")]
            AmountMaxTranche1,
            [StringValue("Montant max de la 2eme tranche")]
            [CodeValue("montant.max.tranche.2")]
            AmountMaxTranche2,
            [StringValue("Montant max de la 3eme tranche")]
            [CodeValue("montant.max.tranche.3")]
            AmountMaxTranche3,
            [StringValue("Montant frais de gestion appartement (2044 - ligne 222)")]
            [CodeValue("montant.gestion.frais.ligne.222")]
            AmountGestionAppartement,
            [StringValue("Taux d'imposition CSG-CRDS")]
            [CodeValue("taux.imposition.CSG-CRDS")]
            TauxImpositionCSGRDS,
            [StringValue("Taux d'imposition PRE-SOL")]
            [CodeValue("taux.imposition.PRE-SOL")]
            TauxImpositionPRESOL,
            [StringValue("Taux d'imposition PRE-SOL [BH]")]
            [CodeValue("taux.imposition.CSG-CRDS.BH")]
            TauxImpositionCSGCRDS_BH,
        }

        #region static 

        /// <summary>
        /// Création d'une nouvelle ligne de la déclaration des revenus
        /// </summary>
        public static void Create(string code, string description)
        {
            var item = new TaxParameterDefinitionEntity()
            {
                DateMaj = DateTime.Now,
                Description = description,
                Code = code,
            };
            DatabaseAccess.Instance.Add(item);
            All.Add(new TaxParameterDefinition(item));
        }

        /// <summary>
        /// Définition du paramètre fiscal pour le calcul de l'imposition
        /// </summary>
        public static TaxParameterDefinition? Select(TaxParameterDefinition.TaxParameterCode code) => All.FirstOrDefault(_ => _.Code == code.GetCodeValue());

        /// <summary>
        /// Liste de toutes les définitions des paramètres fiscaux pour le calcul de l'imposition
        /// </summary>
        public static List<TaxParameterDefinition> All
        {
            get
            {
                if (_all == null)
                {
                    _all = new List<TaxParameterDefinition>();
                    var entities = DatabaseAccess.Instance.GetTaxParameterDefinition();
                    if (!entities.Any())
                    {
                        Reinitialisation();
                        entities = DatabaseAccess.Instance.GetTaxParameterDefinition();
                    }
                    foreach (var entity in entities)
                    {
                        _all.Add(new TaxParameterDefinition(entity));
                    }
                }
                return _all;
            }
        }
        private static List<TaxParameterDefinition>? _all;

        /// <summary>
        /// Réinitialisation de toutes définitions des paramètres fiscaux pour le calcul de l'imposition
        /// </summary>
        public static void Reinitialisation()
        {
            All.ForEach(_ => DatabaseAccess.Instance.Remove(_.Item));
            All.Clear();
            foreach(TaxParameterCode code in Enum.GetValues(typeof(TaxParameterCode)))
            {
                Create(code.GetCodeValue(), code.GetStringValue());
            }
        }

        #endregion

        #region Propriétés

        /// <summary>
        /// Code de la définition des paramètres fiscaux pour le calcul de l'imposition
        /// </summary>
        public string Code => Item.Code;

        /// <summary>
        /// Défintion de la définition des paramètres fiscaux pour le calcul de l'imposition
        /// </summary>
        public string Description => Item.Description;

        /// <summary>
        /// Référence à l'entité
        /// </summary>
        public readonly TaxParameterDefinitionEntity Item;

        #endregion

        #region constructeur

        /// <summary>
        /// Constructeur
        /// </summary>
        private TaxParameterDefinition(TaxParameterDefinitionEntity entity)
        {
            Item = entity;
        }

        #endregion

        /// <summary>
        /// Mise à jour de la définition des paramètres fiscaux pour le calcul de l'imposition
        /// </summary>
        public void Save(string code, string description)
        {
            Item.Code = code;
            Item.Description = description;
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
