using System.Runtime.CompilerServices;
using Avalonia.Controls;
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
        picker.SelectedDateFormat = CalendarDatePickerFormat.Custom;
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
            picker.PropertyChanged += (_, e) => OnSelected(picker, e.Property);
        }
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
            state.Box = null;
        }
    }

    static void HookBox(CalendarDatePicker picker)
    {
        var state = States.GetOrCreateValue(picker);
        var box = picker.GetVisualDescendants().OfType<TextBox>().FirstOrDefault();
        if (box == null || ReferenceEquals(box, state.Box)) return;
        if (state.Box != null)
        {
            state.Box.GotFocus -= OnFocus;
            state.Box.LostFocus -= OnLost;
        }
        state.Box = box;
        box.GotFocus += OnFocus;
        box.LostFocus += OnLost;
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
            picker.SelectedDate = parsed.Date;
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
            Dispatcher.UIThread.Post(() => Refresh(picker), DispatcherPriority.Background);
            return;
        }
        if (!state.Refreshing)
            Dispatcher.UIThread.Post(() => Refresh(picker), DispatcherPriority.Background);
    }

    static void Refresh(CalendarDatePicker picker)
    {
        if (!States.TryGetValue(picker, out var state) || state.Editing) return;
        HookBox(picker);
        if (state.Box == null || picker.SelectedDate is not { } date) return;
        var shown = YearFormats.FormatDay(date);
        if (state.Box.Text == shown) return;
        state.Refreshing = true;
        try { state.Box.Text = shown; }
        finally { state.Refreshing = false; }
    }
}
