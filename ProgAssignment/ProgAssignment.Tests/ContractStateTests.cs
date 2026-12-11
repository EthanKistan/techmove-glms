using ProgAssignment.State;

namespace ProgAssignment.Tests
{
    public class ContractStateTests
    {
        [Fact]
        public void ActiveState_HandleServiceRequest_ReturnsTrue()
        {
            // Arrange
            var context = new ContractContext();
            context.SetState(new ActiveState());

            // Act
            bool result = context.HandleServiceRequest();

            // Assert
            Assert.True(result);
        }
        public void DraftState_HandleServiceRequest_ReturnsFalse()
        {
            // Arrange
            var context = new ContractContext();
            context.SetState(new DraftState());
            // Act
            bool result = context.HandleServiceRequest();

            // Assert
            Assert.False(result);
        }
        [Fact]
        public void ExpiredState_HandleServiceRequest_ReturnsFalse()
        {
            // Arrange
            var context = new ContractContext();
            context.SetState(new ExpiredState());

            // Act
            bool result = context.HandleServiceRequest();

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void OnHoldState_HandleServiceRequest_ReturnsFalse()
        {
            // Arrange
            var context = new ContractContext();
            context.SetState(new OnHoldState());
            // Act
            bool result = context.HandleServiceRequest();

            // Assert
            Assert.False(result);
        }
    }
}