# IrisEQ: free microphone equalizer for Windows

A 9-band mic equalizer that sends your processed voice to a virtual microphone for Discord, OBS, Zoom, Teams and games.

## Features
- Choose any microphone
- 9 bands (62 Hz to 16 kHz, ±12 dB), linked slider option
- Live listen: hear your processed mic on a device you choose
- Input level visualizer, mic and listen volume up to 200%
- Voice changers, character filters, echo, reverb, chorus and mic cleanup effects
- 8 presets, on/off bypass, 3 color themes, saved settings

## Install
Run the IrisEQ setup and restart Windows if asked. It installs everything, including the audio driver, and names the microphone **IrisEQ**. If the mic is not named yet, press **Create IrisEQ mic** in the app. The portable zip does not install the driver.

## Build
Needs Visual Studio with WinUI tools, the .NET 10 SDK and Inno Setup 6. Run `build-setup.cmd`; the installer appears in `setup-bin`.

## Third-party software
The installer includes [VB-CABLE](https://www.vb-cable.com) by VB-Audio. It is donationware, all participations are welcome. Organizations may need to buy licenses. Uninstalling IrisEQ leaves VB-CABLE installed.

## Usage
Select your mic, pick a preset, press **Start**, then choose **IrisEQ** as the microphone in your other app. Keep IrisEQ open while you use it.

## FAQ
**No sound?** Check Windows microphone privacy permissions, then press Refresh and Start.

**Distorted?** Lower the boosted bands.
