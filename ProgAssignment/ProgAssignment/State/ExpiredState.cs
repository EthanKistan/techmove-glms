namespace ProgAssignment.State
{
    public class ExpiredState : IContractState
    {
        public bool HandleServiceRequest()
        {
            return false; // Service request cannot be handled in expired state
        }
    }
}
