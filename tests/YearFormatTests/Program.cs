using System.IO.Compression;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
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

    YearFormats.Set(YearFormats.Be);
    var picker = YearDatePicker.Prepare(new CalendarDatePicker { Width = 180, Name = "YearPicker" });
    picker.SelectedDate = new DateTime(2026, 12, 11);
    var window = new Window { Width = 320, Height = 120, Content = picker };
    window.Show();
    Pump(window);
    var box = picker.GetVisualDescendants().OfType<TextBox>().FirstOrDefault();
    Ok(box != null && box.Text == "11/12/2569", "the date picker shows the Buddhist year while the value stays Christian Era",
        (box?.Text ?? "(no box)") + " selected " + (picker.SelectedDate?.ToString("yyyy-MM-dd") ?? "null"));
    Ok(picker.SelectedDate == new DateTime(2026, 12, 11), "picker SelectedDate is the Christian date");
    YearFormats.Set(YearFormats.Ce);
    Pump(window);
    Ok(box != null && box.Text == "11/12/2026", "switching to Christian Era updates the picker text", box?.Text ?? "");
    window.Close();
}
finally
{
    YearFormats.Set(prevYear);
    Localizer.SetLanguage(prevLang);
}

Console.WriteLine(fail == 0 ? "YearFormatTests: all passed" : $"YearFormatTests: {fail} failed");
return fail;

static void Pump(Window window)
{
    for (var i = 0; i < 8; i++)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick(2);
    }
}
