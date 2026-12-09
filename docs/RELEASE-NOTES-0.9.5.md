# Shotwise 0.9.5 (beta)

A recovery release: Shotwise no longer gets stuck behind a stream of "Something went wrong" pop-ups after
Windows resets the graphics driver. If you already have 0.9.4, Shotwise updates itself — you'll see
**"Shotwise 0.9.5 is ready — Restart now / Later"**.

## Fixed

- **"Something went wrong" pop-ups that made the app unusable.** When the graphics driver resets or the
  Windows desktop compositor restarts while Shotwise is running (common on multi-monitor PCs after sleep,
  a driver update, or a GPU timeout), Windows drops the connection Shotwise draws its windows with. The
  connection cannot be repaired from inside the running app, so every window that tried to open — the
  capture overlay, the editor, dialogs — failed and showed another error dialog, again and again.
  Shotwise now detects this specific failure, skips the pop-ups, and restarts itself quietly in the tray so
  you can keep working. If the failure happens again right after a restart, you get a single explanation
  asking you to restart Shotwise or your PC instead of a restart loop.
