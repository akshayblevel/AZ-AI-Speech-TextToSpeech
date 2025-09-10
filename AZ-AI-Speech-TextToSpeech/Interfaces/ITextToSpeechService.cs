using AZ_AI_Speech_TextToSpeech.Models;

namespace AZ_AI_Speech_TextToSpeech.Interfaces
{
    public interface ITextToSpeechService
    {
        Task<(byte[] AudioData, string ContentType, string FileName)> TextToSpeechAsync(ToSpeechRequest toSpeechRequest);
    }
}
