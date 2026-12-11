namespace ProgAssignment.ContractCreation
{
   public interface IContract
    {
      string  GetTerms();
         bool ValidateContract();
         decimal CalculateShippingCost();

    }
}
