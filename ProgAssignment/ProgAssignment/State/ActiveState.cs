namespace ProgAssignment.State
{
    public class ActiveState : IContractState
    {
        public bool HandleServiceRequest()
        {
            return true; // Service request can be handled in active state
        }
    }
}