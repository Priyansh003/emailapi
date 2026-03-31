    public class ValidationService : IValidationService
    {
    private static readonly HashSet<string> _allowed = new()
    {
        "application/pdf",
        "application/vnd.ms-excel",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
    };

    public ValidationResult ValidateAttachment(IFormFile? file)
    {
        if (file == null) return new ValidationResult { IsValid = true };

        if (file.Length > 100L * 1024 * 1024)
            return new ValidationResult
            {
                IsValid = false,
                StatusCode = 413,
                Error = "Attachment exceeds 100MB."
            };

        if (!_allowed.Contains(file.ContentType))
            return new ValidationResult
            {
                IsValid = false,
                StatusCode = 415,
                Error = "Unsupported file type."
            };

        return new ValidationResult { IsValid = true };
    }
}