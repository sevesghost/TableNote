using System.Globalization;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TableNote;

// 2.10.0: year format. Default (auto + English) keeps Christian Era export, which WestDateExport locks in.
// Buddhist Era is used when the setting is "be", or when it is "auto" and the UI language is Thai.
var fail = 0;
void Ok(bool cond, string name, string detail = "")
{
    Console.WriteLine((cond ? "PASS " : "FAIL ") + name + (cond || detail.Length == 0 ? "" : " — " + detail));
    if (!cond) fail++;
}

var logDir = Directory.CreateTempSubdirectory("tn-year-log").FullName;
AppLog.PathOverride = Path.Combine(logDir, "tablenote.log");
AppBuilder.Configure<App>()
    .UseSkia()
    .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
    .With(AppFonts.ManagerOptions)
    .SetupWithoutStarting();

var prevLang = Localizer.Current;
var prevYear = YearFormats.Current;
try
{
    YearFormats.Set(YearFormats.Auto);
    Localizer.SetLanguage("en");

    Ok(YearFormats.Normalize(null) == "auto" && YearFormats.Normalize(" BE ") == "be" && YearFormats.Normalize("nope") == "auto",
        "unknown year format text becomes auto");
    Ok(!YearFormats.Set("buddhist") && YearFormats.Current == YearFormats.Auto, "Set refuses a word that is not auto, be or ce");
    Ok(YearFormats.Resolve("auto", "en") == "ce" && YearFormats.Resolve("auto", "th") == "be", "auto follows the language");
    Ok(YearFormats.Resolve("be", "en") == "be" && YearFormats.Resolve("ce", "th") == "ce", "be and ce ignore the language");
    Ok(YearFormats.DisplayYear(2026, "be") == 2569 && YearFormats.DisplayYear(2026, "ce", "th") == 2026, "display year is +543 only for Buddhist Era");

    var dateOnly = new DateTime(2026, 11, 20);
    var withTime = new DateTime(2026, 11, 20, 14, 30, 0);
    Ok(Exporter.ExportDate("2026-11-20", dateOnly) == "2026-11-20"
        && Exporter.ExportDate("20/11/2026 14:30", withTime) == "2026-11-20 14:30",
        "default auto + English export stays Christian Era yyyy-MM-dd");
    Ok(DueDates.Format(withTime) == "2026-11-20 14:30" && DueDates.FormatDate(dateOnly) == "2026-11-20",
        "storage format stays Christian Era even before a setting change");
    Ok(ProgressLog.MonthTitle(2026, 12) == "Dec 2026" && CalendarOps.MonthTitle(2026, 11) == "November 2026",
        "English auto shows the Christian year");
    Ok(DaysCounter.Date(new DateTime(2026, 6, 1)) == "01/06/2026"
        && DaysCounter.DateTimeText(new DateTime(2026, 6, 1, 10, 2, 0)) == "01/06/2026 10:02",
        "days counter in English auto is dd/MM/Christian year");

    Localizer.SetLanguage("th");
    Ok(YearFormats.UseBuddhist(), "auto + Thai resolves to Buddhist Era");
    Ok(ProgressLog.MonthTitle(2026, 12) == "ธ.ค. 2569", "progress month heading", ProgressLog.MonthTitle(2026, 12));
    var heading = ProgressLog.DayHeading(new DateOnly(2026, 12, 11));
    Ok(heading.Contains("11", StringComparison.Ordinal) && heading.Contains("ธ.ค.", StringComparison.Ordinal) && heading.EndsWith("2569", StringComparison.Ordinal),
        "progress day header shows the Buddhist year", heading);
    Ok(CalendarOps.MonthTitle(2026, 11) == "พฤศจิกายน 2569", "calendar month", CalendarOps.MonthTitle(2026, 11));
    Ok(CalendarOps.DayTitle(new DateTime(2026, 11, 24)) == "วันอังคารที่ 24 พฤศจิกายน 2569", "calendar day", CalendarOps.DayTitle(new DateTime(2026, 11, 24)));
    Ok(DaysCounter.Date(new DateTime(2026, 6, 1)) == "01/06/2569", "days counter pop-up date", DaysCounter.Date(new DateTime(2026, 6, 1)));
    Ok(ProgressLog.ShortDay(new DateOnly(2025, 12, 10), new DateTime(2026, 12, 11)) == "10 ธ.ค. 2568",
        "a different year in the summary uses the Buddhist year", ProgressLog.ShortDay(new DateOnly(2025, 12, 10), new DateTime(2026, 12, 11)));
    Ok(DueDates.TryParse("09/11/2569 09:00", out var parsed) && parsed == new DateTime(2026, 11, 9, 9, 0, 0)
        && Exporter.ExportDate("09/11/2569 09:00", parsed) == "2569-11-09 09:00",
        "auto + Thai exports the Buddhist year in the same ISO shape");
    Ok(DueDates.Format(parsed) == "2026-11-09 09:00" && DueDates.Format(new DateTime(2569, 11, 9, 9, 0, 0)) == "2026-11-09 09:00",
        "a Buddhist year handed to storage format is written as Christian Era");

    YearFormats.Set(YearFormats.Ce);
    Ok(!YearFormats.UseBuddhist() && Exporter.ExportDate("09/11/2569 09:00", parsed) == "2026-11-09 09:00"
        && ProgressLog.MonthTitle(2026, 12) == "ธ.ค. 2026" && CalendarOps.MonthTitle(2026, 11) == "พฤศจิกายน 2026",
        "explicit Christian Era wins over Thai");

    YearFormats.Set(YearFormats.Be);
    Localizer.SetLanguage("en");
    Ok(YearFormats.UseBuddhist() && ProgressLog.MonthTitle(2026, 12) == "Dec 2569" && CalendarOps.MonthTitle(2026, 11) == "November 2569",
        "explicit Buddhist Era wins over English", ProgressLog.MonthTitle(2026, 12) + " | " + CalendarOps.MonthTitle(2026, 11));
    Ok(Exporter.ExportDate("2026-11-20", dateOnly) == "2569-11-20"
        && Exporter.ExportDate("2026-11-20 14:30", withTime) == "2569-11-20 14:30"
        && Exporter.ExportDate("2026-11-20", dateOnly) != "20/11/2569",
        "Buddhist export is yyyy-MM-dd text, not dd/MM/yyyy");

    var headers = new[] { "Title", "Status", "Due" };
    var rows = new List<TaskRow> { new(["A", "todo", "2026-11-20"]), new(["B", "doing", "20/11/2026 14:30"]) };
    var cols = new ExportColumns(1, 2);
    var (_, presented) = Exporter.Present(rows, headers, cols);
    Ok(presented[0].Cells[2] == "2569-11-20" && presented[1].Cells[2] == "2569-11-20 14:30",
        "Present follows Buddhist Era when that is the setting", presented[0].Cells[2] + " | " + presented[1].Cells[2]);

    var dir = Directory.CreateTempSubdirectory("tn-year").FullName;
    var note = Path.Combine(dir, "note.json");
    Exporter.Export(rows, headers, Path.Combine(dir, "a.csv"), ExportFormat.Csv, cols);
    Exporter.Export(rows, headers, Path.Combine(dir, "a.txt"), ExportFormat.Txt, cols);
    Exporter.Export(rows, headers, Path.Combine(dir, "a.xlsx"), ExportFormat.Xlsx, cols);
    var csv = File.ReadAllText(Path.Combine(dir, "a.csv"), Encoding.UTF8);
    var txt = File.ReadAllText(Path.Combine(dir, "a.txt"), Encoding.UTF8);
    Ok(csv.Contains("2569-11-20") && csv.Contains("2569-11-20 14:30") && !csv.Contains("20/11/2026") && !csv.Contains("2026-11-20"),
        "CSV Buddhist year, still not dd/MM/yyyy", csv);
    Ok(txt.Contains("2569-11-20 14:30") && !txt.Contains("20/11/2569"), "TXT Buddhist year");
    using (var zip = ZipFile.OpenRead(Path.Combine(dir, "a.xlsx")))
    {
        var sheet = new StreamReader(zip.GetEntry("xl/worksheets/sheet1.xml")!.Open()).ReadToEnd();
        Ok(sheet.Contains("<t xml:space=\"preserve\">2569-11-20</t>") && sheet.Contains("2569-11-20 14:30") && !sheet.Contains("<v>2569"),
            "xlsx keeps the Buddhist year as text, not a number", sheet);
    }

    var store = new ProgressLogStore(note);
    var added = store.Add("row1", new DateOnly(2026, 12, 11), "called", null, null, new DateTime(2026, 12, 11, 9, 0, 0));
    var monthFile = Path.Combine(dir, "logs", "row1", "2026-12.json");
    var monthJson = File.Exists(monthFile) ? File.ReadAllText(monthFile) : "";
    Ok(added != null && File.Exists(monthFile) && monthJson.Contains("2026-12-11") && !monthJson.Contains("2569"),
        "the monthly file name and its date field stay Christian Era", monthJson);
    var exportDoc = NoteDocument.CreateDefault();
    ProgressLog.Export(exportDoc, 0, [added!], Path.Combine(dir, "log.csv"));
    var logCsv = File.ReadAllText(Path.Combine(dir, "log.csv"), Encoding.UTF8);
    Ok(logCsv.Contains("2569-12-11") && !logCsv.Contains("2026-12-11"), "progress-log export uses the Buddhist year", logCsv);

    var day = new DateOnly(2026, 12, 11);
    Ok(ProgressLog.DateMatches(day, "2569") && ProgressLog.DateMatches(day, "2569-12") && ProgressLog.DateMatches(day, "11/12/2569"),
        "search matches 2569, 2569-12 and 11/12/2569");
    Ok(ProgressLog.DateMatches(day, "11 ธ.ค.") && ProgressLog.DateMatches(day, "11  ธ.ค.") && ProgressLog.DateMatches(day, "11 ธันวาคม 2569"),
        "search matches a Thai short date and a spaced variant");
    Ok(ProgressLog.DateMatches(day, "2026-12") && ProgressLog.DateMatches(day, "2026-12-11") && ProgressLog.DateMatches(day, "11 Dec"),
        "search still matches the Christian year-month and an English short date");
    Ok(!ProgressLog.DateMatches(day, "2400") && !ProgressLog.DateMatches(day, "11 พ.ย.") && !ProgressLog.DateMatches(day, ""),
        "a year or month that is not on the entry does not match");

    var settings = new AppSettings { Language = "th", Scale = 100, YearFormat = YearFormats.Be };
    settings.Save(note);
    var saved = File.ReadAllText(AppSettings.PathFor(note));
    var loaded = AppSettings.Load(note);
    Ok(saved.Contains("\"yearFormat\": \"be\"") && loaded.YearFormat == "be" && loaded.Language == "th",
        "settings.json keeps yearFormat", saved);
    File.WriteAllText(AppSettings.PathFor(note), "{ \"language\": \"en\", \"yearFormat\": \"sideways\" }");
    Ok(AppSettings.Load(note).YearFormat == YearFormats.Auto, "a bad yearFormat falls back to auto");
    File.WriteAllText(AppSettings.PathFor(note), "{ \"language\": \"th\", \"uiScale\": 100 }");
    Ok(AppSettings.Load(note).YearFormat == YearFormats.Auto && AppSettings.Load(note).Language == "th",
        "a settings file from before this field is auto");

    YearFormats.Set(YearFormats.Auto);
    Localizer.SetLanguage("en");
    Ok(Exporter.ExportDate("2026-11-20", dateOnly) == "2026-11-20", "putting the setting back to auto + English restores Christian export");

    DateBoxUi();
}
finally
{
    YearFormats.Set(prevYear);
    Localizer.SetLanguage(prevLang);
}

Console.WriteLine(fail == 0 ? "YearFormatTests: all passed" : $"YearFormatTests: {fail} failed");
return fail;

/// <summary>
/// Run queued UI work, including a job posted at background priority, then lay the window out.
/// Several passes: a date box that corrects itself only for one turn, then gets overwritten, fails the later pass.
/// </summary>
static void Drain(Window? window = null)
{
    for (var pass = 0; pass < 3; pass++)
    {
        for (var i = 0; i < 4; i++)
        {
            var pending = true;
            Dispatcher.UIThread.Post(() => pending = false, DispatcherPriority.Background);
            var guard = 0;
            while (pending && guard++ < 30)
                Dispatcher.UIThread.RunJobs();
            window?.UpdateLayout();
            if (window != null)
                AvaloniaHeadlessPlatform.ForceRenderTimerTick(1);
        }
    }
}

void DateBoxUi()
{
    // A Thai Windows PC: th-TH's calendar is Buddhist, and TableNote switches that calendar to Gregorian
    // (Program.Main → UseGregorianCalendar) so yyyy stays 2026. The box must still show 2569 in BE mode.
    var prevCulture = CultureInfo.CurrentCulture;
    var prevUi = CultureInfo.CurrentUICulture;
    var prevDefault = CultureInfo.DefaultThreadCurrentCulture;
    var prevDefaultUi = CultureInfo.DefaultThreadCurrentUICulture;
    try
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("th-TH");
        CultureInfo.CurrentUICulture = CultureInfo.CurrentCulture;
        DueDates.UseGregorianCalendar();
        Ok(CultureInfo.CurrentCulture.DateTimeFormat.Calendar is GregorianCalendar,
            "Thai Windows keeps a Gregorian calendar, so yyyy alone would draw 2026");

        PreparedPickersUseTheConverter();
        StandalonePicker();
        KeptDateDialogs();
        MainTable();
    }
    finally
    {
        CultureInfo.CurrentCulture = prevCulture;
        CultureInfo.CurrentUICulture = prevUi;
        CultureInfo.DefaultThreadCurrentCulture = prevDefault;
        CultureInfo.DefaultThreadCurrentUICulture = prevDefaultUi;
    }
}

void PreparedPickersUseTheConverter()
{
    var root = RepoRoot();
    var files = new[]
    {
        "MainWindow.axaml.cs", "ProgressDialog.cs", "DaysDialog.cs",
        "CalendarDayDialog.cs", "CalendarPlaceDialog.cs", "CalendarWindow.cs"
    };
    var bare = new List<string>();
    foreach (var rel in files)
    {
        var text = File.ReadAllText(Path.Combine(root, rel));
        foreach (Match m in Regex.Matches(text, @"new CalendarDatePicker"))
        {
            var start = Math.Max(0, m.Index - 60);
            if (!text.Substring(start, m.Index - start).Contains("YearDatePicker.Prepare", StringComparison.Ordinal))
                bare.Add(rel);
        }
    }
    Ok(bare.Count == 0, "every CalendarDatePicker is created through YearDatePicker", string.Join(", ", bare));
    Ok(File.ReadAllText(Path.Combine(root, "Core", "YearDatePicker.cs")).Contains("TextConverter", StringComparison.Ordinal),
        "the date box formats through CalendarDatePicker.TextConverter");
}

void StandalonePicker()
{
    YearFormats.Set(YearFormats.Be);
    Localizer.SetLanguage("th");
    // SelectedDate is set, then the dispatcher runs, and only then the window is shown.
    // That is the Windows order: the first refresh finds no text box, and the template writes the year afterwards.
    var picker = YearDatePicker.Prepare(new CalendarDatePicker { Width = 180, Name = "YearPicker" });
    picker.SelectedDate = new DateTime(2026, 12, 21);
    Drain();
    var host = new Window { Width = 360, Height = 160, Content = picker };
    host.Show();
    Drain(host);
    Ok(Shows(picker, "21/12/2569"), "after startup the picker text is the Buddhist year", Shown(picker));
    Ok(picker.SelectedDate == new DateTime(2026, 12, 21), "SelectedDate stays the Christian date");
    Drain(host);
    Ok(Shows(picker, "21/12/2569"), "a later dispatcher turn does not put 2026 back", Shown(picker));

    YearFormats.Set(YearFormats.Ce);
    Drain(host);
    Ok(Shows(picker, "21/12/2026"), "switching to Christian Era updates the picker text at once", Shown(picker));
    Ok(picker.SelectedDate == new DateTime(2026, 12, 21), "switching the year does not change the stored date");
    YearFormats.Set(YearFormats.Be);
    Drain(host);
    Ok(Shows(picker, "21/12/2569"), "switching back to Buddhist Era updates the picker text at once", Shown(picker));

    var box = BoxOf(picker)!;
    box.RaiseEvent(new FocusChangedEventArgs(InputElement.GotFocusEvent));
    box.Text = "15/12/2026";
    Ok(picker.SelectedDate == new DateTime(2026, 12, 21), "typing does not change the stored date until the box is left");
    box.RaiseEvent(new FocusChangedEventArgs(InputElement.LostFocusEvent));
    Drain(host);
    Ok(picker.SelectedDate == new DateTime(2026, 12, 15) && Shows(picker, "15/12/2569"),
        "typing a Christian year in BE mode stores the Christian date and shows the Buddhist year", Shown(picker));

    box = BoxOf(picker)!;
    box.RaiseEvent(new FocusChangedEventArgs(InputElement.GotFocusEvent));
    box.Text = "18/12/2569";
    box.RaiseEvent(new FocusChangedEventArgs(InputElement.LostFocusEvent));
    Drain(host);
    Ok(picker.SelectedDate == new DateTime(2026, 12, 18) && Shows(picker, "18/12/2569"),
        "typing a Buddhist year stores the Christian date", Shown(picker) + " selected " + picker.SelectedDate?.ToString("yyyy-MM-dd"));

    // Enter uses the picker's own parser (TextConverter), the same path as opening the calendar.
    box = BoxOf(picker)!;
    box.Focus();
    Drain(host);
    picker.Text = "11/12/2026";
    Drain(host);
    Ok(picker.SelectedDate == new DateTime(2026, 12, 11) && Shows(picker, "11/12/2569"),
        "the picker's own parser accepts a Christian year and shows the Buddhist year", Shown(picker));
    picker.Text = "09/12/2569";
    Drain(host);
    Ok(picker.SelectedDate == new DateTime(2026, 12, 9) && Shows(picker, "09/12/2569"),
        "the picker's own parser accepts a Buddhist year", Shown(picker) + " selected " + picker.SelectedDate?.ToString("yyyy-MM-dd"));

    picker.IsDropDownOpen = true;
    Drain(host);
    var calendar = CalendarOf(picker);
    Ok(picker.IsDropDownOpen && calendar != null, "the calendar popup opened",
        "open=" + picker.IsDropDownOpen + " calendar=" + (calendar == null ? "no" : "yes"));
    if (calendar != null)
    {
        calendar.Measure(new Size(320, 280));
        calendar.Arrange(new Rect(0, 0, 320, 280));
        var days = calendar.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.CalendarDayButton>().Select(b => b.Content?.ToString()).ToList();
        Ok(days.Contains("18"), "the open calendar has a day to pick", string.Join(",", days.Take(12)));
        calendar.SelectedDate = new DateTime(2026, 12, 18);
        Drain(host);
        Ok(picker.SelectedDate == new DateTime(2026, 12, 18) && Shows(picker, "18/12/2569"),
            "picking a day from the calendar stores the Christian date and shows the Buddhist year", Shown(picker));
    }
    picker.IsDropDownOpen = false;
    host.Close();
}

void KeptDateDialogs()
{
    YearFormats.Set(YearFormats.Be);
    Localizer.SetLanguage("th");
    var start = new DateTime(2026, 12, 15);
    var info = DaysInfoOf(start);
    var days = new DaysDialog("แถว", new DaysDialog.Model
    {
        Info = () => info,
        SetStart = d => { info = DaysInfoOf(d.Date); return true; },
        AddNote = _ => false,
        EditNote = (_, _) => false,
        RemoveNote = _ => false
    });
    Drain();
    days.Show();
    Drain(days);
    var startPicker = days.GetVisualDescendants().OfType<CalendarDatePicker>().First();
    Ok(Shows(startPicker, "15/12/2569"), "the days-counter date box shows the Buddhist year", Shown(startPicker));
    YearFormats.Set(YearFormats.Ce);
    Drain(days);
    startPicker = days.GetVisualDescendants().OfType<CalendarDatePicker>().First();
    Ok(Shows(startPicker, "15/12/2026"), "the days-counter date box follows a switch to Christian Era", Shown(startPicker));
    Ok(startPicker.SelectedDate == start, "the days-counter value stays the Christian date");
    days.Close();

    YearFormats.Set(YearFormats.Be);
    var noteDir = Directory.CreateTempSubdirectory("tn-year-ui").FullName;
    var note = Path.Combine(noteDir, "note.json");
    var store = new ProgressLogStore(note);
    var doc = NoteDocument.CreateDefault();
    var rowId = doc.RowIdAt(0);
    store.Add(rowId, new DateOnly(2026, 12, 21), "ส่งของ", null, null, new DateTime(2026, 12, 21, 9, 0, 0));
    var progress = new ProgressDialog("แถว", new ProgressDialog.Model
    {
        RowId = rowId,
        Row = () => 0,
        Doc = doc,
        Store = store,
        WeekStart = () => 0,
        Changed = () => { }
    });
    progress.Show();
    Drain(progress);
    progress.GetVisualDescendants().OfType<Button>().First(b => b.Name == "ProgressEdit")
        .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    Drain(progress);
    var editPicker = progress.GetVisualDescendants().OfType<CalendarDatePicker>().First();
    Ok(Shows(editPicker, "21/12/2569"), "the progress-log date box shows the Buddhist year", Shown(editPicker));
    YearFormats.Set(YearFormats.Ce);
    Drain(progress);
    editPicker = progress.GetVisualDescendants().OfType<CalendarDatePicker>().First();
    Ok(Shows(editPicker, "21/12/2026"), "the progress-log date box follows a switch to Christian Era", Shown(editPicker));
    progress.Close();

    YearFormats.Set(YearFormats.Be);
    var place = new CalendarPlaceDialog(CalModel(unplaced: [new UnplacedRow("r", 0, "แถว", "", false, null, false, null)]), new DateTime(2026, 12, 21));
    Drain();
    place.Show();
    Drain(place);
    var placePicker = place.GetVisualDescendants().OfType<CalendarDatePicker>().First(p => p.Name == "PlaceDate");
    Ok(Shows(placePicker, "21/12/2569"), "the calendar place-date box shows the Buddhist year", Shown(placePicker));
    YearFormats.Set(YearFormats.Ce);
    Drain(place);
    placePicker = place.GetVisualDescendants().OfType<CalendarDatePicker>().First(p => p.Name == "PlaceDate");
    Ok(Shows(placePicker, "21/12/2026") && placePicker.SelectedDate == new DateTime(2026, 12, 21),
        "the place-date box follows the year and keeps the Christian date", Shown(placePicker));
    place.Close();

    YearFormats.Set(YearFormats.Be);
    DateTime? moved = null;
    var day = new DateTime(2026, 12, 21);
    var row = new TableNote.CalendarItem { RowId = "row1", Row = 0, Due = day, Title = "ส่งของ" };
    var dayDialog = new CalendarDayDialog(CalModel(items: [row], move: (_, date) => { moved = date; return true; }), day, "row1");
    dayDialog.Show();
    Drain(dayDialog);
    var moveTo = dayDialog.GetVisualDescendants().OfType<CalendarDatePicker>().First(p => p.Name == "DayMoveTo");
    Ok(moveTo.TextConverter != null, "Move to uses the year converter");
    var moveBox = BoxOf(moveTo);
    Ok(moveBox != null, "Move to has a text box");
    if (moveBox != null)
    {
        moveBox.Text = "18/12/2569";
        moveBox.RaiseEvent(new FocusChangedEventArgs(InputElement.LostFocusEvent));
        Drain(dayDialog);
        Ok(moved == new DateTime(2026, 12, 18), "Move to stores the Christian date from a Buddhist year", moved?.ToString("yyyy-MM-dd") ?? "null");
    }
    dayDialog.Close();

    var jumped = new CalendarWindow(CalModel(), new DateTime(2026, 12, 1));
    jumped.Show();
    Drain(jumped);
    var jump = jumped.GetVisualDescendants().OfType<CalendarDatePicker>().First(p => p.Name == "CalendarJump");
    Ok(jump.TextConverter != null, "the calendar jump box uses the year converter");
    var jumpBox = BoxOf(jump);
    if (jumpBox != null)
    {
        jumpBox.Text = "15/12/2569";
        jumpBox.RaiseEvent(new FocusChangedEventArgs(InputElement.LostFocusEvent));
        Drain(jumped);
        Ok(jumped.Selected == new DateTime(2026, 12, 15), "jumping with a Buddhist year lands on the Christian day", jumped.Selected.ToString("yyyy-MM-dd"));
        var title = jumped.GetVisualDescendants().OfType<TextBlock>().First(t => t.Name == "CalendarTitle").Text ?? "";
        Ok(title.Contains("2569", StringComparison.Ordinal), "the calendar title stays on the Buddhist year", title);
    }
    jumped.Close();
}

void MainTable()
{
    YearFormats.Set(YearFormats.Be);
    Localizer.SetLanguage("th");
    var dir = Directory.CreateTempSubdirectory("tn-year-table").FullName;
    var note = Path.Combine(dir, "note.json");
    Environment.SetEnvironmentVariable("TABLENOTE_DATA", note);
    File.WriteAllText(Path.Combine(dir, "settings.json"), "{ \"language\": \"th\", \"uiScale\": 100, \"yearFormat\": \"be\" }");
    var doc = NoteDocument.CreateDefault();
    var due = doc.DueColumnIndex();
    doc.SetCellRaw(0, 0, "ส่งของ");
    doc.SetCellRaw(1, 0, "นัด");
    doc.SetCellRaw(0, due, "2026-12-21");
    doc.SetCellRaw(1, due, "2026-12-15");
    NoteStore.Save(note, doc);

    var window = new MainWindow { Width = 1100, Height = 720 };
    ToolTip.SetServiceEnabled(window, false);
    Drain();
    window.Show();
    Drain(window);
    Ok(ShowsDue(window, new DateTime(2026, 12, 21), "21/12/2569"), "the table's first due box shows 21/12/2569 when the window opens in BE mode", DueText(window, new DateTime(2026, 12, 21)));
    Ok(ShowsDue(window, new DateTime(2026, 12, 15), "15/12/2569"), "the table's second due box shows 15/12/2569 when the window opens in BE mode", DueText(window, new DateTime(2026, 12, 15)));
    Drain(window);
    Ok(ShowsDue(window, new DateTime(2026, 12, 21), "21/12/2569"), "the due box still shows 2569 after another layout pass", DueText(window, new DateTime(2026, 12, 21)));
    var onDisk = File.ReadAllText(note);
    Ok(onDisk.Contains("2026-12-21", StringComparison.Ordinal) && onDisk.Contains("2026-12-15", StringComparison.Ordinal) && !onDisk.Contains("2569", StringComparison.Ordinal),
        "opening the table in BE mode does not write a Buddhist year into note.json", onDisk);

    var menu = window.FindControl<Menu>("MainMenu") ?? throw new Exception("menu bar missing");
    var view = HeaderItem(menu, "มุมมอง");
    view.Open();
    Drain(window);
    var year = HeaderItem(view, "รูปแบบปี");
    year.Open();
    Drain(window);
    Ok(HintFits(year, out var hintDetail), "the Thai year-format note is fully visible", hintDetail);
    HeaderItem(year, "คริสต์ศักราช (ค.ศ.)").RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
    view.Close();
    Drain(window);
    Ok(ShowsDue(window, new DateTime(2026, 12, 21), "21/12/2026"), "View → Year format → Christian Era updates the due box at once", DueText(window, new DateTime(2026, 12, 21)));
    Ok(ShowsDue(window, new DateTime(2026, 12, 15), "15/12/2026"), "every visible due box updates", DueText(window, new DateTime(2026, 12, 15)));
    Ok(YearFormats.Current == YearFormats.Ce, "the menu selected Christian Era");

    view.Open();
    Drain(window);
    year = HeaderItem(view, "รูปแบบปี");
    year.Open();
    Drain(window);
    HeaderItem(year, "พุทธศักราช (พ.ศ.)").RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
    view.Close();
    Drain(window);
    Ok(ShowsDue(window, new DateTime(2026, 12, 21), "21/12/2569") && ShowsDue(window, new DateTime(2026, 12, 15), "15/12/2569"),
        "switching back to Buddhist Era updates every due box", DueText(window, new DateTime(2026, 12, 21)) + " | " + DueText(window, new DateTime(2026, 12, 15)));

    var first = Picker(window, new DateTime(2026, 12, 21))!;
    var typed = BoxOf(first)!;
    typed.RaiseEvent(new FocusChangedEventArgs(InputElement.GotFocusEvent));
    typed.Text = "01/01/2569";
    typed.RaiseEvent(new FocusChangedEventArgs(InputElement.LostFocusEvent));
    Drain(window);
    Ok(ShowsDue(window, new DateTime(2026, 1, 1), "01/01/2569"), "typing 01/01/2569 in the due box shows the Buddhist year", DueText(window, new DateTime(2026, 1, 1)));
    Flush(window);
    var saved = File.ReadAllText(note);
    Ok(saved.Contains("2026-01-01", StringComparison.Ordinal) && !saved.Contains("2569", StringComparison.Ordinal),
        "the typed Buddhist year is stored as the Christian date", saved);
    Ok(ShowsDue(window, new DateTime(2026, 12, 15), "15/12/2569"), "the other due box is unchanged", DueText(window, new DateTime(2026, 12, 15)));

    var again = Picker(window, new DateTime(2026, 1, 1))!;
    var againBox = BoxOf(again)!;
    againBox.RaiseEvent(new FocusChangedEventArgs(InputElement.GotFocusEvent));
    againBox.Text = "02/02/2026";
    againBox.RaiseEvent(new FocusChangedEventArgs(InputElement.LostFocusEvent));
    Drain(window);
    Ok(ShowsDue(window, new DateTime(2026, 2, 2), "02/02/2569"), "typing a Christian year into the due box shows the Buddhist year", DueText(window, new DateTime(2026, 2, 2)));
    Flush(window);
    saved = File.ReadAllText(note);
    Ok(saved.Contains("2026-02-02", StringComparison.Ordinal) && !saved.Contains("2569", StringComparison.Ordinal),
        "the typed Christian year stays Christian in note.json", saved);

    Localizer.SetLanguage("en");
    Drain(window);
    Ok(ShowsDue(window, new DateTime(2026, 2, 2), "02/02/2569"), "Buddhist Era stays on the due box when the language switches to English", DueText(window, new DateTime(2026, 2, 2)));
    menu = window.FindControl<Menu>("MainMenu")!;
    view = HeaderItem(menu, "View");
    view.Open();
    Drain(window);
    year = HeaderItem(view, "Year format");
    year.Open();
    Drain(window);
    Ok(HintFits(year, out hintDetail), "the English year-format note is fully visible", hintDetail);
    view.Close();
    window.Close();
}

static bool Shows(CalendarDatePicker picker, string text)
{
    var box = BoxOf(picker);
    return picker.Text == text && box?.Text == text && picker.SelectedDate is { Year: < 2400 };
}

static string Shown(CalendarDatePicker picker)
{
    var box = BoxOf(picker);
    return (picker.Text ?? "(null)") + " / box " + (box?.Text ?? "(no box)") + " / " + (picker.SelectedDate?.ToString("yyyy-MM-dd") ?? "null");
}

static TextBox? BoxOf(CalendarDatePicker picker) =>
    picker.GetVisualDescendants().OfType<TextBox>().FirstOrDefault();

static Avalonia.Controls.Calendar? CalendarOf(CalendarDatePicker picker)
{
    picker.ApplyTemplate();
    var field = typeof(CalendarDatePicker).GetField("_calendar", BindingFlags.Instance | BindingFlags.NonPublic);
    if (field?.GetValue(picker) is Avalonia.Controls.Calendar fromField)
        return fromField;
    var direct = picker.GetVisualDescendants().OfType<Avalonia.Controls.Calendar>().FirstOrDefault();
    if (direct != null) return direct;
    var popup = picker.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.Popup>().FirstOrDefault();
    return popup?.Child?.GetVisualDescendants().OfType<Avalonia.Controls.Calendar>().FirstOrDefault();
}

static CalendarDatePicker? Picker(Window window, DateTime date) =>
    window.GetVisualDescendants().OfType<CalendarDatePicker>().FirstOrDefault(p => p.SelectedDate == date);

static bool ShowsDue(Window window, DateTime date, string text)
{
    var picker = Picker(window, date);
    return picker != null && Shows(picker, text);
}

static string DueText(Window window, DateTime date)
{
    var picker = Picker(window, date);
    return picker == null ? "(no picker for " + date.ToString("yyyy-MM-dd") + ")" : Shown(picker);
}

static MenuItem HeaderItem(ItemsControl menu, string header) =>
    menu.Items.OfType<MenuItem>().First(i => i.Header?.ToString() == header);

/// <summary>
/// The submenu is capped at 456. Measure the note inside that cap and require every character on screen,
/// with no ellipsis collapse and no overflow.
/// </summary>
static bool HintFits(MenuItem yearMenu, out string detail)
{
    var block = yearMenu.GetVisualDescendants().OfType<TextBlock>().FirstOrDefault(t => t.Name == "YearFormatHint")
        ?? yearMenu.Items.OfType<MenuItem>().Select(i => i.Header).OfType<TextBlock>().FirstOrDefault(t => t.Name == "YearFormatHint");
    if (block == null)
    {
        detail = "hint text block missing";
        return false;
    }
    if (block.Text != Localizer.T("year.hint") || (block.Text ?? "").Contains('…'))
    {
        detail = block.Text ?? "";
        return false;
    }
    block.Measure(new Size(456, 2000));
    var lines = block.TextLayout.TextLines;
    var covered = lines.Sum(l => l.Length);
    var collapsed = lines.Any(l => l.HasCollapsed);
    var overflow = lines.Any(l => l.HasOverflowed);
    detail = $"text={block.Text} lines={lines.Count} covered={covered}/{block.Text?.Length} collapsed={collapsed} overflow={overflow} size={block.DesiredSize.Width:0}x{block.DesiredSize.Height:0} trim={block.TextTrimming} wrap={block.TextWrapping}";
    return block.TextWrapping == TextWrapping.Wrap
        && block.TextTrimming == TextTrimming.None
        && block.MaxWidth <= 320
        && !collapsed && !overflow
        && covered >= (block.Text?.Length ?? 0)
        && block.DesiredSize.Width <= 456
        && block.DesiredSize.Height > 0;
}

static DaysInfo DaysInfoOf(DateTime start) => new()
{
    Count = new DaysCount(DaysState.Counting, 10, start, null),
    Raw = DueDates.FormatDate(start),
    Headline = "10",
    Range = "range",
    LastUpdateLine = "updated",
    Timeline = []
};

static CalendarModel CalModel(List<TableNote.CalendarItem>? items = null, List<UnplacedRow>? unplaced = null, Func<string, DateTime, bool>? move = null)
{
    items ??= [];
    unplaced ??= [];
    return new CalendarModel
    {
        Items = (a, b, _) => items.Where(i => i.Date >= a.Date && i.Date < b.Date).ToList(),
        CanShow = () => true,
        Columns = () => [],
        Cell = (_, _) => "",
        Show = (_, _) => "",
        SetCell = (_, _, _, _) => true,
        TypeCell = (_, _, _) => true,
        AddRow = _ => null,
        SetTime = (_, _) => true,
        Move = (id, date) => move?.Invoke(id, date) ?? true,
        ClearDate = _ => true,
        SetStatus = (_, _) => true,
        SetRepeat = (_, _) => true,
        EditReminders = (_, _) => Task.CompletedTask,
        Delete = (_, _) => Task.FromResult(true),
        GoToRow = _ => { },
        Undo = () => null,
        Redo = () => null,
        Unplaced = () => unplaced,
        UnplacedCount = () => unplaced.Count,
        Place = _ => 0,
        AddDueColumn = () => false,
        Prefs = () => new CalendarPrefs(CalendarWallpaper.Off, 0, false),
        SetPrefs = _ => { }
    };
}

static void Flush(MainWindow window) =>
    typeof(MainWindow).GetMethod("FlushSave", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(window, null);

static string RepoRoot()
{
    var d = new DirectoryInfo(AppContext.BaseDirectory);
    while (d != null && !File.Exists(Path.Combine(d.FullName, "TableNote.csproj"))) d = d.Parent;
    return d?.FullName ?? throw new Exception("TableNote.csproj not found");
}
