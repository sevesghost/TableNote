using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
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
Ok(ZoomScale.SnapDrag(98) == 100 && ZoomScale.SnapDrag(102) == 100 && ZoomScale.SnapDrag(92) == 100 && ZoomScale.SnapDrag(108) == 100
    && ZoomScale.SnapDrag(91) == 90 && ZoomScale.SnapDrag(109) == 110 && ZoomScale.SnapDrag(85) == 90,
    "a drag near 100% sticks to 100%; further away still snaps to 10%");
Ok(ZoomScale.GridStep(85, 1) == 90 && ZoomScale.GridStep(85, -1) == 80 && ZoomScale.GridStep(90, 1) == 100 && ZoomScale.GridStep(90, -1) == 80
    && ZoomScale.GridStep(10, -1) == 10 && ZoomScale.GridStep(400, 1) == 400 && ZoomScale.GridStep(100, 1) == 110,
    "+/− buttons go to the next multiple of 10 (85 → 90 or 80)");
Ok(ZoomScale.Nudge(100, 1) == 110 && ZoomScale.Nudge(100, -1) == 90 && ZoomScale.Nudge(85, 1) == 95 && ZoomScale.Nudge(85, -1) == 75
    && ZoomScale.Nudge(10, -1) == 10 && ZoomScale.Nudge(400, 1) == 400,
    "Ctrl++ / the wheel add or subtract 10 (85 goes to 95)");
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
Ok(ZoomScale.TryParse("99999999999", out var huge) && huge == 400 && ZoomScale.TryParse("๘๕", out var thai) && thai == 85
    && ZoomScale.TryParse("  ๘๕% ", out var thaiPct) && thaiPct == 85 && ZoomScale.TryParse("๘๕%", out var thai2) && thai2 == 85,
    "a very long number clamps to 400% and Thai digits ๘๕ are 85");
Ok(!ZoomScale.TryParse("", out _) && !ZoomScale.TryParse("abc", out _) && !ZoomScale.TryParse("85.5", out _), "blank, words and a fraction are refused");
Ok(ZoomScale.SliderMin == 0 && ZoomScale.SliderMax > ZoomScale.SliderMin && Math.Abs(ZoomScale.PercentToSlider(100) - ZoomScale.SliderMax / 2) < 0.01,
    "the slider range comes from ZoomScale, and 100% is the middle of it");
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

Ok(slider.Bounds.Width >= 190 && slider.Bounds.Width <= 210 && Math.Abs(slider.Maximum - ZoomScale.SliderMax) < 0.01 && Math.Abs(slider.Minimum - ZoomScale.SliderMin) < 0.01,
    "the slider is about 200 px and its range is ZoomScale.SliderMin–SliderMax",
    $"width={slider.Bounds.Width:0} min={slider.Minimum} max={slider.Maximum}");
Click(window, plus);
Ok(ScaleOf(host) == 110 && percent.Text == "110%" && AppSettings.Load(note).Scale == 100, "＋ goes to 110% and does not write settings.json yet",
    "saved=" + AppSettings.Load(note).Scale);
var zoomTimer = typeof(MainWindow).GetField("_zoomSaveTimer", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(window) as DispatcherTimer;
Ok(zoomTimer is { IsEnabled: true } && zoomTimer.Interval == TimeSpan.FromMilliseconds(ZoomScale.SaveDebounceMs),
    "a button zoom waits for the debounce before it is saved");
FlushZoom(window);
Ok(AppSettings.Load(note).Scale == 110, "when the debounce fires, 110% is saved");
Click(window, minus);
Ok(ScaleOf(host) == 100 && percent.Text == "100%", "− comes back to 100%");
FlushZoom(window);
var gap100 = ColumnGap(window);
var barH = minus.Bounds.Height;
Shot(window, "zoom-100");

TypePercent(window, percent, "85");
Ok(ScaleOf(host) == 85 && percent.Text == "85%" && Math.Abs(slider.Value - ZoomScale.PercentToSlider(85)) < 1,
    "typing 85 sets 85% and puts the thumb between 80 and 90",
    $"scale={ScaleOf(host)} text={percent.Text} slider={slider.Value.ToString("0.0", CultureInfo.InvariantCulture)}");
FlushZoom(window);
Ok(AppSettings.Load(note).Scale == 85, "reopen reads 85 back");
Click(window, plus);
Ok(ScaleOf(host) == 90 && percent.Text == "90%", "from 85%, + snaps to 90%", "scale=" + ScaleOf(host));
Click(window, minus);
Ok(ScaleOf(host) == 80, "from 90%, − snaps to 80%", "scale=" + ScaleOf(host));
TypePercent(window, percent, "85");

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
Ok(ScaleOf(host) == 85, "double-clicking the percent does not reset; Ctrl+0 does", "scale=" + ScaleOf(host));
Press(window, Key.D0, RawInputModifiers.Control);
Ok(ScaleOf(host) == 100, "Ctrl+0 still returns to 100%");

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
FlushZoom(window);

// 10% and 400% shots, and a drag that writes settings.json once.
TypePercent(window, percent, "10");
Pump(window, 80);
Shot(window, "zoom-10");
FlushZoom(window);
var beforeDrag = File.ReadAllText(AppSettings.PathFor(note));
var dragFlag = typeof(MainWindow).GetField("_zoomDragging", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
dragFlag.SetValue(window, true);
slider.Value = ZoomScale.PercentToSlider(40);
slider.Value = ZoomScale.PercentToSlider(70);
slider.Value = ZoomScale.PercentToSlider(160);
Pump(window, 30);
var duringDrag = File.ReadAllText(AppSettings.PathFor(note));
typeof(MainWindow).GetMethod("EndZoomDrag", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.Invoke(window, null);
Pump(window, 40);
var afterDrag = File.ReadAllText(AppSettings.PathFor(note));
Ok(duringDrag == beforeDrag && afterDrag.Contains("\"uiScale\": 160") && ScaleOf(host) == 160,
    "a slider drag writes settings.json once, when the drag ends",
    $"during same={duringDrag == beforeDrag} after={AppSettings.Load(note).Scale} live={ScaleOf(host)}");
TypePercent(window, percent, "100");
Shot(window, "zoom-100");
TypePercent(window, percent, "400");
Pump(window, 80);
Shot(window, "zoom-400");
Press(window, Key.D0, RawInputModifiers.Control);

// Wallpaper mode ignores the typed zoom, and the box shows the real percent again.
var view = typeof(MainWindow).GetField("_view", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
var scaleBefore = ScaleOf(host);
view.SetValue(window, ViewMode.Background);
TypePercent(window, percent, "250");
Ok(ScaleOf(host) == scaleBefore && percent.Text == scaleBefore + "%",
    "in wallpaper mode Enter puts the real zoom back, with a %",
    $"scale={ScaleOf(host)} text={percent.Text}");
percent.Focus();
Pump(window, 30);
percent.Text = "77";
Pump(window, 20);
window.FindControl<Button>("AddRowButton")!.Focus();
Pump(window, 40);
Ok(percent.Text == scaleBefore + "%", "leaving the box in wallpaper mode also puts the real zoom back", percent.Text ?? "");
view.SetValue(window, ViewMode.Edit);

// Hide done: the selected row can be off screen. Focus must leave the percent box.
var session = typeof(MainWindow).GetField("_session", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(window)!;
session.GetType().GetMethod("ChooseCell")!.Invoke(session, [2, 0]); // the done row in the seed
window.FindControl<CheckBox>("HideDoneBox")!.IsChecked = true;
Pump(window, 80);
percent.Focus();
Pump(window, 30);
percent.Text = "120";
window.KeyPress(Key.Enter, RawInputModifiers.None, PhysicalKey.None, "");
window.KeyRelease(Key.Enter, RawInputModifiers.None, PhysicalKey.None, "");
Pump(window, 80);
var anchor = (int)session.GetType().GetProperty("AnchorRow")!.GetValue(session)!;
Ok(!percent.IsFocused && anchor == 2, "with the selected row hidden, Enter leaves the percent box and keeps that row selected",
    $"focused={percent.IsFocused} anchor={anchor} text={percent.Text}");
window.FindControl<CheckBox>("HideDoneBox")!.IsChecked = false;
Pump(window, 40);

var sharp = ImageSharpness();
Console.WriteLine($"image check: cell-style edge dark={sharp.cellDark} light={sharp.cellLight} mid={sharp.cellMid}; layer edge dark={sharp.layerDark} light={sharp.layerLight} mid={sharp.layerMid}");
Ok(sharp.cellDark < 40 && sharp.cellLight > 220 && sharp.layerDark < 40 && sharp.layerLight > 220,
    "at 400% a hard black/white edge stays black and white (only the boundary is smoothed)",
    $"cell {sharp.cellDark}/{sharp.cellMid}/{sharp.cellLight} layer {sharp.layerDark}/{sharp.layerMid}/{sharp.layerLight}");

var bigDir = Directory.CreateTempSubdirectory("tn-zoom-1000").FullName;
var bigNote = Path.Combine(bigDir, "note.json");
File.WriteAllText(Path.Combine(bigDir, "settings.json"), "{ \"language\": \"en\", \"uiScale\": 10 }");
var big = new NoteDocument { Columns = ["Title", "Detail"], ColumnRolesList = ["title", ""], ColumnWidths = [220, 280], TrayNoticeShown = true };
for (var i = 0; i < 1000; i++) big.Rows.Add(["Row " + i, "Detail " + i]);
big.EnsureRowIds();
big.EnsureColumnIds();
NoteStore.Save(bigNote, big);
Environment.SetEnvironmentVariable("TABLENOTE_DATA", bigNote);
var sw = System.Diagnostics.Stopwatch.StartNew();
var wide = new MainWindow { Width = 1100, Height = 720 };
wide.Show();
Pump(wide, 400);
sw.Stop();
var list = wide.FindControl<ItemsControl>("RowsList")!;
var realized = 0;
for (var i = 0; i < 1000; i++) if (list.ContainerFromIndex(i) != null) realized++;
Console.WriteLine($"1000-row check at 10%: realized {realized} of 1000 in {sw.ElapsedMilliseconds} ms");
Ok(realized > 0 && realized < 400, "a 1,000-row table at 10% still virtualizes (far fewer than 1,000 rows are built)",
    $"realized={realized} ms={sw.ElapsedMilliseconds}");
Shot(wide, "zoom-1000rows-10");
wide.Close();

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

static void FlushZoom(Window window) =>
    typeof(MainWindow).GetMethod("FlushZoomSave", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
        .Invoke(window, [null, EventArgs.Empty]);

static (int cellDark, int cellMid, int cellLight, int layerDark, int layerMid, int layerLight) ImageSharpness()
{
    var src = SharpBitmap();
    var picture = new Image { Source = src, Width = 16, Height = 16, Stretch = Stretch.Fill };
    var cell = RenderScaled(picture);
    var doc = new InkDocument();
    doc.ActiveLayer.Images.Add(new SketchImage("edge", "edge", 0, 0, 16, 16));
    var overlay = new InkOverlay { Width = 16, Height = 16, Document = doc, ImageFor = _ => src };
    var layer = RenderScaled(overlay);
    return (Band(cell, 2, 10), Band(cell, 30, 34), Band(cell, 54, 62),
        Band(layer, 2, 10), Band(layer, 30, 34), Band(layer, 54, 62));
}

static WriteableBitmap SharpBitmap()
{
    var bmp = new WriteableBitmap(new PixelSize(16, 16), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
    using var fb = bmp.Lock();
    for (var y = 0; y < 16; y++)
        for (var x = 0; x < 16; x++)
            System.Runtime.InteropServices.Marshal.WriteInt32(fb.Address, y * fb.RowBytes + x * 4, x < 8 ? unchecked((int)0xFF000000) : unchecked((int)0xFFFFFFFF));
    return bmp;
}

static byte[] RenderScaled(Control child)
{
    RenderOptions.SetBitmapInterpolationMode(child, BitmapInterpolationMode.HighQuality);
    var host = new LayoutTransformControl
    {
        LayoutTransform = new ScaleTransform(4, 4),
        Width = 64,
        Height = 64,
        Child = child
    };
    host.Measure(new Size(64, 64));
    host.Arrange(new Rect(0, 0, 64, 64));
    using var frame = new RenderTargetBitmap(new PixelSize(64, 64), new Vector(96, 96));
    frame.Render(host);
    var pixels = new byte[64 * 64 * 4];
    var handle = System.Runtime.InteropServices.GCHandle.Alloc(pixels, System.Runtime.InteropServices.GCHandleType.Pinned);
    try { frame.CopyPixels(new PixelRect(0, 0, 64, 64), handle.AddrOfPinnedObject(), pixels.Length, 64 * 4); }
    finally { handle.Free(); }
    return pixels;
}

static int Band(byte[] bgra, int x0, int x1)
{
    long sum = 0;
    var n = 0;
    for (var y = 20; y < 44; y++)
        for (var x = x0; x < x1; x++)
        {
            var i = (y * 64 + x) * 4;
            sum += bgra[i];
            n++;
        }
    return n == 0 ? -1 : (int)(sum / n);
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
