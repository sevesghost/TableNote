using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace TableNote;

/// <summary>
/// 2.9.0: pop-up of a progress-log cell. Same cream page and fonts as the days counter.
/// A one-line box at the top adds today's entry on Enter. Entries are newest first, grouped under the day,
/// with a week line when the week changes. A past month stays faded until Edit is clicked.
/// </summary>
public sealed class ProgressDialog : Window
{
    public sealed class Model
    {
        public required string RowId { get; init; }
        /// <summary>Current row index, or -1 when the row is gone (the pop-up closes).</summary>
        public required Func<int> Row { get; init; }
        public required NoteDocument Doc { get; init; }
        public required ProgressLogStore Store { get; init; }
        public required Func<int> WeekStart { get; init; }
        public required Action Changed { get; init; }
    }

    private static readonly IBrush TextFg = new SolidColorBrush(Color.Parse("#3B3222"));
    private static readonly IBrush SoftFg = new SolidColorBrush(Color.Parse("#7A6A48"));
    private static readonly IBrush Line = new SolidColorBrush(Color.Parse("#E6D7A2"));
    private static readonly IBrush Stripe = new SolidColorBrush(Color.Parse("#FFFDF6"));
    private static readonly IBrush StripeAlt = new SolidColorBrush(Color.Parse("#FFF4C8"));
    private static readonly IBrush DangerFg = new SolidColorBrush(Color.Parse("#B03A2E"));
    private static readonly IBrush ContinueBrush = new SolidColorBrush(Color.Parse("#3F7A47"));
    private static readonly IBrush WaitingBrush = new SolidColorBrush(Color.Parse("#C47B16"));
    private static readonly IBrush BlockedBrush = new SolidColorBrush(Color.Parse("#B03A2E"));
    private static readonly IBrush DoneBrush = new SolidColorBrush(Color.Parse("#6E7C86"));

    private readonly Model _model;
    private readonly TextBlock _summary = new() { Foreground = SoftFg, TextWrapping = TextWrapping.Wrap };
    private readonly TextBlock _monthTitle = new() { FontSize = 16, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center, Name = "ProgressMonth" };
    private readonly ComboBox _months = new() { MinWidth = 150, MaxWidth = 220 };
    private readonly TextBox _search;
    private readonly TextBox _quick;
    private readonly Border _pastBar = new() { IsVisible = false, Margin = new Thickness(0, 0, 0, 6) };
    private readonly Button _unlock;
    private readonly StackPanel _list = new() { Name = "ProgressEntries" };
    private readonly TextBlock _footerNote = new() { FontSize = 12, Foreground = SoftFg, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
    private readonly Button _csv;
    private readonly Button _xlsx;
    private int _year;
    private int _month;
    private bool _syncing;
    private string? _editId;
    private string? _editText;
    private string? _editNotes;
    private DateTime? _editDate;
    private TextBox? _editTextBox;
    private TextBox? _editNotesBox;
    private CalendarDatePicker? _editPicker;
    private readonly HashSet<string> _unlocked = new(StringComparer.Ordinal);

    public ProgressDialog(string heading, Model model, double zoom = 1, double? maxHeight = null)
    {
        _model = model;
        var today = DateTime.Today;
        _year = today.Year;
        _month = today.Month;
        zoom = Math.Clamp(zoom, 0.5, 3);
        Title = Localizer.T("plog.title");
        Width = 680 * zoom;
        Height = Math.Max(320, Math.Min(620 * zoom, maxHeight ?? double.MaxValue));
        MinWidth = Math.Min(480 * zoom, Width);
        MinHeight = Math.Min(360 * zoom, Height);
        ShowInTaskbar = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = new SolidColorBrush(Color.Parse("#FFF6C2"));
        FontFamily = AppFonts.Thai;
        Foreground = TextFg;

        var title = new TextBlock { Text = heading, FontSize = 16, FontWeight = FontWeight.Bold, TextWrapping = TextWrapping.Wrap };

        var prev = Nav("‹", -1);
        prev.Name = "ProgressPrev";
        var next = Nav("›", 1);
        next.Name = "ProgressNext";
        _months.SelectionChanged += (_, _) =>
        {
            if (_syncing || _months.SelectedItem is not MonthChoice choice) return;
            _year = choice.Year;
            _month = choice.Month;
            _syncing = true;
            try { _search!.Text = ""; }
            finally { _syncing = false; }
            Render();
        };
        var nav = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("Auto,Auto,Auto,*,Auto"),
            Margin = new Thickness(0, 8, 0, 4)
        };
        nav.Children.Add(prev);
        Grid.SetColumn(_monthTitle, 1);
        _monthTitle.Margin = new Thickness(8, 0, 8, 0);
        nav.Children.Add(_monthTitle);
        Grid.SetColumn(next, 2);
        nav.Children.Add(next);
        Grid.SetColumn(_months, 4);
        nav.Children.Add(_months);

        _search = new TextBox
        {
            Name = "ProgressSearch",
            PlaceholderText = Localizer.T("plog.search_ph"),
            MinHeight = 32
        };
        _search.TextChanged += (_, _) => { if (!_syncing) Render(); };

        _quick = new TextBox
        {
            Name = "ProgressQuick",
            PlaceholderText = Localizer.T("plog.quick_ph"),
            MaxLength = TableLimits.MaxCellChars,
            TextWrapping = TextWrapping.Wrap,
            AcceptsReturn = false,
            MinHeight = 34
        };
        _quick.AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key != Key.Return) return;
            e.Handled = true;
            AddQuick();
        }, RoutingStrategies.Tunnel);

        _unlock = new Button
        {
            Name = "ProgressUnlock",
            Content = Localizer.T("plog.edit_month"),
            Padding = new Thickness(10, 4),
            HorizontalAlignment = HorizontalAlignment.Right
        };
        _unlock.Click += (_, _) =>
        {
            _unlocked.Add(KeyOf(_year, _month));
            Render();
        };
        var pastText = new TextBlock
        {
            Text = Localizer.T("plog.past_hint"),
            Foreground = SoftFg,
            TextWrapping = TextWrapping.Wrap,
            VerticalAlignment = VerticalAlignment.Center,
            FontSize = 13
        };
        var pastGrid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        pastGrid.Children.Add(pastText);
        Grid.SetColumn(_unlock, 1);
        pastGrid.Children.Add(_unlock);
        _pastBar.Child = pastGrid;
        _pastBar.Background = StripeAlt;
        _pastBar.Padding = new Thickness(8, 6);
        _pastBar.CornerRadius = new CornerRadius(2);

        var header = new StackPanel
        {
            Spacing = 4,
            Margin = new Thickness(0, 0, 0, 6),
            Children =
            {
                title, _summary, nav, _search, _pastBar, _quick,
                new Border { Height = 1, Background = Line, Margin = new Thickness(0, 4, 0, 0) }
            }
        };

        _csv = new Button { Name = "ProgressExportCsv", Content = Localizer.T("plog.export_csv"), Padding = new Thickness(10, 4), Margin = new Thickness(0, 0, 6, 0) };
        _xlsx = new Button { Name = "ProgressExportXlsx", Content = Localizer.T("plog.export_xlsx"), Padding = new Thickness(10, 4), Margin = new Thickness(0, 0, 6, 0) };
        _csv.Click += async (_, _) => await ExportAsync(".csv");
        _xlsx.Click += async (_, _) => await ExportAsync(".xlsx");
        var close = new Button { Content = Localizer.T("detail.close"), IsCancel = true, MinWidth = 90, HorizontalContentAlignment = HorizontalAlignment.Center };
        close.Click += (_, _) => Close();
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Children = { _csv, _xlsx, close } };
        var footer = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Margin = new Thickness(0, 8, 0, 0) };
        _footerNote.Text = Localizer.T("plog.hint");
        footer.Children.Add(_footerNote);
        Grid.SetColumn(buttons, 1);
        footer.Children.Add(buttons);

        DockPanel.SetDock(header, Dock.Top);
        DockPanel.SetDock(footer, Dock.Bottom);
        var body = new DockPanel
        {
            Margin = new Thickness(16, 14),
            Children = { header, footer, new ScrollViewer { Content = _list, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled } }
        };
        Content = Math.Abs(zoom - 1) < 0.001 ? body : new LayoutTransformControl { LayoutTransform = new ScaleTransform(zoom, zoom), Child = body };

        Opened += (_, _) => _quick.Focus();
        Closing += (_, e) => { if (!KeepEdit()) e.Cancel = true; };
        YearFormats.Changed += OnYearFormat;
        Localizer.LanguageChanged += OnYearFormat;
        Closed += (_, _) =>
        {
            YearFormats.Changed -= OnYearFormat;
            Localizer.LanguageChanged -= OnYearFormat;
        };
        Render();
    }

    private void OnYearFormat()
    {
        if (_syncing) return;
        Render();
    }

    private Button Nav(string glyph, int delta)
    {
        var b = new Button { Content = glyph, Width = 32, Padding = new Thickness(0, 4), FontSize = 16 };
        b.Click += (_, _) =>
        {
            var d = new DateTime(_year, _month, 1).AddMonths(delta);
            if (d.Year < ProgressLog.MinYear || d.Year > ProgressLog.MaxYear) return;
            _year = d.Year;
            _month = d.Month;
            Render();
        };
        return b;
    }

    private static string KeyOf(int year, int month) => year.ToString("0000", System.Globalization.CultureInfo.InvariantCulture) + "-" + month.ToString("00", System.Globalization.CultureInfo.InvariantCulture);

    private bool Locked => ProgressLog.IsPastMonth(_year, _month, DateTime.Today) && !_unlocked.Contains(KeyOf(_year, _month));

    private void AddQuick()
    {
        var text = (_quick.Text ?? "").Trim();
        if (text.Length == 0) return;
        if (!KeepEdit()) return;
        var today = DateOnly.FromDateTime(DateTime.Today);
        var added = _model.Store.Add(_model.RowId, today, text, ProgressStatuses.Continue, "", DateTime.Now);
        if (added == null)
        {
            _footerNote.Text = Localizer.T("plog.too_many");
            return;
        }
        _quick.Text = "";
        _year = today.Year;
        _month = today.Month;
        _syncing = true;
        try { _search.Text = ""; }
        finally { _syncing = false; }
        _model.Changed();
        _footerNote.Text = Localizer.T("plog.added_ok");
        Render();
    }

    private void Render()
    {
        if (_model.Row() < 0) { Close(); return; }
        CaptureEdit();
        var now = DateTime.Now;
        var search = (_search.Text ?? "").Trim();
        IReadOnlyList<ProgressEntry> entries = search.Length > 0
            ? _model.Store.Search(_model.RowId, search)
            : _model.Store.Month(_model.RowId, _year, _month);
        var total = entries.Count;
        var truncated = total > ProgressLog.MaxPerMonth;
        if (truncated) entries = entries.Take(ProgressLog.MaxPerMonth).ToList();
        _summary.Text = _model.Store.Summary(_model.RowId, now);
        if (_summary.Text.Length == 0) _summary.Text = Localizer.T("plog.summary_empty");
        _monthTitle.Text = ProgressLog.MonthTitle(_year, _month);

        var months = _model.Store.Months(_model.RowId);
        _syncing = true;
        try
        {
            var choices = months.Select(m => new MonthChoice(m.Year, m.Month, ProgressLog.MonthTitle(m.Year, m.Month) + " · " + m.Count.ToString(System.Globalization.CultureInfo.InvariantCulture))).ToList();
            _months.ItemsSource = choices;
            _months.SelectedItem = choices.FirstOrDefault(c => c.Year == _year && c.Month == _month);
        }
        finally { _syncing = false; }

        var past = ProgressLog.IsPastMonth(_year, _month, DateTime.Today);
        _pastBar.IsVisible = past;
        _unlock.IsVisible = past && Locked;
        var monthEntries = _model.Store.Month(_model.RowId, _year, _month);
        var canExport = monthEntries.Count > 0;
        _csv.IsEnabled = canExport;
        _xlsx.IsEnabled = canExport;
        ToolTip.SetTip(_csv, Localizer.T("plog.export_tip", _monthTitle.Text ?? ""));
        ToolTip.SetTip(_xlsx, Localizer.T("plog.export_tip", _monthTitle.Text ?? ""));

        var showNotes = entries.Any(e => e.Notes.Length > 0);
        var groups = ProgressLog.Group(entries, _model.WeekStart());
        if (_editId != null && entries.All(e => e.Id != _editId))
            KeepEdit(); // the entry left this view (a search, or a date moved away): keep what was typed
        _editTextBox = null;
        _editNotesBox = null;
        _editPicker = null;
        _list.Children.Clear();
        _list.Opacity = Locked ? 0.62 : 1;
        if (search.Length > 0)
            _list.Children.Add(new TextBlock
            {
                Text = Localizer.T(truncated ? "plog.search_more" : total == 1 ? "plog.search_one" : "plog.search_n", truncated ? ProgressLog.MaxPerMonth : total),
                Foreground = SoftFg, FontSize = 12, Margin = new Thickness(0, 2, 0, 4)
            });
        if (entries.Count == 0)
        {
            _list.Children.Add(new TextBlock
            {
                Text = Localizer.T(search.Length > 0 ? "plog.no_matches" : "plog.empty"),
                Foreground = SoftFg, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0)
            });
            return;
        }
        var stripe = 0;
        var row = _model.Row();
        foreach (var g in groups)
        {
            if (g.WeekHeader)
                _list.Children.Add(new TextBlock
                {
                    Text = Localizer.T("plog.week", ProgressLog.ShortDay(g.WeekStart, now)),
                    FontSize = 12, Foreground = SoftFg, Margin = new Thickness(0, 10, 0, 2)
                });
            _list.Children.Add(new TextBlock
            {
                Text = ProgressLog.DayHeading(g.Date),
                FontWeight = FontWeight.SemiBold, FontSize = 13, Margin = new Thickness(0, 6, 0, 2)
            });
            foreach (var e in g.Entries)
            {
                _list.Children.Add(EntryRow(e, row, stripe % 2 == 1, showNotes));
                stripe++;
            }
        }
        if (_editTextBox is { } box)
            Dispatcher.UIThread.Post(() =>
            {
                if (!ReferenceEquals(box, _editTextBox)) return;
                box.Focus();
                box.CaretIndex = (box.Text ?? "").Length;
            }, DispatcherPriority.Loaded);
    }

    private Control EntryRow(ProgressEntry entry, int row, bool alt, bool showNotes)
    {
        var editing = entry.Id == _editId;
        var locked = Locked && !editing;
        var day = new TextBlock
        {
            Text = ProgressLog.DayText(_model.Doc, row, entry.Date),
            Width = 36,
            Foreground = SoftFg,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, 2, 8, 0)
        };
        var body = new StackPanel { Spacing = 2 };
        if (editing) body.Children.Add(Editor(entry));
        else
        {
            body.Children.Add(new TextBlock { Text = entry.Text, TextWrapping = TextWrapping.Wrap });
            if (showNotes && entry.Notes.Length > 0)
                body.Children.Add(new TextBlock { Text = entry.Notes, TextWrapping = TextWrapping.Wrap, FontSize = 12, Foreground = SoftFg });
        }

        Control status = locked ? StatusRead(entry) : StatusCombo(entry);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Top };
        if (!locked)
        {
            if (!editing)
            {
                var edit = Quiet(Localizer.T("plog.edit"));
                edit.Name = "ProgressEdit";
                edit.Click += (_, _) => StartEdit(entry);
                var delete = Quiet("✕");
                ToolTip.SetTip(delete, Localizer.T("plog.delete"));
                var armed = false;
                delete.Click += (_, _) =>
                {
                    if (!armed) { armed = true; delete.Content = Localizer.T("plog.delete_ask"); delete.Foreground = DangerFg; return; }
                    if (!KeepEdit()) return;
                    if (_model.Store.Remove(_model.RowId, entry.Id)) { _model.Changed(); _footerNote.Text = Localizer.T("plog.removed"); }
                    Render();
                };
                delete.LostFocus += (_, _) => { armed = false; delete.Content = "✕"; delete.ClearValue(ForegroundProperty); };
                buttons.Children.Add(edit);
                buttons.Children.Add(delete);
            }
        }

        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto,Auto") };
        grid.Children.Add(day);
        Grid.SetColumn(body, 1);
        grid.Children.Add(body);
        Grid.SetColumn(status, 2);
        status.Margin = new Thickness(8, 0, 0, 0);
        status.VerticalAlignment = VerticalAlignment.Top;
        grid.Children.Add(status);
        Grid.SetColumn(buttons, 3);
        grid.Children.Add(buttons);

        var border = new Border
        {
            Background = alt ? StripeAlt : Stripe,
            BorderBrush = Line,
            BorderThickness = new Thickness(0, 0, 0, 1),
            Padding = new Thickness(8, 6),
            Child = grid
        };
        if (!locked && !editing)
            border.DoubleTapped += (_, ev) =>
            {
                if (ev.Source is Visual v && (v as Button ?? v.FindAncestorOfType<Button>()) != null) return;
                StartEdit(entry);
            };
        return border;
    }

    private Control Editor(ProgressEntry entry)
    {
        var picker = YearDatePicker.Prepare(new CalendarDatePicker
        {
            SelectedDate = _editDate ?? entry.Date.ToDateTime(TimeOnly.MinValue),
            Width = 150
        });
        _editPicker = picker;
        var box = new TextBox
        {
            Name = "ProgressEditText",
            Text = _editText ?? entry.Text,
            MaxLength = TableLimits.MaxCellChars,
            TextWrapping = TextWrapping.Wrap,
            AcceptsReturn = false,
            MinHeight = 32
        };
        _editTextBox = box;
        var notes = new TextBox
        {
            Text = _editNotes ?? entry.Notes,
            PlaceholderText = Localizer.T("plog.note_ph"),
            MaxLength = TableLimits.MaxCellChars,
            TextWrapping = TextWrapping.Wrap,
            AcceptsReturn = false,
            MinHeight = 32
        };
        _editNotesBox = notes;
        var save = new Button { Name = "ProgressSave", Content = Localizer.T("common.save"), Padding = new Thickness(12, 3), Margin = new Thickness(0, 0, 6, 0) };
        var cancel = new Button { Content = Localizer.T("common.cancel"), Padding = new Thickness(12, 3) };
        void RefreshSave() => save.IsEnabled = (box.Text ?? "").Trim().Length > 0;
        RefreshSave();
        box.TextChanged += (_, _) => RefreshSave();
        save.Click += (_, _) => SaveEdit();
        cancel.Click += (_, _) => CancelEdit();
        void OnKey(object? _, KeyEventArgs e)
        {
            if (e.Key == Key.Return) { e.Handled = true; SaveEdit(); }
            else if (e.Key == Key.Escape) { e.Handled = true; CancelEdit(); }
        }
        box.AddHandler(KeyDownEvent, OnKey, RoutingStrategies.Tunnel);
        notes.AddHandler(KeyDownEvent, OnKey, RoutingStrategies.Tunnel);
        var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 0, 0), Children = { save, cancel } };
        return new StackPanel { Spacing = 4, Children = { picker, box, notes, row } };
    }

    private Control StatusRead(ProgressEntry entry)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        panel.Children.Add(Dot(entry.Status));
        panel.Children.Add(new TextBlock { Text = ProgressStatuses.Label(entry.Status), VerticalAlignment = VerticalAlignment.Center, FontSize = 13 });
        return panel;
    }

    private Control StatusCombo(ProgressEntry entry)
    {
        var labels = ProgressStatuses.All.Select(ProgressStatuses.Label).ToList();
        var combo = new ComboBox
        {
            ItemsSource = labels,
            SelectedIndex = Array.IndexOf(ProgressStatuses.All, ProgressStatuses.Normalize(entry.Status)),
            Width = 118,
            FontSize = 13
        };
        var panel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        var dot = Dot(entry.Status);
        panel.Children.Add(dot);
        panel.Children.Add(combo);
        combo.SelectionChanged += (_, _) =>
        {
            if (_syncing || combo.SelectedIndex < 0) return;
            var status = ProgressStatuses.All[combo.SelectedIndex];
            if (status == entry.Status) return;
            if (_model.Store.Update(_model.RowId, entry.Id, entry.Date, entry.Text, status, entry.Notes))
            {
                _model.Changed();
                Render();
            }
            else
            {
                _footerNote.Text = Localizer.T("plog.save_failed");
                Render();
            }
        };
        return panel;
    }

    private static Ellipse Dot(string status) => new()
    {
        Width = 8, Height = 8,
        Fill = ProgressStatuses.Normalize(status) switch
        {
            ProgressStatuses.Waiting => WaitingBrush,
            ProgressStatuses.Blocked => BlockedBrush,
            ProgressStatuses.Done => DoneBrush,
            _ => ContinueBrush
        },
        VerticalAlignment = VerticalAlignment.Center
    };

    private static Button Quiet(string text) => new()
    {
        Content = text,
        Padding = new Thickness(8, 2),
        Margin = new Thickness(4, 0, 0, 0),
        Background = Brushes.Transparent,
        BorderThickness = new Thickness(0),
        Foreground = SoftFg,
        VerticalAlignment = VerticalAlignment.Top
    };

    private void StartEdit(ProgressEntry entry)
    {
        if (Locked) return;
        if (_editId == entry.Id) { _editTextBox?.Focus(); return; }
        if (!KeepEdit()) { Render(); return; }
        _editId = entry.Id;
        _editText = entry.Text;
        _editNotes = entry.Notes;
        _editDate = entry.Date.ToDateTime(TimeOnly.MinValue);
        Render();
    }

    private void SaveEdit()
    {
        if (_editId == null) return;
        CaptureEdit();
        var text = (_editText ?? "").Trim();
        if (text.Length == 0) return;
        var date = DateOnly.FromDateTime(_editDate ?? DateTime.Today);
        var current = Find(_editId);
        if (current == null) { CancelEdit(); return; }
        if (!_model.Store.Update(_model.RowId, _editId, date, text, current.Status, _editNotes ?? ""))
        {
            _editText = text;
            _editNotes = _editNotes ?? "";
            _editDate = date.ToDateTime(TimeOnly.MinValue);
            _footerNote.Text = Localizer.T("plog.save_failed");
            Render();
            return;
        }
        if (date.Year != _year || date.Month != _month) { _year = date.Year; _month = date.Month; }
        _model.Changed();
        _footerNote.Text = Localizer.T("plog.changed");
        _editId = null;
        _editText = _editNotes = null;
        _editDate = null;
        Render();
    }

    private void CancelEdit()
    {
        _editId = null;
        _editText = _editNotes = null;
        _editDate = null;
        Render();
    }

    /// <summary>Writes the open edit (when it changed) before adding, deleting or closing the editor.
    /// False when the write failed: the editor stays open and the typed text is kept.</summary>
    private bool KeepEdit()
    {
        if (_editId == null) return true;
        CaptureEdit();
        var id = _editId;
        var text = (_editText ?? "").Trim();
        var notes = _editNotes ?? "";
        var date = _editDate;
        var current = Find(id);
        if (current == null || text.Length == 0)
        {
            _editId = null;
            _editText = _editNotes = null;
            _editDate = null;
            return true;
        }
        var next = DateOnly.FromDateTime(date ?? current.Date.ToDateTime(TimeOnly.MinValue));
        if (text == current.Text && notes.Trim() == current.Notes && next == current.Date)
        {
            _editId = null;
            _editText = _editNotes = null;
            _editDate = null;
            return true;
        }
        if (!_model.Store.Update(_model.RowId, id, next, text, current.Status, notes))
        {
            _editText = text;
            _editNotes = notes;
            _editDate = date;
            _footerNote.Text = Localizer.T("plog.save_failed");
            return false;
        }
        _editId = null;
        _editText = _editNotes = null;
        _editDate = null;
        _model.Changed();
        return true;
    }

    private void CaptureEdit()
    {
        if (_editTextBox != null) _editText = _editTextBox.Text;
        if (_editNotesBox != null) _editNotes = _editNotesBox.Text;
        if (_editPicker?.SelectedDate is { } d) _editDate = DueDates.NormalizeBuddhistYear(d).Date;
    }

    private ProgressEntry? Find(string id)
    {
        foreach (var m in _model.Store.Months(_model.RowId))
        {
            var hit = _model.Store.Month(_model.RowId, m.Year, m.Month).FirstOrDefault(e => e.Id == id);
            if (hit != null) return hit;
        }
        return null;
    }

    private async Task ExportAsync(string extension)
    {
        var entries = _model.Store.Month(_model.RowId, _year, _month);
        if (entries.Count == 0 || _model.Row() < 0) return;
        var top = TopLevel.GetTopLevel(this);
        if (top?.StorageProvider is not { CanSave: true } sp)
        {
            _footerNote.Text = Localizer.T("export.failed", "no save dialog");
            return;
        }
        var file = await sp.SaveFilePickerAsync(new Avalonia.Platform.Storage.FilePickerSaveOptions
        {
            Title = Localizer.T("plog.export_title"),
            SuggestedFileName = "Progress-" + KeyOf(_year, _month) + extension,
            DefaultExtension = extension.TrimStart('.'),
            ShowOverwritePrompt = true,
            FileTypeChoices =
            [
                new Avalonia.Platform.Storage.FilePickerFileType(extension == ".csv" ? "CSV" : "Excel") { Patterns = ["*" + extension] }
            ]
        });
        var path = file?.TryGetLocalPath();
        if (string.IsNullOrEmpty(path)) return;
        try
        {
            ProgressLog.Export(_model.Doc, _model.Row(), entries, path);
            _footerNote.Text = Localizer.T("plog.exported", System.IO.Path.GetFileName(path));
            AppLog.Write("progress", "exported " + entries.Count + " entries → " + path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.InvalidOperationException)
        {
            AppLog.Write("progress", "export failed: " + ex.Message);
            _footerNote.Text = Localizer.T("export.failed", ex.Message);
        }
    }

    private sealed record MonthChoice(int Year, int Month, string Label)
    {
        public override string ToString() => Label;
    }
}
