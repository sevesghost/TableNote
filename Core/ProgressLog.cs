using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

[assembly: InternalsVisibleTo("ProgressTests")]

namespace TableNote;

/// <summary>2.9.0: status of one progress-log entry. Stored as these codes; the pop-up shows the label.</summary>
public static class ProgressStatuses
{
    public const string Continue = "continue";
    public const string Waiting = "waiting";
    public const string Blocked = "blocked";
    public const string Done = "done";

    public static readonly string[] All = [Continue, Waiting, Blocked, Done];

    public static string Normalize(string? status)
    {
        var s = (status ?? "").Trim().ToLowerInvariant();
        return All.Contains(s) ? s : Continue;
    }

    public static string Label(string? status) => Normalize(status) switch
    {
        Waiting => Localizer.T("plog.status.waiting"),
        Blocked => Localizer.T("plog.status.blocked"),
        Done => Localizer.T("plog.status.done"),
        _ => Localizer.T("plog.status.continue")
    };
}

/// <summary>One line of a row's progress log. <see cref="Date"/> decides which monthly file holds it.</summary>
public sealed class ProgressEntry
{
    public string Id { get; set; } = "";
    public DateOnly Date { get; set; }
    public string Text { get; set; } = "";
    public string Status { get; set; } = ProgressStatuses.Continue;
    public string Notes { get; set; } = "";
    /// <summary>When the entry was added. Orders entries on the same day (newest first). Not shown.</summary>
    public DateTime Added { get; set; }
    /// <summary>JSON properties this build does not know. Written back unchanged.</summary>
    public JsonObject? Extra { get; set; }

    public ProgressEntry Copy() => new()
    {
        Id = Id, Date = Date, Text = Text, Status = Status, Notes = Notes, Added = Added,
        Extra = Extra?.DeepClone().AsObject()
    };
}

/// <summary>One month of a row's log, as stored in <c>logs/&lt;rowId&gt;/yyyy-MM.json</c>.</summary>
public sealed class ProgressMonth
{
    public int Version { get; set; } = 1;
    public List<ProgressEntry> Entries { get; set; } = [];
    public JsonObject? Extra { get; set; }
    /// <summary>Entries dropped while reading (bad shape, duplicate id). The original file is copied to .bak before the next save.</summary>
    public int Skipped { get; set; }
}

/// <summary>A day of entries, newest day first. <see cref="WeekHeader"/> is set on the first day of each week in that order.</summary>
public sealed class ProgressDayGroup
{
    public required DateOnly Date { get; init; }
    public required DateOnly WeekStart { get; init; }
    public required bool WeekHeader { get; init; }
    public required List<ProgressEntry> Entries { get; init; }
}

/// <summary>
/// 2.9.0: a progress log per row, one JSON file per month next to note.json (<c>logs/&lt;rowId&gt;/yyyy-MM.json</c>).
/// The cell in note.json stays empty; the column type <see cref="ColumnTypes.Progress"/> is the only note.json change.
/// A file that cannot be read is set aside and logged. Deleting a row does not delete these files
/// (<see cref="ProgressLogStore.OnRowDeleted"/>).
/// </summary>
public static class ProgressLog
{
    public const int MaxPerMonth = 400;
    /// <summary>Same cap as note.json. A full month (400 entries, 2,000 Thai characters in the text and the notes)
    /// is about 5 MB of UTF-8; the cap stays above that, and a save refuses to write anything larger.</summary>
    public const int MaxFileBytes = 8 * 1024 * 1024;
    public const int MinYear = 1970;
    public const int MaxYear = 2100;

    private static readonly HashSet<string> MonthProps = new(StringComparer.Ordinal) { "version", "entries" };
    private static readonly HashSet<string> EntryProps = new(StringComparer.Ordinal) { "id", "date", "text", "status", "notes", "added" };

    public static bool IsColumn(NoteDocument doc, int column) =>
        column >= 0 && column < doc.Columns.Count && ColumnSettingsOps.TypeOf(doc, column) == ColumnTypes.Progress;

    public static List<int> ColumnIndexes(NoteDocument doc)
    {
        var list = new List<int>();
        for (var c = 0; c < doc.Columns.Count; c++)
            if (IsColumn(doc, c)) list.Add(c);
        return list;
    }

    public static bool HasColumn(NoteDocument doc) => ColumnIndexes(doc).Count > 0;

    /// <summary>Row ids are hex (or letters, digits, "_" and "-"). Anything else is refused, so a path cannot escape <c>logs/</c>.</summary>
    public static bool IsSafeRowId(string? id)
    {
        if (string.IsNullOrEmpty(id) || id.Length > 64) return false;
        foreach (var c in id)
            if (!char.IsAsciiLetterOrDigit(c) && c is not '_' and not '-') return false;
        return true;
    }

    public static bool IsPastMonth(int year, int month, DateTime today) =>
        year < today.Year || (year == today.Year && month < today.Month);

    /// <summary>"Dec 2026", or "ธ.ค. 2569" when <see cref="YearFormats"/> is showing the Buddhist year.</summary>
    public static string MonthTitle(int year, int month)
    {
        var name = CalendarOps.MonthShort(Math.Clamp(month, 1, 12));
        return name + " " + YearFormats.DisplayYear(year).ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>The day header in the pop-up: short date plus the year the setting shows ("Fri 11 Dec 2026", "ศ. 11 ธ.ค. 2569").</summary>
    public static string DayHeading(DateOnly date)
    {
        var text = CalendarOps.ShortDate(date.ToDateTime(TimeOnly.MinValue));
        return text + " " + YearFormats.DisplayYear(date.Year).ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>"10 Dec", or "10 Dec 2025" when the year is not <paramref name="today"/>'s. The year follows <see cref="YearFormats"/>.</summary>
    public static string ShortDay(DateOnly date, DateTime today)
    {
        var text = date.Day.ToString(CultureInfo.InvariantCulture) + " " + CalendarOps.MonthShort(date.Month);
        if (date.Year == today.Year) return text;
        return text + " " + YearFormats.DisplayYear(date.Year).ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// True when <paramref name="query"/> is a date written the way a person looks for it:
    /// <c>2026-12</c>, <c>2569</c>, <c>2569-12</c>, <c>11/12/2569</c>, <c>11 ธ.ค.</c>, and the same shapes in ค.ศ.
    /// The stored date stays Christian Era; this only compares text.
    /// </summary>
    public static bool DateMatches(DateOnly date, string? query)
    {
        var q = Squash(query ?? "");
        if (q.Length == 0) return false;
        return DateSearchText(date).Contains(q, StringComparison.OrdinalIgnoreCase);
    }

    static string Squash(string s)
    {
        var sb = new StringBuilder(s.Length);
        var gap = false;
        foreach (var c in s.Trim())
        {
            if (char.IsWhiteSpace(c))
            {
                if (!gap && sb.Length > 0) sb.Append(' ');
                gap = true;
            }
            else
            {
                sb.Append(c);
                gap = false;
            }
        }
        return sb.ToString();
    }

    static string DateSearchText(DateOnly date)
    {
        var ce = date.Year;
        var be = ce + YearFormats.BuddhistOffset;
        var day = date.Day.ToString(CultureInfo.InvariantCulture);
        var month = date.Month.ToString(CultureInfo.InvariantCulture);
        var dd = date.Day.ToString("00", CultureInfo.InvariantCulture);
        var mm = date.Month.ToString("00", CultureInfo.InvariantCulture);
        var sb = new StringBuilder();
        void Add(string s)
        {
            if (s.Length > 0) sb.Append('\n').Append(s);
        }
        Add(ce.ToString("0000", CultureInfo.InvariantCulture) + "-" + mm + "-" + dd);
        Add(ce.ToString(CultureInfo.InvariantCulture) + "-" + mm);
        Add(ce.ToString(CultureInfo.InvariantCulture) + "-" + month);
        Add(ce.ToString(CultureInfo.InvariantCulture));
        Add(be.ToString(CultureInfo.InvariantCulture) + "-" + mm + "-" + dd);
        Add(be.ToString(CultureInfo.InvariantCulture) + "-" + mm);
        Add(be.ToString(CultureInfo.InvariantCulture) + "-" + month);
        Add(be.ToString(CultureInfo.InvariantCulture));
        foreach (var y in new[] { ce, be })
        {
            Add(day + "/" + month + "/" + y);
            Add(dd + "/" + mm + "/" + y);
            Add(day + "-" + month + "-" + y);
            Add(dd + "-" + mm + "-" + y);
            Add(day + "." + month + "." + y);
            Add(dd + "." + mm + "." + y);
        }
        AddNamed(Localizer.Table("th"));
        AddNamed(Localizer.Table("en"));
        return sb.ToString();

        void AddNamed(IReadOnlyDictionary<string, string> table)
        {
            string Take(string key) => table.TryGetValue(key, out var v) ? v : "";
            foreach (var name in new[] { Take("calendar.mon." + date.Month), Take("calendar.month." + date.Month) })
            {
                if (name.Length == 0) continue;
                Add(day + " " + name);
                Add(dd + " " + name);
                Add(day + " " + name + " " + be);
                Add(day + " " + name + " " + ce);
                Add(name + " " + be);
                Add(name + " " + ce);
            }
        }
    }

    /// <summary>"📝 12 · latest 10 Dec". Empty when there are no entries.</summary>
    public static string FormatSummary(int count, DateOnly? latest, DateTime today)
    {
        if (count <= 0 || latest == null) return "";
        return Localizer.T("plog.summary", count.ToString(CultureInfo.InvariantCulture), ShortDay(latest.Value, today));
    }

    /// <summary>Days from the row's days-counter start to <paramref name="date"/>. Null when the row has no readable start date.</summary>
    public static int? DayNumber(NoteDocument doc, int row, DateOnly date)
    {
        if (row < 0 || row >= doc.Rows.Count) return null;
        var cols = DaysCounter.ColumnIndexes(doc);
        if (cols.Count == 0) return null;
        if (!DueDates.TryParse(doc.GetCell(row, cols[0]), out var start)) return null;
        return date.DayNumber - DateOnly.FromDateTime(start.Date).DayNumber;
    }

    public static string DayText(NoteDocument doc, int row, DateOnly date) =>
        DayNumber(doc, row, date) is { } n ? n.ToString(CultureInfo.InvariantCulture) : "";

    public static DateOnly WeekStart(DateOnly date, int weekStart)
    {
        var first = CalendarOps.NormalizeWeekStart(weekStart); // 0 Sunday, 1 Monday
        var delta = ((int)date.DayOfWeek - first + 7) % 7;
        return date.AddDays(-delta);
    }

    /// <summary>Newest day first. Entries on a day are newest-added first. A week header marks the first day of each week.</summary>
    public static List<ProgressDayGroup> Group(IEnumerable<ProgressEntry> entries, int weekStart)
    {
        var list = entries
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.Added)
            .ThenByDescending(e => e.Id, StringComparer.Ordinal)
            .ToList();
        var groups = new List<ProgressDayGroup>();
        DateOnly? prev = null;
        foreach (var day in list.GroupBy(e => e.Date))
        {
            var start = WeekStart(day.Key, weekStart);
            groups.Add(new ProgressDayGroup
            {
                Date = day.Key,
                WeekStart = start,
                WeekHeader = prev != start,
                Entries = day.ToList()
            });
            prev = start;
        }
        return groups;
    }

    public static string SearchBlob(IEnumerable<ProgressEntry> entries, string summary)
    {
        var sb = new System.Text.StringBuilder(summary);
        foreach (var e in entries)
        {
            sb.Append('\n').Append(e.Text);
            if (e.Notes.Length > 0) sb.Append('\n').Append(e.Notes);
            sb.Append('\n').Append(ProgressStatuses.Label(e.Status));
        }
        return sb.ToString();
    }

    /// <summary>Rows for <see cref="Exporter"/>: the entries as given (the pop-up passes newest first).</summary>
    public static (List<string> Headers, List<TaskRow> Rows) ExportRows(NoteDocument doc, int row, IReadOnlyList<ProgressEntry> entries)
    {
        var headers = new List<string>
        {
            Localizer.T("plog.col_date"),
            Localizer.T("plog.col_day"),
            Localizer.T("plog.col_what"),
            Localizer.T("plog.col_status"),
            Localizer.T("plog.col_notes")
        };
        var rows = new List<TaskRow>(entries.Count);
        foreach (var e in entries)
        {
            rows.Add(new TaskRow(
            [
                YearFormats.FormatIso(e.Date.ToDateTime(TimeOnly.MinValue), false),
                DayText(doc, row, e.Date),
                e.Text,
                ProgressStatuses.Label(e.Status),
                e.Notes
            ]));
        }
        return (headers, rows);
    }

    public static void Export(NoteDocument doc, int row, IReadOnlyList<ProgressEntry> entries, string path)
    {
        var (headers, rows) = ExportRows(doc, row, entries);
        // What was done and Notes stay text, so "-5" is not stored as a number.
        Exporter.Export(rows, headers, path, Exporter.FormatForPath(path), textColumns: new HashSet<int> { 2, 4 });
    }

    internal static JsonObject EntryJson(ProgressEntry e)
    {
        var o = new JsonObject
        {
            ["id"] = e.Id,
            ["date"] = e.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["text"] = e.Text,
            ["status"] = ProgressStatuses.Normalize(e.Status)
        };
        if (e.Notes.Length > 0) o["notes"] = e.Notes;
        o["added"] = e.Added.ToString("yyyy-MM-dd'T'HH:mm:ss.fff", CultureInfo.InvariantCulture);
        if (e.Extra != null)
            foreach (var p in e.Extra)
                if (!EntryProps.Contains(p.Key)) o[p.Key] = p.Value?.DeepClone();
        return o;
    }

    internal static string MonthJson(ProgressMonth month)
    {
        var o = new JsonObject { ["version"] = month.Version < 1 ? 1 : month.Version };
        var arr = new JsonArray();
        foreach (var e in month.Entries.OrderBy(e => e.Date).ThenBy(e => e.Added).ThenBy(e => e.Id, StringComparer.Ordinal))
            ((IList<JsonNode?>)arr).Add(EntryJson(e));
        o["entries"] = arr;
        if (month.Extra != null)
            foreach (var p in month.Extra)
                if (!MonthProps.Contains(p.Key)) o[p.Key] = p.Value?.DeepClone();
        return o.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
    }

    internal static bool TryParse(string text, int fileYear, int fileMonth, out ProgressMonth month, List<string> issues)
    {
        month = new ProgressMonth();
        JsonNode? node;
        try { node = JsonNode.Parse(text); }
        catch (JsonException ex) { issues.Add("not json: " + ex.Message); return false; }
        if (node is not JsonObject root) { issues.Add("not an object"); return false; }
        if (root["version"] is JsonValue ver)
        {
            if (ver.TryGetValue<int>(out var n) && n >= 1) month.Version = n;
            else issues.Add("version is not a number, kept as 1");
        }
        JsonObject? extra = null;
        foreach (var p in root)
        {
            if (MonthProps.Contains(p.Key)) continue;
            extra ??= new JsonObject();
            extra[p.Key] = p.Value?.DeepClone();
        }
        month.Extra = extra;
        if (root["entries"] is null)
            return true;
        if (root["entries"] is not JsonArray arr)
        {
            issues.Add("entries is not an array");
            return false;
        }
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var skipped = 0;
        foreach (var item in arr)
        {
            if (item is not JsonObject eo) { issues.Add("an entry is not an object, skipped"); skipped++; continue; }
            if (!TryEntry(eo, out var entry, issues)) { skipped++; continue; }
            if (!seen.Add(entry.Id)) { issues.Add("duplicate id " + entry.Id + ", skipped"); skipped++; continue; }
            month.Entries.Add(entry);
        }
        month.Skipped = skipped;
        _ = fileYear;
        _ = fileMonth;
        return true;
    }

    private static string Str(JsonObject o, string name) =>
        o[name] is JsonValue v && v.TryGetValue<string>(out var s) ? s ?? "" : "";

    private static bool TryEntry(JsonObject eo, out ProgressEntry entry, List<string> issues)
    {
        entry = new ProgressEntry();
        var dateText = Str(eo, "date");
        if (!DateOnly.TryParseExact(dateText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            || date.Year < MinYear || date.Year > MaxYear)
        {
            issues.Add("entry date \"" + dateText + "\" skipped");
            return false;
        }
        var text = TableLimits.Clip(Str(eo, "text").Trim(), TableLimits.MaxCellChars);
        if (text.Length == 0) { issues.Add("blank entry on " + dateText + " skipped"); return false; }
        var id = Str(eo, "id").Trim();
        if (id.Length == 0 || id.Length > 64) id = Guid.NewGuid().ToString("N");
        var addedText = Str(eo, "added");
        var added = DateTime.TryParseExact(addedText, ["yyyy-MM-dd'T'HH:mm:ss.fff", "yyyy-MM-dd'T'HH:mm:ss"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var a)
            ? a : date.ToDateTime(TimeOnly.MinValue);
        JsonObject? extra = null;
        foreach (var p in eo)
        {
            if (EntryProps.Contains(p.Key)) continue;
            extra ??= new JsonObject();
            extra[p.Key] = p.Value?.DeepClone();
        }
        entry.Id = id;
        entry.Date = date;
        entry.Text = text;
        entry.Status = ProgressStatuses.Normalize(Str(eo, "status"));
        entry.Notes = TableLimits.Clip(Str(eo, "notes").Trim(), TableLimits.MaxCellChars);
        entry.Added = added;
        entry.Extra = extra;
        return true;
    }
}

/// <summary>Reads and writes <c>logs/&lt;rowId&gt;/yyyy-MM.json</c> beside note.json. Safe to call from the UI thread.</summary>
public sealed class ProgressLogStore
{
    private readonly string _notePath;
    private readonly object _gate = new();
    private readonly Dictionary<(string Row, int Year, int Month), Slot> _files = new();
    private readonly Dictionary<string, (int Count, DateOnly? Latest)> _totals = new();
    private readonly HashSet<string> _adopting = new(StringComparer.Ordinal);
    /// <summary>Test hook: read a month file. Null uses <see cref="File.ReadAllText"/>.</summary>
    internal Func<string, string>? ReadText;
    /// <summary>Test hook: the next quarantine (corrupt / too big) fails and leaves the file in place.</summary>
    internal bool FailQuarantine;
    /// <summary>Test hook: counts down on each save. The save that reaches 0 is refused and the counter stays 0. 0 refuses nothing.</summary>
    internal int FailSaveCountdown;
    /// <summary>Test hook: entry cap, so a full month can be exercised without writing 400 entries.</summary>
    internal int EntryCap = ProgressLog.MaxPerMonth;
    /// <summary>Test hook: byte cap for one month file. Defaults to <see cref="ProgressLog.MaxFileBytes"/>.</summary>
    internal int MaxBytes = ProgressLog.MaxFileBytes;

    private sealed class Slot
    {
        public required ProgressMonth Month { get; init; }
        public bool Missing { get; init; }
        public long Length { get; init; }
        public DateTime MtimeUtc { get; init; }
    }

    public ProgressLogStore(string notePath) => _notePath = notePath;

    public string Root => Path.Combine(Path.GetDirectoryName(Path.GetFullPath(_notePath)) ?? ".", "logs");

    public string Summary(string rowId, DateTime now)
    {
        var (n, latest) = Totals(rowId);
        return ProgressLog.FormatSummary(n, latest, now);
    }

    public string SearchText(string rowId, DateTime now) =>
        ProgressLog.SearchBlob(All(rowId), Summary(rowId, now));

    public bool Has(string rowId) => Totals(rowId).Count > 0;

    public (int Count, DateOnly? Latest) Totals(string rowId)
    {
        lock (_gate)
        {
            if (!ProgressLog.IsSafeRowId(rowId)) return (0, null);
            if (_totals.TryGetValue(rowId, out var cached)) return cached;
            DateOnly? latest = null;
            var n = 0;
            var entries = AllCore(rowId, out var complete);
            foreach (var e in entries)
            {
                n++;
                if (latest == null || e.Date > latest) latest = e.Date;
            }
            var t = (n, latest);
            if (complete) _totals[rowId] = t;
            return t;
        }
    }

    public IReadOnlyList<(int Year, int Month, int Count)> Months(string rowId)
    {
        lock (_gate)
        {
            if (!ProgressLog.IsSafeRowId(rowId)) return [];
            var list = new List<(int Year, int Month, int Count)>();
            foreach (var (y, m) in ListFiles(rowId))
            {
                if (!TryLoad(rowId, y, m, out var month)) continue;
                if (month.Entries.Count > 0) list.Add((y, m, month.Entries.Count));
            }
            list.Sort((a, b) => b.Year != a.Year ? b.Year - a.Year : b.Month - a.Month);
            return list;
        }
    }

    public IReadOnlyList<ProgressEntry> Month(string rowId, int year, int month)
    {
        lock (_gate)
        {
            if (!ProgressLog.IsSafeRowId(rowId) || month is < 1 or > 12) return [];
            if (!TryLoad(rowId, year, month, out var loaded)) return [];
            return loaded.Entries.Select(e => e.Copy()).OrderByDescending(e => e.Date).ThenByDescending(e => e.Added).ThenByDescending(e => e.Id, StringComparer.Ordinal).ToList();
        }
    }

    public IReadOnlyList<ProgressEntry> Search(string rowId, string? query)
    {
        var q = (query ?? "").Trim();
        if (q.Length == 0 || !ProgressLog.IsSafeRowId(rowId)) return [];
        lock (_gate)
        {
            return AllCore(rowId, out _).Where(e => Matches(e, q)).Select(e => e.Copy())
                .OrderByDescending(e => e.Date).ThenByDescending(e => e.Added).ThenByDescending(e => e.Id, StringComparer.Ordinal)
                .ToList();
        }
    }

    public ProgressEntry? Add(string rowId, DateOnly date, string? text, string? status, string? notes, DateTime now)
    {
        lock (_gate)
        {
            if (!ProgressLog.IsSafeRowId(rowId) || !GoodDate(date)) return null;
            var body = TableLimits.Clip((text ?? "").Trim(), TableLimits.MaxCellChars);
            if (body.Length == 0) return null;
            if (!TryLoad(rowId, date.Year, date.Month, out var month)) return null;
            if (month.Entries.Count >= EntryCap) return null;
            var entry = new ProgressEntry
            {
                Id = Guid.NewGuid().ToString("N"),
                Date = date,
                Text = body,
                Status = ProgressStatuses.Normalize(status),
                Notes = TableLimits.Clip((notes ?? "").Trim(), TableLimits.MaxCellChars),
                Added = now
            };
            month.Entries.Add(entry);
            if (!SaveCore(rowId, date.Year, date.Month, month))
            {
                month.Entries.Remove(entry);
                return null;
            }
            Invalidate(rowId);
            AppLog.Write("progress", "entry added " + date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            return entry.Copy();
        }
    }

    /// <summary>Changes an entry. A new date moves it into that month's file.</summary>
    public bool Update(string rowId, string id, DateOnly date, string? text, string? status, string? notes)
    {
        lock (_gate)
        {
            if (!ProgressLog.IsSafeRowId(rowId) || !GoodDate(date) || string.IsNullOrEmpty(id)) return false;
            var body = TableLimits.Clip((text ?? "").Trim(), TableLimits.MaxCellChars);
            if (body.Length == 0) return false;
            if (!FindCore(rowId, id, out var fromYear, out var fromMonth, out var entry)) return false;
            var notesText = TableLimits.Clip((notes ?? "").Trim(), TableLimits.MaxCellChars);
            var previous = entry.Copy();
            if (fromYear == date.Year && fromMonth == date.Month)
            {
                if (!TryLoad(rowId, fromYear, fromMonth, out var same)) return false;
                entry.Date = date;
                entry.Text = body;
                entry.Status = ProgressStatuses.Normalize(status);
                entry.Notes = notesText;
                if (!SaveCore(rowId, fromYear, fromMonth, same))
                {
                    CopyOnto(previous, entry);
                    return false;
                }
                Invalidate(rowId);
                return true;
            }
            // Write the destination first. The source copy stays until that save has succeeded.
            if (!TryLoad(rowId, date.Year, date.Month, out var dest)) return false;
            if (dest.Entries.Any(e => e.Id == id)) return false;
            if (dest.Entries.Count >= EntryCap) return false;
            if (!TryLoad(rowId, fromYear, fromMonth, out var source)) return false;
            var moved = entry.Copy();
            moved.Date = date;
            moved.Text = body;
            moved.Status = ProgressStatuses.Normalize(status);
            moved.Notes = notesText;
            dest.Entries.Add(moved);
            if (!SaveCore(rowId, date.Year, date.Month, dest))
            {
                dest.Entries.Remove(moved);
                return false;
            }
            source.Entries.Remove(entry);
            if (!SaveCore(rowId, fromYear, fromMonth, source))
            {
                source.Entries.Add(entry);
                dest.Entries.Remove(moved);
                if (!SaveCore(rowId, date.Year, date.Month, dest))
                    AppLog.Write("progress", "could not roll back " + id + " in " + date.ToString("yyyy-MM", CultureInfo.InvariantCulture) + "; load keeps the copy whose date matches its file");
                return false;
            }
            Invalidate(rowId);
            AppLog.Write("progress", "entry moved to " + date.ToString("yyyy-MM", CultureInfo.InvariantCulture));
            return true;
        }
    }

    public bool Remove(string rowId, string id)
    {
        lock (_gate)
        {
            if (!FindCore(rowId, id, out var y, out var m, out var entry)) return false;
            if (!TryLoad(rowId, y, m, out var month)) return false;
            month.Entries.Remove(entry);
            if (!SaveCore(rowId, y, m, month))
            {
                month.Entries.Add(entry);
                return false;
            }
            Invalidate(rowId);
            AppLog.Write("progress", "entry removed");
            return true;
        }
    }

    /// <summary>The table calls this after a row is deleted. The files stay, so undo can show them again.</summary>
    public void OnRowDeleted(string rowId)
    {
        if (!Has(rowId)) return;
        AppLog.Write("progress", "row removed; progress logs kept for " + rowId);
    }

    private static bool GoodDate(DateOnly date) => date.Year is >= ProgressLog.MinYear and <= ProgressLog.MaxYear && date.Month is >= 1 and <= 12;

    private static void CopyOnto(ProgressEntry from, ProgressEntry to)
    {
        to.Date = from.Date;
        to.Text = from.Text;
        to.Status = from.Status;
        to.Notes = from.Notes;
        to.Added = from.Added;
    }

    private static bool Matches(ProgressEntry e, string q) =>
        e.Text.Contains(q, StringComparison.OrdinalIgnoreCase)
        || e.Notes.Contains(q, StringComparison.OrdinalIgnoreCase)
        || e.Status.Contains(q, StringComparison.OrdinalIgnoreCase)
        || ProgressStatuses.Label(e.Status).Contains(q, StringComparison.OrdinalIgnoreCase)
        || ProgressLog.DateMatches(e.Date, q);

    private List<ProgressEntry> All(string rowId)
    {
        lock (_gate) return AllCore(rowId, out _).Select(e => e.Copy()).ToList();
    }

    /// <summary>One copy of each entry. A copy whose date matches its file wins over one that does not.
    /// If two copies both match (a move that could not be rolled back), the earlier date is kept.</summary>
    private List<ProgressEntry> AllCore(string rowId, out bool complete)
    {
        complete = true;
        var best = new Dictionary<string, (ProgressEntry Entry, int Year, int Month)>(StringComparer.Ordinal);
        foreach (var (y, m) in ListFiles(rowId))
        {
            if (!TryLoad(rowId, y, m, out var month)) { complete = false; continue; }
            foreach (var e in month.Entries)
            {
                var matches = e.Date.Year == y && e.Date.Month == m;
                if (!best.TryGetValue(e.Id, out var cur))
                {
                    best[e.Id] = (e, y, m);
                    continue;
                }
                var curMatches = cur.Entry.Date.Year == cur.Year && cur.Entry.Date.Month == cur.Month;
                if (matches && !curMatches) best[e.Id] = (e, y, m);
                else if (matches && curMatches && (e.Date < cur.Entry.Date || (e.Date == cur.Entry.Date && e.Added < cur.Entry.Added)))
                    best[e.Id] = (e, y, m);
            }
        }
        return best.Values.Select(v => v.Entry).ToList();
    }

    private bool FindCore(string rowId, string id, out int year, out int month, out ProgressEntry entry)
    {
        year = 0; month = 0; entry = null!;
        if (!ProgressLog.IsSafeRowId(rowId)) return false;
        var chosen = false;
        var chosenMatches = false;
        foreach (var (y, m) in ListFiles(rowId))
        {
            if (!TryLoad(rowId, y, m, out var loaded)) continue;
            var found = loaded.Entries.FirstOrDefault(e => e.Id == id);
            if (found == null) continue;
            var matches = found.Date.Year == y && found.Date.Month == m;
            if (!chosen || (matches && !chosenMatches) || (matches && chosenMatches && found.Date < entry.Date))
            {
                year = y; month = m; entry = found; chosen = true; chosenMatches = matches;
            }
        }
        return chosen;
    }

    private List<(int Year, int Month)> ListFiles(string rowId)
    {
        var dir = RowDir(rowId);
        var list = new List<(int, int)>();
        if (dir == null || !Directory.Exists(dir)) return list;
        try
        {
            foreach (var file in Directory.EnumerateFiles(dir, "*.json"))
            {
                var name = Path.GetFileNameWithoutExtension(file);
                if (name.Length == 7 && name[4] == '-'
                    && int.TryParse(name[..4], NumberStyles.None, CultureInfo.InvariantCulture, out var y)
                    && int.TryParse(name[5..], NumberStyles.None, CultureInfo.InvariantCulture, out var m)
                    && y is >= ProgressLog.MinYear and <= ProgressLog.MaxYear && m is >= 1 and <= 12)
                    list.Add((y, m));
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            AppLog.Write("progress", "could not list " + dir + " (" + ex.Message + ")");
        }
        return list;
    }

    /// <summary>False when the file is there but could not be read or set aside. Callers must not write that month.</summary>
    private bool TryLoad(string rowId, int year, int month, out ProgressMonth loaded)
    {
        loaded = new ProgressMonth();
        var key = (rowId, year, month);
        var path = FilePath(rowId, year, month);
        if (_files.TryGetValue(key, out var slot) && Fresh(slot, path))
        {
            loaded = slot.Month;
            return true;
        }
        if (path == null) return false;
        if (!File.Exists(path))
        {
            Remember(key, loaded, path);
            return true;
        }
        try
        {
            var info = new FileInfo(path);
            if (info.Length > MaxBytes)
            {
                if (!Quarantine(path, "larger than " + MaxBytes + " bytes")) return false;
                Remember(key, loaded, path);
                return true;
            }
            var issues = new List<string>();
            var text = ReadText != null ? ReadText(path) : File.ReadAllText(path);
            if (!ProgressLog.TryParse(text, year, month, out var parsed, issues))
            {
                if (!Quarantine(path, issues.Count > 0 ? issues[0] : "could not read")) return false;
                Remember(key, loaded, path);
                return true;
            }
            if (issues.Count > 0)
                AppLog.Write("progress", Path.GetFileName(path) + ": " + string.Join("; ", issues));
            loaded = parsed;
            Remember(key, loaded, path);
            Adopt(rowId, year, month, loaded);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            AppLog.Write("progress", "could not read " + Path.GetFileName(path) + " (" + ex.Message + ")");
            if (ex is JsonException && Quarantine(path, ex.Message))
            {
                loaded = new ProgressMonth();
                Remember(key, loaded, path);
                return true;
            }
            return false; // locked or still in place: do not cache an empty month
        }
    }

    private static bool Fresh(Slot slot, string? path)
    {
        var exists = path != null && File.Exists(path);
        if (slot.Missing) return !exists;
        if (!exists || path == null) return false;
        var info = new FileInfo(path);
        return info.Length == slot.Length && info.LastWriteTimeUtc == slot.MtimeUtc;
    }

    private void Remember((string Row, int Year, int Month) key, ProgressMonth month, string path)
    {
        var exists = File.Exists(path);
        var info = exists ? new FileInfo(path) : null;
        _files[key] = new Slot
        {
            Month = month,
            Missing = !exists,
            Length = info?.Length ?? 0,
            MtimeUtc = info?.LastWriteTimeUtc ?? default
        };
        _totals.Remove(key.Row);
    }

    /// <summary>An entry whose date is another month is written there first. It leaves this file only after that save works.</summary>
    private void Adopt(string rowId, int year, int month, ProgressMonth loaded)
    {
        var path = FilePath(rowId, year, month);
        if (path == null || !_adopting.Add(path)) return;
        try
        {
            var foreign = loaded.Entries.Where(e => e.Date.Year != year || e.Date.Month != month).ToList();
            if (foreign.Count == 0) return;
            var drop = new List<ProgressEntry>();
            var added = new List<ProgressEntry>();
            foreach (var e in foreign)
            {
                if (!TryLoad(rowId, e.Date.Year, e.Date.Month, out var dest))
                {
                    AppLog.Write("progress", "could not read " + e.Date.ToString("yyyy-MM", CultureInfo.InvariantCulture) + "; left " + e.Id + " where it was");
                    continue;
                }
                if (dest.Entries.Any(x => x.Id == e.Id))
                {
                    drop.Add(e); // already in the month of its date; do not write it again
                    continue;
                }
                if (dest.Entries.Count >= EntryCap)
                {
                    AppLog.Write("progress", "could not move " + e.Id + " (month is full); left it in " + year + "-" + month.ToString("00", CultureInfo.InvariantCulture));
                    continue;
                }
                dest.Entries.Add(e);
                if (!SaveCore(rowId, e.Date.Year, e.Date.Month, dest))
                {
                    dest.Entries.Remove(e);
                    AppLog.Write("progress", "could not write " + e.Date.ToString("yyyy-MM", CultureInfo.InvariantCulture) + "; left " + e.Id + " where it was");
                    continue;
                }
                added.Add(e);
                drop.Add(e);
            }
            if (drop.Count == 0) return;
            foreach (var e in drop) loaded.Entries.Remove(e);
            if (SaveCore(rowId, year, month, loaded)) return;
            foreach (var e in drop) loaded.Entries.Add(e);
            foreach (var e in added)
            {
                if (!TryLoad(rowId, e.Date.Year, e.Date.Month, out var dest)) continue;
                var copy = dest.Entries.FirstOrDefault(x => x.Id == e.Id);
                if (copy == null) continue;
                dest.Entries.Remove(copy);
                if (!SaveCore(rowId, e.Date.Year, e.Date.Month, dest))
                    AppLog.Write("progress", "could not roll back " + e.Id + "; load keeps the copy whose date matches its file");
            }
        }
        finally { _adopting.Remove(path); }
    }

    private bool SaveCore(string rowId, int year, int month, ProgressMonth data)
    {
        if (FailSaveCountdown > 0 && --FailSaveCountdown == 0)
        {
            AppLog.Write("progress", "save refused");
            return false;
        }
        var path = FilePath(rowId, year, month);
        if (path == null) return false;
        try
        {
            if (data.Entries.Count == 0)
            {
                if (File.Exists(path)) File.Delete(path);
                var dir = Path.GetDirectoryName(path);
                if (dir != null && Directory.Exists(dir) && !Directory.EnumerateFileSystemEntries(dir).Any())
                    Directory.Delete(dir);
                Remember((rowId, year, month), data, path);
                return true;
            }
            var json = ProgressLog.MonthJson(data);
            if (Encoding.UTF8.GetByteCount(json) > MaxBytes)
            {
                AppLog.Write("progress", "not written: " + year + "-" + month.ToString("00", CultureInfo.InvariantCulture) + " would exceed " + MaxBytes + " bytes");
                return false;
            }
            if (data.Skipped > 0 && File.Exists(path) && !BackupSkipped(path)) return false;
            var tmp = path + ".tmp";
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(tmp, json);
            if (File.Exists(path))
            {
                try { File.Replace(tmp, path, null); data.Skipped = 0; Remember((rowId, year, month), data, path); return true; }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or PlatformNotSupportedException)
                {
                    AppLog.Write("progress", "File.Replace failed (" + ex.Message + ") → move");
                }
            }
            File.Move(tmp, path, overwrite: true);
            data.Skipped = 0;
            Remember((rowId, year, month), data, path);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            AppLog.Write("progress", "could not write " + year + "-" + month.ToString("00", CultureInfo.InvariantCulture) + " (" + ex.Message + ")");
            return false;
        }
    }

    private static bool BackupSkipped(string path)
    {
        var bak = path + ".bak";
        if (File.Exists(bak)) bak = path + ".bak-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        try
        {
            File.Copy(path, bak, overwrite: false);
            AppLog.Write("progress", "kept skipped entries aside as " + Path.GetFileName(bak));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            AppLog.Write("progress", "could not back up " + Path.GetFileName(path) + " before dropping unreadable entries (" + ex.Message + ")");
            return false;
        }
    }

    private void Invalidate(string rowId) => _totals.Remove(rowId);

    private string? RowDir(string rowId)
    {
        if (!ProgressLog.IsSafeRowId(rowId)) return null;
        var dir = Path.GetFullPath(Path.Combine(Root, rowId));
        var root = Path.GetFullPath(Root);
        if (!dir.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal)) return null;
        return dir;
    }

    private string? FilePath(string rowId, int year, int month)
    {
        var dir = RowDir(rowId);
        if (dir == null) return null;
        return Path.Combine(dir, year.ToString("0000", CultureInfo.InvariantCulture) + "-" + month.ToString("00", CultureInfo.InvariantCulture) + ".json");
    }

    /// <summary>False when the original file is still in place. The caller must not overwrite it.</summary>
    private bool Quarantine(string path, string why)
    {
        if (FailQuarantine)
        {
            AppLog.Write("progress", why + "; could not set the file aside, left in place");
            return false;
        }
        var stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        var bad = path + ".bad-" + stamp;
        for (var i = 1; File.Exists(bad); i++) bad = path + ".bad-" + stamp + "-" + i;
        try
        {
            File.Move(path, bad);
            AppLog.Write("progress", why + "; kept as " + Path.GetFileName(bad));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            AppLog.Write("progress", why + "; could not set the file aside (" + ex.Message + "), left in place");
            return false;
        }
    }
}
