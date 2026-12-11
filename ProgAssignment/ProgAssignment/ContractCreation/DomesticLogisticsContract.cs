namespace ProgAssignment.ContractCreation
{
    public class DomesticLogisticsContract : IContract
    {
        public decimal CalculateShippingCost()
        {
            decimal baseCostShipping = 5_000; // currently in ZAR
            return baseCostShipping;
        }

        public string GetTerms()
        {
            string terms = "Domestic logistics contracts are subject to local regulations and may require specific documentation. " +
                           "Please ensure that all necessary paperwork is completed to facilitate smooth transportation within the country.";
            return terms;
        }

        public bool ValidateContract()
        {
            bool contractValidation = true;
            return contractValidation;
        }
    }
}
