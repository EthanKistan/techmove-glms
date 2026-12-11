namespace ProgAssignment.ContractCreation
{
    public class ExpressShippingLogisticsContract : IContract
    {
        public decimal CalculateShippingCost()
        {
            decimal baseCostShipping = 15_000; // currently in ZAR
            return baseCostShipping;
        }

        public string GetTerms()
        {
            string terms = "Express shipping is available for urgent deliveries. Please ensure that all necessary documentation is provided to avoid delays.";
            return terms;
        }

        public bool ValidateContract()
        {
            bool contractValidation = true;
            return contractValidation;
        }
    }
}
