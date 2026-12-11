using System.Globalization;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace TableNote;

/// <summary>
/// The date picker keeps a Christian <see cref="DateTime"/> (so storage stays <c>yyyy-MM-dd</c>) and shows
/// <see cref="YearFormats.FormatDay"/>. Typed text still goes through <see cref="DueDates.TryParse"/>, which accepts
/// both พ.ศ. and ค.ศ. A year the picker reads as 2569 is put back to the Christian year before anyone saves it.
/// </summary>
public static class YearDatePicker
{
    /// <summary>
    /// Avalonia draws the box from <c>DateTimeToString</c> when the template is applied and again from a deferred
    /// <c>SelectedDate</c> update. Both use <c>yyyy</c> on the Gregorian calendar (<see cref="DueDates.UseGregorianCalendar"/>),
    /// so a Buddhist year written onto the inner <see cref="TextBox"/> is replaced by 2026 once that write runs —
    /// and on Windows it runs after the first refresh, when the text box did not exist yet. <see cref="TextConverter"/>
    /// is what <c>DateTimeToString</c> and parsing actually call, so the year on screen follows
    /// <see cref="YearFormats"/> and a typed 2569 or 2026 both come back as the Christian date.
    /// </summary>
    sealed class EraText : IValueConverter
    {
        public static readonly EraText Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not DateTime dt) return null;
            return YearFormats.FormatDay(DueDates.NormalizeBuddhistYear(dt));
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var text = (value as string ?? "").Trim();
            if (text.Length == 0) return null;
            // FormatException (not null): a null result is a valid "clear the date", which would wipe a typo.
            if (!DueDates.TryParse(text, out var parsed))
                throw new FormatException();
            return DueDates.NormalizeBuddhistYear(parsed).Date;
        }
    }

    sealed class State
    {
        public TextBox? Box;
        public bool Editing;
        public bool Normalizing;
        public bool Refreshing;
        public Action? OnFormat;
        public bool Listening;
    }

    static readonly ConditionalWeakTable<CalendarDatePicker, State> States = new();

    public static CalendarDatePicker Prepare(CalendarDatePicker picker)
    {
        ArgumentNullException.ThrowIfNull(picker);
        picker.TextConverter = EraText.Instance;
        picker.SelectedDateFormat = CalendarDatePickerFormat.Custom;
        // Fallback only. yyyy here is the Gregorian year; EraText is what the box actually shows and parses.
        picker.CustomDateFormatString = "dd/MM/yyyy";
        var state = States.GetOrCreateValue(picker);
        if (!state.Listening)
        {
            state.Listening = true;
            state.OnFormat = () =>
            {
                if (Dispatcher.UIThread.CheckAccess()) Refresh(picker);
                else Dispatcher.UIThread.Post(() => Refresh(picker));
            };
            picker.AttachedToVisualTree += (_, _) => Connect(picker);
            picker.DetachedFromVisualTree += (_, _) => Disconnect(picker);
            picker.TemplateApplied += (_, e) =>
            {
                // The text box is not always a visual descendant yet when the template is applied.
                if (e.NameScope?.Find<TextBox>("PART_TextBox") is { } named)
                    AttachBox(picker, named);
                else
                    HookBox(picker);
                Refresh(picker);
            };
            picker.PropertyChanged += (_, e) => OnSelected(picker, e.Property);
        }
        Refresh(picker);
        return picker;
    }

    static void Connect(CalendarDatePicker picker)
    {
        var state = States.GetOrCreateValue(picker);
        if (state.OnFormat != null)
        {
            YearFormats.Changed -= state.OnFormat;
            Localizer.LanguageChanged -= state.OnFormat;
            YearFormats.Changed += state.OnFormat;
            Localizer.LanguageChanged += state.OnFormat;
        }
        HookBox(picker);
        Refresh(picker);
    }

    static void Disconnect(CalendarDatePicker picker)
    {
        if (!States.TryGetValue(picker, out var state) || state.OnFormat == null) return;
        YearFormats.Changed -= state.OnFormat;
        Localizer.LanguageChanged -= state.OnFormat;
        if (state.Box != null)
        {
            state.Box.GotFocus -= OnFocus;
            state.Box.LostFocus -= OnLost;
            state.Box.PropertyChanged -= OnBoxText;
            state.Box = null;
        }
    }

    static void HookBox(CalendarDatePicker picker)
    {
        var box = picker.GetVisualDescendants().OfType<TextBox>().FirstOrDefault();
        if (box != null) AttachBox(picker, box);
    }

    static void AttachBox(CalendarDatePicker picker, TextBox box)
    {
        var state = States.GetOrCreateValue(picker);
        if (ReferenceEquals(box, state.Box)) return;
        if (state.Box != null)
        {
            state.Box.GotFocus -= OnFocus;
            state.Box.LostFocus -= OnLost;
            state.Box.PropertyChanged -= OnBoxText;
        }
        state.Box = box;
        box.GotFocus += OnFocus;
        box.LostFocus += OnLost;
        box.PropertyChanged += OnBoxText;
    }

    /// <summary>
    /// Avalonia copies the box into <see cref="CalendarDatePicker.Text"/> with its text handler suspended, and that
    /// path calls <c>SetWaterMarkText</c>, which clears <see cref="CalendarDatePicker.Text"/> and leaves the box.
    /// The box is what is drawn; put <see cref="CalendarDatePicker.Text"/> back so both say the same year.
    /// </summary>
    static void OnBoxText(object? sender, Avalonia.AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != TextBox.TextProperty || sender is not TextBox box) return;
        var picker = box.FindAncestorOfType<CalendarDatePicker>();
        if (picker == null || !States.TryGetValue(picker, out var state) || state.Editing || state.Refreshing) return;
        Dispatcher.UIThread.Post(() => SyncDisplayedText(picker), DispatcherPriority.Background);
    }

    static void SyncDisplayedText(CalendarDatePicker picker)
    {
        if (!States.TryGetValue(picker, out var state) || state.Editing || state.Refreshing) return;
        if (state.Box == null || picker.SelectedDate is not { } date) return;
        var shown = YearFormats.FormatDay(DueDates.NormalizeBuddhistYear(date));
        if (state.Box.Text != shown || picker.Text == shown) return;
        state.Refreshing = true;
        try { picker.Text = shown; }
        finally { state.Refreshing = false; }
        // Setting Text copies into the box, and that copy clears Text again. One more pass, after the box
        // already shows the year, leaves Text in place.
        if (picker.Text != shown && state.Box.Text == shown)
            Dispatcher.UIThread.Post(() => SyncDisplayedText(picker), DispatcherPriority.Background);
    }

    static void OnFocus(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is not TextBox box) return;
        var picker = box.FindAncestorOfType<CalendarDatePicker>();
        if (picker != null && States.TryGetValue(picker, out var state)) state.Editing = true;
    }

    static void OnLost(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is not TextBox box) return;
        var picker = box.FindAncestorOfType<CalendarDatePicker>();
        if (picker == null || !States.TryGetValue(picker, out var state)) return;
        state.Editing = false;
        var text = (box.Text ?? "").Trim();
        if (text.Length == 0)
        {
            picker.SelectedDate = null;
            return;
        }
        if (DueDates.TryParse(text, out var parsed))
        {
            var ce = DueDates.NormalizeBuddhistYear(parsed).Date;
            if (picker.SelectedDate != ce)
                picker.SelectedDate = ce;
        }
        Refresh(picker);
    }

    static void OnSelected(CalendarDatePicker picker, Avalonia.AvaloniaProperty property)
    {
        if (property != CalendarDatePicker.SelectedDateProperty) return;
        var state = States.GetOrCreateValue(picker);
        if (picker.SelectedDate is { Year: >= 2400 } be)
        {
            if (state.Normalizing) return;
            state.Normalizing = true;
            try { picker.SelectedDate = DueDates.NormalizeBuddhistYear(be); }
            finally { state.Normalizing = false; }
            if (!state.Refreshing)
                Dispatcher.UIThread.Post(() => Refresh(picker), DispatcherPriority.Background);
            return;
        }
        if (!state.Refreshing)
            Dispatcher.UIThread.Post(() => Refresh(picker), DispatcherPriority.Background);
    }

    /// <summary>
    /// Push the year <see cref="YearFormats"/> is showing. <see cref="CalendarDatePicker.Text"/> is what Avalonia
    /// copies into the inner box; setting the box alone is not enough when the template (or a deferred
    /// <c>SelectedDate</c> update) writes afterwards, and it does nothing at all until the template exists.
    /// </summary>
    static void Refresh(CalendarDatePicker picker)
    {
        if (!States.TryGetValue(picker, out var state) || state.Editing || state.Refreshing) return;
        if (picker.SelectedDate is not { } date) return;
        var shown = YearFormats.FormatDay(DueDates.NormalizeBuddhistYear(date));
        state.Refreshing = true;
        try
        {
            HookBox(picker);
            // Setting Text before the template exists runs the picker's parser with no calendar and throws.
            // Until the text box exists, DateTimeToString (TextConverter) writes the year when the template is applied.
            if (state.Box == null) return;
            if (state.Box.Text != shown)
                state.Box.Text = shown;
            // The box change above clears CalendarDatePicker.Text. Write it again once that has finished.
            Dispatcher.UIThread.Post(() => SyncDisplayedText(picker), DispatcherPriority.Background);
        }
        finally { state.Refreshing = false; }
    }
}
