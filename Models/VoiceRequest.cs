using System.ComponentModel.DataAnnotations;
using VoiceToTextAgentApi.Validators;

namespace VoiceToTextAgentApi.Models;

public class VoiceRequest
{
    [Required(ErrorMessage = "Audio file is required.")]
    [AudioFileValidator]
    public IFormFile? AudioFile { get; set; }
}
