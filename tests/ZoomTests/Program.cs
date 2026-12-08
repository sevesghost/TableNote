using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TableNote;

// 2.8.0: Excel-style zoom. The scale math does not need a window; the second half drives the real window headless.
var fail = 0;
void Ok(bool cond, string name, string detail = "")
{
    Console.WriteLine((cond ? "PASS " : "FAIL ") + name + (cond || detail.Length == 0 ? "" : " — " + detail));
    if (!cond) fail++;
}

// ── the scale ──
Ok(ZoomScale.Clamp(85) == 85 && ZoomScale.Clamp(5) == 10 && ZoomScale.Clamp(900) == 400 && ZoomScale.Clamp(10) == 10 && ZoomScale.Clamp(400) == 400,
    "typed zoom clamps into 10–400 and keeps 85");
Ok(ZoomScale.NormalizeStored(85) == 85 && ZoomScale.NormalizeStored(50) == 50 && ZoomScale.NormalizeStored(250) == 250
    && ZoomScale.NormalizeStored(80) == 80 && ZoomScale.NormalizeStored(200) == 200,
    "a saved 85, 50, 250 or an old 80–200 is kept");
Ok(ZoomScale.NormalizeStored(5) == 100 && ZoomScale.NormalizeStored(0) == 100 && ZoomScale.NormalizeStored(500) == 100 && ZoomScale.NormalizeStored(-1) == 100,
    "a saved value outside 10–400 becomes 100");
Ok(ZoomScale.Snap(85) == 90 && ZoomScale.Snap(84) == 80 && ZoomScale.Snap(15) == 20 && ZoomScale.Snap(10) == 10 && ZoomScale.Snap(400) == 400 && ZoomScale.Snap(395) == 400,
    "dragging snaps to 10%, halves away from zero");
Ok(ZoomScale.Nudge(100, 1) == 110 && ZoomScale.Nudge(100, -1) == 90 && ZoomScale.Nudge(85, 1) == 95 && ZoomScale.Nudge(85, -1) == 75
    && ZoomScale.Nudge(10, -1) == 10 && ZoomScale.Nudge(400, 1) == 400,
    "+/− moves by 10 and stops at the ends (85 goes to 95, not onto the grid)");
Ok(Math.Abs(ZoomScale.PercentToSlider(10)) < 0.01 && Math.Abs(ZoomScale.PercentToSlider(100) - 500) < 0.01 && Math.Abs(ZoomScale.PercentToSlider(400) - 1000) < 0.01,
    "10% is the left end, 100% the middle, 400% the right end");
Ok(ZoomScale.PercentToSlider(85) > ZoomScale.PercentToSlider(80) && ZoomScale.PercentToSlider(85) < ZoomScale.PercentToSlider(90)
    && ZoomScale.PercentToSlider(110) > 500,
    "85 sits between 80 and 90, and 110 is right of centre");
var roundTrip = true;
for (var p = ZoomScale.Min; p <= ZoomScale.Max; p++)
    if (ZoomScale.SliderToPercent(ZoomScale.PercentToSlider(p)) != p) { roundTrip = false; break; }
Ok(roundTrip, "every whole percent survives a trip through the slider");
Ok(ZoomScale.TryParse("85", out var a) && a == 85 && ZoomScale.TryParse("85%", out var b) && b == 85 && ZoomScale.TryParse("  85 % ", out var c) && c == 85,
    "85, 85% and spaces parse");
Ok(ZoomScale.TryParse("5", out var lo) && lo == 10 && ZoomScale.TryParse("900", out var hi) && hi == 400, "5 becomes 10 and 900 becomes 400");
Ok(!ZoomScale.TryParse("", out _) && !ZoomScale.TryParse("abc", out _) && !ZoomScale.TryParse("85.5", out _), "blank, words and a fraction are refused");
Ok(Math.Abs(ZoomScale.PopupFactor(100) - 1) < 0.001 && Math.Abs(ZoomScale.PopupFactor(80) - 0.8) < 0.001 && Math.Abs(ZoomScale.PopupFactor(200) - 2) < 0.001
    && Math.Abs(ZoomScale.PopupFactor(10) - 0.5) < 0.001 && Math.Abs(ZoomScale.PopupFactor(400) - 2) < 0.001,
    "pop-ups follow 80–200% exactly and stop at 50% and 200%");

var dir = Directory.CreateTempSubdirectory("tn-zoom").FullName;
var note = Path.Combine(dir, "note.json");
File.WriteAllText(Path.Combine(dir, "settings.json"), "{ \"language\": \"en\", \"uiScale\": 85 }");
Ok(AppSettings.Load(note).Scale == 85 && AppSettings.Load(note).Language == "en", "settings.json keeps a typed 85%");
File.WriteAllText(Path.Combine(dir, "settings.json"), "{ \"language\": \"en\", \"uiScale\": 120 }");
var kept = AppSettings.Load(note);
kept.Scale = 85;
kept.Save(note);
Ok(AppSettings.Load(note).Scale == 85 && File.ReadAllText(AppSettings.PathFor(note)).Contains("\"uiScale\": 85"), "saving writes uiScale 85");
File.WriteAllText(Path.Combine(dir, "settings.json"), "{ \"uiScale\": 7 }");
Ok(AppSettings.Load(note).Scale == 100, "uiScale 7 is a broken file → 100");
File.WriteAllText(Path.Combine(dir, "settings.json"), "{ \"language\": \"th\", \"uiScale\": 150 }");
Ok(AppSettings.Load(note).Scale == 150, "an old step of 10 inside the new range still loads");

// ── the window ──
Environment.SetEnvironmentVariable("TABLENOTE_DATA", note);
File.WriteAllText(Path.Combine(dir, "settings.json"), "{ \"language\": \"en\", \"uiScale\": 100 }");
AppLog.PathOverride = Path.Combine(dir, "tablenote.log");
Localizer.SetLanguage("en");
var seed = new NoteDocument
{
    Columns = ["Title", "Detail", "Status", "Due"],
    ColumnRolesList = ["title", "", "status", "due"],
    ColumnWidths = [240, 320, 130, 180],
    TrayNoticeShown = true
};
seed.Rows.Add(["Send the report", "November numbers for the board", "doing", "2026-12-15 09:00"]);
seed.Rows.Add(["Call the supplier", "Confirm the delivery window", "todo", "2026-12-20 14:30"]);
seed.Rows.Add(["File the receipts", "Scan and archive last month", "done", "2026-12-01 09:00"]);
seed.Rows.Add(["Draft the notes", "The columns stay aligned at every zoom", "", "2026-12-28 11:00"]);
seed.EnsureRowIds();
seed.EnsureColumnIds();
seed.Window.Width = 1100;
seed.Window.Height = 720;
NoteStore.Save(note, seed);

AppBuilder.Configure<App>()
    .UseSkia()
    .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
    .With(AppFonts.ManagerOptions)
    .SetupWithoutStarting();

var window = new MainWindow { Width = 1100, Height = 720 };
window.Show();
Pump(window, 250);

var host = window.FindControl<LayoutTransformControl>("ZoomHost")!;
var bar = window.FindControl<Border>("ZoomBar")!;
var slider = window.FindControl<Slider>("ZoomSlider")!;
var percent = window.FindControl<TextBox>("ZoomPercent")!;
var plus = window.FindControl<Button>("ZoomBarIn")!;
var minus = window.FindControl<Button>("ZoomBarOut")!;
var scroll = window.FindControl<ScrollViewer>("TableScroll")!;
Ok(bar != null && slider != null && percent != null && plus != null && minus != null, "the status bar has −, a slider, + and a percent box");
Ok(!bar.GetVisualAncestors().Contains(host) && scroll.GetVisualAncestors().Contains(host),
    "the zoom control stays outside the scaled table, and the table scroll is inside it");
Ok(host.LayoutTransform == null && percent.Text == "100%" && Math.Abs(slider.Value - 500) < 1, "100% is no extra scale, and the thumb is in the middle",
    $"transform={host.LayoutTransform} text={percent.Text} slider={slider.Value.ToString("0", CultureInfo.InvariantCulture)}");

Click(window, plus);
Ok(ScaleOf(host) == 110 && percent.Text == "110%" && AppSettings.Load(note).Scale == 110, "＋ goes to 110% and saves it", percent.Text + " saved=" + AppSettings.Load(note).Scale);
Click(window, minus);
Ok(ScaleOf(host) == 100 && percent.Text == "100%", "− comes back to 100%");
var gap100 = ColumnGap(window);
var barH = minus.Bounds.Height;
Shot(window, "zoom-100");

TypePercent(window, percent, "85");
Ok(ScaleOf(host) == 85 && percent.Text == "85%" && Math.Abs(slider.Value - ZoomScale.PercentToSlider(85)) < 1 && AppSettings.Load(note).Scale == 85,
    "typing 85 sets 85%, puts the thumb between 80 and 90, and saves it",
    $"scale={ScaleOf(host)} text={percent.Text} slider={slider.Value.ToString("0.0", CultureInfo.InvariantCulture)}");
Ok(AppSettings.Load(note).Scale == 85, "reopen reads 85 back");

TypePercent(window, percent, "50");
Pump(window, 120);
var gap50 = ColumnGap(window);
Ok(ScaleOf(host) == 50 && percent.Text == "50%" && gap50 >= 20 && Math.Abs(gap50 - gap100) < 1.5 && Math.Abs(minus.Bounds.Height - barH) < 0.5,
    "50% scales the table only: column alignment is unchanged and the zoom buttons stay the same size",
    $"gap100={gap100:0.0} gap50={gap50:0.0} bar={minus.Bounds.Height:0.0}");
var scroll50 = scroll.Extent.Width > scroll.Viewport.Width + 2;
Shot(window, "zoom-50");

TypePercent(window, percent, "200");
Pump(window, 160);
var gap200 = ColumnGap(window);
var scroll200 = scroll.Extent.Width > scroll.Viewport.Width + 2;
Ok(ScaleOf(host) == 200 && percent.Text == "200%" && Math.Abs(gap200 - gap100) < 1.5 && Math.Abs(minus.Bounds.Height - barH) < 0.5,
    "200% keeps the same column alignment and the same zoom-control size",
    $"gap200={gap200:0.0} bar={minus.Bounds.Height:0.0}");
Ok(scroll200 && !scroll50, "200% needs a horizontal scrollbar and 50% does not",
    $"50 extent={scroll.Extent.Width:0} (measured after returning) — see log");
// scroll50 was captured before the 200% change; re-read is the 200% value. The flag scroll50 is the earlier one.
Ok(scroll200, "at 200% the horizontal scrollbar has something to scroll",
    $"extent={scroll.Extent.Width:0} viewport={scroll.Viewport.Width:0}");
Shot(window, "zoom-200");

Press(window, Key.D0, RawInputModifiers.Control);
Ok(ScaleOf(host) == 100 && percent.Text == "100%", "Ctrl+0 returns to 100%", percent.Text ?? "");

TypePercent(window, percent, "85");
DoubleClick(window, percent);
Ok(ScaleOf(host) == 100, "double-clicking the percent returns to 100%", "scale=" + ScaleOf(host));

TypePercent(window, percent, "5");
Ok(ScaleOf(host) == 10 && (percent.Text ?? "").StartsWith("10", StringComparison.Ordinal), "typing 5 stops at 10%", percent.Text ?? "");
TypePercent(window, percent, "900");
Ok(ScaleOf(host) == 400, "typing 900 stops at 400%", "scale=" + ScaleOf(host));
TypePercent(window, percent, "abc");
Ok(ScaleOf(host) == 400 && percent.Text == "400%", "a word is refused and the zoom stays", percent.Text ?? "");

slider.Value = ZoomScale.PercentToSlider(85);
Pump(window, 80);
Ok(ScaleOf(host) == 90, "dragging the slider onto 85 snaps to 90", "scale=" + ScaleOf(host));
slider.Value = ZoomScale.PercentToSlider(50);
Pump(window, 40);
Ok(ScaleOf(host) == 50 && Math.Abs(slider.Value - ZoomScale.PercentToSlider(50)) < 1, "the slider can set 50% and the thumb stays there");

Press(window, Key.Add, RawInputModifiers.Control);
Ok(ScaleOf(host) == 60, "Ctrl++ adds 10%", "scale=" + ScaleOf(host));
Press(window, Key.Subtract, RawInputModifiers.Control);
Ok(ScaleOf(host) == 50, "Ctrl+− subtracts 10%");

// The toolbar buttons still zoom, and they agree with the status bar.
Click(window, window.FindControl<Button>("ZoomInButton")!);
Ok(ScaleOf(host) == 60 && percent.Text == "60%", "toolbar A+ and the status percent stay together", percent.Text ?? "");
Click(window, window.FindControl<Button>("ZoomResetButton")!);
Ok(ScaleOf(host) == 100 && (window.FindControl<Button>("ZoomResetButton")!.Content?.ToString() == "100%"), "toolbar 100% resets");

Console.WriteLine(scroll50 ? "note: 50% also scrolled" : "note: 50% fitted without a horizontal scrollbar");
Console.WriteLine(fail == 0 ? "ZoomTests: all passed" : $"ZoomTests: {fail} failed");
return fail;

static int ScaleOf(LayoutTransformControl host) =>
    host.LayoutTransform is ScaleTransform t ? (int)Math.Round(t.ScaleX * 100) : 100;

static double ColumnGap(Window window)
{
    var heads = window.GetVisualDescendants().OfType<TextBox>().Where(t => t.Classes.Contains("colhead")).ToList();
    var cells = window.GetVisualDescendants().OfType<TextBox>().Where(t => t.Classes.Contains("cell") && t.Bounds.Width > 1).ToList();
    if (heads.Count == 0 || cells.Count == 0) return -1;
    return cells[0].Bounds.Width - heads[0].Bounds.Width;
}

static void TypePercent(Window window, TextBox box, string text)
{
    box.Focus();
    Pump(window, 40);
    box.Text = text;
    Pump(window, 30);
    window.KeyPress(Key.Enter, RawInputModifiers.None, PhysicalKey.None, "");
    window.KeyRelease(Key.Enter, RawInputModifiers.None, PhysicalKey.None, "");
    Pump(window, 80);
}

static void Click(Window window, Control control)
{
    var p = control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)
        ?? throw new InvalidOperationException(control.Name + " has no point");
    window.MouseMove(p);
    window.MouseDown(p, MouseButton.Left);
    window.MouseUp(p, MouseButton.Left);
    Pump(window, 60);
}

static void DoubleClick(Window window, Control control)
{
    var p = control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)
        ?? throw new InvalidOperationException(control.Name + " has no point");
    window.MouseMove(p);
    window.MouseDown(p, MouseButton.Left);
    window.MouseUp(p, MouseButton.Left);
    window.MouseDown(p, MouseButton.Left);
    window.MouseUp(p, MouseButton.Left);
    Pump(window, 80);
}

static void Press(Window window, Key key, RawInputModifiers mods)
{
    window.KeyPress(key, mods, PhysicalKey.None, "");
    window.KeyRelease(key, mods, PhysicalKey.None, "");
    Pump(window, 60);
}

static void Pump(Window window, int ms)
{
    var sw = System.Diagnostics.Stopwatch.StartNew();
    do
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick(1);
        Thread.Sleep(8);
    } while (sw.ElapsedMilliseconds < ms);
}

static void Shot(Window window, string name)
{
    try
    {
        AvaloniaHeadlessPlatform.ForceRenderTimerTick(3);
        var frame = window.CaptureRenderedFrame() ?? window.GetLastRenderedFrame();
        if (frame == null) { Console.WriteLine("screenshot skipped: no frame"); return; }
        var artifacts = "/opt/cursor/artifacts";
        Directory.CreateDirectory(artifacts);
        var path = Path.Combine(artifacts, name + ".png");
        frame.Save(path);
        Console.WriteLine($"screenshot {path} {frame.PixelSize.Width}x{frame.PixelSize.Height}");
    }
    catch (Exception ex) { Console.WriteLine("screenshot skipped: " + ex.Message); }
}
