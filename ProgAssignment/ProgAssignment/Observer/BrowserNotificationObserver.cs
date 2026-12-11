namespace ProgAssignment.Observer
{
    public class BrowserNotificationObserver : IObserver
    {
        public void Update(string message)
        {
            Console.WriteLine($"Browser notification: {message}");
        }
    }
}
