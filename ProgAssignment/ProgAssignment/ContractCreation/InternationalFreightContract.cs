using System;
namespace ProgAssignment.ContractCreation

{
    public class InternationalFreightContract : IContract

    {
        public decimal CalculateShippingCost()
        {
           decimal baseCostShipping = 10_000; // currently in ZAR
            return baseCostShipping;
        }

        public string GetTerms()
        {
            string terms = "Please review your local regulations for international shipping.";
            return terms;
        }

        public bool ValidateContract()
        {
            bool contractValidation = true;
            return contractValidation;
        }
    }

}