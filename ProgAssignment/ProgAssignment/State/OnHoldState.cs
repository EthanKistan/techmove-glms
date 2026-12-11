namespace ProgAssignment.State
{
    public class OnHoldState : IContractState
    {
        public bool HandleServiceRequest()
        {
            return false; // Service request cannot be handled when contract is on hold
        }
    }
}
