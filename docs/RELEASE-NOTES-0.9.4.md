# Shotwise 0.9.4 (beta)

A reliability release: video capture no longer shows a false error, updates always jump straight to the
newest version, and the Create GIF dialog is tidier. This release also moves Shotwise to a
source-available license with Terms of Service and an Acceptable Use Policy. If you already have 0.9.3,
Shotwise updates itself — you'll see **"Shotwise 0.9.4 is ready — Restart now / Later"**.

## Fixed

- **"Preview in editor" (and the other capture switches) now take effect everywhere.** Turning off *Preview
  in editor* next to the Capture button used to apply only when you pressed that button — a capture started
  from the global PrintScreen hotkey or a preset hotkey still opened the editor, because those run the saved
  preset and the switch was never saved. The capture-behavior switches (Preview in editor, Clipboard, Cursor,
  recording options, delay) now save immediately, so every way of starting a capture honors them and the
  setting sticks across restarts.
- **Video capture no longer reports "Something went wrong."** Recordings were saving correctly, but a
  bug in the tray icon could throw right after a recording finished and pop up an error dialog, which
  made capture look like it had failed intermittently. The tray icon now reloads its image safely, so
  the error is gone.
- **Updates always install the latest version.** When you were several versions behind, Shotwise applied
  pending updates one version per restart. It now always checks the feed — even when an update is already
  downloaded — and if a newer release is available it supersedes the staged one and installs the newest
  build directly. An already-downloaded update is kept if the server is briefly unreachable.

## Changed

- **Tidier Create GIF dialog.** The dialog is narrower, the preset cards are smaller, and the Loop,
  Fade to black, Use selection, and Keep aspect switches sit next to their labels and pair up two to a
  row, so the window no longer feels stretched out.

## Security

- **Release hardening.** Shipped builds continue to exclude debug symbols and precompile to native images
  (ReadyToRun), and now also block startup-hook DLL injection and the in-process metadata/hot-reload
  updater, making the app harder to tamper with or inject into.
- **License and terms.** Shotwise is now under the [Shotwise Source-Available License](../LICENSE) with a
  [Terms of Service](../TERMS.md) and [Acceptable Use Policy](ACCEPTABLE-USE.md) that prohibit reverse
  engineering the compiled app, circumventing its protections, and redistributing modified copies.
  Third-party components keep their own licenses. Releases before 0.9.4 remain under the MIT License.

## Tip

Keep automatic updates on (**Preferences → Updates**) so you always run the latest, most secure build.
