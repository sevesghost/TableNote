using System.Globalization;
using System.Text.Json.Nodes;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TableNote;

// 2.9.0 progress log: monthly files beside note.json, and the pop-up.
var fail = 0;
void Ok(bool cond, string name, string detail = "")
{
    Console.WriteLine((cond ? "PASS " : "FAIL ") + name + (cond || detail.Length == 0 ? "" : " — " + detail));
    if (!cond) fail++;
}

var logDir = Directory.CreateTempSubdirectory("tn-plog-log").FullName;
AppLog.PathOverride = Path.Combine(logDir, "tablenote.log");
Avalonia.AppBuilder.Configure<App>()
    .UseSkia()
    .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
    .With(AppFonts.ManagerOptions)
    .SetupWithoutStarting();
Localizer.SetLanguage("en");

var dir = Directory.CreateTempSubdirectory("tn-plog").FullName;
var note = Path.Combine(dir, "note.json");
var store = new ProgressLogStore(note);
var now = new DateTime(2026, 12, 11, 9, 30, 0);
var today = DateOnly.FromDateTime(now);

Ok(store.Root == Path.Combine(dir, "logs"), "logs/ sits next to note.json", store.Root);
Ok(!ProgressLog.IsSafeRowId("..") && !ProgressLog.IsSafeRowId("a/b") && !ProgressLog.IsSafeRowId("a\\b") && ProgressLog.IsSafeRowId("abc123"),
    "a row id cannot escape the logs folder");
Ok(store.Add("..", today, "nope", null, null, now) == null && store.Add("a/b", today, "nope", null, null, now) == null && !Directory.Exists(Path.Combine(dir, "logs")),
    "a bad row id writes nothing");

var row = "row0001";
var dec = store.Add(row, new DateOnly(2026, 12, 10), "  called the client  ", null, null, now) ?? throw new InvalidOperationException("add");
var nov = store.Add(row, new DateOnly(2026, 11, 2), "sent the draft", ProgressStatuses.Waiting, "waiting on them", now.AddMinutes(1)) ?? throw new InvalidOperationException("add");
Ok(dec.Text == "called the client" && nov.Status == ProgressStatuses.Waiting, "two entries are stored");
Ok(File.Exists(Path.Combine(store.Root, row, "2026-12.json")) && File.Exists(Path.Combine(store.Root, row, "2026-11.json")),
    "an entry is filed by its date, one JSON file per month");
Ok(!File.Exists(Path.Combine(store.Root, row, "2026-12.json")).Equals(false) && store.Month(row, 2026, 12).Count == 1
    && store.Month(row, 2026, 12)[0].Text == "called the client" && store.Month(row, 2026, 12)[0].Status == ProgressStatuses.Continue,
    "blank edges are trimmed and a missing status is Continue");

var moved = new DateOnly(2026, 11, 20);
Ok(store.Update(row, dec.Id, moved, "called the client", ProgressStatuses.Blocked, ""), "changing the date is allowed");
Ok(!store.Month(row, 2026, 12).Any(e => e.Id == dec.Id) && store.Month(row, 2026, 11).Any(e => e.Id == dec.Id && e.Status == ProgressStatuses.Blocked),
    "moving the date moves the entry into that month's file");
Ok(store.Update(row, dec.Id, new DateOnly(2026, 12, 10), "called the client", ProgressStatuses.Continue, "back"), "moving it back");

Localizer.SetLanguage("en");
Ok(store.Summary(row, now) == "📝 2 · latest 10 Dec", "English summary", store.Summary(row, now));
Localizer.SetLanguage("th");
Ok(store.Summary(row, now) == "📝 2 · ล่าสุด 10 ธ.ค.", "Thai summary", store.Summary(row, now));
Ok(ProgressLog.MonthTitle(2026, 12) == "ธ.ค. 2569", "Thai month heading uses the Buddhist year", ProgressLog.MonthTitle(2026, 12));
Localizer.SetLanguage("en");
Ok(ProgressLog.MonthTitle(2026, 12) == "Dec 2026", "English month heading", ProgressLog.MonthTitle(2026, 12));
Ok(ProgressLog.ShortDay(new DateOnly(2025, 12, 10), now) == "10 Dec 2025", "another year keeps the year", ProgressLog.ShortDay(new DateOnly(2025, 12, 10), now));
Ok(ProgressLog.IsPastMonth(2026, 11, now) && !ProgressLog.IsPastMonth(2026, 12, now) && !ProgressLog.IsPastMonth(2027, 1, now),
    "only months before the current one are past");

var doc = NoteDocument.CreateDefault();
doc.AddColumn();
var daysCol = doc.Columns.Count - 1;
ColumnSettingsOps.Apply(doc, daysCol, "Days", ColumnTypes.Days, null, null);
doc.SetCellRaw(0, daysCol, "2026-12-01");
Ok(ProgressLog.DayText(doc, 0, new DateOnly(2026, 12, 11)) == "10", "day count is days since the days-counter start", ProgressLog.DayText(doc, 0, new DateOnly(2026, 12, 11)));
Ok(ProgressLog.DayText(doc, 0, new DateOnly(2026, 11, 2)) == "-29", "a date before the start is negative");
doc.SetCellRaw(0, daysCol, "not a date");
Ok(ProgressLog.DayText(doc, 0, new DateOnly(2026, 12, 11)) == "", "an unreadable start date leaves the day blank");
var plain = NoteDocument.CreateDefault();
Ok(ProgressLog.DayText(plain, 0, today) == "", "no days column leaves the day blank");

var found = store.Search(row, "draft");
Ok(found.Count == 1 && found[0].Id == nov.Id, "search looks through every month", found.Count.ToString());
Ok(store.Search(row, "Waiting").Count == 1, "search matches the status label");
Ok(store.Search(row, "zzz").Count == 0, "a miss is empty");

var months = store.Months(row);
Ok(months.Count == 2 && months[0].Year == 2026 && months[0].Month == 12 && months[0].Count == 1 && months[1].Month == 11,
    "the month list hides empty months and is newest first", string.Join(",", months.Select(m => m.Year + "-" + m.Month + ":" + m.Count)));

// Same day: newest added first. Week header on the first day of each week (Sunday start).
var later = store.Add(row, new DateOnly(2026, 12, 10), "afternoon", ProgressStatuses.Done, "", now.AddHours(5))!;
var groups = ProgressLog.Group(store.Month(row, 2026, 12), weekStart: 0);
Ok(groups.Count == 1 && groups[0].Date == new DateOnly(2026, 12, 10) && groups[0].WeekHeader
    && groups[0].Entries[0].Id == later.Id && groups[0].Entries[1].Text == "called the client",
    "one day header, newest entry first");
var sun = new DateOnly(2026, 12, 6); // Sunday
var mon = new DateOnly(2026, 12, 7);
var weekEntries = new[]
{
    new ProgressEntry { Id = "a", Date = mon, Text = "mon", Added = now },
    new ProgressEntry { Id = "b", Date = sun, Text = "sun", Added = now }
};
var bySunday = ProgressLog.Group(weekEntries, 0);
var byMonday = ProgressLog.Group(weekEntries, 1);
Ok(bySunday.Count == 2 && bySunday[0].Date == mon && bySunday[0].WeekHeader && bySunday[1].Date == sun && !bySunday[1].WeekHeader,
    "Sunday week start keeps Sun and Mon in one week, header on the newest day");
Ok(byMonday.Count == 2 && byMonday[0].WeekHeader && byMonday[1].WeekHeader, "Monday week start splits Sunday off");

// Unknown fields round-trip. A bad entry is skipped. A broken file is set aside.
var decPath = Path.Combine(store.Root, row, "2026-12.json");
var node = JsonNode.Parse(File.ReadAllText(decPath))!.AsObject();
node["kept"] = "yes";
var first = node["entries"]![0]!.AsObject();
first["colour"] = "blue";
node["entries"]!.AsArray().Add(new JsonObject { ["date"] = "nope", ["text"] = "drop me" });
node["entries"]!.AsArray().Add(new JsonObject { ["text"] = 5, ["date"] = "2026-12-03" });
File.WriteAllText(decPath, node.ToJsonString());
var fresh = new ProgressLogStore(note);
var loaded = fresh.Month(row, 2026, 12);
Ok(loaded.Count == 2 && loaded.All(e => e.Text != "drop me"), "a bad entry is skipped and the rest is kept", loaded.Count.ToString());
Ok(fresh.Update(row, later.Id, new DateOnly(2026, 12, 10), "afternoon", ProgressStatuses.Done, "note"), "the good entry can still be edited");
var again = JsonNode.Parse(File.ReadAllText(decPath))!.AsObject();
Ok(again["kept"]?.GetValue<string>() == "yes" && again["entries"]!.AsArray().Any(e => e?["colour"]?.GetValue<string>() == "blue"),
    "unknown fields are written back", again.ToJsonString());

var broken = Path.Combine(store.Root, row, "2026-10.json");
File.WriteAllText(broken, "{ this is not json");
var afterBad = fresh.Month(row, 2026, 10);
Ok(afterBad.Count == 0 && !File.Exists(broken) && Directory.GetFiles(Path.Combine(store.Root, row), "2026-10.json.bad-*").Length == 1,
    "a corrupt month file is set aside and the month opens empty");
Ok(fresh.Month(row, 2026, 11).Count == 1 && fresh.Month(row, 2026, 11)[0].Text == "sent the draft", "another month is untouched");
Ok(fresh.Add(row, new DateOnly(2026, 10, 4), "after the break", null, null, now) != null
    && File.Exists(Path.Combine(store.Root, row, "2026-10.json")),
    "the month can be written again after a corrupt file");

// An entry dated in another month is moved into that month's file on read.
var strayPath = Path.Combine(store.Root, row, "2026-09.json");
File.WriteAllText(strayPath, """
{"version":1,"entries":[{"id":"stray1","date":"2026-08-15","text":"belongs in August","status":"continue","added":"2026-08-15T08:00:00"}]}
""");
fresh.Month(row, 2026, 9); // reading the file moves the entry into August
var adopted = fresh.Month(row, 2026, 8);
var sepLeft = File.Exists(strayPath) ? File.ReadAllText(strayPath) : "";
Ok(adopted.Any(e => e.Id == "stray1") && !sepLeft.Contains("stray1"),
    "an entry is moved into the file of its date");

var longText = new string('ก', TableLimits.MaxCellChars + 40);
var clipped = fresh.Add(row, new DateOnly(2026, 12, 1), longText, null, null, now)!;
Ok(clipped.Text.Length == TableLimits.MaxCellChars, "text is clipped to the cell limit", clipped.Text.Length.ToString());
// Fill January to the cap, then one more is refused and the file is unchanged.
var jan = new ProgressLogStore(note);
for (var i = jan.Month(row, 2026, 1).Count; i < ProgressLog.MaxPerMonth; i++)
    jan.Add(row, new DateOnly(2026, 1, 1 + (i % 27)), "n" + i, null, null, now.AddMinutes(i));
Ok(jan.Month(row, 2026, 1).Count == ProgressLog.MaxPerMonth, "a month holds the cap", jan.Month(row, 2026, 1).Count.ToString());
Ok(jan.Add(row, new DateOnly(2026, 1, 2), "one too many", null, null, now) == null, "the next entry is refused");

// Deleting a row does not delete the files.
var before = Directory.GetFiles(Path.Combine(store.Root, row), "*.json").Length;
jan.OnRowDeleted(row);
Ok(Directory.GetFiles(Path.Combine(store.Root, row), "*.json").Length == before, "OnRowDeleted keeps every monthly file", before.ToString());
var keptLog = File.ReadAllText(AppLog.PathOverride!);
Ok(keptLog.Contains("progress logs kept for " + row), "the keep is logged");

// Removing the last entry of one month deletes that file only.
var only = jan.Month(row, 2026, 10).Single(e => e.Text == "after the break");
Ok(jan.Remove(row, only.Id) && !File.Exists(Path.Combine(store.Root, row, "2026-10.json")) && File.Exists(Path.Combine(store.Root, row, "2026-11.json")),
    "removing the last entry of a month removes that file and leaves the others");

// Export reuses the table exporter.
var exportDoc = NoteDocument.CreateDefault();
exportDoc.AddColumn();
ColumnSettingsOps.Apply(exportDoc, exportDoc.Columns.Count - 1, "Days", ColumnTypes.Days, null, null);
exportDoc.SetCellRaw(0, exportDoc.Columns.Count - 1, "2026-12-01");
var exportEntries = jan.Month(row, 2026, 12);
var csv = Path.Combine(dir, "month.csv");
var xlsx = Path.Combine(dir, "month.xlsx");
ProgressLog.Export(exportDoc, 0, exportEntries, csv);
ProgressLog.Export(exportDoc, 0, exportEntries, xlsx);
var csvText = File.ReadAllText(csv);
Ok(csvText.Contains("What was done") && csvText.Contains("called the client") && csvText.Contains("2026-12-10"),
    "CSV export has the columns and the entries", csvText.Split('\n')[0]);
Ok(File.ReadAllBytes(xlsx).Length > 4 && File.ReadAllBytes(xlsx)[0] == (byte)'P' && File.ReadAllBytes(xlsx)[1] == (byte)'K',
    "xlsx export is a workbook");

// note.json only gains the column type. Entries stay out of it.
var table = NoteDocument.CreateDefault();
table.AddColumn();
var pcol = table.Columns.Count - 1;
ColumnSettingsOps.Apply(table, pcol, "Progress", ColumnTypes.Progress, 180, null);
NoteStore.Save(note, table);
var saved = File.ReadAllText(note);
Ok(saved.Contains("\"progress\"") && !saved.Contains("\"entries\""), "note.json stores the column type and not the log");
var reloaded = NoteStore.Load(note);
Ok(ProgressLog.IsColumn(reloaded.Document, pcol), "the column type survives save and load");

// Pop-up: today's month, Enter adds an entry, a past month asks for Edit.
Localizer.SetLanguage("en");
var uiDir = Directory.CreateTempSubdirectory("tn-plog-ui").FullName;
var uiNote = Path.Combine(uiDir, "note.json");
var ui = new ProgressLogStore(uiNote);
var uiDoc = NoteDocument.CreateDefault();
uiDoc.EnsureRowIds();
var uiRow = uiDoc.RowIdAt(0);
uiDoc.AddColumn();
ColumnSettingsOps.Apply(uiDoc, uiDoc.Columns.Count - 1, "Days", ColumnTypes.Days, null, null);
var start = DateOnly.FromDateTime(DateTime.Today.AddDays(-10));
uiDoc.SetCellRaw(0, uiDoc.Columns.Count - 1, start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
ui.Add(uiRow, DateOnly.FromDateTime(DateTime.Today), "wrote the summary", ProgressStatuses.Continue, "", DateTime.Now);
var dialog = new ProgressDialog("The task", new ProgressDialog.Model
{
    RowId = uiRow,
    Row = () => 0,
    Doc = uiDoc,
    Store = ui,
    WeekStart = () => 0,
    Changed = () => { }
}, 1, 800);
dialog.Show();
Pump(dialog);
var title = dialog.GetVisualDescendants().OfType<TextBlock>().First(t => t.Name == "ProgressMonth").Text ?? "";
Ok(title == ProgressLog.MonthTitle(DateTime.Today.Year, DateTime.Today.Month), "the pop-up opens on this month", title);
Ok(dialog.GetVisualDescendants().OfType<TextBlock>().Any(t => t.Text == "wrote the summary"), "the entry is listed");
Ok(dialog.GetVisualDescendants().OfType<TextBlock>().Count(t => (t.Text ?? "").Contains("wrote the summary")) == 1, "the date is not repeated on the entry");
var quick = dialog.GetVisualDescendants().OfType<TextBox>().First(t => t.Name == "ProgressQuick");
quick.Focus();
Pump(dialog);
quick.Text = "shipped the draft";
dialog.KeyPress(Key.Return, RawInputModifiers.None, PhysicalKey.None, "");
Pump(dialog, 40);
Ok(ui.Month(uiRow, DateTime.Today.Year, DateTime.Today.Month).Any(e => e.Text == "shipped the draft") && (quick.Text ?? "") == "",
    "Enter adds today's entry and clears the box");
var prev = dialog.GetVisualDescendants().OfType<Button>().First(b => b.Name == "ProgressPrev");
prev.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
Pump(dialog);
var unlock = dialog.GetVisualDescendants().OfType<Button>().First(b => b.Name == "ProgressUnlock");
Ok(unlock.IsVisible, "a past month shows Edit before it can be changed");
dialog.Close();

Console.WriteLine(fail == 0 ? "ProgressTests: all passed" : $"ProgressTests: {fail} failed");
return fail;

static void Pump(Window window, int ms = 0)
{
    var sw = System.Diagnostics.Stopwatch.StartNew();
    do
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick(2);
        if (ms > 0) Thread.Sleep(20);
    } while (sw.ElapsedMilliseconds < ms);
}
