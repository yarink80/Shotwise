using System;
using System.IO;
using System.Threading.Tasks;
using Shotwise.Core.Capture;
using Shotwise.Core.Platform;
using Shotwise.UI.Capture.Views;
using Xunit;

namespace Shotwise.UI.Capture.Tests;

/// <summary>
/// The capture window's live behaviour switches (Preview in editor, Clipboard, Cursor, recording, timing) must take effect for
/// every capture trigger. The in-window Capture button runs the window's working copy, but the global capture hotkey and preset
/// hotkeys run the <em>stored</em> preset (<c>IPresetRepository.Active</c> / <c>Find</c>). Regression: unchecking "Preview in
/// editor" only affected the in-window button because the toggle was never persisted, so a hotkey capture still opened the editor.
/// </summary>
public sealed class CaptureWindowModelTests : IDisposable
{
    private readonly string _file = Path.Combine(Path.GetTempPath(), "Shotwise-CWModel-" + Guid.NewGuid().ToString("N"), "presets.json");

    public void Dispose()
    {
        try { Directory.Delete(Path.GetDirectoryName(_file)!, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }

    private PresetRepository NewRepo() => new(_file);

    [Fact]
    public async Task TogglingPreviewInEditor_PersistsToTheStoredActivePreset()
    {
        var repo = NewRepo();
        Assert.True(repo.Active.PreviewInEditor);   // All-in-One ships with Preview in editor on
        var model = new CaptureWindowModel(repo);

        model.Working.PreviewInEditor = false;      // user unchecks the switch
        await model.SaveLiveBehaviourAsync();

        // The stored preset that the global capture hotkey (repo.Active) and preset hotkeys (repo.Find) run is updated.
        Assert.False(repo.Active.PreviewInEditor);
        Assert.False(repo.Find(model.Working.Id)!.PreviewInEditor);
        Assert.False(model.IsModified);             // nothing left pending once it is saved
    }

    [Fact]
    public async Task TogglingPreviewInEditor_SurvivesAReload()
    {
        var id = NewRepo().Active.Id;
        var model = new CaptureWindowModel(NewRepo());
        model.Working.PreviewInEditor = false;
        await model.SaveLiveBehaviourAsync();

        // A fresh repository reads it back from disk: the setting sticks across restarts.
        Assert.False(NewRepo().Find(id)!.PreviewInEditor);
    }

    [Fact]
    public async Task SaveLiveBehaviour_DoesNotCommitUnrelatedDraftEdits()
    {
        var repo = NewRepo();
        var model = new CaptureWindowModel(repo);
        var originalMode = repo.Active.Mode;

        model.SetMode(originalMode == CaptureMode.Video ? CaptureMode.Image : CaptureMode.Video);   // a draft edit the user has NOT saved
        model.Working.CopyToClipboard = !model.Working.CopyToClipboard;                              // a live behaviour change

        await model.SaveLiveBehaviourAsync();

        // The behaviour change persisted; the staged mode change did not and is still reported as modified.
        Assert.Equal(model.Working.CopyToClipboard, repo.Active.CopyToClipboard);
        Assert.Equal(originalMode, repo.Active.Mode);
        Assert.True(model.IsModified);
    }

    [Fact]
    public async Task LiveRecordingAndTiming_Persist()
    {
        var repo = NewRepo();
        var model = new CaptureWindowModel(repo);

        model.Working.Recording = model.Working.Recording with { RecordMicrophone = true };
        model.Working.Timing = model.Working.Timing with { DelaySeconds = 3 };
        await model.SaveLiveBehaviourAsync();

        Assert.True(repo.Active.Recording.RecordMicrophone);
        Assert.Equal(3, repo.Active.Timing.DelaySeconds);
    }
}
