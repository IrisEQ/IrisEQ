

<!-- <p align="center"><img src="IrisEQ%20Icon%204%20mic.png" width="128" alt="IrisEQ microphone equalizer icon"></p> -->

<h1 align="center">IrisEQ: Free Microphone Equalizer and Voice Changer for Windows</h1>

<p align="center">A 9-band mic EQ, voice effects, noise cleanup and a virtual microphone for Discord, OBS, Zoom, Teams and games.</p>

![Alt text](https://github.com/IrisEQ/.github/blob/main/Preview-IrisEQ.png?raw=true)



## Table of contents
1. [What is IrisEQ?](#what-is-iriseq)
2. [Feature overview](#feature-overview)
3. [Requirements](#requirements)
4. [Installation](#installation)
5. [Quick start](#quick-start)
6. [Equalizer](#equalizer)
7. [Presets](#presets)
8. [Voice changer and filters](#voice-changer-and-filters)
9. [Echo, reverb and chorus](#echo-reverb-and-chorus)
10. [Microphone cleanup](#microphone-cleanup)
11. [Volume, level meter and live listen](#volume-level-meter-and-live-listen)
12. [Appearance](#appearance)
13. [App setup guides](#app-setup-guides)
14. [Recipes](#recipes)
15. [How it works](#how-it-works)
16. [Build from source](#build-from-source)
17. [Project structure](#project-structure)
18. [Settings and privacy](#settings-and-privacy)
19. [Troubleshooting](#troubleshooting)
20. [FAQ](#faq)
21. [Known limitations](#known-limitations)
22. [Contributing](#contributing)
23. [License and credits](#license-and-credits)

## What is IrisEQ?
IrisEQ is a free, open-source microphone equalizer for Windows. It reads your real microphone, processes the sound in real time, and sends the result to a virtual microphone named **IrisEQ**. Choose that microphone in any chat, meeting, streaming or recording app, and others hear your processed voice.

It is for streamers, gamers, podcasters, students, remote workers and anyone who wants a clearer or more playful mic without a hardware mixer.

## Feature overview
| Area | What you get |
|---|---|
| Equalizer | 9 bands from 62 Hz to 16 kHz, ±12 dB, linked sliders, on/off bypass |
| Presets | 8 ready-made sounds, plus your own custom setting |
| Voice | Deep, High, Robot, Alien, Whisper |
| Filters | Radio, Telephone, Megaphone, Underwater |
| Space | Echo, Reverb, Chorus |
| Cleanup | Noise gate, Noise suppression, Compressor, Limiter, De-esser |
| Monitoring | Input level visualizer and Live listen on a device you choose |
| Volume | Mic and listen volume, each up to 200% |
| Virtual mic | Installer includes VB-CABLE and names the recording device IrisEQ |
| Design | Android-style controls, 4 color palettes, light and dark modes, fading scrollbar |

## Requirements
- Windows 10 or Windows 11, 64-bit (x64). The app targets Windows build 19041.
- A microphone.
- Administrator rights to install the audio driver.
- Headphones are recommended for Live listen.

## Installation
### Setup file (recommended)
1. Run `IrisEQ-<version>-setup.exe`. Build it yourself as described in [Build from source](#build-from-source), or download it from this repository's Releases page if one is published.
2. Accept the license and approve any Windows driver prompt.
3. Restart Windows if asked.
4. Open IrisEQ.

The setup installs the app, the Microsoft Visual C++ runtime when needed, and the VB-CABLE audio driver when it is not already present.

### Portable zip
The portable zip contains the app only. It does **not** install a driver. Install [VB-CABLE](https://www.vb-cable.com) yourself, restart, then press **Create IrisEQ mic** in IrisEQ.

### Name the virtual mic by hand
If Windows blocks the automatic rename, open `mmsys.cpl`, go to **Recording**, open **CABLE Output** properties and rename it to **IrisEQ**. Press **Refresh** in the app.

## Quick start
1. Select your real microphone.
2. Pick a preset.
3. Press **Start**. The visualizer should move when you speak.
4. In your other app, choose **IrisEQ** as the microphone.
5. Keep IrisEQ running while you talk. Closing it stops the processed audio.

## Equalizer
| Band | What it affects | Try this |
|---|---|---|
| 62 Hz | Rumble and thump | Cut it if you hear desk bumps |
| 125 Hz | Body and warmth | Boost gently for a fuller voice |
| 250 Hz | Thickness, mud | Cut if you sound boxy |
| 500 Hz | Hollowness | Cut slightly for clarity |
| 1 kHz | Nasal tone | Adjust in small steps |
| 2 kHz | Speech definition | Boost to be understood better |
| 4 kHz | Presence | Boost for crispness, cut if harsh |
| 8 kHz | Brightness and "s" sounds | Cut if sibilant |
| 16 kHz | Air | Boost for openness, cut for hiss |

Sliders move in 0.5 dB steps. **Move nearby sliders together** moves each neighbour by half as much. The **On** switch bypasses the equalizer without losing your values. It does not switch off the effects.

## Presets
| Preset | Sound |
|---|---|
| Flat | No change |
| Clear | Less low end, more presence |
| Podcast | A full, speech-focused tone |
| Warm | Soft highs and rich low mids |
| Deep | Stronger bass |
| Bright | Lifted treble |
| De-mud | Reduces muddiness around 250 to 500 Hz |
| Less hiss | Cuts the highest bands |

When you move a slider away from a preset, the list shows **Custom**.

## Voice changer and filters
One voice or filter is active at a time. Choose **None** to turn them off.

| Choice | Effect |
|---|---|
| Deep | Lowers pitch by 1 to 12 semitones |
| High | Raises pitch by 1 to 12 semitones |
| Robot | Metallic, synthetic tone |
| Alien | Warbling, shifting pitch |
| Whisper | Breathy, voiceless sound |
| Radio | Narrow, crunchy walkie-talkie tone |
| Telephone | Phone-call bandwidth |
| Megaphone | Loud, distorted horn sound |
| Underwater | Muffled with a slow wobble |

The **Deep / High strength** slider controls the pitch amount.

## Echo, reverb and chorus
- **Echo** repeats your voice. Set the delay from 50 to 900 ms.
- **Reverb** adds space. Slide from a room, through a hall, to a cave.
- **Chorus** adds delayed copies so you sound like several voices.

These can be combined with each other and with a voice choice.

## Microphone cleanup
- **Noise gate** mutes quiet sound between sentences.
- **Noise suppression** is a basic built-in spectral filter for steady noise such as fans. It is not an AI model, and it can sound watery.
- **Compressor** evens out quiet and loud speech.
- **Limiter** softens peaks to reduce harsh clipping. It is on by default.
- **De-esser** tames sharp "s" sounds.

## Volume, level meter and live listen
- **Visualizer:** shows the raw input level while IrisEQ is running, with **Receiving sound** or **No sound**.
- **Mic volume:** 0 to 200%. This is what other apps receive.
- **Live listen:** plays your processed voice on the headphones or speakers you select.
- **Listen volume:** 0 to 200%, applied on top of mic volume.

Use headphones to prevent feedback. Bluetooth devices can add noticeable delay.

## Appearance
Four palettes, **Peach**, **Violet**, **Orange** and **Mint**, each have light and dark modes. Pick a color dot at the bottom, and use the mode button next to the dots. The window has tabs for **Equalizer**, **Effects** and **Device**.

## App setup guides
Menu names can change between app versions.

- **Discord:** User Settings, Voice & Video, Input Device, IrisEQ. Consider turning off Discord's own noise processing if the voice sounds doubled or choppy.
- **OBS Studio:** add an Audio Input Capture source and choose IrisEQ.
- **Zoom:** Settings, Audio, Microphone, IrisEQ.
- **Microsoft Teams:** Settings, Devices, Microphone, IrisEQ.
- **Games:** choose IrisEQ in the game's voice settings, or set it as the Windows default recording device.

## Recipes
| Goal | Starting point |
|---|---|
| Clear meetings | Clear preset, noise gate, limiter |
| Podcast | Podcast preset, compressor, de-esser |
| Noisy room | De-mud preset, noise suppression, noise gate |
| Radio role-play | Radio filter, noise gate |
| Cave narrator | Deep voice, reverb near the cave end |

## How it works
```
Microphone -> Equalizer -> Cleanup and voice effects -> Space effects
           -> Compressor -> Volume -> Limiter -> CABLE Input -> IrisEQ mic
                                               \-> Live listen device
```
Audio is captured and played through WASAPI with [NAudio](https://github.com/naudio/NAudio). The equalizer uses peaking biquad filters. Buffers are capped to limit delay. The app is written in C# with WinUI 3.

A virtual microphone needs a signed Windows audio driver. IrisEQ uses VB-CABLE for that: it sends audio to **CABLE Input**, and apps record it from **CABLE Output**, renamed to **IrisEQ**.

## Build from source
You need:
- Visual Studio with the WinUI application development tools
- .NET 10 SDK
- Inno Setup 6, for the installer
- Internet access for package and driver downloads

```bat
git clone https://github.com/IrisEQ/IrisEQ.git
cd IrisEQ
build.cmd
```
To make the installer and portable zip:
```bat
build-setup.cmd
```
Enter a version such as `v.1.0.0`. Output is written to `setup-bin\`. If the VB-CABLE download fails, save the pack from [vb-audio.com/Cable](https://vb-audio.com/Cable/) as `installer\vbcable.zip` and run the script again.

## Project structure
| File | Purpose |
|---|---|
| `MainWindow.xaml`, `.cs` | User interface and settings |
| `App.xaml`, `.cs` | Styles, startup and setup commands |
| `Engine.cs` | Audio capture, equalizer and output |
| `Effects.cs` | Voice, space and cleanup effects |
| `VirtualMic.cs` | Names the virtual microphone |
| `installer\` | Inno Setup script and license |
| `tools\make-icon.ps1` | Converts the PNG icon to ICO |
| `Other Icons\` | Alternative logos |

## Settings and privacy
Settings are saved in `%LOCALAPPDATA%\IrisEQ\settings.json`. The app's audio processing runs on your PC, and its code does not upload or record your voice. Links open in your browser. Other apps that receive your mic follow their own privacy policies.

## Troubleshooting
| Problem | Fix |
|---|---|
| No sound | Allow desktop apps to use the microphone in Windows privacy settings, press Refresh, then Start |
| IrisEQ mic missing | Restart, press **Create IrisEQ mic**, or rename it by hand |
| Distorted voice | Lower mic volume and boosted bands, keep the limiter on |
| Echo or feedback | Use headphones or turn off Live listen |
| Choppy audio | Close heavy programs, turn off noise suppression, set both cable devices to the same sample rate |
| Friends hear nothing | Keep IrisEQ running and check the other app's input device |
| Build error NETSDK1226 | Update Visual Studio and the .NET SDK. The project includes `AllowMissingPrunePackageData` as a workaround |

## FAQ
**Is IrisEQ free?** Yes. Its code is under the MIT License. VB-CABLE is separate donationware.

**Can I use it as a voice changer for Discord?** Yes. Pick a voice, press Start and select IrisEQ in Discord.

**Does it work without VB-CABLE?** You can open the app, but other apps cannot receive the processed mic without the virtual cable.

**Does uninstalling IrisEQ remove VB-CABLE?** No. Remove it separately if nothing else uses it.

**Does it support Mac or Linux?** No, Windows only.

## Known limitations
- Pitch effects and whisper sound synthetic.
- Whisper and noise suppression add a small delay.
- Noise suppression is basic.
- IrisEQ must stay open while in use.

## Contributing
Open an issue with your Windows version, microphone, steps to reproduce and any error text. For pull requests, keep changes focused and test them with real audio.

## License and credits
MIT License, Copyright (c) 2026 InterCentury. See `installer\license.txt`.

- [VB-CABLE](https://www.vb-cable.com) by VB-Audio is donationware, all participations are welcome. Organizations may need to buy licenses. It is not covered by IrisEQ's MIT License.
- [NAudio](https://github.com/naudio/NAudio) provides audio input, output and DSP building blocks.
