using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace TableNote;

/// <summary>2.9.0: progress-log column. The cell shows a short summary; clicking it opens <see cref="ProgressDialog"/>.</summary>
public partial class MainWindow
{
    private readonly ProgressLogStore _progress;
    private static readonly IBrush ProgressPlaceholderFg = new SolidColorBrush(Color.Parse("#A08E5C"));

    private string? ProgressSummary(NoteDocument doc, int row, int column) =>
        ProgressLog.IsColumn(doc, column) && row >= 0 && row < doc.Rows.Count ? _progress.Summary(doc.RowIdAt(row), DateTime.Now) : null;

    /// <summary>Table export: a progress cell is the summary, not the empty stored text.</summary>
    private string? ProgressCell(int row, int column) => ProgressSummary(_session.Doc, row, column);

    private Control MakeProgressCell(int row, int column, IBrush bg)
    {
        var doc = _session.Doc;
        var id = doc.RowIdAt(row);
        var summary = _progress.Summary(id, DateTime.Now);
        var blank = summary.Length == 0;
        var label = new TextBlock
        {
            Text = blank ? Localizer.T("plog.blank") : summary,
            FontFamily = AppFonts.Thai,
            FontSize = 14,
            FontStyle = blank ? FontStyle.Italic : FontStyle.Normal,
            VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis
        };
        var cell = new Button
        {
            Content = label,
            Background = bg,
            Foreground = blank ? ProgressPlaceholderFg : TextFg,
            BorderBrush = GridLine,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(0),
            Padding = new Thickness(6, 4),
            MinWidth = 96,
            MinHeight = 32,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Left,
            VerticalContentAlignment = VerticalAlignment.Center,
            IsHitTestVisible = _view == ViewMode.Edit,
            Tag = "progress"
        };
        ToolTip.SetTip(cell, Localizer.T("plog.cell_tip"));
        var shift = false;
        cell.AddHandler(PointerPressedEvent, (_, e) =>
        {
            if (_view != ViewMode.Edit) return;
            shift = e.KeyModifiers.HasFlag(KeyModifiers.Shift);
            if (shift) _session.ExtendTo(row, column);
            else _session.ChooseCell(row, column);
            Highlight();
            UpdateStatus();
        }, RoutingStrategies.Tunnel);
        cell.GotFocus += (_, e) => { if (_view == ViewMode.Edit) OnCellFocused(row, column, e.KeyModifiers); };
        AttachCellMenu(cell, row, column);
        var rowId = id;
        var columnId = doc.ColumnIdAt(column);
        cell.Click += (_, _) =>
        {
            if (shift) { shift = false; return; }
            _ = OpenProgressAsync(rowId, columnId);
        };
        AttachEnterNavigation(cell, row, column);
        return cell;
    }

    private async Task OpenProgressAsync(string rowId, string columnId)
    {
        if (_busy || _view != ViewMode.Edit) return;
        CommitFocusedEdit();
        var doc = _session.Doc;
        var row = FindRowById(rowId);
        var column = doc.ColumnIds.IndexOf(columnId);
        if (row < 0 || column < 0 || !ProgressLog.IsColumn(doc, column)) return;
        _busy = true;
        try
        {
            var screen = Screens.ScreenFromWindow(this) ?? Screens.Primary;
            double? room = screen == null ? null : screen.WorkingArea.Height / Math.Max(0.5, screen.Scaling) - 40;
            var dialog = new ProgressDialog(RowHeading(row), new ProgressDialog.Model
            {
                RowId = rowId,
                Row = () =>
                {
                    var r = FindRowById(rowId);
                    var c = _session.Doc.ColumnIds.IndexOf(columnId);
                    return r < 0 || c < 0 || !ProgressLog.IsColumn(_session.Doc, c) ? -1 : r;
                },
                Doc = _session.Doc,
                Store = _progress,
                WeekStart = () => _settings.CalendarWeekStart,
                Changed = () =>
                {
                    var r = FindRowById(rowId);
                    if (r >= 0) RefreshRow(r);
                    SyncFormulaBar();
                }
            }, _settings.Scale / 100.0, room);
            await dialog.ShowDialog(this);
        }
        catch (Exception ex)
        {
            AppLog.Write("progress", "pop-up failed: " + ex.GetType().Name + ": " + ex.Message);
            StatusText.Text = Localizer.T("ui.action_failed", ex.Message);
        }
        finally { _busy = false; }
        var at = FindRowById(rowId);
        if (at >= 0) RefreshRow(at);
        SyncFormulaBar();
    }

    /// <summary>Table → Add progress log column, just before the status column, same place as the days counter.</summary>
    private Task AddProgressColumnAsync()
    {
        if (_view != ViewMode.Edit) return Task.CompletedTask;
        var doc = _session.Doc;
        var err = _session.AddColumn();
        if (err != null) { StatusText.Text = err; return Task.CompletedTask; }
        var column = doc.Columns.Count - 1;
        var name = Localizer.T("plog.default_name");
        for (var i = 2; doc.Columns.Take(column).Contains(name); i++) name = Localizer.T("plog.default_name") + " " + i;
        ColumnSettingsOps.Apply(doc, column, name, ColumnTypes.Progress, 180, null);
        var before = new[] { doc.StatusColumnIndex(), doc.DueColumnIndex() }.Where(i => i >= 0).DefaultIfEmpty(-1).Min();
        if (before >= 0 && before < column && !ColumnGroupOps.IsChild(doc, before) && !ColumnGroupOps.IsParent(doc, before) &&
            doc.MoveColumn(column, before)) column = before;
        _session.ChooseCell(Math.Max(0, _session.ActiveRow), column);
        Rebuild();
        FocusActiveCell();
        FlushSave();
        StatusText.Text = Localizer.T("plog.added");
        AppLog.Write("table", $"progress column added at {column + 1}");
        return Task.CompletedTask;
    }
}
