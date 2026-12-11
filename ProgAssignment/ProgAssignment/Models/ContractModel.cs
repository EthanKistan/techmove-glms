using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProgAssignment.Models
{
    public class ContractModel
    {
        [Key] public int ContractId { get; set; }

        [ForeignKey("ClientModel")] 
        public int ClientId { get; set; }
        public ClientModel? ClientModel { get; set; }
        [Required] public DateTime StartDate { get; set; }

        [Required] public DateTime EndDate { get; set; }
        public ContractStatus Status { get; set; }
        public string? ServiceLevel { get; set; }

        public decimal BaseCost { get; set; }
        public ContractType ContractType { get; set; }
        public string? FilePath { get; set; }

        public ICollection<ServiceRequestModel> ServiceRequests { get; set; } = new List<ServiceRequestModel>();
    }
}