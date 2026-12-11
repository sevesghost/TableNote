using System.Globalization;

namespace TableNote;

/// <summary>
/// 2.10.0: which year the screen and exported files use.
/// <c>auto</c> follows the UI language (Thai → Buddhist Era, any other language → Christian Era).
/// <c>be</c> is always Buddhist Era (year + 543). <c>ce</c> is always Christian Era.
/// Saved in settings.json as <c>yearFormat</c>.
/// note.json and <c>logs/&lt;rowId&gt;/yyyy-MM.json</c> stay Christian Era (<c>yyyy-MM-dd</c>, invariant culture),
/// so sorting and a file opened on another computer do not depend on this setting.
/// </summary>
public static class YearFormats
{
    public const string Auto = "auto";
    public const string Be = "be";
    public const string Ce = "ce";
    public const int BuddhistOffset = 543;

    public static string Current { get; private set; } = Auto;

    /// <summary>Raised when <see cref="Current"/> changes. Display reads <see cref="Resolve"/> at draw time.</summary>
    public static event Action? Changed;

    /// <summary>Unknown text becomes <see cref="Auto"/> (what a missing settings.json field means).</summary>
    public static string Normalize(string? value)
    {
        var v = (value ?? "").Trim().ToLowerInvariant();
        return v is Auto or Be or Ce ? v : Auto;
    }

    /// <summary>Unknown text is refused and nothing changes. The same value does not raise <see cref="Changed"/>.</summary>
    public static bool Set(string? value)
    {
        var v = (value ?? "").Trim().ToLowerInvariant();
        if (v is not (Auto or Be or Ce)) return false;
        if (v == Current) return true;
        Current = v;
        Changed?.Invoke();
        return true;
    }

    /// <summary>
    /// <paramref name="setting"/> <c>auto</c> follows <paramref name="language"/> (Thai → <see cref="Be"/>).
    /// The default setting is <see cref="Auto"/> and the default language is English, so export stays Christian Era
    /// until the user chooses <see cref="Be"/> or switches the UI to Thai while the setting is still <see cref="Auto"/>.
    /// </summary>
    public static string Resolve(string? setting = null, string? language = null)
    {
        var chosen = Normalize(setting ?? Current);
        if (chosen == Be || chosen == Ce) return chosen;
        return string.Equals((language ?? Localizer.Current).Trim(), "th", StringComparison.OrdinalIgnoreCase) ? Be : Ce;
    }

    public static bool UseBuddhist(string? setting = null, string? language = null) =>
        Resolve(setting, language) == Be;

    public static int DisplayYear(int gregorianYear, string? setting = null, string? language = null) =>
        UseBuddhist(setting, language) ? gregorianYear + BuddhistOffset : gregorianYear;

    /// <summary>Day/month plus the year the setting shows: <c>11/12/2026</c> or <c>11/12/2569</c>.</summary>
    public static string FormatDay(DateTime gregorian)
    {
        var d = DueDates.NormalizeBuddhistYear(gregorian);
        return d.ToString("dd'/'MM'/'", CultureInfo.InvariantCulture)
            + DisplayYear(d.Year).ToString("0000", CultureInfo.InvariantCulture);
    }

    /// <summary><see cref="FormatDay"/> plus <c>HH:mm</c>.</summary>
    public static string FormatDayTime(DateTime gregorian)
    {
        var d = DueDates.NormalizeBuddhistYear(gregorian);
        return FormatDay(d) + " " + d.ToString("HH:mm", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Export shape <c>yyyy-MM-dd</c> or <c>yyyy-MM-dd HH:mm</c>, still text (never an Excel serial, never <c>dd/MM/yyyy</c>).
    /// Only the year number follows <see cref="Resolve"/>. With the default (auto, English) this is the Christian year,
    /// which is what the WestDateExport checks lock in.
    /// </summary>
    public static string FormatIso(DateTime gregorian, bool withTime)
    {
        var d = DueDates.NormalizeBuddhistYear(gregorian);
        var date = DisplayYear(d.Year).ToString("0000", CultureInfo.InvariantCulture)
            + d.ToString("-MM-dd", CultureInfo.InvariantCulture);
        return withTime ? date + " " + d.ToString("HH:mm", CultureInfo.InvariantCulture) : date;
    }
}
