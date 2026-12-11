namespace ProgAssignment.State
{
    public class DraftState : IContractState
    {
        public bool HandleServiceRequest()
        {
            return false; // Service request cannot be handled in draft state
        }
    }
}
