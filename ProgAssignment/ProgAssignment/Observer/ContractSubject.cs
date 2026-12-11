using System.Net.NetworkInformation;

namespace ProgAssignment.Observer
{
    public class ContractSubject : ISubject
    {
        private List<IObserver> _observers = new List<IObserver>();

        private string _status;

        public string Status
        {
            get { return _status; }
            set
            {
                _status = value;
                Notify(); // automatically notify when status changes
            }
        }
        public void Attach(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            _observers.Remove(observer);
        }

        public void Notify()
        {
            foreach (var observer in _observers)
            {
                observer.Update($"Contract status changed to: {_status}");
            }
        }
    }
}
