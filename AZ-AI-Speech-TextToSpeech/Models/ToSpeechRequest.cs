namespace AZ_AI_Speech_TextToSpeech.Models
{
    public class ToSpeechRequest
    {
        public string Text { get; set; } = default!;
        public string? Voice { get; set; } // e.g., "en-US-GuyNeural"
        public string? Locale { get; set; } // e.g., "en-US"
        public string? Rate { get; set; } // e.g., "+20%", "-10%"
        public string? Pitch { get; set; } // e.g., "+2st"
        public string? Volume { get; set; } // e.g., "+6dB"
        public bool UseSsml { get; set; } = true;
        public string? OutputFormat { get; set; } // e.g., "Riff24Khz16BitMonoPcm"
    }
}
