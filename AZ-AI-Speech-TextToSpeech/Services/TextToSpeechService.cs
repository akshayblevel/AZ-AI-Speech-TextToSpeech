using AZ_AI_Speech_TextToSpeech.Interfaces;
using AZ_AI_Speech_TextToSpeech.Models;
using Microsoft.CognitiveServices.Speech;

namespace AZ_AI_Speech_TextToSpeech.Services
{
    public class TextToSpeechService : ITextToSpeechService
    {
        private readonly string _subscriptionKey;
        public TextToSpeechService(IConfiguration config)
        {
            _subscriptionKey = config["AzureSpeech:Key"] ?? "";
        }
        public async Task<(byte[] AudioData, string ContentType, string FileName)> TextToSpeechAsync(ToSpeechRequest toSpeechRequest)
        {
            var speechConfig = SpeechConfig.FromSubscription(_subscriptionKey, "eastus2");

            speechConfig.SpeechSynthesisVoiceName = toSpeechRequest.Voice ?? "en-US-AriaNeural";
            if (!string.IsNullOrEmpty(toSpeechRequest.OutputFormat))
            {
                speechConfig.SetSpeechSynthesisOutputFormat((SpeechSynthesisOutputFormat)Enum.Parse(typeof(SpeechSynthesisOutputFormat), toSpeechRequest.OutputFormat));
            }
            using var synthesizer = new SpeechSynthesizer(speechConfig, null);

            SpeechSynthesisResult result;

            if (toSpeechRequest.UseSsml)
            {
                var ssml = string.Join(Environment.NewLine,
                            $"<speak version='1.0' xml:lang='{toSpeechRequest.Locale ?? "en-US"}'>",
                            $"  <voice name='{toSpeechRequest.Voice ?? "en-US-AriaNeural"}'>",
                            $"    <prosody rate='{toSpeechRequest.Rate ?? "0%"}' pitch='{toSpeechRequest.Pitch ?? "0%"}' volume='{toSpeechRequest.Volume ?? "+0dB"}'>",
                            $"      {System.Security.SecurityElement.Escape(toSpeechRequest.Text)}",
                            $"    </prosody>",
                            $"  </voice>",
                            $"</speak>"
                        );
                ssml = ssml.Trim();
                ssml = ssml.Replace("\uFEFF", "");
                result = await synthesizer.SpeakSsmlAsync(ssml);
            }
            else
            {
                result = await synthesizer.SpeakTextAsync(toSpeechRequest.Text);
            }

            if (result.Reason == ResultReason.SynthesizingAudioCompleted)
            {
                var audioBytes = result.AudioData;
                return (audioBytes, "audio/wav", "output.wav");
            }
            else 
            {
                return (new byte[1], "", "");
            }
        }
    }
}
