using Microsoft.AspNetCore.Mvc;
using VoiceToTextAgentApi.Models;
using VoiceToTextAgentApi.Services.IServces;

namespace VoiceToTextAgentApi;

[ApiController]
[Route("api/voice")]
public class VoiceController : ControllerBase
{
    private readonly IVoiceToTextService _voiceToTextService;
    private readonly IChatService _chatService;
    private readonly ILogger<VoiceController> _logger;
    public VoiceController(IVoiceToTextService voiceToTextService, IChatService chatService, ILogger<VoiceController> logger)
    {
        _voiceToTextService = voiceToTextService;
        _chatService = chatService;
        _logger = logger;
    }

    [HttpPost("transcribe")]
    public async Task<ActionResult<VoiceResponse>> Transcribe([FromForm] VoiceRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (request.AudioFile == null)
        {
            return BadRequest("Audio file is required");
        }

        try
        {
            var tempFilePath = Path.Combine(Path.GetTempPath(), request.AudioFile.FileName);

            using (var stream = new FileStream(tempFilePath, FileMode.Create))
            {
                await request.AudioFile.CopyToAsync(stream);
            }

            var transcription = await _voiceToTextService.TranscribeAsync(tempFilePath);

            if (System.IO.File.Exists(tempFilePath))
            {
                System.IO.File.Delete(tempFilePath);
            }

            var chatRequest = new ChatRequest { Question = transcription };
            var chatResponse = await _chatService.ProcessChatAsync(chatRequest);

            var response = new VoiceResponse
            {
                ExtractedText = transcription,
                Answer = chatResponse.Answer
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error transcribing audio file");
            return StatusCode(500, "Error processing audio file");
        }
    }

    [HttpPost("translate")]
    public async Task<ActionResult<VoiceResponse>> Translate([FromForm] VoiceRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (request.AudioFile == null)
        {
            return BadRequest("Audio file is required");
        }

        try
        {
            var tempFilePath = Path.Combine(Path.GetTempPath(), request.AudioFile.FileName);

            using (var stream = new FileStream(tempFilePath, FileMode.Create))
            {
                await request.AudioFile.CopyToAsync(stream);
            }

            var translation = await _voiceToTextService.TranslateAsync(tempFilePath);

            if (System.IO.File.Exists(tempFilePath))
            {
                System.IO.File.Delete(tempFilePath);
            }

            var chatRequest = new ChatRequest { Question = translation };
            var chatResponse = await _chatService.ProcessChatAsync(chatRequest);

            var response = new VoiceResponse
            {
                ExtractedText = translation,
                Answer = chatResponse.Answer
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error translating audio file");
            return StatusCode(500, "Error processing audio file");
        }
    }
}
