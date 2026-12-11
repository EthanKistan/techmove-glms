using ProgAssignment.Services;

namespace ProgAssignment.Tests
{
    public class FileValidationTests
    {
        private readonly FileValidationService _service = new FileValidationService();

        [Fact]
        public void FileValidation_PdfFile_ReturnsTrue()
        {
            // Arrange
            string fileName = "contract.pdf";

            // Act
            bool result = _service.IsValidPdf(fileName);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void FileValidation_ExeFile_ReturnsFalse()
        {
            // Arrange
            string fileName = "malicious.exe";

            // Act
            bool result = _service.IsValidPdf(fileName);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void FileValidation_EmptyFileName_ThrowsException()
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() => _service.IsValidPdf(""));
        }
    }
}