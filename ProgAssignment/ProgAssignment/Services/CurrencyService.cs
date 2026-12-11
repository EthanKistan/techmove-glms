namespace ProgAssignment.Services
{
    public class CurrencyService
    {
        public decimal ConvertUsdToZar(decimal usdAmount, decimal exchangeRate)
        {
            if (exchangeRate <= 0) throw new ArgumentException("Exchange rate must be positive");
            if (usdAmount < 0) throw new ArgumentException("Amount cannot be negative");
            return usdAmount * exchangeRate;
        }
    }
}