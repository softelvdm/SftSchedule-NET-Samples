using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

using Softelvdm.SftScheduleNET;

namespace EventViewer {
    public partial class Form1 : Form {
        public Form1() {
            InitializeComponent();
            DpiChanged += Form1_DpiChanged;
            listView1.DpiChangedAfterParent += listView1_DpiChangedAfterParent;

            // a few appointments in the current week
            DateTime monday = DateTime.Today.AddDays(1 - (int)DateTime.Today.DayOfWeek);
            AppointmentClass standup = sftSchedule1.Appointments.Add(monday.AddHours(9), monday.AddHours(9.5), "Stand-up");
            standup.RecurrenceRule = RecurrenceRuleClass.Parse("FREQ=WEEKLY;BYDAY=MO,WE,FR");
            sftSchedule1.Appointments.Add(monday.AddDays(1).AddHours(10), monday.AddDays(1).AddHours(12), "Workshop");
            sftSchedule1.Appointments.Add(monday.AddDays(3).AddHours(14), monday.AddDays(3).AddHours(15), "Phone call");
            sftSchedule1.Appointments.Add(monday.AddDays(2), monday.AddDays(4), "Trade show").AllDay = true;

            // a note and a few tasks
            sftSchedule1.Notes.Add(monday.AddDays(1), "Release day");
            sftSchedule1.Tasks.Add(monday.AddDays(1), "Write the release notes");
            sftSchedule1.Tasks.Add(monday.AddDays(3), "Call the customer").Priority = TaskPriorityEnum.High;
            sftSchedule1.Tasks.Add(monday.AddDays(4), "Weekly report").RecurrenceRule = RecurrenceRuleClass.Parse("FREQ=WEEKLY;BYDAY=FR");
        }

        private string strLastEvent = "";
        private bool fLastEventDup = false;

        // This is a small helper routine to show all properties and fields of an object
        private void DumpValues(string title, object o) {

            string s = "";

            if (strLastEvent == title) {
                if (!fLastEventDup) {
                    s = "Additional " + title + " events ... now suppressed";
                    fLastEventDup = true;
                } else
                    return;
            } else {
                strLastEvent = title;
                fLastEventDup = false;

                PropertyInfo[] api = o.GetType().GetProperties();
                foreach (PropertyInfo pi in api)
                    s += pi.Name + "=" + Describe(pi.GetValue(o, new object[] { })) + " ";
                FieldInfo[] afi = o.GetType().GetFields();
                foreach (FieldInfo fi in afi)
                    s += fi.Name + "=" + Describe(fi.GetValue(o)) + " ";
            }

            ListViewItem item = listView1.Items.Add(new ListViewItem(new string[] { title, s }));
            listView1.SelectedItems.Clear();
            item.Selected = true;
            item.EnsureVisible();
        }

        private string Describe(object value) {
            return value == null ? "null" : value is DateTime ? DateText((DateTime)value, "g") : value.ToString();
        }
        // The calendar of a culture does not have all dates: the Hijri calendar ends in 2077, the Japanese one starts in 1868.
        private static string DateText(DateTime date, string format) {
            CultureInfo culture = CultureInfo.CurrentCulture;
            Calendar calendar = culture.DateTimeFormat.Calendar;
            if (date < calendar.MinSupportedDateTime || date > calendar.MaxSupportedDateTime)
                culture = CultureInfo.InvariantCulture;
            return date.ToString(format, culture);
        }

        private void buttonClear_Click(object sender, EventArgs e) {
            listView1.Items.Clear();
            strLastEvent = "";
            fLastEventDup = false;
        }

        // True if the appointment lies within the working hours of its day. All-day appointments are accepted.
        private bool InWorkingHours(AppointmentClass appointment) {
            if (appointment.AllDay)
                return true;
            DateTime day = appointment.Start.Date;
            DaysOfWeekEnum flag = (DaysOfWeekEnum)(1 << (int)day.DayOfWeek);
            return sftSchedule1.WorkingHours.Any(w => (w.Days & flag) != 0 && appointment.Start >= day + w.Start && appointment.End <= day + w.End);
        }

        // sftSchedule1 - the events before a change can refuse it

        private void sftSchedule1_AppointmentAdding(object sender, AppointmentCancelEventArgs e) {
            if (checkWorkingHours.Checked && !InWorkingHours(e.Appointment)) {
                e.Cancel = true;
                DumpValues("sftSchedule1.AppointmentAdding (canceled, outside of the working hours)", e);
            } else
                DumpValues("sftSchedule1.AppointmentAdding", e);
        }

        private void sftSchedule1_AppointmentAdded(object sender, AppointmentEventArgs e) {
            DumpValues("sftSchedule1.AppointmentAdded", e);
        }

        private void sftSchedule1_AppointmentChanging(object sender, AppointmentChangingEventArgs e) {
            // e.Appointment still has the old values, e.NewValues has the new ones
            if (checkWorkingHours.Checked && !InWorkingHours(e.NewValues)) {
                e.Cancel = true;
                DumpValues("sftSchedule1.AppointmentChanging (canceled, outside of the working hours)", e);
            } else
                DumpValues("sftSchedule1.AppointmentChanging", e);
        }

        private void sftSchedule1_AppointmentChanged(object sender, AppointmentEventArgs e) {
            DumpValues("sftSchedule1.AppointmentChanged", e);
        }

        private void sftSchedule1_AppointmentDeleting(object sender, AppointmentCancelEventArgs e) {
            DumpValues("sftSchedule1.AppointmentDeleting", e);

            // e.Cancel = true; would keep the appointment
        }

        private void sftSchedule1_AppointmentDeleted(object sender, AppointmentEventArgs e) {
            DumpValues("sftSchedule1.AppointmentDeleted", e);
        }

        private void sftSchedule1_AppointmentEditing(object sender, AppointmentEditingEventArgs e) {
            DumpValues("sftSchedule1.AppointmentEditing", e);

            // an application can show its own dialog for e.Appointment here and set e.DialogResult
        }

        private void sftSchedule1_AppointmentClick(object sender, AppointmentMouseEventArgs e) {
            DumpValues("sftSchedule1.AppointmentClick", e);
        }

        private void sftSchedule1_AppointmentDoubleClick(object sender, AppointmentMouseEventArgs e) {
            DumpValues("sftSchedule1.AppointmentDoubleClick", e);
        }

        private void sftSchedule1_AppointmentFormatting(object sender, AppointmentFormattingEventArgs e) {
            // DumpValues("sftSchedule1.AppointmentFormatting", e);  // deliberately suppressed, it occurs for every appointment shown
        }

        private void sftSchedule1_CellFormatting(object sender, CellFormattingEventArgs e) {
            // DumpValues("sftSchedule1.CellFormatting", e);  // deliberately suppressed, it occurs for every time shown
        }

        private void sftSchedule1_ContextMenuOpening(object sender, ScheduleMenuEventArgs e) {
            DumpValues("sftSchedule1.ContextMenuOpening", e);

            // e.Menu.Items can be changed here, e.Cancel = true; would show no menu
        }

        private void sftSchedule1_LoadAppointments(object sender, LoadAppointmentsEventArgs e) {
            DumpValues("sftSchedule1.LoadAppointments (" + DateText(e.Start, "d") + " - " + DateText(e.End, "d") + ")", e);

            // an application can read the appointments of the period from a database here and add them with e.AddRange
        }

        private void sftSchedule1_ReminderDue(object sender, ReminderEventArgs e) {
            DumpValues("sftSchedule1.ReminderDue", e);
        }

        // sftSchedule1 - notes and tasks

        private void sftSchedule1_NoteChanging(object sender, NoteChangingEventArgs e) {
            DumpValues("sftSchedule1.NoteChanging", e);

            // e.NewValues has the new values, or is null if the note is deleted; e.Cancel = true; would keep the note as it is
        }

        private void sftSchedule1_NoteChanged(object sender, NoteEventArgs e) {
            DumpValues("sftSchedule1.NoteChanged", e);
        }

        private void sftSchedule1_NoteEditing(object sender, NoteEditingEventArgs e) {
            DumpValues("sftSchedule1.NoteEditing", e);

            // an application can show its own dialog for e.Note here and set e.DialogResult
        }

        private void sftSchedule1_TaskChanging(object sender, TaskChangingEventArgs e) {
            DumpValues("sftSchedule1.TaskChanging", e);

            // checking a task is a change too; e.Cancel = true; would keep the task as it is
        }

        private void sftSchedule1_TaskChanged(object sender, TaskEventArgs e) {
            DumpValues("sftSchedule1.TaskChanged", e);
        }

        private void sftSchedule1_TaskEditing(object sender, TaskEditingEventArgs e) {
            DumpValues("sftSchedule1.TaskEditing", e);

            // an application can show its own dialog for e.Task here and set e.DialogResult
        }

        // sftSchedule1 - other events

        private void sftSchedule1_SelectionChanged(object sender, EventArgs e) {
            DumpValues("sftSchedule1.SelectionChanged (" + (sftSchedule1.SelectedOccurrence != null ? sftSchedule1.SelectedOccurrence.ToString() : Describe(sftSchedule1.SelectionStart)) + ")", e);
        }

        private void sftSchedule1_ViewChanged(object sender, EventArgs e) {
            DumpValues("sftSchedule1.ViewChanged (" + sftSchedule1.View + ")", e);
        }

        private void sftSchedule1_VisibleRangeChanged(object sender, EventArgs e) {
            DumpValues("sftSchedule1.VisibleRangeChanged (" + DateText(sftSchedule1.VisibleStart, "d") + " - " + DateText(sftSchedule1.VisibleEnd, "d") + ")", e);
        }

        private void sftSchedule1_Enter(object sender, EventArgs e) {
            DumpValues("sftSchedule1.Enter", e);
        }

        private void sftSchedule1_Leave(object sender, EventArgs e) {
            DumpValues("sftSchedule1.Leave", e);
        }

        private void sftSchedule1_KeyDown(object sender, KeyEventArgs e) {
            DumpValues("sftSchedule1.KeyDown", e);
        }

        // sftScheduleNavigator1

        private void sftScheduleNavigator1_SelectedDateChanged(object sender, EventArgs e) {
            DumpValues("sftScheduleNavigator1.SelectedDateChanged (" + DateText(sftScheduleNavigator1.SelectedDate, "d") + ")", e);
        }

        private void sftScheduleNavigator1_DayFormatting(object sender, DayFormattingEventArgs e) {
            // DumpValues("sftScheduleNavigator1.DayFormatting", e);  // deliberately suppressed, it occurs for every day shown
        }

        private void sftScheduleNavigator1_Enter(object sender, EventArgs e) {
            DumpValues("sftScheduleNavigator1.Enter", e);
        }

        private void sftScheduleNavigator1_Leave(object sender, EventArgs e) {
            DumpValues("sftScheduleNavigator1.Leave", e);
        }

        private void sftScheduleNavigator1_KeyDown(object sender, KeyEventArgs e) {
            DumpValues("sftScheduleNavigator1.KeyDown", e);
        }

        private void sftScheduleNavigator1_MouseDown(object sender, MouseEventArgs e) {
            DumpValues("sftScheduleNavigator1.MouseDown", e);
        }

        // sftScheduleTaskList1

        private void sftScheduleTaskList1_SelectedTaskChanged(object sender, EventArgs e) {
            DumpValues("sftScheduleTaskList1.SelectedTaskChanged (" + Describe(sftScheduleTaskList1.SelectedTask) + ")", e);
        }

        private void sftScheduleTaskList1_ContextMenuOpening(object sender, TaskListMenuEventArgs e) {
            DumpValues("sftScheduleTaskList1.ContextMenuOpening", e);

            // e.Menu.Items can be changed here, e.Cancel = true; would show no menu
        }

        private void sftScheduleTaskList1_Enter(object sender, EventArgs e) {
            DumpValues("sftScheduleTaskList1.Enter", e);
        }

        private void sftScheduleTaskList1_Leave(object sender, EventArgs e) {
            DumpValues("sftScheduleTaskList1.Leave", e);
        }

        private void sftScheduleTaskList1_KeyDown(object sender, KeyEventArgs e) {
            DumpValues("sftScheduleTaskList1.KeyDown", e);
        }

        // Windows Forms scales a ListView with its form, but not the widths of its columns.
        private void Form1_DpiChanged(object sender, DpiChangedEventArgs e) {
            foreach (ColumnHeader column in listView1.Columns)
                column.Width = (int)Math.Round(column.Width * e.DeviceDpiNew / (float)e.DeviceDpiOld);
        }

        // Windows Forms gives a ListView its new font without drawing it again.
        private void listView1_DpiChangedAfterParent(object sender, EventArgs e) {
            listView1.Invalidate(true);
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
