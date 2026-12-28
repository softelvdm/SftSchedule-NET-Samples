using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

using Softelvdm.SftScheduleNET;
using Softelvdm.SftScheduleNET.Controls;

namespace DemoSample {
    public partial class Form1 : Form {

        // the time zones in comboZone
        private readonly string[] zones = { "", "UTC", "America/New_York", "Europe/London", "Europe/Berlin", "Asia/Tokyo" };

        public Form1() {
            InitializeComponent();

            AddAppointments();
            AddNotesAndTasks();
            foreach (ResourceClass resource in sftSchedule1.Resources)
                checkedListResources.Items.Add(resource, resource.Visible);

            FillCombo(comboView, typeof(ScheduleViewEnum), sftSchedule1.View);
            FillCombo(comboGrouping, typeof(ResourceGroupingEnum), sftSchedule1.Grouping);
            comboCulture.Items.AddRange(new object[] {
                "(Windows setting)",
                "English (United States)",
                "German (Germany)",
                "French (France)",
                "Japanese (Japan), Japanese calendar",
                "Arabic (Saudi Arabia), Hijri calendar",
                "Hebrew (Israel)",
                "Thai (Thailand), Buddhist calendar",
                "Persian (Iran), Persian calendar",
                "Spanish (Spain)",
            });
            comboCulture.SelectedIndex = 0;
            comboLanguage.Items.AddRange(new object[] { "English", "Fran\u00e7ais", "Deutsch", "Espa\u00f1ol" });
            comboLanguage.SelectedIndex = 0;
            FillCombo(comboDarkMode, typeof(DarkModeEnum), sftSchedule1.DarkMode);
            FillCombo(comboHighContrast, typeof(HighContrastModeEnum), sftSchedule1.HighContrastMode);
            comboInterval.Items.AddRange(new object[] { 5, 10, 15, 30, 60 });
            comboInterval.SelectedItem = (int)sftSchedule1.DayView.TimeInterval.TotalMinutes;
            FillCombo(comboScale, typeof(TimelineScaleEnum), sftSchedule1.TimelineView.Scale);
            comboZone.Items.Add("(none)");
            comboZone.Items.AddRange(zones.Skip(1).ToArray());
            comboZone.SelectedIndex = 0;
            checkHolidays_CheckedChanged(checkHolidays, EventArgs.Empty);
            checkWeekNumbers_CheckedChanged(checkWeekNumbers, EventArgs.Empty);
            ShowSelection();
        }

        // On the .NET Framework, a ComboBox in a container and a NumericUpDown keep their old font, and a CheckedListBox the height
        // of its rows, when the window moves to a monitor with another scale. Setting another font and then the inherited one
        // again makes them use the new one.
        private void Form1_DpiChanged(object sender, DpiChangedEventArgs e) {
            BeginInvoke(new MethodInvoker(delegate {
                foreach (Control c in groupOptions.Controls.Cast<Control>().Concat(groupResources.Controls.Cast<Control>())) {
                    if (!(c is ComboBox) && !(c is NumericUpDown) && !(c is CheckedListBox)) continue;
                    using (Font other = new Font(Font.FontFamily, Font.Size + 1, Font.Style, Font.Unit)) {
                        c.Font = other;
                        c.Font = null;
                    }
                }
            }));
        }

        private void FillCombo(ComboBox combo, Type enumType, object current) {
            foreach (object value in Enum.GetValues(enumType))
                combo.Items.Add(value);
            combo.SelectedItem = current;
        }

        // Appointments

        private void AddAppointments() {
            sftSchedule1.Resources.Add("anna", "Anna Weber").Color = Color.FromArgb(0, 120, 140);
            sftSchedule1.Resources.Add("ben", "Ben Ortiz").Color = Color.FromArgb(190, 60, 110);
            sftSchedule1.Resources.Add("room", "Meeting Room").Color = Color.FromArgb(110, 110, 120);
            sftSchedule1.Categories.Add("Customer", Color.FromArgb(16, 124, 65));
            sftSchedule1.Categories.Add("Internal", Color.FromArgb(0, 95, 184));
            sftSchedule1.Categories.Add("Travel", Color.FromArgb(202, 80, 16));
            sftSchedule1.Categories.Add("Personal", Color.FromArgb(135, 100, 184));

            // the Monday of this week; on a Sunday, the next day
            DateTime monday = DateTime.Today.AddDays(1 - (int)DateTime.Today.DayOfWeek);

            // a repeating appointment, with a deleted occurrence on Thursday and a changed one on Wednesday
            AppointmentClass standup = Add(monday.AddDays(-28), 9, 0, 15, "Stand-up", "Online", "Internal", "anna", "ben");
            standup.RecurrenceRule = RecurrenceRuleClass.Parse("FREQ=WEEKLY;BYDAY=MO,TU,WE,TH,FR");
            standup.ExceptionDates.Add(monday.AddDays(3).AddHours(9));
            AppointmentClass late = new AppointmentClass(monday.AddDays(2).AddHours(9.5), monday.AddDays(2).AddHours(10), "Stand-up (later and longer)");
            late.OriginalStart = monday.AddDays(2).AddHours(9);
            late.Category = "Internal";
            late.ResourceIds.Add("anna");
            late.ResourceIds.Add("ben");
            standup.ChangedOccurrences.Add(late);
            // a series starts on an occurrence: the last Friday of the month before
            DateTime lastFriday = new DateTime(monday.Year, monday.Month, 1).AddDays(-1);
            while (lastFriday.DayOfWeek != DayOfWeek.Friday) lastFriday = lastFriday.AddDays(-1);
            Add(lastFriday, 16, 0, 60, "Review of the month", "", "Internal", "anna", "ben", "room").RecurrenceRule = RecurrenceRuleClass.Parse("FREQ=MONTHLY;BYDAY=-1FR");

            Add(monday, 10, 0, 90, "Project review with Contoso", "Meeting Room", "Customer", "anna", "room").ReminderTime = TimeSpan.FromMinutes(15);
            Add(monday, 10, 30, 60, "Phone call", "", "Customer", "ben").BusyStatus = BusyStatusEnum.Tentative;
            Add(monday, 13, 0, 120, "Prepare the release notes", "", "Internal", "ben");
            Add(monday.AddDays(1), 10, 0, 180, "Workshop", "Meeting Room", "Customer", "anna", "ben", "room");
            Add(monday.AddDays(1), 14, 30, 60, "Interview", "", "Internal", "anna").BusyStatus = BusyStatusEnum.Tentative;
            Add(monday.AddDays(2), 11, 0, 60, "Support case 4711", "", "Customer", "ben");
            Add(monday.AddDays(2), 11, 30, 90, "Support case 4712", "", "Customer", "ben");
            Add(monday.AddDays(2), 12, 0, 60, "Lunch with Carla", "Main Street 5", "Personal", "anna").BusyStatus = BusyStatusEnum.Free;
            Add(monday.AddDays(3), 15, 0, 45, "Dentist", "Main Street 5", "Personal", "anna").BusyStatus = BusyStatusEnum.OutOfOffice;
            Add(monday.AddDays(3), 10, 0, 120, "Planning", "Meeting Room", "Internal", "ben", "room");
            Add(monday.AddDays(4), 9, 30, 150, "Training", "Meeting Room", "Internal", "anna", "ben", "room").BackColor = Color.FromArgb(255, 236, 160);

            // all day: the end is the midnight after the last day
            AddDays(monday.AddDays(3), 2, "Trade show", "Orlando", "Travel", "ben");
            AddDays(monday.AddDays(7), 5, "Vacation", "", "Personal", "anna").BusyStatus = BusyStatusEnum.OutOfOffice;
        }

        // Notes and tasks

        // A note belongs to a day and to one resource, or to all of them. A task is shown on its due date and in the task list.
        private void AddNotesAndTasks() {
            DateTime monday = DateTime.Today.AddDays(1 - (int)DateTime.Today.DayOfWeek);

            sftSchedule1.Notes.Add(monday, "Release week: no changes to the build server");
            sftSchedule1.Notes.Add(monday.AddDays(1), "Works from home").ResourceId = "anna";
            sftSchedule1.Notes.Add(monday.AddDays(4), "The office closes at 3 PM");

            TaskClass offer = AddTask(monday.AddDays(1), "Send the offer to Contoso", "Customer", "anna");
            offer.Priority = TaskPriorityEnum.High;
            offer.ReminderDate = monday.AddDays(1).AddHours(9);
            AddTask(monday.AddDays(2), "Book the hotel for the trade show", "Travel", "ben").PercentComplete = 50;
            // due before this week and not completed: overdue
            AddTask(monday.AddDays(-3), "Update the price list", "Internal", "ben");
            AddTask(monday.AddDays(-4), "Renew the domain", "Internal", "anna").Completed = true;
            // completing a repeating task adds a completed copy and moves the task to its next date
            AddTask(monday.AddDays(4), "Weekly report", "Internal", "anna").RecurrenceRule = RecurrenceRuleClass.Parse("FREQ=WEEKLY;BYDAY=FR");
            // without a due date, a task is only in the task list
            TaskClass chairs = new TaskClass { Subject = "Order new chairs", Priority = TaskPriorityEnum.Low };
            chairs.ResourceIds.Add("room");
            sftSchedule1.Tasks.Add(chairs);
        }

        private TaskClass AddTask(DateTime due, string subject, string category, string resourceId) {
            TaskClass task = sftSchedule1.Tasks.Add(due, subject);
            task.Category = category;
            task.ResourceIds.Add(resourceId);
            return task;
        }

        private void checkItems_CheckedChanged(object sender, EventArgs e) {
            sftSchedule1.ShowNotes = sftSchedule1.ShowTasks = checkItems.Checked;
        }

        private AppointmentClass Add(DateTime day, int hour, int minute, int minutes, string subject, string location, string category, params string[] resourceIds) {
            DateTime start = day.AddHours(hour).AddMinutes(minute);
            AppointmentClass appointment = sftSchedule1.Appointments.Add(start, start.AddMinutes(minutes), subject);
            appointment.Location = location;
            appointment.Category = category;
            foreach (string id in resourceIds)
                appointment.ResourceIds.Add(id);
            return appointment;
        }

        private AppointmentClass AddDays(DateTime first, int days, string subject, string location, string category, params string[] resourceIds) {
            AppointmentClass appointment = Add(first, 0, 0, days * 24 * 60, subject, location, category, resourceIds);
            appointment.AllDay = true;
            return appointment;
        }

        private void checkedListResources_ItemCheck(object sender, ItemCheckEventArgs e) {
            ((ResourceClass)checkedListResources.Items[e.Index]).Visible = e.NewValue == CheckState.Checked;
        }

        // Options

        private void comboView_SelectedIndexChanged(object sender, EventArgs e) {
            sftSchedule1.View = (ScheduleViewEnum)comboView.SelectedItem;
        }

        private void sftSchedule1_ViewChanged(object sender, EventArgs e) {
            comboView.SelectedItem = sftSchedule1.View;
        }

        private void comboGrouping_SelectedIndexChanged(object sender, EventArgs e) {
            sftSchedule1.Grouping = (ResourceGroupingEnum)comboGrouping.SelectedItem;
        }

        private CultureInfo SelectedCulture() {
            CultureInfo culture;
            switch (comboCulture.SelectedIndex) {
            case 1: return new CultureInfo("en-US");
            case 2: return new CultureInfo("de-DE");
            case 3: return new CultureInfo("fr-FR");
            case 4:
                culture = new CultureInfo("ja-JP");
                culture.DateTimeFormat.Calendar = new JapaneseCalendar();
                return culture;
            case 5: return new CultureInfo("ar-SA");
            case 6: return new CultureInfo("he-IL");
            case 7: return new CultureInfo("th-TH");
            case 8: return new CultureInfo("fa-IR");
            case 9: return new CultureInfo("es-ES");
            default: return null;
            }
        }

        // The navigator and the task list take the culture, the colors and the time zone from the schedule.
        private void comboCulture_SelectedIndexChanged(object sender, EventArgs e) {
            CultureInfo culture = SelectedCulture();
            sftSchedule1.Culture = culture;
            checkRightToLeft.Checked = culture != null && culture.TextInfo.IsRightToLeft;
            ShowSelection();
        }

        // The texts of a language come from the texts files of SftSchedule/NET, which the project embeds.
        private void comboLanguage_SelectedIndexChanged(object sender, EventArgs e) {
            string[] files = { "en", "fr", "de", "es" };
            using (Stream stream = GetType().Assembly.GetManifestResourceStream("SftScheduleTexts." + files[comboLanguage.SelectedIndex] + ".txt"))
            using (StreamReader reader = new StreamReader(stream))
                sftSchedule1.Texts.Import(reader.ReadToEnd());
        }

        private void checkRightToLeft_CheckedChanged(object sender, EventArgs e) {
            sftSchedule1.RightToLeft = sftScheduleNavigator1.RightToLeft = sftScheduleTaskList1.RightToLeft = checkRightToLeft.Checked ? RightToLeft.Yes : RightToLeft.No;
        }

        private void comboDarkMode_SelectedIndexChanged(object sender, EventArgs e) {
            sftSchedule1.DarkMode = sftScheduleNavigator1.DarkMode = sftScheduleTaskList1.DarkMode = (DarkModeEnum)comboDarkMode.SelectedItem;
        }

        private void comboHighContrast_SelectedIndexChanged(object sender, EventArgs e) {
            sftSchedule1.HighContrastMode = sftScheduleNavigator1.HighContrastMode = sftScheduleTaskList1.HighContrastMode = (HighContrastModeEnum)comboHighContrast.SelectedItem;
        }

        private void comboInterval_SelectedIndexChanged(object sender, EventArgs e) {
            sftSchedule1.DayView.TimeInterval = TimeSpan.FromMinutes((int)comboInterval.SelectedItem);
        }

        private void comboScale_SelectedIndexChanged(object sender, EventArgs e) {
            sftSchedule1.TimelineView.Scale = (TimelineScaleEnum)comboScale.SelectedItem;
        }

        private void comboZone_SelectedIndexChanged(object sender, EventArgs e) {
            string zone = zones[comboZone.SelectedIndex];
            sftSchedule1.DayView.SecondTimeZoneId = zone;
            sftSchedule1.DayView.SecondTimeZoneLabel = zone.Substring(zone.IndexOf('/') + 1).Replace('_', ' ');
        }

        private void workingHours_ValueChanged(object sender, EventArgs e) {
            if (numericStart.Value >= numericEnd.Value || sftSchedule1.WorkingHours.Count == 0) return;
            sftSchedule1.WorkingHours[0].Start = TimeSpan.FromHours((int)numericStart.Value);
            sftSchedule1.WorkingHours[0].End = TimeSpan.FromHours((int)numericEnd.Value);
        }

        private void checkWeekNumbers_CheckedChanged(object sender, EventArgs e) {
            sftSchedule1.MonthView.ShowWeekNumbers = sftSchedule1.YearView.ShowWeekNumbers = checkWeekNumbers.Checked;
            sftScheduleNavigator1.Calendar.ShowWeekNumbers = checkWeekNumbers.Checked;
        }

        // Special dates repeat every year, month or week, and can be bold, colored or show a tooltip.
        private void checkHolidays_CheckedChanged(object sender, EventArgs e) {
            sftSchedule1.SpecialDates.Clear();
            if (!checkHolidays.Checked)
                return;
            int year = DateTime.Today.Year;
            AddHoliday(new DateTime(year, 1, 1), "New Year's Day");
            AddHoliday(new DateTime(year, 7, 4), "Independence Day");
            AddHoliday(new DateTime(year, 12, 25), "Christmas Day");
            SpecialDateClass payday = sftSchedule1.SpecialDates.Add(new DateTime(year, 1, 15), RecurrenceEnum.Monthly);
            payday.ForeColor = Color.SeaGreen;
            payday.ToolTip = "Payday";
        }

        private void AddHoliday(DateTime date, string name) {
            SpecialDateClass holiday = sftSchedule1.SpecialDates.Add(date, RecurrenceEnum.Annually);
            holiday.Bold = true;
            holiday.ForeColor = Color.Firebrick;
            holiday.ToolTip = name;
        }

        private void checkUser_CheckedChanged(object sender, EventArgs e) {
            sftSchedule1.AllowAdd = checkAdd.Checked;
            sftSchedule1.AllowEdit = checkEdit.Checked;
            sftSchedule1.AllowMove = checkMove.Checked;
            sftSchedule1.AllowResize = checkResize.Checked;
            sftSchedule1.AllowDelete = checkDelete.Checked;
            sftSchedule1.AllowOverlapping = checkOverlap.Checked;
        }

        // The AppointmentFormatting event can change how any appointment is shown; here it adds the names of the people and
        // the room, and shows past appointments in gray.
        private void sftSchedule1_AppointmentFormatting(object sender, AppointmentFormattingEventArgs e) {
            if (!checkFormatting.Checked)
                return;
            string names = string.Join(", ", sftSchedule1.Resources.Where(r => e.Occurrence.Appointment.ResourceIds.Contains(r.Id)).Select(r => r.Name));
            e.Details = string.IsNullOrEmpty(e.Details) ? names : e.Details + " - " + names;
            if (e.Occurrence.End < DateTime.Now) {
                e.ForeColor = Color.Gray;
                e.BarColor = Color.Gray;
            }
        }

        private void checkFormatting_CheckedChanged(object sender, EventArgs e) {
            sftSchedule1.RefreshAppointments();
        }

        // The CellFormatting event can change the background of any time; here the lunch hour does not belong to the working hours.
        private void sftSchedule1_CellFormatting(object sender, CellFormattingEventArgs e) {
            if (checkLunch.Checked && !e.AllDay && e.Start.Hour == 12)
                e.IsWorkingTime = false;
        }

        private void checkLunch_CheckedChanged(object sender, EventArgs e) {
            sftSchedule1.RefreshAppointments();
        }

        // Selection

        private void sftSchedule1_SelectionChanged(object sender, EventArgs e) {
            ShowSelection();
        }

        private void ShowSelection() {
            string text = "(none)";
            OccurrenceClass occurrence = sftSchedule1.SelectedOccurrence;
            if (occurrence != null)
                text = occurrence.Appointment.Subject + ", " + DateText(occurrence.Start) + (occurrence.IsRecurring ? " (repeating)" : "");
            else if (sftSchedule1.SelectedNote != null)
                text = "note, " + sftSchedule1.SelectedNote.Text;
            else if (sftSchedule1.SelectedTask != null)
                text = "task, " + sftSchedule1.SelectedTask.Subject;
            else if (sftSchedule1.SelectionStart.HasValue) {
                text = DateText(sftSchedule1.SelectionStart.Value) + " - " + DateText(sftSchedule1.SelectionEnd.Value);
                if (sftSchedule1.SelectedResource != null)
                    text += ", " + sftSchedule1.SelectedResource.Name;
            }
            labelSelection.Text = "Selected: " + text;
        }

        // The calendar of a culture does not have all dates: the Hijri calendar ends in 2077, the Japanese one starts in 1868.
        private string DateText(DateTime date) {
            CultureInfo culture = sftSchedule1.Culture ?? CultureInfo.CurrentCulture;
            Calendar calendar = culture.DateTimeFormat.Calendar;
            if (date < calendar.MinSupportedDateTime || date > calendar.MaxSupportedDateTime)
                culture = CultureInfo.InvariantCulture;
            return date.ToString("f", culture);
        }

        // Windows Forms on .NET Framework lays out a form that opens on a monitor whose scaling differs from the primary monitor's
        // for the primary monitor and never scales it; the message it missed makes it scale for the monitor the window is on.
        // It is sent before the Load event, whose handlers can then measure texts in the scaled font.
        protected override void OnLoad(EventArgs e) {
            int dpi = (int)GetDpiForWindow(Handle);
            if (dpi != DeviceDpi) {
                float factor = dpi / (float)DeviceDpi;
                Size size = SizeFromClientSize(ClientSize);
                RECT bounds = new RECT { left = Left, top = Top, right = Left + (int)Math.Round(size.Width * factor), bottom = Top + (int)Math.Round(size.Height * factor) };
                SendMessage(Handle, WM_DPICHANGED, (IntPtr)(dpi << 16 | dpi), ref bounds);
            }
            base.OnLoad(e);
        }

        // The new window has the frame of its monitor, which leaves more or less room inside than the form was laid out for.
        protected override void CreateHandle() {
            Size client = ClientSize;
            SuspendLayout();
            base.CreateHandle();
            if (GetDpiForWindow(Handle) != DeviceDpi && WindowState == FormWindowState.Normal)
                Size += client - ClientSize;
            ResumeLayout();
        }

        private const int WM_DPICHANGED = 0x02E0;
        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int left, top, right, bottom; }
        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr hwnd);
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, ref RECT lParam);
    }
}
