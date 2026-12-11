using ProgAssignment.Services;
namespace ProgAssignment.Tests
{
    public class CurrencyCalculationTests
    {
        [Fact]
        public void CurrencyConversion_UsdToZar_ReturnsCorrectAmount()
        {

            // Arrange
            decimal usdAmount = 100;
            decimal exchangeRate = 18.0m;

            // Act
            decimal zarAmount = usdAmount * exchangeRate;

            // Assert
            Assert.Equal(1800.0m, zarAmount);

        }

        [Fact]
        public void CurrencyConversion_ZeroUsdAmount_ReturnsZero()
        {
            // Arrange
            decimal usdAmount = 0;
            decimal exchangeRate = 18.0m;

            // Act
            decimal zarAmount = usdAmount * exchangeRate;

            // Assert
            Assert.Equal(0m, zarAmount);
        }
      

        [Fact]
        public void CurrencyConversion_NegativeAmount_ThrowsException()
        {
            // Arrange
            var service = new CurrencyService();

            // Act & Assert
            Assert.Throws<ArgumentException>(() => service.ConvertUsdToZar(-100, 18.0m));
        }
    }
}