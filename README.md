# KNM Atlas

A small Windows app with two parts: a desk of AI agents for writing and planning, and a video studio that turns one idea into an AI video of 5 to 60 seconds.

The heavy work does not run on your computer. Text comes from the AI you choose (cloud or local). Video is made by [Wan](https://huggingface.co/Wan-AI/Wan2.1-T2V-1.3B-Diffusers) on Kaggle's free GPU, with a Python script that the app prepares for you.

![Wan script maker](docs/wan-script.png)

## What it does

| | |
|---|---|
| **Wan script maker** | An AI writes the shots. The app puts them in a ready Python script. Paste it in one Kaggle cell and run it. |
| **Longer videos** | Wan makes about 5 seconds at a time. The script makes many shots and joins them, up to 60 seconds. |
| **Nine agents** | Planning, legal, finance, websites, video, research, writing, code and HR. You can add your own. |
| **Your choice of AI** | Groq (free plan), Ollama or LM Studio on your computer, Google Gemini, Z.ai, or Ollama on Kaggle. |
| **Video studio** | Scenes, captions, voice-over and MP4 export with FFmpeg. |

![Agent desk](docs/agent-desk.png)

![Video studio](docs/video-studio.png)

## Install

Download `KNM-Atlas-Setup-0.7.exe` from **Releases** on the right side of this page and run it. You need Windows 10 or 11.

The file is not signed, so Windows may show a warning. Click *More info*, then *Run anyway*. If you do not want to run a file from the internet, build the app from the source as shown below.

The full guide with pictures: [docs/KNM-Atlas-Guide.pdf](docs/KNM-Atlas-Guide.pdf). Short steps: [HOW_TO_USE.txt](HOW_TO_USE.txt).

## Use only the notebooks

You can make videos without the app. Import a file from the `notebooks` folder in Kaggle, with GPU T4 x2 and Internet on:

- `KNM-Atlas-Wan-Video.ipynb` makes video clips with Wan.
- `KNM-Atlas-Kaggle.ipynb` runs a writing model with Ollama.

## Build from source

No extra software is needed for the app. Windows already has the C# compiler. Run:

```
src\build.cmd
```

It makes `KNM Atlas.exe` in the main folder. To make the setup file as well, install [NSIS](https://nsis.sourceforge.io) and run `makensis src\setup.nsi`.

`src/Test.cs` holds the self-tests. Compile it together with `Atlas.cs` and the option `/define:TEST`.

## Privacy

- What you type goes to the AI service that you select. With Ollama or LM Studio it stays on your computer.
- The Groq key is stored encrypted for your Windows account. Other keys are not stored.
- The app collects no usage data.
- Do not paste confidential papers in a cloud AI or on Kaggle.

## Known limits

- Tested on one Windows laptop.
- One 5 second clip took 5 to 7 minutes on Kaggle. Joining shots into a longer video was tested with small practice models only.
- A long video has cuts between shots, and a person's face may change a little from shot to shot. Clips have no sound.
- Gemini, Z.ai and LM Studio have not been tested with a real account.

## Rules of the services

Kaggle's free service is, as we understand its terms, for personal and non-commercial use. Do not open a tunnel (public link) to a Kaggle notebook. Read the terms of each service before business use.

## Credits

Wan 2.1 and Wan 2.2 (Apache 2.0) are downloaded by the script and are not part of this project. FFmpeg is installed separately. The code was written with the help of AI coding assistants.

## License

[MIT](LICENSE)
