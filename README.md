# PS Remote Web

A local Windows web-app shell for a future Chiaki 2.2.0 streaming integration.

## Important current status

This repository currently builds a Windows self-contained EXE that launches a loopback-only local web server and opens the dashboard in the default browser.

**It does not yet register or stream from a PS4.** The native Chiaki 2.2.0 session/decoder bridge is not implemented in this first code drop. The UI deliberately reports this instead of pretending a connection or fabricated FPS is real.

The reason: upstream Chiaki 2.2.0 is a complete Qt/SDL desktop client, not a ready-made browser streaming service. A real browser stream requires a native frame/audio bridge and a browser media transport. That integration must use actual Chiaki source APIs and be compiled/tested, not guessed.

## Target

- Windows 10 x64
- Intel Core i5-650 (no AVX/AVX2)
- 8 GB RAM
- Local browser UI at `http://127.0.0.1:17861`
- Intended target: 30 FPS, Compatibility profile
- No guarantee of zero stutter or zero latency

## Build on GitHub

1. Create a new empty GitHub repository.
2. Upload the contents of this folder, preserving `.github/workflows/windows.yml`.
3. Open **Actions** and run **Build Windows EXE**.
4. Download the `PS-Remote-Web-win-x64` artifact from the completed run.
5. Extract the artifact folder and run `PS-Remote-Web.exe` (keep the `wwwroot` folder beside it).

The workflow uses .NET 8 and publishes a self-contained Windows x64 application folder containing `PS-Remote-Web.exe` and its local web assets.

## Run locally

Run `PS-Remote-Web.exe`. It binds only to `127.0.0.1`, chooses port `17861`, and opens the browser. If the port is busy, the app exits with an error rather than exposing a random network listener.

## Security

- The server binds to loopback only.
- Account ID and PIN are validated in the browser but are not transmitted or persisted in this shell.
- Do not enter real credentials into unofficial builds you do not trust.
- No cloud server or telemetry is included.

## Next engineering milestone

Implement the native Chiaki 2.2.0 integration:
1. Pin and vendor the exact upstream 2.2.0 source revision.
2. Build the protocol/session library for Windows x64 with a conservative CPU baseline (no AVX-family flags).
3. Connect registration and session lifecycle to the local API.
4. Forward decoded H.264 video and audio to the browser through a measured low-latency transport (likely WebRTC with local signaling).
5. Test on a real PS4 and the i5-650 machine.

Until those steps are complete, this is a buildable local UI shell, not a working Remote Play client.
