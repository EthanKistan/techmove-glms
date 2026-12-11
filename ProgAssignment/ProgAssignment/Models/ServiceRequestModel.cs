using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProgAssignment.Models
{
    public class ServiceRequestModel
    {
        [Key] public int ServiceRequestId { get; set; }
        [ForeignKey("ContractModel")] public int ContractId { get; set; }
        public ContractModel? ContractModel { get; set; }
        [Required][StringLength(255)] public string? Description { get; set; }
        [Column(TypeName = "decimal(18,2)")] public decimal? Cost { get; set; }
        public ServiceRequestStatus? Status { get; set; }

    }
}
