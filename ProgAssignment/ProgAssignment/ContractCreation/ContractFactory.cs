

namespace ProgAssignment.ContractCreation
{
    public class ContractFactory
    {
        public IContract ContractSelector(string contractType)

        {

           return contractType switch

            {  "DomesticType" => new DomesticLogisticsContract(),
             "InternationalType" => new InternationalFreightContract(),
             "ExpressType" => new ExpressShippingLogisticsContract(),
            _ => throw new ArgumentException("Invalid contract type", nameof(contractType))
        
            };
         }
    }
    }

