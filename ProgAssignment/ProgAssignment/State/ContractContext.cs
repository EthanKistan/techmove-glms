

namespace ProgAssignment.State
{
    public class ContractContext
    {
        private IContractState _currentState;


        public void SetState(IContractState state)
        { 
            _currentState = state;
        }
        public bool HandleServiceRequest()
        {
            return _currentState.HandleServiceRequest();


        }


    }
}
