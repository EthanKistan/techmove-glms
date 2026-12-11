namespace ProgAssignment.Services
{
    public class FileValidationService
    {
        public bool IsValidPdf(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                throw new ArgumentException("Filename cannot be empty");

            return Path.GetExtension(fileName).ToLower() == ".pdf";
        }
    }
}