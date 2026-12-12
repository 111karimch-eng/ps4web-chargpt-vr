# PS Remote Web — Chiaki native integration prototype

This development branch combines the existing local dashboard with an experimental native Chiaki 2.2.0 bridge.

## Current status

- The native C++ source and browser viewer have been added.
- The Windows workflow fetches the original Chiaki v2.2.0 tag and attempts an x64 build.
- Requested stream profile: 640x360 at 30 FPS.
- The build deliberately does not enable AVX/AVX2 compiler flags for the Intel Core i5-650 target.
- **View-only:** controller input forwarding is not implemented.
- Compilation, registration with PS4 firmware 11.02, browser playback, audio, and performance on the i5-650 are not yet verified. A successful build alone does not prove a working PS4 connection.

## Build

Open GitHub Actions and run **Chiaki Native Windows Build** on branch `chiaki-native-engine`. Download the `ps4web-chiaki-native-win-x64` artifact if the workflow succeeds.

## Pairing and use (only after a successful build)

1. On PS4, enable Remote Play and open Settings > Remote Play Connection Settings > Add Device.
2. Run `ps4web.exe register <PS4-IP> <8-digit-PIN> <PSN-AccountID-base64>`.
3. Start `ps4web.exe`, then open `http://127.0.0.1:8765` in current Chrome or Edge.
4. Press Connect.

Registration keys are stored with Windows DPAPI in the current Windows user profile.

## Important limitations

This is an experimental view-only prototype, not a finished Remote Play client. No guarantee is made of 30 FPS, zero stutter, or zero latency. Browser WebCodecs support is required. PS4 firmware 11.02 compatibility and performance on this legacy PC must be tested on the actual devices.

Chiaki is AGPL-3.0. CivetWeb is MIT-licensed. Preserve upstream license notices when redistributing.
