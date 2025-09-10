using AZ_AI_Speech_TextToSpeech.Interfaces;
using AZ_AI_Speech_TextToSpeech.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AZ_AI_Speech_TextToSpeech.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpeechController(ITextToSpeechService textToSpeechService) : ControllerBase
    {
        [HttpPost("ToSpeech")]
        public async Task<IActionResult> ConvertToSpeech(ToSpeechRequest toSpeechRequest)
        {
            var result = await textToSpeechService.TextToSpeechAsync(toSpeechRequest);
            return File(result.AudioData,result.ContentType,result.FileName);
        }
    }
}
