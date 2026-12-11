# Changelog

บันทึกของทุกรุ่นที่เผยแพร่ ดาวน์โหลดได้ที่หน้า [Releases](https://github.com/sevesghost/TableNote/releases)

Notes for every published release. Downloads are on the [Releases](https://github.com/sevesghost/TableNote/releases) page.

## v2.10.1 (11 December 2026)

ภาษาไทย

TableNote 2.10.1 แก้ช่องวันที่ที่ยังแสดงปี ค.ศ. ทั้งที่เลือก พ.ศ. ไว้แล้ว และแก้ข้อความในเมนูรูปแบบปีที่อ่านไม่จบ

แก้: เลือก **มุมมอง → รูปแบบปี → พุทธศักราช (พ.ศ.)** แล้วช่อง **กำหนดส่ง** ในตารางยังเป็น `21/12/2026` แทน `21/12/2569` ช่องวันทุกช่อง (กำหนดส่ง บันทึกความคืบหน้า นับวัน ปฏิทิน) แสดงปีที่เลือกตั้งแต่เปิดโปรแกรม และเปลี่ยนทันทีเมื่อสลับ พ.ศ. / ค.ศ. ไม่ต้องเปิดใหม่
พิมพ์หรือเลือกจากปฏิทินได้ทั้ง `21/12/2569` และ `21/12/2026` วันที่ที่บันทึกใน `note.json` และ `logs/` ยังเป็น ค.ศ.
แก้: บรรทัดคำอธิบายบนสุดของ **มุมมอง → รูปแบบปี** ถูกตัดด้วย `...` เพราะยาวกว่าความกว้างของเมนู ตอนนี้อ่านได้ทั้งประโยค ทั้งไทยและอังกฤษ
รุ่นนี้มีทุกอย่างของ 2.10.0 ด้วย `note.json` ยังเป็นรุ่น 6

English

TableNote 2.10.1 fixes date boxes that kept showing the Christian year after Buddhist Era was selected, and the Year format note that was cut off.

Fixed: with **View → Year format → Buddhist Era (B.E.)** checked, the **Due** box in the table still showed `21/12/2026` instead of `21/12/2569`. Every date box (due, progress log, days counter, calendar) shows the year you chose as soon as the window opens, and it updates as soon as you switch, with no restart.
Typing a date or picking one from the calendar accepts both `21/12/2569` and `21/12/2026`. The date stored in `note.json` and `logs/` stays the Christian year.
Fixed: the note at the top of **View → Year format** was cut off with `...` because it was wider than the menu. The whole sentence is visible, in Thai and in English.
This version also has everything of 2.10.0. `note.json` stays version 6.

## v2.10.0 (11 December 2026)

ภาษาไทย

TableNote 2.10.0 เพิ่ม **รูปแบบปี** ให้เลือกได้ว่าจะเห็นและส่งออกเป็น พ.ศ. หรือ ค.ศ.

ใหม่: **มุมมอง → รูปแบบปี** (ข้างภาษา) มีสามค่า จำไว้ใน `settings.json` ที่ฟิลด์ `yearFormat`
- `auto` ตามภาษาของหน้าต่าง: ไทยเป็น พ.ศ. (2569) อังกฤษเป็น ค.ศ. (2026)
- `be` เป็น พ.ศ. เสมอ
- `ce` เป็น ค.ศ. เสมอ
เปลี่ยนเฉพาะที่แสดงและไฟล์ที่ส่งออก: บันทึกความคืบหน้า (หัวเดือน หัววัน ช่องวันที่ สรุป) กำหนดส่งในตารางและปฏิทิน หน้าต่างนับวัน และ `.csv` `.xlsx` `.txt` ทั้งตารางและบันทึกความคืบหน้า พิมพ์วันได้ทั้ง พ.ศ. และ ค.ศ.
ไฟล์ภายในไม่เปลี่ยน: `note.json` และ `logs/<รหัสแถว>/yyyy-MM.json` (ชื่อไฟล์และฟิลด์ `"date"` / `"added"`) ยังเป็น ค.ศ. รูปแบบ `yyyy-MM-dd` เสมอ การเรียงและเปิดบนเครื่องอื่นจึงไม่พัง
ส่งออกยังเป็นข้อความ `yyyy-MM-dd` หรือ `yyyy-MM-dd HH:mm` ไม่ใช่ `dd/MM/yyyy` และไม่ใช่เลขลำดับของ Excel ค่าเริ่มต้น (`auto` + ภาษาอังกฤษ) ยังเป็น ค.ศ. เหมือนเดิม จะเป็น พ.ศ. เมื่อเลือก `be` หรือเมื่อ `auto` ขณะภาษาเป็นไทย
ค้นหาในบันทึกความคืบหน้าเพิ่ม `2569-12`, `11/12/2569` และ `11 ธ.ค.` นอกจาก `2569` และ `2026-12`
รุ่นนี้มีทุกอย่างของ 2.9.0 ด้วย `note.json` ยังเป็นรุ่น 6

English

TableNote 2.10.0 adds a **Year format** choice for what you see and what you export: Buddhist Era or Christian Era.

New: **View → Year format** (next to Language). Three values, kept in `settings.json` as `yearFormat`.
- `auto` follows the UI language: Thai shows the Buddhist year (2569), English the Christian year (2026).
- `be` is always Buddhist Era.
- `ce` is always Christian Era.
This changes display and exported files only: the progress log (month heading, day headers, the date box, the summary), the due date in the table and the calendar, the days-counter pop-up, and `.csv` / `.xlsx` / `.txt` for the table and the progress log. Typed dates still accept both eras.
Internal files do not change. `note.json` and `logs/<row id>/yyyy-MM.json` (the file name and the `"date"` / `"added"` fields) stay Christian Era `yyyy-MM-dd`, so sorting and opening the file on another computer stay the same.
Export is still text `yyyy-MM-dd` or `yyyy-MM-dd HH:mm`, never `dd/MM/yyyy` and never an Excel serial. The default (`auto` with English) stays the Christian year, as before. It becomes the Buddhist year when you choose `be`, or when `auto` is on and the language is Thai.
Progress-log search also finds `2569-12`, `11/12/2569` and `11 ธ.ค.`, as well as `2569` and `2026-12`.
This version also has everything of 2.9.0. `note.json` stays version 6.

## v2.9.0 (11 December 2026)

ภาษาไทย

TableNote 2.9.0 เพิ่มคอลัมน์บันทึกความคืบหน้า เก็บเป็นไฟล์รายเดือนข้าง note.json

ใหม่: **ตาราง → เพิ่มคอลัมน์บันทึกความคืบหน้า** (หรือ **ตั้งค่าคอลัมน์… → บันทึกความคืบหน้า**) แต่ละแถวแสดงสรุปสั้น ๆ เช่น `📝 12 · ล่าสุด 10 ธ.ค.` คลิกช่อง (หรือกด Space) เพื่อเปิดหน้าต่างสีเดียวกับหน้าต่างนับวัน
ใหม่: ด้านบนมีช่องบรรทัดเดียว กด Enter เพื่อเพิ่มรายการของวันนี้ทันที รายการเรียงใหม่สุดอยู่บน วันที่แสดงครั้งเดียวต่อวัน มีเส้นบางบอกสัปดาห์ แถบสีสลับอ่อน ไม่มีตารางเส้นหนา คอลัมน์มีไม่เกิน 5: วันที่ (ค่าเริ่มต้นคือวันนี้ แก้ได้) วันที่นับจากวันเริ่มของแถวถ้ามีคอลัมน์นับวัน (ไม่มีก็เว้นว่าง) สิ่งที่ทำ สถานะเป็นจุดสี (ทำต่อ / รอ / ติดขัด / เสร็จ) และหมายเหตุซึ่งซ่อนไว้จนกว่าจะมีข้อความ ไม่มีคอลัมน์เวลา
ใหม่: หัวหน้าต่างมี ‹ เดือน › ภาษาไทยแสดงปี พ.ศ. เช่น `ธ.ค. 2569` และรายการเฉพาะเดือนที่มีรายการพร้อมจำนวน เดือนที่ผ่านมาแสดงจางและต้องกด **แก้ไข** ก่อนจึงจะแก้ได้ ค้นหาได้ทุกเดือน ส่งออกเดือนที่เปิดอยู่เป็น `.csv` และ `.xlsx`
ไฟล์: `logs/<รหัสแถว>/2026-12.json` ข้าง `note.json` (ตาม `TABLENOTE_DATA`) รายการอยู่ในไฟล์ของวันที่ของมัน การย้ายวันที่คือการย้ายไฟล์ ไฟล์ที่อ่านไม่ได้จะถูกเก็บเป็น `*.bad-…` และบันทึกลง `tablenote.log` โปรแกรมไม่ปิด การลบแถวไม่ลบไฟล์บันทึก (ถามเมื่อแถวว่างแต่มีบันทึก และข้อความยืนยันบอกว่าบันทึกยังอยู่) Ctrl+Z ไม่ย้อนรายการในบันทึก แต่ย้อนการลบแถวได้และบันทึกยังอยู่
ความเข้ากันได้: `note.json` ยังเป็นรุ่น 6 สิ่งที่เพิ่มคือชนิดคอลัมน์ `progress` รุ่นเก่าเปิดไฟล์ได้และไม่แตะโฟลเดอร์ `logs` ถ้ารุ่น 2.8.0 บันทึกไฟล์ จะเปลี่ยนชนิดคอลัมน์เป็น `text` เพราะรุ่นนั้นไม่เก็บชนิดที่ยังไม่รู้จัก ไฟล์รายเดือนยังอยู่ รุ่นนี้มีทุกอย่างของ 2.8.0 ด้วย

English

TableNote 2.9.0 adds a progress log column, kept in monthly files next to note.json.

New: **Table → Add progress log column** (or **Column settings… → Progress log**). Each row shows a short summary, for example `📝 12 · latest 10 Dec`. Click the cell (or press Space) for a pop-up in the same colours as the days counter.
New: a one-line box at the top; Enter adds today's entry at once. Entries are newest first, the date is shown once per day, with a thin week line, light stripes and no heavy grid. At most five columns: Date (today until you change it), the day since the row's start date when a days counter is present (blank otherwise), what was done, a status dot (Continue / Waiting / Blocked / Done) and notes, hidden until they have text. No time column.
New: ‹ month › in the header. Thai shows the Buddhist year, for example `ธ.ค. 2569`. The list offers only months that have entries, with the count. A past month is faded until you click **Edit**. Search covers every month. The month on screen exports to `.csv` and `.xlsx`.
Files: `logs/<row id>/2026-12.json` next to `note.json` (`TABLENOTE_DATA` is respected). An entry lives in the file of its date; changing the date moves it. A file that cannot be read is kept as `*.bad-…` and noted in `tablenote.log`; TableNote stays open. Deleting a row does not delete the log (an empty row that only has a log still asks, and the confirmation says the notes are kept). Ctrl+Z does not undo log entries; undoing a row delete brings the log back because the files were kept.
Compatibility: `note.json` stays version 6. The new column type is `progress`. An older build still opens the file and leaves the `logs` folder alone. Saving the file in 2.8.0 rewrites that column type to `text`, because 2.8.0 does not keep a type it does not know. The monthly files stay. This version also has everything of 2.8.0.

## v2.8.0 (8 December 2026)

ภาษาไทย

TableNote 2.8.0 เพิ่มการซูมแบบ Excel บนแถบสถานะ มุมขวาล่าง ย่อและขยายตารางทั้งก้อนโดยสัดส่วนไม่เปลี่ยน

ใหม่: แถบซูมแบบ Excel ที่แถบสถานะมุมขวาล่าง มีปุ่ม − แถบเลื่อนยาวประมาณ 200 พิกเซล ปุ่ม + และตัวเลขเปอร์เซ็นต์ที่คลิกแล้วพิมพ์ได้ เช่น 85 หรือเลขไทย ๘๕ แล้วกด Enter ช่วงซูมคือ 10–400% (เดิม 80–200%) และ 100% อยู่ตรงกลางแถบเลื่อน
ใหม่: ลากแถบเลื่อนแล้วขยับทีละ 10% และเมื่อลากผ่านใกล้ 100% จะติดที่ 100% ปุ่ม − และ + (รวมปุ่ม A− / A+ บนแถบเครื่องมือ เมนู มุมมอง และเมนูที่ถาด) ไปที่จำนวนเต็มสิบถัดไป จาก 85% กด + เป็น 90% และกด − เป็น 80% Ctrl+ล้อเมาส์ และ Ctrl++ / Ctrl+− บวกหรือลบ 10 Ctrl+0 กลับเป็น 100%
ใหม่: พิมพ์ตัวเลขยาวมาก เช่น 99999999999 จะถูกจำกัดที่ 400% และพิมพ์ 5 จะเป็น 10% ไม่มีการดับเบิลคลิกเพื่อกลับ 100% แล้ว ใช้ Ctrl+0
ตารางทั้งตารางขยายพร้อมกัน ทั้งตัวอักษร ความสูงแถว ความกว้างคอลัมน์ ช่องว่าง และเส้นขอบ สัดส่วนจึงไม่เปลี่ยน และตัวอักษรยังคม เมนู แถบเครื่องมือ แถบสูตร และแถบสถานะขนาดเท่าเดิม ภาพในช่องและภาพบนเลเยอร์โน้ตใช้การย่อขยายคุณภาพสูง ที่ 400% พื้นสีทึบยังเป็นสีเดิม มีแค่ขอบที่ถูกเกลี่ย
การจำค่า: ระดับซูมยังเก็บใน settings.json ที่ฟิลด์ uiScale การลากแถบเลื่อนบันทึกครั้งเดียวเมื่อปล่อยเมาส์ การซูมแบบอื่นบันทึกอีกครู่หนึ่ง รูปแบบ note.json ไม่เปลี่ยน รุ่นนี้มีทุกอย่างของ 2.7.0 ด้วย

English

TableNote 2.8.0 adds an Excel-style zoom on the status bar, bottom right. The table grows and shrinks as a whole, and its shape stays.

New: the zoom control on the status bar, bottom right: −, a slider about 200 px wide, +, and a percent you can click and type, for example 85 or Thai digits ๘๕, then Enter. The range is 10–400% (was 80–200%), and 100% is the middle of the slider.
New: dragging snaps by 10%, and the thumb sticks to 100% when it passes close to the middle. − and + (and A− / A+ on the toolbar, View, and the tray menu) go to the next multiple of 10: from 85%, + is 90% and − is 80%. Ctrl+mouse wheel and Ctrl++ / Ctrl+− add or subtract 10. Ctrl+0 returns to 100%.
New: a very long number such as 99999999999 is limited to 400%, and 5 becomes 10%. Double-click no longer returns to 100%; use Ctrl+0.
The whole table scales together: text, row heights, column widths, padding and borders, so the proportions stay and the text stays sharp. The menu, toolbar, formula bar and status bar keep their size. Pictures in cells and on note layers use high-quality scaling: at 400% a solid colour stays that colour, and only the edge is smoothed.
Saved zoom: the level is still uiScale in settings.json. A slider drag is written once, when you let go; other zoom changes are written a moment later. The note.json format is unchanged. This version also has everything of 2.7.0.

## v2.7.0 (24 November 2026)

ภาษาไทย

TableNote 2.7.0 เพิ่มปฏิทิน ตารางของวันแบบป๊อปอัพที่เชื่อมกับตารางหลัก และปฏิทินบนวอลเปเปอร์มุมขวาล่าง

ใหม่: ปฏิทิน กดปุ่ม ปฏิทิน บนแถบเครื่องมือ (หรือ F9, ตาราง → ปฏิทิน…, ปฏิทิน ในเมนูที่ถาด) แสดงทีละเดือน ทุกแถวที่มีกำหนดส่งอยู่ในวันของมัน พร้อมเวลาและหัวข้อ สีเหมือนในตาราง (เลยกำหนด วันนี้ เสร็จแล้ว หรือสีแถวที่ตั้งไว้) ชี้ที่วันหรือที่งานเพื่อดูรายละเอียด รอบถัดไปของงานที่ทำซ้ำแสดงไว้ล่วงหน้าด้วย 🔁 ด้านล่างมี ซ่อนงานเสร็จ และ สัปดาห์เริ่มวัน (อาทิตย์ / จันทร์)
ใหม่: ตารางของวันแบบป๊อปอัพ คลิกวันในปฏิทินจะเปิดตารางของวันนั้น มีคอลัมน์เหมือนตารางหลักและช่อง เวลา (เว้นว่าง = ทั้งวัน) + แถว การพิมพ์ สถานะ ⏰ 🔁 ย้ายไปวันที่ เอาวันที่ออก และ − แถว แก้ในตารางหลักทันที ย้อนได้ทีละขั้นด้วย Ctrl+Z และแก้ในตารางหลักก็แสดงในป๊อปอัพที่เปิดอยู่ ปุ่ม ↗ ไปที่แถวนั้นในตาราง ส่วนคลิกขวาเลขแถว → ดูในปฏิทิน ไปทางกลับ
ใหม่: ใส่ข้อมูลเก่าลงปฏิทิน แถวที่มีกำหนดส่งอยู่แล้วขึ้นในปฏิทินเองโดยไม่ต้องย้ายข้อมูล แถวที่ยังไม่มีกำหนดส่งใส่ได้จาก ใส่แถวเดิม… (มุมขวาบนของปฏิทิน), + แถวเดิม… (ในตารางของวัน) หรือคลิกขวาเลขแถว → ใส่ในปฏิทิน… ถ้าในแถวเขียนวันที่ไว้ (เช่น 15/12/2569, 5 ม.ค. 2570 9.30 น., Jan 5, 2026) จะเสนอวันนั้นให้ ถ้าตารางยังไม่มีคอลัมน์กำหนดส่ง ปฏิทินจะมีปุ่ม เพิ่มคอลัมน์กำหนดส่ง
ใหม่: ปฏิทินบนวอลเปเปอร์ มุมขวาล่าง เลือก มุมขวาล่าง คู่กับตาราง หรือ มุมขวาล่าง เฉพาะปฏิทิน (บนวอลเปเปอร์ ในหน้าต่างปฏิทิน หรือ มุมมอง → ปฏิทินบนวอลเปเปอร์) แล้วกดปุ่ม วอลเปเปอร์ การ์ดที่มุมขวาล่างแสดงวันนี้ตัวใหญ่ เดือนนี้พร้อมจุดใต้วันที่มีงาน และงานที่เลยกำหนดหรือกำลังจะถึง วาดใหม่ตามตาราง และ ถาด → ปฏิทิน เปิดปฏิทินได้โดยไม่ต้องออกจากวอลเปเปอร์ ค่าเริ่มต้นคือไม่แสดง
การแจ้งเตือน: แถวในปฏิทินเตือนเหมือนทุกแถว ถ้ากำหนดส่งที่ตั้งจากปฏิทินเป็นเวลาที่ผ่านไปแล้ว (เช่นใส่แถวเก่าลงวันที่ผ่านมา) จะไม่เด้งเตือน แถวแสดงเป็นเลยกำหนดจนกว่าจะเสร็จ
ภาษาไทย: ชื่อเดือนและชื่อวันเป็นภาษาไทย มีปี พ.ศ. กำกับข้างปี ค.ศ. ("พฤศจิกายน 2026 (พ.ศ. 2569)") วันที่ยังเก็บและพิมพ์เป็น ค.ศ. เหมือนเดิม

ปฏิทินไม่มีข้อมูลของตัวเอง งานในปฏิทินคือแถวของตาราง รูปแบบ note.json ยังเป็นรุ่น 6 เหมือน 2.6.x ใช้สลับกันได้ (รุ่นเก่าไม่มีปฏิทิน) ค่าของปฏิทินเก็บใน settings.json รุ่นนี้มีทุกอย่างของ 2.6.1.1 ด้วย (วาดเขียนบนตารางแบบเลเยอร์ และภาพในช่อง)

English

TableNote 2.7.0 adds a calendar, a day's pop-up table linked with the main table, and the calendar on the wallpaper, bottom right.

New: Calendar. Calendar on the toolbar (or F9, Table → Calendar…, Calendar in the tray menu) shows a month with every row that has a due date on its day: its time and title, coloured like the table (overdue, today, done, or the row's own colour). Point at a day or an item for the details; the coming rounds of repeating tasks are shown ahead with 🔁. Hide done and Week starts on (Sunday / Monday) are at the bottom.
New: a day's pop-up table. Click a day: the table's rows due that day, with the table's columns and a Time (empty = all day). + Row, typing, status, ⏰, 🔁, Move to, Remove the date and − Row change the main table at once (one Ctrl+Z step each), and a change made in the main table shows in the open pop-up. ↗ goes to the row in the table; a row's right-click menu → Show in calendar goes the other way.
New: rows written before go on the calendar. Rows with a due date are on it by themselves, with nothing to move. For the others: Put existing rows… (top right of the calendar), + Existing rows… (a day's pop-up) or a row's right-click menu → Put on the calendar…; a date written in the row (15/12/2569, 5 ม.ค. 2570 9.30 น., Jan 5, 2026) is offered as its day. A table without a due date column gets an Add the due date column button.
New: the calendar on the wallpaper, bottom right. Choose Bottom right, with the table or Bottom right, calendar only (On the wallpaper in the calendar, or View → Calendar on the wallpaper), then press Wallpaper. The card at the bottom right shows today in large, the month with a dot under days with rows due, and what is overdue or comes next. It is redrawn with the table, and Tray → Calendar opens the calendar without leaving the wallpaper. Off unless chosen.
Reminders: the calendar's rows remind like every row. A due moment that has already passed when it is set from the calendar (an old row put on a past day) pops no reminder; the row shows as overdue until it is done.
Thai: month and day names in Thai, with the Buddhist year beside the CE year ("พฤศจิกายน 2026 (พ.ศ. 2569)"); dates are still stored and typed as CE.

The calendar keeps nothing of its own: everything on it is a row of the table. The note.json format is still version 6, as in 2.6.x; you can switch between them (older versions have no calendar). The calendar's settings are in settings.json. This version also has everything of 2.6.1.1 (drawing on the table in layers, pictures in cells).

## v2.6.1.1 (23 November 2026)

ภาษาไทย

TableNote 2.6.1.1 เพิ่มการวาดเขียนบนตารางแบบเลเยอร์ และใส่ภาพในช่อง

ใหม่: วาดเขียนบนตารางโดยตรง กดปุ่ม วาดเขียน บนแถบเครื่องมือ (หรือ ตาราง → วาดเขียนบนตาราง) แล้วเขียนทับตารางได้เลย มีปากกา ยางลบ ไม้บรรทัด (กด Shift ล็อกมุมทีละ 15°) สีปากกา ขนาด ลบทั้งหมด และย้อนกลับ / ทำซ้ำ (Ctrl+Z / Ctrl+Y ระหว่างวาด แยกจากการย้อนกลับของตาราง) กด เสร็จ หรือ Esc เพื่อกลับไปใช้ตารางตามปกติ ภาพวาดยังแสดงอยู่และเลื่อนไปพร้อมตาราง ใหม่: เลเยอร์ สูงสุด 10 เลเยอร์ ติ๊กเพื่อเปิด/ปิดแต่ละเลเยอร์ คลิกชื่อเพื่อเลือกวาด เพิ่ม เปลี่ยนชื่อ ลบเลเยอร์ได้ และเปิด/ปิดได้ทุกเวลาที่ มุมมอง → เลเยอร์โน้ต ใหม่: ความคมชัด 0–100% ของแต่ละเลเยอร์ 100% = ชัดเต็มที่ 50% = จางลงครึ่งหนึ่ง ใช้กับทั้งเส้นและรูปภาพในเลเยอร์ ใหม่: รูปภาพบนเลเยอร์ ปุ่ม + รูปภาพ วางภาพ PNG, JPEG, BMP, GIF หรือ WebP แล้วใช้ ย้าย ลากเพื่อย้าย ลากมุมเพื่อย่อ/ขยาย ใหม่: ภาพในช่อง คลิกขวาที่ช่อง → ใส่ภาพในช่อง… แล้วกดปุ่ม ภาพ ▾ / ▸ ในช่องเพื่อเปิด/ปิดภาพ คลิกภาพเพื่อดูเต็ม

ภาพวาดอยู่ตรงตำแหน่งที่วาดบนตาราง (เหมือนรูปทรงใน Excel) การเรียง ซ่อน หรือย้ายแถวจะไม่ย้ายภาพวาดตาม ส่วนภาพในช่องอยู่กับช่องเดิมเสมอ เลเยอร์และภาพในช่องยังไม่อยู่ในภาพที่ส่งออก การพิมพ์ และวอลเปเปอร์

เลเยอร์และภาพเก็บแยกใน layers.json และโฟลเดอร์ images ข้าง note.json รูปแบบ note.json ยังเป็นรุ่น 6 เหมือน 2.6.0 และ 2.6.1 ใช้สลับกันได้ (รุ่นเก่าจะไม่แสดงเลเยอร์และภาพ แต่ไม่ลบทิ้ง)

English

TableNote 2.6.1.1 adds drawing on the table in layers, and pictures in cells.

New: draw straight on the table. Draw on the toolbar (or Table → Draw on the table) turns drawing on: pen, eraser, ruler (Shift keeps 15° steps), pen colour, size, Clear all, and undo / redo (Ctrl+Z / Ctrl+Y while drawing, separate from the table's undo). Done or Esc goes back to the table; the drawing stays and scrolls with it. New: layers, up to 10. Tick to show or hide each one, click a name to draw on it; add, rename and delete layers. View → Note layers shows or hides them at any time. New: sharpness 0–100 % per layer: 100 % clear, 50 % half faded, for the layer's drawing and pictures. New: pictures on a layer. + Picture places a PNG, JPEG, BMP, GIF or WebP picture; with Move, drag it and drag its corner to resize. New: pictures in cells. Right-click a cell → Insert picture in cell…; the Picture ▾ / ▸ button in the cell shows or hides it. Click the picture to see it whole.

The drawing stays where it was drawn on the table (like a shape in Excel): sorting, hiding or moving rows does not move it. Pictures in cells always stay with their cell. Layers and cell pictures are not part of image export, print or the wallpaper yet.

Layers and pictures are kept separately in layers.json and an images folder next to note.json. The note.json format is still version 6, as in 2.6.0 and 2.6.1; you can switch between them (older versions do not show the layers and pictures, but leave them alone).

## v2.6.1 (22 November 2026)

ภาษาไทย

TableNote 2.6.1 เปิดเร็วขึ้นราว 3–4 เท่า และใช้หน่วยความจำกับ CPU น้อยลง

เร็วขึ้น: โค้ดของโปรแกรมแปลงเป็นภาษาเครื่องไว้ล่วงหน้าในไฟล์ exe แล้ว ไม่ต้องแปลงใหม่ทุกครั้งที่เปิด และไม่คอมไพล์ซ้ำเบื้องหลังหลังเปิด
เร็วขึ้น: หน้าโหลดรอไม่เกิน 0.3 วินาที (เดิม 1.2 วินาที) เมื่อตารางพร้อมก่อน
เบาลง: ช่องในตารางมีชิ้นส่วนน้อยลงมาก และเมนูคลิกขวาของแถว / คอลัมน์สร้างตอนเปิดเมนูเท่านั้น
แก้: แถบเลื่อนที่เคยขึ้นในช่องที่ข้อความยาว (เส้นเทาบาง ๆ ใต้ข้อความ หรือแถบมีลูกศรตอนแก้ไข) หายไปแล้ว
ใหม่: tablenote.log บันทึกเวลาของแต่ละขั้นตอนตอนเปิดโปรแกรม (บรรทัด start timeline) ถ้าเครื่องไหนเปิดช้า ส่งบรรทัดนี้มาจะรู้ว่าช้าที่ขั้นตอนไหน

ผลวัดบนเครื่องทดสอบ (2 คอร์ ตาราง 40 แถว): เปิดจนใช้งานได้ 3.7 → 1.0 วินาที หน่วยความจำ 148 → 91 MB CPU ในครึ่งนาทีแรก 6.0 → 1.4 วินาที

ไฟล์ดาวน์โหลดใหญ่ขึ้น (zip ราว 29 MB, exe ราว 69 MB เดิม 18 และ 23 MB) เพราะเก็บโค้ดที่แปลงไว้ล่วงหน้า ซึ่งเป็นสิ่งที่ทำให้เปิดเร็ว ครั้งแรกที่เปิดรุ่นใหม่อาจช้ากว่าปกติเล็กน้อย เพราะ Windows และโปรแกรมสแกนไวรัสอ่านไฟล์ใหม่ก่อน

รูปแบบไฟล์บันทึกยังเป็นรุ่น 6 เหมือน 2.6.0 ใช้สลับกับ 2.6.0 ได้

English

TableNote 2.6.1 opens about 3 to 4 times sooner and uses less memory and CPU.

Faster: the program's code is compiled ahead of time inside the exe, so it is not compiled again at every start, nor a second time in the background after the start.
Faster: the loading screen waits at most 0.3 s (was 1.2 s) when the table is ready sooner.
Lighter: table cells have far fewer parts, and the row / column right-click menus are made only when they open.
Fixed: the scroll bar that showed inside a cell with long text (a thin grey line under the text, or a bar with arrows while editing) is gone.
New: tablenote.log records how long each step of a start took (the "start timeline" line). If a PC starts slowly, that line shows which step took the time.

Measured on a test machine (2 cores, 40-row table): ready to use 3.7 → 1.0 s, memory 148 → 91 MB, CPU time in the first half minute 6.0 → 1.4 s.

The download is bigger (zip about 29 MB, exe about 69 MB; was 18 and 23 MB): the precompiled code is what makes the start fast. The first start of the new version can be a little slower, while Windows and the antivirus read the new file.

The note.json format is still version 6, as in 2.6.0; you can switch between 2.6.0 and 2.6.1.

## v2.6.0 (22 November 2026)

ภาษาไทย

TableNote 2.6.0 เพิ่มโหมดวอลเปเปอร์ ช่องแบบ Excel คอลัมน์นับวัน แถบการทำงาน และอื่น ๆ อีกหลายอย่าง

ใหม่: โหมดวอลเปเปอร์ (Windows) ใช้แทน วางแนบพื้นหลัง ปุ่ม วอลเปเปอร์ วาดตารางทับวอลเปเปอร์ของคุณแบบเต็มจอ คลิกไอคอนที่ถาดหรือกด Ctrl+Shift+E เพื่อกลับมาแก้ไข แล้ววอลเปเปอร์เดิมจะกลับมา
ใหม่: ช่องแบบ Excel คลิก = เลือกช่อง (สีทอง) ลากเพื่อคลุมหลายช่อง พิมพ์ = เขียนทับ ดับเบิลคลิกหรือ F2 = แก้ข้อความเดิม Delete = ล้าง Ctrl+C / X / V คัดลอก ตัด วาง ไป-มากับ Excel
ใหม่: แถบสูตรเหนือตาราง (แสดงชื่อช่องและข้อความทั้งหมด ไม่คำนวณ) และ Ctrl+F ค้นหาในตาราง
ใหม่: เลือกทั้งแถว / ทั้งคอลัมน์ (คลิกเลขแถวหรือหัวคอลัมน์) คลิกขวาเพื่อแทรก ลบ หรือแทรกแถว / คอลัมน์ที่คัดลอก ลาก ⋮⋮ ข้างเลขแถวเพื่อย้ายแถว ดับเบิลคลิกหัวคอลัมน์เพื่อเปลี่ยนชื่อ
ใหม่: คอลัมน์นับวัน (ตาราง → เพิ่มคอลัมน์นับวัน) บอกว่ารับงานมากี่วัน คลิกที่ช่องเพื่อดูประวัติของแถว และเพิ่ม / แก้ / ลบบันทึกความคืบหน้า
ใหม่: แถบการทำงานด้านล่าง บอกว่าโปรแกรมกำลังทำอะไร มีหลอดความคืบหน้า บันทึกล่าสุดเมื่อไร และปุ่ม ประวัติ กด ✕ เพื่อซ่อน (มุมมอง → แถบการทำงาน เปิดคืน)
ใหม่: ตั้งค่าเสียงแจ้งเตือน (มุมมอง → ตั้งค่าระบบ → เสียงแจ้งเตือน…) เลือกเสียง ตั้งความดัง (เริ่มต้น 50% เกิน 50% จะถามก่อน) ปิดเสียง และทดลองฟัง
ใหม่: ตาราง → ย้อนกลับ / ทำซ้ำ ในเมนู (Ctrl+Z / Ctrl+Y จำได้ 100 ครั้ง)
ใหม่: ไฟล์ → ปิดหน้าต่าง (ไปอยู่ที่ถาด) และ ไฟล์ → ออกจากโปรแกรม (ปิดจริง)
ใหม่: วิธีใช้แบ่งเป็นหัวข้อ คลิกเพื่อขยาย คลิกอีกครั้งเพื่อยุบ
ใหม่: หน้าโหลดพร้อมโลโก้ตอนเปิดโปรแกรม และโลโก้ Table Note เป็นไอคอนโปรแกรม
ใหม่: ถ้ามีตารางโน้ตอีกตัวเปิดค้างอยู่ (เช่นรุ่นเก่าในถาด) จะถามก่อนว่าจะปิดตัวนั้นหรือไม่ และ tablenote.log บันทึกทุกครั้งที่เปิดโปรแกรม
เปลี่ยน: แถบเครื่องมือเหลือแถวเดียว คำสั่งอื่นอยู่ในแถบเมนู และใช้ฟอนต์เดียวกันทั้งภาษาไทย ตัวเลข และภาษาอังกฤษ
แก้: หลังเปิดโปรแกรมแบบซ่อนตอนเข้าสู่ระบบ คลิกไอคอนที่ถาดแล้วหน้าต่างไม่ขึ้น

รูปแบบไฟล์บันทึกยังเป็นรุ่น 6 ข้อมูลใหม่ (ประวัติแถว ชนิดคอลัมน์นับวัน) เป็นฟิลด์เสริม ถ้าจะย้อนกลับไปใช้ 2.5.1 ให้ออกจากโหมดวอลเปเปอร์ก่อน

English

TableNote 2.6.0 adds wallpaper mode, Excel-style cells, a days counter column, an activity bar and more.

New: wallpaper mode (Windows) replaces Pin to desktop. Wallpaper draws the table over your own wallpaper, full screen; the tray icon or Ctrl+Shift+E brings the editor back, and your own wallpaper with it.
New: Excel-style cells: click selects (gold), drag selects a block, typing replaces, double-click or F2 edits, Delete clears, Ctrl+C / X / V copy, cut and paste to and from Excel.
New: a formula bar above the table (address and whole text, no calculation) and Ctrl+F to find in the table.
New: whole rows and columns (click a row number or a header); right-click to insert, delete or insert copied rows / columns; drag ⋮⋮ beside a row number to move rows; double-click a header to rename it.
New: days counter column (Table → Add days counter column): how many days each task has been open; click the cell for the row's history and to add, edit or delete progress notes.
New: activity bar at the bottom: what TableNote is doing, a progress bar, when it last saved, and History. ✕ hides it (View → Activity bar brings it back).
New: reminder sound settings (View → System → Reminder sound…): the sound, the volume (50 % by default; above 50 % it asks first), mute and test.
New: Table → Undo / Redo in the menu (Ctrl+Z / Ctrl+Y, 100 steps).
New: File → Close window (to the tray) and File → Exit TableNote (quits).
New: Help in topics that open and close with a click.
New: a loading screen with the logo, and the Table Note logo as the program icon.
New: if another copy of TableNote is running (e.g. an older one in the tray), it asks before closing it; tablenote.log gets a line on every start.
Changed: one toolbar row (the rest is in the menu bar), and one font for Thai, digits and Latin.
Fixed: after a hidden start at sign-in, the tray icon did not bring the window back.

The note.json format is still version 6; the new data (row history, days columns) are optional fields. To go back to 2.5.1, leave wallpaper mode first.

## v2.5.1 (19 November 2026)

ภาษาไทย

TableNote 2.5.1 แก้บั๊ก 7 ข้อจากการตรวจรุ่น 2.5.0 และไฟล์ exe เล็กลงจาก 56 MB เหลือราว 24 MB (ไฟล์ zip 18 MB จากเดิม 50 MB)

แก้: กำหนดส่งที่มีชื่อเดือนหรือปีสองหลัก (5 Jan 2026, 05-Jan-2026, 5 ม.ค. 2026, 5-Jan-26, 5/1/26) เช่น วางมาจาก Excel ถูกอ่านเป็นปี 1483 หรือ 1983
งานจึงขึ้นว่าเลยกำหนดทันที และหน้าต่างเตือนเด้งว่าพลาดการเตือน
งานซ้ำรายเดือนสร้างรอบถัดไปในปี 1683
เกิดบน Windows ภาษาอังกฤษด้วย ส่วนปี พ.ศ. ยังแปลงได้เหมือนเดิม
แก้: ถ้าติ๊ก ซ่อนงานเสร็จ อยู่ การวางหลายบรรทัดจะลงไปในแถวงานเสร็จที่ซ่อนอยู่ บรรทัดที่วางหายไปจากจอ และข้อความเดิมของงานนั้นถูกเขียนทับ ตอนนี้วางลงเฉพาะแถวที่มองเห็น
แก้: ลบแถวแล้วกด Ctrl+Z ตารางรายละเอียดและปุ่มรายละเอียดของแถวนั้นหายถาวร
แก้: ลบคอลัมน์แล้วกด Ctrl+Z สีของคอลัมน์นั้นหาย และถ้าเป็นคอลัมน์กำหนดส่ง เตือนเก่าที่รับทราบไปแล้วจะเด้งกลับมาหมด
แก้: ถ้าตอนเปิดโปรแกรม note.json ถูกโปรแกรมอื่นใช้อยู่ (แอนติไวรัส โปรแกรมแบ็กอัป) ทั้งรอบจะเป็นตารางว่างที่ไม่มีการเตือน
ถ้าเปิดตอนเข้าสู่ระบบ โปรแกรมจะซ่อนอยู่ในถาดโดยไม่เตือนอะไรทั้งวัน
รายการ "เปิดเมื่อเข้าสู่ระบบ" ถูกลบ ครั้งถัดไปโปรแกรมจึงไม่เปิดเองอีก
ตอนนี้ไม่แตะค่านั้น และเปิด note.json ให้ทันทีที่อ่านได้
ถ้าพิมพ์ลงตารางชั่วคราวไปแล้ว จะเก็บไว้ใน note.unsaved.json และการเปิดครั้งถัดไปจะเก็บไว้เป็น note.unsaved-<วันเวลา>.json ไม่ให้ถูกเขียนทับ
แก้: ถ้าสร้างไอคอนในถาดไม่ได้ การปิดหน้าต่างจะทำให้โปรแกรมค้างอยู่เบื้องหลัง ทำให้เปิดใหม่ไม่ขึ้น ตอนนี้ปิดหน้าต่างแล้วออกจากโปรแกรม
แก้: หน้าต่างช่วยเหลือ (Help) แสดงรุ่น 2.4.2 ผิด และบันทึกการเปลี่ยนแปลงในโปรแกรมไม่มีรุ่น 2.5.0
เปลี่ยน: เอา toast ของ Windows ที่ไม่มีเสียงออก หน้าต่างเตือนสีเหลืองและเสียงยังเหมือนเดิม
เปลี่ยน: ไฟล์ exe ตัดโค้ดส่วนที่ไม่ได้ใช้ออก (trimmed) เหลือราว 24 MB และใช้หน่วยความจำน้อยลง

ไม่ต้องใช้ Microsoft.Toolkit.Uwp.Notifications และ System.Drawing.Common แล้ว (ออกไปพร้อม toast)

รูปแบบไฟล์บันทึกยังเป็นรุ่น 6 เหมือน 2.5.0 และ note.json ถูกเขียนเหมือนเดิมทุกไบต์ จึงย้อนกลับไปใช้ 2.5.0 ได้

ข้อจำกัดอื่นของ 2.5.0 ยังเหมือนเดิม (ดู CHANGELOG)

English

TableNote 2.5.1 fixes 7 bugs found in a review of 2.5.0, and the exe goes from 56 MB to about 24 MB (zip 18 MB, was 50 MB).

Fixed: a due date with a month name or a two-digit year (5 Jan 2026, 05-Jan-2026, 5 ม.ค. 2026, 5-Jan-26, 5/1/26), for example pasted from Excel, was read as 1483 or 1983.
The task showed as overdue at once, and a "missed" reminder popped up.
A monthly repeat created its next task in 1683.
It happened on English Windows too. Buddhist Era input converts as before.
Fixed: with Hide done on, pasting several lines wrote into the hidden done rows. A pasted line vanished from view and that task's text was overwritten. Lines now go into the visible rows only.
Fixed: Ctrl+Z after deleting a row brought it back without its detail tables and detail buttons, which were then lost for good.
Fixed: Ctrl+Z after deleting a column brought it back without its colours. For the Due column, every acknowledged overdue task also popped up again.
Fixed: if another program was using note.json at start-up (antivirus, a backup tool), the whole session ran on an empty table with no reminders.
Started at sign-in, TableNote sat in the tray all day without reminding.
The "launch at sign-in" entry was removed, so TableNote didn't start at the next sign-in either.
Now that setting is left alone, and note.json opens as soon as it can be read.
Anything typed into the stand-in table is kept in note.unsaved.json, which the next start keeps as note.unsaved-<time>.json, so it can't be overwritten.
Fixed: when the tray icon couldn't be created, closing the window left TableNote running invisibly, so it couldn't be started again. Closing the window now exits.
Fixed: the Help window said 2.4.2, and the in-app change log had no 2.5.0 entry.
Changed: the silent Windows toast is removed. The yellow reminder window and its sound are unchanged.
Changed: the exe is trimmed (unused code removed): about 24 MB, and it uses less memory.

Microsoft.Toolkit.Uwp.Notifications and System.Drawing.Common are no longer needed; they went with the toast.

The save-file format stays at version 6, as in 2.5.0, and note.json is written byte for byte as before, so going back to 2.5.0 works.

The other known limitations of 2.5.0 still apply (see CHANGELOG).

## v2.5.0 (17 November 2026)

## ภาษาไทย

TableNote 2.5.0 รวมความสามารถ 2.1 ถึง 2.6

- **2.1** กลุ่มคอลัมน์ที่ยุบ/ขยายได้ การส่งออก CSV/XLSX และการคัดลอกแบบ Excel ยังรวมคอลัมน์ที่ยุบไว้ การวางจาก Excel ข้ามคอลัมน์ที่ซ่อนอยู่เหมือนเดิม
- **2.2** ส่งออกเป็นภาพและพิมพ์ตารางตามที่เห็นบนจอ
- **2.3** ตารางรายละเอียดของช่องที่เลือก
- **2.4** กล่องแจ้งเตือน เพิ่ม แก้ เรียงลำดับ และลบ (ถามยืนยันก่อน) การแก้กล่องนี้ไม่อยู่ใน Ctrl+Z
- **2.5** เลือกสี RGB เก็บใน `partColors` กล่องแจ้งเตือนใช้รหัส `alert:{id}`
- **2.6** กำหนดความกว้างคอลัมน์ (72–800) และความสูงแถว (`rowHeights`) ได้ด้วยตัวเลข
- ปุ่มบนแถบเครื่องมือจัดเป็น 5 กลุ่มที่มีป้ายชื่อ และมีแถบเมนูด้านบน (ไฟล์ / ตาราง / คอลัมน์ / แถว / มุมมอง / ช่วยเหลือ) ซึ่งใช้ตัวสร้างเมนูคลิกขวาชุดเดิม
- ลบคอลัมน์สถานะและคอลัมน์วันเตือนได้ และเพิ่มกลับได้ ไม่เกินหนึ่งคอลัมน์ต่อชนิด ไฟล์เก่าเปิดได้
- การพิมพ์: ไม่ตัดแถวตอนขึ้นหน้าใหม่ หัวคอลัมน์ซ้ำทุกหน้า หลายหน้าถูกส่งเป็น PDF เดียว หน้าพิมพ์เป็น 200 dpi ไฟล์พิมพ์ชั่วคราวถูกเก็บไว้แล้วลบหลังหนึ่งชั่วโมง

**ความปลอดภัย:** ปัก `System.Drawing.Common` ที่รุ่น 4.7.3 เพื่อแก้ช่องโหว่ GHSA-rxg9-xrhp-64gj (ร้ายแรง) ที่ถูกดึงมาโดย `Microsoft.Toolkit.Uwp.Notifications` 7.1.3

รูปแบบไฟล์บันทึกยังเป็นรุ่น 6 ไฟล์จาก TableNote 2.4.2 (รุ่นไฟล์ 5) ยังเปิดได้ การบันทึกครั้งแรกจะเขียนเป็นรุ่น 6 โดยข้อมูลเดิมไม่หาย

### ข้อจำกัดที่ทราบ

- ยังไม่ได้ทดสอบการพิมพ์กับเครื่องพิมพ์ Windows จริง ถ้าคำสั่งพิมพ์ PDF ใช้ไม่ได้ ระบบจะส่ง PNG ทีละหน้า ซึ่งอาจเปิดหน้าต่างพิมพ์ทีละหน้า
- ลบคอลัมน์สถานะแล้ว แถวที่เคยเสร็จแต่เลยกำหนดจะเตือนอีกครั้ง เพราะไม่มีอะไรบอกว่าเสร็จแล้ว
- Ctrl+Z ไม่คืนสี `notify:*`
- ป้ายกลุ่มบนแถบเครื่องมือกว้างคงที่ 124 พิกเซล ดังนั้นป้ายภาษาไทยที่ยาวจะขึ้นบรรทัดใหม่
- เมนูลอยของปุ่ม “+ คอลัมน์” ไม่ตรวจโหมดมุมมองเอง มีปุ่มที่ซ่อนและ `AddSystemColumnAsync` เป็นตัวกัน
- ภาพและการพิมพ์ไม่วาดสีตัวอักษรของเลขแถว และไม่ใช้สี `section:table`
- ช่องความกว้างในหน้าตั้งค่าคอลัมน์เดิม (`ColumnSettingsDialog`) ยังเป็นตัวเลื่อนตัวเลข จึงปัดและจำกัดค่าเอง (801 กลายเป็น 800) ต่างจากกล่องความกว้างของ 2.6 ที่ปฏิเสธตัวเลขนอกช่วง

ชุดนี้ยังไม่ได้ทดสอบบน Windows จริง

## English

TableNote 2.5.0 brings features 2.1 through 2.6.

- **2.1** Collapsible column groups. CSV/XLSX export and Excel-style copy still include collapsed columns. Pasting from Excel still skips hidden columns.
- **2.2** Image export and printing of the table as shown on screen.
- **2.3** A detail table for chosen cells.
- **2.4** Alert boxes: add, edit, reorder, and delete (asks first). These edits are not undone with Ctrl+Z.
- **2.5** RGB colours stored in `partColors`. An alert box is `alert:{id}`.
- **2.6** Typed column width (72–800) and row height (`rowHeights`).
- Toolbar buttons are grouped into 5 labelled groups, and a top menu bar (File / Table / Column / Row / View / Help) reuses the right-click menu builders.
- The status column and the reminder-date column can be deleted and added back, at most one of each. Older files still open.
- Print fixes: a page break does not split a row, the column header is repeated on every page, a multi-page job is sent as one PDF, print pages are 200 dpi, and temporary print files are kept and removed after one hour.

**Security:** `System.Drawing.Common` is pinned to 4.7.3, fixing GHSA-rxg9-xrhp-64gj (critical), which was pulled in by `Microsoft.Toolkit.Uwp.Notifications` 7.1.3.

The save-file format stays at version 6. A TableNote 2.4.2 file (format version 5) still opens. The first save writes version 6 and keeps the existing data.

### Known limitations

- Printing has not been tested on a real Windows printer. If the PDF print verb fails, printing falls back to one PNG per page, which may show one dialog per page.
- Deleting the status column makes rows that were done but overdue alert again, because nothing marks them done.
- Undo does not restore `notify:*` colours.
- Toolbar group labels are a fixed 124px wide, so a long Thai label wraps.
- The “+ column” flyout itself does not check view mode. The hidden button and `AddSystemColumnAsync` guard it.
- Image and print do not draw row-number text colour or `section:table`.
- The width field in the older Column settings dialog (`ColumnSettingsDialog`) still uses a numeric stepper, which silently clamps and rounds (801 becomes 800). The 2.6 column-width dialog rejects a number outside 72–800.

This build has not been tested on a real Windows machine.

## v2.4.2 (12 November 2026)

TableNote 2.4.2

- English is the default UI. User-facing strings live in `lang/*.json`; add a language by copying `en.json`.
- The taskbar icon is shown in normal use. When the window is pinned to the desktop, the app is tray-only.
- Fixed a crash when several reminders fire at once. Errors are logged to `tablenote.log`.
- Export dates use ISO `yyyy-MM-dd`.
- Added README, CONTRIBUTING, CHANGELOG, and LICENSE.

The Windows x64 build will be attached separately.

Built with AI (Grok) for office use.

## v2.4.0 (12 November 2026)

Review build of TableNote v2.4.0 for Windows x64.
Built with AI (Grok) for office use.

Downloads
- TableNote-win-x64-v2.4.0-review.zip: unzip and run TableNote.exe (no install needed)
- TableNote-source-v2.4.0-review.zip: source code (C# / .NET)

Notes
- User data is stored locally in AppData, not in this repository.
- This is a review build; please report any issues.
