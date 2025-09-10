**Request with SSML**

```JSON
{
  "text": "Hello! This is a test of Azure AI Speech Service in .NET 8.",
  "voice": "en-US-AriaNeural",
  "locale": "en-US",
  "rate": "+10%",
  "pitch": "+2st",
  "volume": "medium",
  "useSsml": true,
  "outputFormat": "Riff24Khz16BitMonoPcm"
}

```
<img width="940" height="513" alt="image" src="https://github.com/user-attachments/assets/bf04adee-c36b-45ed-9935-3dd2c3bfbbb3" />

<img width="940" height="229" alt="image" src="https://github.com/user-attachments/assets/d8195166-b4af-4775-85f3-062ba2313810" />


**Request without SSML**

```JSON
{
  "text": "Hello! This is a test of Azure AI Speech Service in .NET 8.",
  "voice": "en-US-AriaNeural",
  "locale": "en-US",
  "rate": "+10%",
  "pitch": "+2st",
  "volume": "medium",
  "useSsml": false,
  "outputFormat": "Riff24Khz16BitMonoPcm"
}

```
<img width="940" height="511" alt="image" src="https://github.com/user-attachments/assets/b47808e9-fe54-4bb9-aec0-b65a190a90ee" />

<img width="940" height="228" alt="image" src="https://github.com/user-attachments/assets/cbe3ce10-a679-42b2-a222-4caff5786f4a" />


