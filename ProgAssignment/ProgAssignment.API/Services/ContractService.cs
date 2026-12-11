using ProgAssignment.API.Repositories;
using ProgAssignment.Models;
using ProgAssignment.ContractCreation;
using ProgAssignment.Observer;
using ProgAssignment.State;

namespace ProgAssignment.API.Services
{
    // ContractService applies all three GoF patterns required by the rubric:
    //
    // FACTORY  — ContractFactory selects the correct contract behaviour and
    //            calculates the base cost based on the contract type.
    //
    // OBSERVER — ContractSubject notifies attached observers (e.g. browser
    //            notifications) whenever a contract's status changes.
    //
    // STATE    — ContractContext enforces business rules by checking whether
    //            the contract's current state allows a new service request.

    public class ContractService : IContractService
    {
        private readonly IContractRepository _contractRepo;
        private readonly IServiceRequestRepository _serviceRequestRepo;

        public ContractService(
            IContractRepository contractRepo,
            IServiceRequestRepository serviceRequestRepo)
        {
            _contractRepo = contractRepo;
            _serviceRequestRepo = serviceRequestRepo;
        }

        public async Task<List<ContractModel>> GetContractsAsync(
            ContractStatus? status, DateTime? startDate, DateTime? endDate)
        {
            return await _contractRepo.GetAllAsync(status, startDate, endDate);
        }

        public async Task<ContractModel?> GetContractByIdAsync(int id)
        {
            return await _contractRepo.GetByIdAsync(id);
        }

        public async Task<ContractModel> CreateContractAsync(ContractModel contract)
        {
            // FACTORY PATTERN
            // Selects the correct contract type and calculates base cost.
            var factory = new ContractFactory();
            var contractBehaviour = factory.ContractSelector(contract.ContractType.ToString());
            contract.BaseCost = contractBehaviour.CalculateShippingCost();

            return await _contractRepo.CreateAsync(contract);
        }

        public async Task<bool> UpdateContractStatusAsync(int id, ContractStatus newStatus)
        {
            // OBSERVER PATTERN
            // Notifies registered observers when a contract's status changes.
            var subject = new ContractSubject();
            var notifier = new BrowserNotificationObserver();
            subject.Attach(notifier);
            subject.Status = newStatus.ToString();

            return await _contractRepo.UpdateStatusAsync(id, newStatus);
        }

        public async Task<bool> DeleteContractAsync(int id)
        {
            return await _contractRepo.DeleteAsync(id);
        }

        public async Task<(bool success, string error, ServiceRequestModel? result)>
            CreateServiceRequestAsync(ServiceRequestModel request)
        {
            var contract = await _contractRepo.GetByIdAsync(request.ContractId);
            if (contract == null)
                return (false, "Contract not found.", null);

            // STATE PATTERN
            // Checks whether the contract's current state allows service requests.
            var context = new ContractContext();
            context.SetState(GetStateForStatus(contract.Status));

            if (!context.HandleServiceRequest())
                return (false, $"Cannot create a service request on a contract with status: {contract.Status}.", null);

            var created = await _serviceRequestRepo.CreateAsync(request);
            return (true, string.Empty, created);
        }

        public async Task AddApprovedCostToContractAsync(int contractId, decimal amount)
        {
            await _contractRepo.AddCostAsync(contractId, amount);
        }

        private static IContractState GetStateForStatus(ContractStatus status) => status switch
        {
            ContractStatus.Active  => new ActiveState(),
            ContractStatus.Draft   => new DraftState(),
            ContractStatus.Expired => new ExpiredState(),
            ContractStatus.OnHold  => new OnHoldState(),
            _                      => new ExpiredState()
        };
    }
}
