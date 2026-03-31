public interface IValidationService
{
    ValidationResult ValidateAttachment(IFormFile? file);
}

public class ValidationResult
{
    public bool IsValid { get; set; }
    public int StatusCode { get; set; }
    public string? Error { get; set; }
}