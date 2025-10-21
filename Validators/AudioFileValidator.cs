using System.ComponentModel.DataAnnotations;

namespace VoiceToTextAgentApi.Validators;

public class AudioFileValidator : ValidationAttribute
{
    private static readonly string[] AllowedExtensions = { ".mp3", ".mp4", ".mpeg", ".mpga", ".m4a", ".wav", ".webm" };
    private static readonly string[] AllowedMimeTypes =
    {
        "audio/mpeg",
        "audio/mp3",
        "audio/mp4",
        "audio/wav",
        "audio/webm",
        "audio/x-m4a",
        "video/mp4",
        "video/mpeg"
    };
    private const long MaxFileSizeInBytes = 25 * 1024 * 1024; // 25 MB (OpenAI limit)

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not IFormFile file)
        {
            return new ValidationResult("Audio file is required.");
        }

        // Check file size
        if (file.Length == 0)
        {
            return new ValidationResult("Audio file cannot be empty.");
        }

        if (file.Length > MaxFileSizeInBytes)
        {
            return new ValidationResult($"Audio file size cannot exceed 25 MB. Current size: {file.Length / (1024 * 1024)} MB");
        }

        // Check file extension
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(fileExtension))
        {
            return new ValidationResult(
                $"Invalid file format. Allowed formats: {string.Join(", ", AllowedExtensions)}");
        }

        // Check MIME type
        if (!string.IsNullOrEmpty(file.ContentType) && !AllowedMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
        {
            return new ValidationResult(
                $"Invalid file content type '{file.ContentType}'. Allowed types: {string.Join(", ", AllowedMimeTypes)}");
        }

        return ValidationResult.Success;
    }
}
