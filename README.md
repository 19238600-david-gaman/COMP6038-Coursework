# Live Caption (COMP6038 Advanced Interfaces, Team 22)

Live Caption is a mixed reality app for the Meta Quest 3 that listens to spoken Spanish and shows English captions over the passthrough view, so the wearer can follow a conversation while still looking at the speaker.

## How it works
- The app runs in Unity on a Windows laptop and is streamed to the Quest 3 over Meta Horizon Link.
- Speech recognition and translation use whisper.unity 1.4.0 (whisper.cpp) with the multilingual Whisper Base model.
- All speech is processed locally on the laptop. Nothing is sent to the internet.

## Requirements
- Unity 6000.3.28f1 (Unity 6.3)
- Windows laptop with the Meta Horizon Link app
- Meta Quest 3, or the Meta XR Simulator for testing without a headset

## Setup
1. Clone this repository.
2. Download `ggml-base.bin` from https://huggingface.co/ggerganov/whisper.cpp (it is not committed because of its size).
3. Put it in `Assets/StreamingAssets/Whisper/`.
4. In Unity Hub, choose Add > Add project from disk and select this folder.
5. Open `Assets/Scenes/LiveCaption.unity`.
6. Connect the Quest 3 over Meta Horizon Link (or use the Meta XR Simulator) and press Play.

## Using the app
- Press Start and speak Spanish. English captions appear over passthrough.
- Pause stops captioning. Settings changes text size, caption position, caption background, background opacity and the profanity filter.
- If the model fails to load, an Error state appears with a Retry option.

## Limitations
- Spanish to English only.
- Needs a laptop running Unity, streamed over Link.

## Contributing
Work on a branch and open a pull request into `main`. Do not push to `main` directly. Model files (`*.bin`) are ignored by `.gitignore`.

## Team
- David Gaman: interface UI design and build, Unity project, Whisper integration
- Santiago Suarez Barajas: Whisper integration and Spanish translation (co-author)
- Maxwell Emmanuel: testing (test plan, questionnaire, user test) and UI design research, on the [group Google Drive](https://drive.google.com/drive/folders/1sVTbgtutP8xh1QkMR5KPTqrNBXb0t1sX?usp=drive_link)
- Robert Noble: 
- Ugur Yildiz: E1 ethics form and in-app privacy notice (not linked) 

## Credits
whisper.unity (Macoron), whisper.cpp (ggml-org) and OpenAI's Whisper model.
