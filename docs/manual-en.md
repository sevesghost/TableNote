# TableNote User Guide 2.10.0

TableNote is a spreadsheet-style task list, similar to Excel, that reminds you when a task is due and can remind you in advance.

---

## 1. Getting started

1. Double-click `TableNote.exe`. You will see a light-yellow table with 4 columns: **Title, Details, Status, Due**. The interface is in English by default; switch to Thai in **View → Language** (see section 11).
2. Click any cell and start typing. TableNote **saves automatically** about 1.5 seconds after you stop typing, so you never need to save by hand.
3. Only one TableNote window can be open at a time. If you launch it again, the existing window is used.
4. While you edit the table, TableNote has an icon on the taskbar and a **TableNote** icon in the system tray in the corner of the screen. In wallpaper mode (section 8) only the tray icon remains.
5. The toolbar has one row of everyday buttons: **+ Row**, **− Row**, **+ Column**, **Colors**, **Hide done rows**, **Sort by due**, **A−** / **100%** / **A+**, **Export** and **Wallpaper**. The status bar at the bottom right has the zoom slider (see section 12). Everything else is in the menu bar: **File** (copy, export, export image, print, set as wallpaper), **Table** (colours, rows, columns, sort, add alert box), **Column**, **Row**, **View** (hide done, sort, zoom, language, year format, and **System**: always on top, lock position, launch at sign-in, mute reminders) and **Help** (help, change log).

> **Reminders work only while TableNote is running**
>
> - Clicking the main window's close button (X) does **not** quit TableNote. It minimizes to the tray icon and keeps reminding you. A message explains this the first time.
> - If there is no TableNote icon in the tray (for example, the system could not create it), clicking X really quits, and you won't get reminders until you open it again.
> - To bring the window back, click the tray icon or choose **Edit table**.
> - To really quit, choose **File → Exit TableNote**, or right-click the tray icon and choose **Quit**. You won't get reminders until you open TableNote again. (**File → Close window** does the same as X.)

**Activity bar (2.6.0).** The slim bar at the bottom of the window tells you what TableNote is doing: a moving progress bar while it exports, saves a picture, prepares pages to print or draws the wallpaper; "Saving in a moment…" right after an edit; otherwise the last thing it did and when, plus the time it last saved note.json. The dot is green when all is well, yellow while it works, orange for something worth knowing (for example "did not respond for 3.2 s while saving note.json") and red when something failed. **History** lists what it did lately, newest first, and **Open folder** opens the folder with `tablenote.log`. Click **✕** to hide the bar; **View → Activity bar** shows it again.
> - We recommend turning on **View → System → Launch at sign-in**. TableNote then starts hidden in the tray every time you sign in. If you last used wallpaper mode, it puts the table on the wallpaper again instead.
> - For in-app help, choose **Help → Help** in the menu bar or **Help** from the tray menu.

## 2. Adding tasks

| To do this | Button or menu | Shortcut |
|---|---|---|
| Add a row | `+ Row` | F5 |
| Delete a row (asks first if it has text) | `− Row` | F6 |
| Add a column | `+ Column` | F7 |
| Delete a column (asks first if it has text; the Due column can't be deleted) | **Table → − Column** | F8 |

**Working with cells (like Excel, 2.6.0)**
- A click **selects** a cell: it turns gold and the formula bar above the table shows its address (B3) and its whole text. Typing **replaces** what is in the cell. To change the text that is there, **double-click** the cell or press **F2**; the caret is at the end. **Esc** puts the text back, **Enter** keeps it and moves down, **Tab** moves right.
- **Drag** across cells (or Shift+click, or Shift+arrows) to select a block. **Delete** clears it, **Ctrl+C** copies it, **Ctrl+X** cuts it, **Ctrl+V** pastes. **Ctrl+A** or a click on the top-left corner of the table selects every cell; a click on an empty spot clears the selection. Right-click a cell for the same commands.
- The **formula bar** is for reading and editing long text: click it, change the text, press Enter (Esc puts it back, Alt+Enter adds a line). It does not calculate.
- **Ctrl+F** (or **Table → Find…**) finds text: every cell that has it turns yellow, the current one is selected; Enter / Shift+Enter (or F3 / Shift+F3) go to the next / previous one; Esc closes the find bar.

**Whole rows and columns (2.6.0)**
- Click a **row number** to select the whole row, or a **column header** to select the whole column. Drag along the numbers or headers, or Shift+click, to select several.
- **Right-click** the selected row numbers: **Insert N rows above / below**, **Delete N rows**, **Insert copied rows**. On column headers: **Insert N columns left / right**, **Delete N columns**, **Insert copied columns**. On a cell: **Insert ▸** and **Delete ▸** for its rows or columns, and **Insert copied cells**. N is how many are selected. Deleting asks first when there is text; F6 and F8 delete every selected row or column.
- **Insert copied**: copy whole rows (or columns) with Ctrl+C, select where they should go, right-click → Insert copied. Rows come back with their row colour, highlight, repeat and advance reminders; columns with their name, type, choices and width. A copied status or reminder-date column becomes a plain text column (the table keeps one of each). Text copied from Excel goes in as new rows.
- **Move rows**: drag the faint **⋮⋮** grip at the left of a row number. When several rows are selected, they move together.
- **Rename a column**: double-click its header (or select it and press F2), type the name, press Enter. Esc keeps the old name.

Steps
1. Click **+ Row** or press F5.
2. Enter a **Title**, which is the name shown in the reminder window, and add **Details** if you like.
3. Pick a **Status** from the list. There are 3 values: `Not started`, `In progress`, `Done`.
4. Set the **Due** date and choose whether the task **repeats** (see the next section).

TableNote stores the status in your file as one of 3 language-neutral codes, `todo` (Not started), `doing` (In progress) and `done` (Done), and translates it only for display, so switching the language never changes your data or a task's status.
- When an older file is opened, only the standard labels are converted: `ยังไม่เริ่ม`, `ยังไม่เสร็จ` and `todo` become `todo`; `กำลังทำ` becomes `doing`; and `เสร็จ`, `เสร็จแล้ว`, `done` and `complete` become `done`. Other words, such as `completed`, `✓` and `✔`, are kept as typed but still count as done.
- A status you type yourself is kept exactly as you typed it. It counts as done only if it exactly matches one of these words: `เสร็จ`, `เสร็จแล้ว`, `done`, `complete`, `completed`, `✓`, `✔` (any letter case). Anything else counts as not done.

A status left empty is saved as empty, is shown as `Not started` (or `ยังไม่เริ่ม` in Thai), and counts as not done. TableNote doesn't fill it in for you.

Phrases such as `ไม่เสร็จ` or `เสร็จไม่ทัน` ("not finished", "late") **do not count as done**, so the task keeps reminding you as usual.

You can rename every column header, including "Status" and "Due", because TableNote remembers each column's role rather than reading its name. The Due column **can't be deleted** because reminders use it; trying to delete it shows a message. If a file has no Due column, a message appears right away saying reminders won't work.

A table can have up to 1,000 rows (raised from 200 in 2.3.0) and 30 user-added columns (system columns may add a few more). Each cell holds up to 2,000 characters.

## 3. Setting due dates and repeating tasks

The **Due** cell has 5 parts, side by side:

1. **Date box**: click it and pick a day from the calendar.
2. **Time box**: type a time as `HH:mm`, for example `14:30`. If you leave it empty, `09:00` is used.
3. **Repeat box**: choose `None`, `Daily`, `Weekly` or `Monthly`. Repeating tasks show 🔁 in front of the cell.
4. **📅 button**
   - Click: if the cell already has a date, the calendar opens so you can pick one. If the cell is empty, the due time is set to 1 minute from now right away (the calendar doesn't open). Use this to test that reminders work.
   - Hold Shift and click: sets the due time to tomorrow at 09:00.
5. **⏰ button**: sets advance reminders (see 3.1). Once set, it shows how many, for example ⏰2.

A ⚠ in front of the cell means TableNote can't read the due date in that cell, so that task won't remind you. Set the date again from the calendar.

### 3.1 Advance reminders ⏰

1. Click the ⏰ button in the task's Due cell.
2. Tick **15 minutes before**, **1 hour before**, **1 day before**, or enter a **Custom:** number and pick minutes / hours / days, then click **Add**.
3. Click **Save**.

Good to know
- You can set up to **5 per task**. Duplicate values count once, and an advance reminder can be at most 30 days before.
- **The on-time reminder is always there.** You don't need to add it.
- Reminder times that have already passed when you set them are skipped and don't pop up right away. For example, setting "1 day before" on a task due in 2 hours.
- A task that is already overdue (for example, when you turn on your computer) only gives the **Due now** reminder. Missed advance reminders don't pop up.
- For a repeating task, the next occurrence gets the same advance reminders.
- If you set an advance reminder by mistake, press Ctrl+Z to undo it.
- Changing advance reminders (even clicking Save without changing anything) **doesn't clear earlier acknowledgements**, so tasks you already acknowledged won't pop up again. Acknowledgements are cleared when you edit the due date, or when you change a `Done` task back to not done. Reminders are then recalculated from that moment: advance reminders that have already passed don't pop up, but if the due time has passed, you get the Due now reminder.

**How repeating tasks work**: when you change the status to `Done`, either from the status list or with the button in the reminder window, the original row is kept as history and TableNote inserts a row for the next occurrence below it, with the status `Not started`.
- `Monthly`: if the next month doesn't have that day, the last day of the month is used, then the original day comes back in months that have it. For example, Jan 31 → Feb 28 → Mar 31.
- If the due date has only a date and no time, the next occurrence also has only a date.
- When you change the repeat setting, the 🔁 appears or disappears right away, and Ctrl+Z can undo it.
- The repeat setting is saved in your file as a code, like the status. When a file is opened, both the old Thai values and the English labels are converted to codes, so switching the language doesn't change it.
- Pasting from Excel doesn't create next occurrences.
- If the table is already full (1,000 rows), the next occurrence can't be created and a message tells you so.

**Pasting dates from Excel**: TableNote reads many formats, such as `2026-11-20 14:30`, `20/11/2026 14:30`, `5/1/2026 9:00` or `2026-11-20`. It always reads them as **day/month/year** (`5/1/2026 9:00` is 5 January 2026 at 09:00), whatever language or calendar your computer uses. Single-digit hours and seconds are fine. With no time, 00:00 is used. If you enter a Buddhist Era year, such as `09/11/2569`, TableNote converts it to 2026 for you. Dates with a month name (`5 Jan 2026`, `5 ม.ค. 2569`) and two-digit years (`5/1/26`) work too; a two-digit year is read as the C.E. or B.E. year nearest to today.

When you change the due date with the calendar, the time box or the 📅 button, that task's snoozes and acknowledgements are cancelled, and reminder times (both advance and on-time) are recalculated immediately.

The **Sort by due** button puts the tasks closest to their due time first. Tasks with no due date go to the bottom of the table.

## 4. What to do when a reminder appears

TableNote checks tasks about every 30 seconds, so a reminder appears within roughly half a minute of its set time. Tasks marked `Done` don't remind you.

When the time comes, you get the **Windows notification sound** and a yellow window on top of everything. This window **doesn't take focus**, so you can keep typing in whatever you're doing. If several tasks are due at the same time, they are listed together in one window. From 2.3.0 there is only ever one reminder window: reminders that come in while it is open are added to its list instead of opening a new window.

Each task shows what kind of reminder it is:
- **⏰ Due in 15 minutes** (or 1 hour, 1 day, and so on) is an advance reminder.
  - If it pops up late, for example because you just opened TableNote, it shows the real time left, such as **Due in 7 minutes (…) — missed at …**.
  - If you leave an advance reminder window open until the due time, the text changes to **Due now** and the sound plays once more. The buttons then apply to the on-time reminder.
- **🔔 Due now** is the on-time reminder. If it is very late, it adds "— missed at ...".
- If one task has several reminders due at the same time, it appears only once, using the time closest to the due time.

Each task in the reminder window has its own buttons:

| Button | What it does |
|---|---|
| **Snooze 10 min** | Snoozes only that reminder for that task; it reminds you again in 10 minutes. TableNote remembers the snooze even if you quit and reopen it. If you snooze an advance reminder past the due time, it merges into the on-time reminder. |
| **Done** | Sets the task to `Done` and stops reminding. If the task repeats, a row for the next occurrence is created. |
| **Acknowledge** | Won't remind again for this reminder time (and any earlier advance reminders), for that task only. If an on-time reminder is still to come, you'll still get it at the due time. |

At the bottom of the window are buttons that apply to every task still in the window. They **work differently**, so choose carefully:

| Button | What it does |
|---|---|
| **Close (acknowledge all)** (with a single task it reads **Close (acknowledge — don't remind again for this time)**) | **Acknowledges** every task still in the window, the same as clicking Acknowledge on each one. |
| **X** at the top-right of the window | **Snoozes 10 minutes**. Tasks still in the window remind you again in 10 minutes. |

> If you haven't done the task yet and want another reminder, click **X** or **Snooze 10 min**. Don't click **Close** or **Acknowledge** on an on-time reminder, because it won't remind you again until you change the due date.
>
> If you change a task to `Done` in the table while the reminder window is open, it disappears from the reminder window within a few seconds.

To turn off the sound, choose **View → System → Mute reminders**. The reminder window still appears as usual.

The yellow reminder window appears even when Windows notifications are turned off (for example, in Focus mode).

**Reminder sound** (2.6.0): **View → System → Reminder sound…** sets the sound and how loud it is. Pick the Windows warning sound (as before), another Windows sound (calendar, alarm 1–10, ring 1–6, chimes…) or your own .wav file with **Choose .wav…**, move the volume slider (50 % unless you change it) and press **▶ Test** to hear it. Above 50 % TableNote asks whether you are sure, because a loud reminder can startle people nearby; **No** puts it back to 50 %. **Mute reminder sounds** turns the sound off; the reminder window still opens.

## 5. What the colors mean

| Row color | Meaning |
|---|---|
| **Light red** | Overdue |
| **Dark yellow** | Due today, but the time hasn't come yet |
| **Pale gray** with strikethrough and faded text | Done |
| Normal light yellow | Not due yet, or no due date |

You can also give a row its own colour or a highlight: right-click the **row number** and choose a colour (8 pastel colours, or none), **Highlight**, or **Clear**. These follow the row when you move or sort it. Due-date colours still apply when a row has no custom colour.

Tick **Hide done** to hide rows that are done, and untick it to show them again.

## 6. Pasting from Excel and copying out

- **Paste from Excel**: copy a range from Excel or Google Sheets, click the cell where pasting should start, then press Ctrl+V. The data spreads across cells for you. Up to 256 KB can be pasted at a time. Pasted data is plain text, and formulas are not calculated. When **Hide done** is on, pasted lines go into the rows you can see; hidden done tasks are skipped.
- **Copy table** copies every cell without the column headers.
- **Copy with headers** copies the whole table with the headers as the first row.
- **Ctrl+C** copies only the selected cells (drag or Shift+click to select several, Ctrl+A for all). A status is copied as its label, as you see it.
- **Ctrl+V** with one cell selected pastes from that cell; a single value copied from anywhere fills every selected cell.
- Copied data is plain text, ready to paste into Excel.

## 7. Undo

Press **Ctrl+Z** to undo, and **Ctrl+Y** or **Ctrl+Shift+Z** to redo — or use **Table → Undo / Redo**, which also shows what will be undone ("Undo: Delete rows"). Up to 100 steps are kept.

Each of these is undone one step at a time:
- Typing in a cell (one step per edit, counted when you press Enter or click out of the cell)
- Editing a column header
- Pasting from Excel (the whole paste is one step)
- Adding or deleting rows and columns (F5 to F8), including several at once and Insert copied, from any menu
- Moving a column or a row
- Column settings, and a row's colour or highlight
- Changing the status, including clicking **Done** when it creates the next occurrence (one step)
- Setting the due date, repeat, and advance reminders

**While you are typing in a cell**, Ctrl+Z first undoes characters in that cell. After you leave the cell, Ctrl+Z undoes the whole edit.

Undo is tied to the row itself, not its position, so it stays correct even after you click **Sort by due**.

**Not undoable**: snoozes, acknowledgements, hiding done tasks, muting, and the window position.

## 8. Window modes and wallpaper mode

- **Always on top** (View → System) keeps the window above all others.
- **Lock position** (View → System) stops the window from being dragged. Unlock it first to move it.
- **Wallpaper** (toolbar, or File → Set as wallpaper; Windows only) puts the table on your desktop wallpaper, full screen. Your own wallpaper stays, with a card on it holding the alert boxes and the table, where the window was and at the window's size at most (rows that don't fit are counted as "+ N more rows"). Only the monitor the window is on changes. The editor goes to the tray, and the picture is redrawn when the table changes, when a task turns overdue or due today, and on a new day. This replaces Pin to desktop from earlier versions.

**5 ways to get back to editing from wallpaper mode** (your own wallpaper comes back at once)
1. Click the **TableNote** tray icon.
2. Right-click it and choose **Edit table**.
3. Press **Ctrl+Shift+E**.
4. Launch TableNote again.
5. Run `TableNote.exe --edit`.

Good to know
- **Quit** in the tray menu puts your own wallpaper back too; wallpaper mode stays on, and the next start draws the table again. Signing out with **Launch at sign-in** on keeps the table on the wallpaper (it is redrawn at sign-in); with it off, your wallpaper is put back.
- A slideshow is started again when you leave wallpaper mode. **Windows spotlight** can't be turned back on by a program, so TableNote asks first; when you leave, today's spotlight picture stays as a fixed picture (turn spotlight on again in Settings › Personalization › Background).
- If you pick another wallpaper while the table is on it, TableNote keeps yours. A wallpaper fixed by your organization is not changed.
- TableNote keeps a copy of your wallpaper in `%LOCALAPPDATA%\TableNote\wallpaper\` before it changes anything, so it can put it back even after a crash.

The tray menu has **Edit table**, **Help**, **Log**, **Export…**, **Language**, zoom, **Move to center** and **Quit**. If the window ends up off-screen, choose **Move to center**. Closing the main window minimizes it to the tray; the only way to really quit is **Quit**.

## 9. Keyboard shortcuts

| Key | What it does |
|---|---|
| F5 | Add a row |
| F6 | Delete the selected rows |
| F7 | Add a column |
| F8 | Delete the selected columns |
| Click a row number / header | Select the whole row / column (drag or Shift+click for several) |
| Double-click a header / F2 | Rename the column |
| Alt+Shift+← / → | Move the active column left / right |
| Alt+Shift+↑ / ↓ | Move the active row up / down (skips hidden rows when Hide done is on) |
| Click / drag | Select a cell / a block |
| Typing | Replace the selected cell's text |
| Double-click / F2 | Edit the cell's text (Esc puts it back) |
| Arrows / Tab / Shift+Tab | Move to the next cell (Shift+arrows grow the block) |
| Enter | Keep the edit and move to the cell below |
| Shift+Enter | Move to the cell above |
| Delete | Clear the selected cells |
| Ctrl+A | Select every cell (also: the top-left corner) |
| Ctrl+C | Copy the selected cells, without headers |
| Ctrl+X | Cut the selected cells |
| Ctrl+V | Paste text or a table from Excel |
| Ctrl+F / F3 / Shift+F3 | Find / next / previous |
| Ctrl+Z | Undo (see section 7) |
| Ctrl+Y or Ctrl+Shift+Z | Redo |
| Shift+click | Select several cells |
| Shift+click 📅 | Set the due time to tomorrow at 09:00 |
| Ctrl+Shift+E | Back to editing from wallpaper mode (Windows) |
| Ctrl++ / Ctrl+− / Ctrl+0 | Zoom in / zoom out / back to 100% (see section 12) |
| Ctrl+mouse wheel | Zoom in or out (see section 12) |
| Ctrl+Home / Ctrl+End | Go to the first cell / the last cell of the last row |

## 10. FAQ

**Where is my data stored?**
- On Windows: `%APPDATA%\TableNote\note.json`. To open the folder, type `%APPDATA%\TableNote` in the File Explorer address bar.
- On Linux: `~/.local/share/TableNote/note.json`.
- Hover over the status bar at the bottom of the window to see the actual file path.

**Can I use a file from an older version?**
Yes. TableNote adds the Status and Due columns for you, and your existing data is kept. Tasks from an old file get on-time reminders only, until you add ⏰ reminders. Before the first save in a newer format, TableNote backs up the original file in the same folder, named after the file's version: `note.v2.bak` for 1.x/2.0, `note.v3.bak` for 2.1.0, and `note.v4.bak` for 2.2–2.3 files (format version 4). Existing backups are never overwritten; if the name is taken, a date and time is added, for example `note.v3.20261109141500.bak`. A 2.3.x build can still open a 2.4.0 (v5) file: it does not reject it or drop the new fields, but it will not show column settings or row colours.


**How long does TableNote take to open on my PC?**
The first line of **History** in the activity bar says how many rows were opened and how long the start took. `tablenote.log` (next to `note.json`) has the details since 2.6.1, one line per start, for example `start timeline (ms after the process started): code 90 ms · ui ready 300 ms · splash drawn 420 ms · table built 500 ms · editor shown 720 ms · editor opened 900 ms · editor ready 950 ms · editor drawn 960 ms`. If a start is slow, send that line with your question: it shows which step took the time.

**If the reminder settings in my file are wrong, will TableNote delete my table?**
No. If a value in `reminders` has the wrong type (for example, `"offsets": ["15"]`), TableNote drops only that value, keeps the rest of the table, and records it in `tablenote.log` next to `note.json`.

**It says "The save file couldn't be read" and the table is empty. What do I do?**
Your data is still there. TableNote moved the original file to a `.bak` copy in the same folder.

**It says note.json was larger than 8 MB. What happens?**
Your data is still there. If TableNote opened a file larger than 8 MB (raised from 2 MB in 2.3.0), it first copied the full file to `note.overlimit-<time>.bak` in the same folder and opened the table within the limits. If a save would make `note.json` larger than 8 MB, the last saved file is left unchanged, the current table is copied to `note.overlimit-<time>.bak`, and a message tells you so. Remove some text to save again.

**It says the table is full, or the file has more rows than the limit. What happens?**
- When the table reaches 1,000 rows, you can't add more rows (including next occurrences of repeating tasks) and a message tells you so. Delete or move old rows to make room.
- If a file has more rows than the limit, TableNote first copies the full file to `note.overlimit-<time>.bak` in the same folder (for example `note.overlimit-20261109153000.bak`; never deleted automatically), then opens the first 1,000 rows and shows a message.

**How do I restore from a .bak file?**
1. Right-click the tray icon and choose **Quit** to close TableNote completely.
2. Open the `%APPDATA%\TableNote` folder.
3. Find `note.json.bak`, a file with a date and time in its name such as `note.json.20261109153000.bak`, `note.v2.bak` (data from 1.x/2.0), `note.v3.bak` (data from 2.1.0) or `note.v4.bak` (data from 2.2–2.3), and pick the one you want.
4. Rename the current `note.json` to something else to keep it, for example `note-new.json`.
5. Copy the `.bak` file you picked and rename the copy to `note.json`.
6. Open TableNote again. If it still says the file can't be read, that file is really damaged; try another .bak file.

**Are backup files kept forever?**
Not all of them. From 2.3.0, TableNote keeps only the 5 newest `note.json*.bak` files (backups made when the save file couldn't be read or was too big). When a new one is made, the oldest is deleted. If you want to keep one of these, copy it to another folder.

Version backups (`note.v2.bak`, `note.v3.bak` and so on) and the full backup made when a file has more rows than the limit (`note.overlimit-<time>.bak`) are never deleted automatically and don't count toward the 5.

If two time-stamped backups would get the same name, TableNote adds `-1`, `-2` and so on to the end of the new file's name, so an existing backup is never overwritten.

**Why can't it save?**
The status bar shows "Couldn't save" with the reason, for example the file is locked by another program. Close any program that might have the file open, then edit any cell again so TableNote saves again.

**I deleted something by mistake. Can I undo it?**
Yes. Deleting a row (F6), deleting a column (F8) and clearing text in a cell can all be undone with Ctrl+Z (up to 100 steps; undo history is lost when TableNote quits).

**Why doesn't it remind me again after I click "Close"?**
**Close** and **Acknowledge** both mean you've seen it, so that reminder time won't remind you again. To get another reminder, change the due date. Next time, if you're not ready yet, click **X** or **Snooze 10 min** instead.

**Why does it still remind me when the status says "ยังไม่เสร็จ" (not done)?**
That's expected: that phrase means not done (from 2.3.0 it is converted to the not-done status when the file is opened). When the task is finished, choose `Done` from the list.

**Where can I see the version?**
Choose **Help → Help** in the menu bar, or right-click the tray icon and choose **Help** or **Log**. The version is shown at the top, for example TableNote 2.3.0.

**Why is TableNote still running after I close the window?**
That's by design, so reminders keep working. TableNote stays in the tray. To really quit, right-click the tray icon and choose **Quit**.

**I switched the language or zoom and it's back to English / 100%. Why?**
Language and zoom are saved in `settings.json` next to `note.json` (on Windows, `%APPDATA%\TableNote\settings.json`). If that file is damaged or missing, TableNote goes back to English and 100% zoom. Your tasks in `note.json` aren't affected; just choose the language and zoom again.

**Can I export the table to a txt or Excel file?**
Yes: use **Export** and choose .txt, .csv or .xlsx (see section 13). You can also use **File → Copy with headers** and paste into Excel.

## 11. Changing the language

- The interface is in **English** by default for everyone, including people upgrading from an older version. Once you choose a language, TableNote remembers it.
- To switch, open **View → Language** in the menu bar, or **Language / ภาษา** in the tray menu, and choose **English** or **ไทย**.
- The change applies right away, without restarting TableNote. A reminder window that is already open stays in the old language until you close it.
- The language you choose is saved in `settings.json`, next to `note.json`, so TableNote remembers it next time. Switching the language doesn't change `note.json`.
- Changing the language changes only the interface text. Your table data, statuses and repeat settings don't change: statuses and repeat settings are stored as codes and only their labels are translated (see section 2). Text you typed yourself, including column headers you renamed, stays as you typed it.
- If `settings.json` is damaged or missing, TableNote goes back to English.
- **View → Year format** chooses the year you see and the year in exported files. **Auto** follows the language (Thai shows the Buddhist year, English the Christian year). **Buddhist Era** and **Christian Era** force that year. A line in the menu says this changes display and exported files only: `note.json` and `logs/<row id>/yyyy-MM.json` stay Christian Era (`yyyy-MM-dd`), so sorting and another computer stay the same. You can still type either year in Due: a year from 2400 up is treated as Buddhist and 543 is subtracted (2569 becomes 2026) before it is saved.

## 12. Resizing the display (zoom)

- The status bar at the bottom right has the same kind of control as Excel: **−**, a slider, **+**, and the current percent.
- Drag the slider to zoom. **100% is the middle.** The left half is 10–100%, the right half is 100–400%. The zoom snaps by 10% while you drag, and it sticks on 100% when the thumb passes close to the middle.
- **−** and **+** go to the next multiple of 10. From 85%, **+** goes to 90% and **−** goes to 80%. Ctrl++ / Ctrl+− and Ctrl with the mouse wheel add or subtract 10 (from 85%, Ctrl++ goes to 95%).
- Click the percent and type an exact size, for example **85** or **๘๕**, then press Enter (or click somewhere else). **5** becomes 10% and **900** or a longer number becomes 400%. Press **Ctrl+0** to go back to 100%. The toolbar **A−** / **100%** / **A+** buttons, **View**, and the tray menu do the same thing as **−** / **+**.
- Zoom scales the alert boxes and the table together (text, row heights, column widths, padding and borders), so the layout keeps its shape and the text stays sharp. The menu, the toolbar and the status bar keep their size. The table on the wallpaper uses the same zoom.
- The zoom level is saved in `settings.json`, next to `note.json`, so TableNote remembers it next time, including a size that is not a multiple of 10. If `settings.json` is damaged or missing, or the saved zoom is outside 10–400%, the zoom goes back to 100%.

## 13. Exporting the table

Click **Export** on the toolbar and choose a format:

| Format | What you get |
|---|---|
| **Text (.txt)** | Plain text with columns separated by tabs. Tabs and line breaks inside a cell become a space. |
| **CSV (.csv)** | Comma-separated values, for Excel, Google Sheets and other programs. |
| **Excel (.xlsx)** | An Excel workbook you can open directly in Excel. |

- All three formats support Thai text.
- **.xlsx**: a cell is saved as a number only if Excel would show it back exactly as you typed it, character for character, for example `12`, `-5` or `3.25`. Values such as `+3.5`, `12.50`, `-0`, `007`, `1e5` and numbers with more than 11 digits before the point, such as a 13-digit Thai ID (Excel would show `1.10370E+12`), are saved as text, so they never change. All other cells are saved as text, with no formulas.
- **.csv and .txt**: a cell that starts with `=`, `+`, `-`, `@`, a tab or a line break gets a `'` in front, so Excel doesn't treat it as a formula. Plain numbers such as `-5` or `+3.5` stay as numbers.
- Status labels and repeat settings in the exported file follow the language currently selected, for example `Done` and `Weekly` in English, or `เสร็จแล้ว` and `ทุกสัปดาห์` in Thai. A status you typed yourself is exported as typed.
- An empty status is exported as `Not started` in English or `ยังไม่เริ่ม` in Thai, the same as it appears on screen.
- When **Hide done** is ticked, only the rows you can see are exported. To export the done tasks too, tick **Include completed tasks** in the export window.
- Due dates are written as text in the format `yyyy-MM-dd`, or `yyyy-MM-dd HH:mm` when the task has a time. The year follows **View → Year format**. The default (Auto, English) is the Christian year. It is the Buddhist year when you choose Buddhist Era, or when Auto is on and the language is Thai. It is never `dd/MM/yyyy` and never an Excel serial. `note.json` stays Christian Era.
- The first row of the file is the column headers, followed by your rows in the order shown on screen.
- The suggested file name is `TableNote-YYYY-MM-DD`. You choose the folder in the save dialog. The default format in the dialog is Excel (.xlsx). **Export…** in the tray menu opens the editor first (in wallpaper mode, your own wallpaper comes back).


## 14. Moving columns and rows, column settings, row colours

**Columns**
- Drag the **⋮⋮** grip on the left of a column header to move that column, or right-click the header and choose Move left / right / to first / to last, or press **Alt+Shift+←** / **Alt+Shift+→**.
- Right-click the header and choose **Delete this column…** to remove it. TableNote always asks for confirmation. The Due column cannot be deleted.
- Right-click the header and choose **Column settings…** to change the name, width, and type:
  - **Text** (default), **Number**, **Choice** (a drop-down; type one option per line), **Check** (✓), **Days counter**, or **Progress log**.
  - Changing the type does not change the text already in the cells. (An empty column that becomes a days counter starts counting today in the rows that are not done.)
  - Status and Due columns can only change name and width.

**Days counter (2.6.0)**
- **Table → Add days counter column** adds a "Days" column just before the status column. Each cell keeps the day the work came in and shows how many days ago that was: "Today", "1 day", "150 days". Rows that are not done start today; a row you add later starts on the day you add it.
- A row set to **Done** stops counting and shows how long it took, for example "42 days ✓".
- Click a days cell (or press **Space**) to open its pop-up. It shows how long the work has been open, from which date to which, the **Start date** (pick another day, or **Today**), the status and since when, and the last update.
- Below that is the row's history, newest first: status changes, edits of the row, and progress notes, each with its date, time and the day since the start ("141 days after the start"). Type a note such as "called the client, documents come Friday" and press **Enter** (or **Add note**). To change a note, click **Edit** next to it (or double-click the note), change the text and press **Enter** or **Save**; **Esc** or **Cancel** puts the old text back. The note keeps the date and time it was written and shows when it was edited ("Edited 21/11/2026 08:05"). If you edit another note, add a note or close the pop-up while a note is open, the change you typed is kept. To delete a note, click **✕**, then **Delete?**.
- History starts on the day the table gets a days column. Changes to one cell within 10 minutes count as one entry, and typing a new row's first values is not listed (its status changes are). Undoing an edit with Ctrl+Z is listed as another change; notes are not part of Ctrl+Z.
- Exports and Copy give the start date (`yyyy-MM-dd`). Image export, print and the wallpaper show the days.

**Progress log (2.9.0)**
- **Table → Add progress log column** adds a "Progress" column just before the status column. **Column settings… → Progress log** does the same for a column you already have. The cell shows a short summary, for example "📝 12 · latest 10 Dec". Click it, or press **Space**, to open the log.
- The pop-up matches the days counter. Type what was done in the box at the top and press **Enter** to add today's entry. Entries are newest first, the date is shown once per day, with a thin week line and light stripes. Columns: the day since the row's start (from the days counter; blank if there is none), what was done, a coloured status (**Continue** / **Waiting** / **Blocked** / **Done**) and notes, which stay hidden until they have text. **Edit** (or a double-click) changes the date, the text and the notes; changing the date moves the entry into that month's file. **✕** then **Delete?** removes an entry.
- **‹ ›** moves by month. The list shows only months that have entries, with the count. A past month is faded until you click **Edit**. **Search all months** looks through every month. **CSV** and **Excel** export the month in the heading.
- Files are `logs/<row id>/2026-12.json` next to `note.json`. Deleting a row keeps them (the question says so). They are not undone with Ctrl+Z. Image export, print and the wallpaper show the same summary as the cell.

**Rows**
- Drag the **row number** to move the row, or right-click it and choose Move up / down / to top / to bottom, or press **Alt+Shift+↑** / **Alt+Shift+↓**. When **Hide done** is on, these moves skip hidden rows.
- Right-click the row number to set a colour (8 colours, or none), toggle **Highlight**, or **Clear** the style. The style stays with the row when you move or sort it, and is saved immediately.

Moving columns or rows, deleting a column, changing column settings, and changing a row's colour or highlight can all be undone with **Ctrl+Z**.

## 15. Alert boxes

**Table → Add alert box** adds a box. The alert panel above the table is hidden while there are no boxes and appears with the first one; its **+ Alert** adds more. Each box has a title and a text you can edit. **Delete** asks for confirmation, then removes that box. This can't be undone. Drag the **⋮⋮** grip to change the order, or use **Up** and **Down** — those buttons work without dragging and can be reached with the keyboard. The boxes and their order are saved in `note.json` and are still there after you close and open TableNote. They are separate from due-date reminders. Ctrl+Z does not undo alert-box changes.

## 16. Exporting an image and printing

**Export an image**
1. Choose **File → Export image**.
2. Choose **PNG (.png)** or **JPEG (.jpg)** and pick a folder. The suggested file name is `TableNote-YYYY-MM-DD`.

**Print** (sending to a printer works on Windows only)
1. Choose **File → Print**. A **Print preview** window opens.
2. Click **Print** to send it to the printer, or **Close** to cancel.

**Good to know**
- The image and the printout show only the table. The toolbar, the selected cell and the buttons in cells are not included.
- Header colours, row-number colours, status colours, row colours and per-cell colours are kept. A cell colour replaces the row colour, and a row colour replaces the status colour, the same as on screen.
- The ⚠ and ⏰ marks appear as on screen. Dates are shown as `dd/MM/yyyy`, as on screen.
- Only the rows you can see are included. When **Hide done rows** is ticked, done tasks are left out. Collapsed columns are left out too (.csv and .xlsx exports still contain every column).
- A table wider than the page is scaled down to fit the page width. A long table continues on the next page, breaking between rows, and the column headers repeat on every page.
- When there are several pages, they are combined into one file and printed in one job.
- Text in the print preview can look slightly blurrier than the real printout. The printed page is sharper.
- Zoom does not change the image. Export image and Print work while you are editing the table, and they do not change `note.json`.

**Limitations in this version**
- Only A4 paper is supported. Set margins and colour or black-and-white printing in the Windows print dialog.
- If no installed program can print PDF files through Windows (for example, when Edge opens PDFs), each page is printed separately and the print dialog may open once per page.
- A single row taller than a page continues on the next page and may be cut in the middle of a line.
- Print files stay in `%TEMP%\TableNote-print` until TableNote is opened again or you print again.
- The printout is an image. If you print to PDF, you cannot copy or search the text in the file.
- A very wide table is scaled down so much that the text becomes very small.
- The exported image has screen resolution. For a sharp printout, use **Print** in TableNote.
- The text colour of row numbers and the background colour of the whole table are not included in the image or printout yet.

## 17. Drawing on the table, layers and pictures

Click **Draw** on the toolbar (or **Table → Draw on the table**). A drawing bar shows under the toolbar, and you write and draw straight on the table with the mouse, a pen or a finger. Click **Done** or press **Esc** to go back to editing the table; what you drew stays on the table.

| Tool | Key | What it does |
|---|---|---|
| **Pen** | P | Draws freehand. |
| **Eraser** | E | Erases the lines it passes over on the active layer. The eraser end of a stylus erases too. |
| **Ruler** | R | Drag from the start to the end for a straight line. Hold **Shift** to keep the angle on 15° steps. |
| **Move** | M | Drag a picture to move it; drag its bottom-right corner to resize it (Shift: any shape). **Delete** removes it. |

- **Colour:** click a swatch, or type `#RRGGBB` and press Enter. **Size:** 1–60 (the eraser has its own size).
- **Sharpness 0–100 %:** how clear the active layer is: 100 % clear, 50 % half faded, lower still fainter. It applies to the whole layer (drawing and pictures) at once, each layer has its own, and the layer's name shows it when it is below 100 %.
- **Clear all** empties the active layer after asking. **↩ / ↪** or **Ctrl+Z / Ctrl+Y** undo and redo the drawing while drawing is on.
- The mouse wheel still scrolls the table; the drawing moves with it. It stays where it was drawn on the table: moving, sorting or hiding rows does not move it.

**Layers.** The bar lists the layers. Tick or untick a layer to show or hide it; click its name to draw on it. **+ Layer** adds one (up to 10), **Rename** and **Delete layer** change the active one. When drawing is off, **View → Note layers** shows or hides each layer, or all of them.

**Pictures on a layer.** **+ Picture** puts a PNG, JPEG, BMP, GIF or WebP picture on the active layer; use **Move** to place and size it.

**Pictures in cells.** Right-click a cell and choose **Insert picture in cell…** (or **Table → Picture in the selected cell…**). The cell gets a **Picture ▾** button and shows the picture under its text; click the button (**Picture ▸**) to hide it and again to show it. Click the picture to see it whole. Right-click the cell for **Change picture…**, **Show / Hide picture** and **Remove picture…**.

Everything is saved by itself in `layers.json` next to `note.json`; the pictures are copied into the `images` folder beside it. Layers and cell pictures are not included in image export, print or the wallpaper yet.

## 18. Calendar

Click **Calendar** on the toolbar (or press **F9**, or **Table → Calendar…**, or **Calendar** in the tray menu). The calendar shows a month; every task with a due date is on its day, with its time and title, coloured like the table:

| Colour | Meaning |
|---|---|
| Light red | Overdue |
| Yellow | Due today |
| Faded, struck through | Done |
| 🔁 in italics | A coming round of a repeating task (added to the table when the round before is done) |

Point at a day or a task to see its details: status, repeat, advance reminders, the row number and the detail text. ◀ ▶ (or PageUp / PageDown) change the month, **Today** (or Home) comes back to today.

**Filling in a day.** Click a day. A pop-up table opens with the tasks due that day — they are the same rows as in the main table:

1. Click **+ Row**. A row is added to the main table, due that day at 09:00 (today: the next whole hour).
2. Type the title and the detail. Press **Enter** to keep a cell. The main table changes at once; **Ctrl+Z** undoes it.
3. Change the **Time** if needed (leave it empty for all day), and set the status, **⏰** advance reminders or **🔁** repeat as in the table.

The selected row can also be moved to another day (**Move to**), taken off the calendar (**Remove the date** — the row stays in the table) or deleted (**− Row**). **↗** opens the main table with that row selected; from the table, right-click a row number → **Show in calendar** to go back to its day.

Reminders for these tasks come as for every task. A time that has already passed when you set it from the calendar does not pop a reminder; the task shows as overdue until it is done.

**Rows you wrote before.** Rows that already have a due date are on the calendar by themselves — use ◀ ▶ or **Go to…** to reach their month. For rows without a date, click **Put existing rows… (N)** at the top right of the calendar:

1. The list shows each row with no date, or with a date that can't be read. If a date is written in the row — in its title, in a column of dates, or in its text — it is shown in green, and the row is ticked.
2. Tick the rows you want. Keep **Use the date found in a row** on to put those rows on their own dates; the other rows go on the **Date** below, at the **Time** below (empty = all day).
3. Click **Put on the calendar**. **Ctrl+Z** takes it back.

You can also open this list from a day's pop-up (**+ Existing rows…** puts rows on that day) or right-click a row number in the table → **Put on the calendar…**.

**Calendar on the wallpaper.** At the bottom of the calendar, **On the wallpaper** has three choices: **Off**, **Bottom right, with the table**, **Bottom right, calendar only**. When you press **Wallpaper**, the calendar is drawn at the bottom right of the screen: today in large, the month, and what is overdue or comes next. It follows the table like the rest of the wallpaper. Use **Tray → Calendar** to open the calendar while the table stays on the wallpaper.

---
*This guide is based on the TableNote 2.6.0 code as of 21 Nov 2026 (Thailand time, UTC+7).*
