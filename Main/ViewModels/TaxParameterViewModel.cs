using Business;
using Common;

namespace Main.ViewModels
{
    /// <summary>
    /// Visualisation des paramètres fiscaux pour le calcul de l'imposition
    /// </summary>
    public class TaxParameterViewModel : BaseViewModel
    {
        public double Abattement => TaxParameter.Select(Year,TaxParameterDefinition.TaxParameterCode.Abattement, 10.0);
        public string AbatementDesc { get; } = TaxParameterDefinition.TaxParameterCode.Abattement.GetStringValue();

        public double TauxForfaitaire => TaxParameter.Select(Year,TaxParameterDefinition.TaxParameterCode.TauxForfaitaire, 12.8);
        public string TauxForfaitaireDesc { get; } = TaxParameterDefinition.TaxParameterCode.TauxForfaitaire.GetStringValue();

        public double TauxImposition1 => TaxParameter.Select(Year,TaxParameterDefinition.TaxParameterCode.TauxImposition1, 0.0);
        public string TauxImposition1Desc { get; } = TaxParameterDefinition.TaxParameterCode.TauxImposition1.GetStringValue();

        public double TauxImposition2 => TaxParameter.Select(Year,TaxParameterDefinition.TaxParameterCode.TauxImposition2, 11.0);
        public string TauxImposition2Desc { get; } = TaxParameterDefinition.TaxParameterCode.TauxImposition2.GetStringValue();

        public double TauxImposition3 => TaxParameter.Select(Year,TaxParameterDefinition.TaxParameterCode.TauxImposition3, 30.0);
        public string TauxImposition3Desc { get; } = TaxParameterDefinition.TaxParameterCode.TauxImposition3.GetStringValue();

        public double AmountMaxTranche1 => TaxParameter.Select(Year,TaxParameterDefinition.TaxParameterCode.AmountMaxTranche1, 11600.0);
        public string AmountMaxTranche1Desc { get; } = TaxParameterDefinition.TaxParameterCode.AmountMaxTranche1.GetStringValue();

        public double AmountMaxTranche2 => TaxParameter.Select(Year,TaxParameterDefinition.TaxParameterCode.AmountMaxTranche2, 29579.0);
        public string AmountMaxTranche2Desc { get; } = TaxParameterDefinition.TaxParameterCode.AmountMaxTranche2.GetStringValue();

        public double AmountMaxTranche3 => TaxParameter.Select(Year,TaxParameterDefinition.TaxParameterCode.AmountMaxTranche3, 84577.0);
        public string AmountMaxTranche3Desc { get; } = TaxParameterDefinition.TaxParameterCode.AmountMaxTranche3.GetStringValue();

        public double AmountGestionAppartement => TaxParameter.Select(Year,TaxParameterDefinition.TaxParameterCode.AmountGestionAppartement, 20.0);
        public string AmountGestionAppartementDesc { get; } = TaxParameterDefinition.TaxParameterCode.AmountGestionAppartement.GetStringValue();

        public string DescriptionAbattement => $"{AbatementDesc} : {Abattement:N2} %";

        public string DescriptionTauxForfaitaire => $"{TauxForfaitaireDesc} : {TauxForfaitaire:N2} %";

        public string DescriptionAmountGestionAppartement => $"{AmountGestionAppartementDesc} : {AmountGestionAppartement:N2} %";

        public string DescriptionTranche1 => $"Tranche d'imposition de 0.00 € à {AmountMaxTranche1:N2} € imposé à {TauxImposition1:N2} %";

        public string DescriptionTranche2 => $"Tranche d'imposition de {AmountMaxTranche1+1:N2} € à {AmountMaxTranche2:N2} € imposé à {TauxImposition2:N2} %";

        public string DescriptionTranche3 => $"Tranche d'imposition de {AmountMaxTranche2 + 1:N2} € à {AmountMaxTranche3:N2} € imposé à {TauxImposition3:N2} %";

        public int Year { get; }

        public TaxParameterViewModel(int year)
        {
            Year = year;
        }
    }
}
