using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

using Softelvdm.SftScheduleNET;

namespace Bookings {
    // Meeting rooms and their bookings in two tables. The schedule writes what the user does to the rows, and shows what
    // changes in the rows. Here the tables are saved in an XML file; with a database, a data adapter would fill and update them.
    public partial class Form1 : Form {

        private readonly DataSet dataSet = new DataSet("RoomBookings");
        private bool unreadable;    // the file exists, but could not be read
        private string fileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Softelvdm\SftSchedule NET 3.0 Samples\Bookings.xml");

        public Form1() {
            InitializeComponent();

            // the dialog of the control speaks of rooms and bookings
            sftSchedule1.Texts[ScheduleTextEnum.ResourcesLabel] = "R&ooms:";
            sftSchedule1.Texts[ScheduleTextEnum.NewAppointment] = "&New Booking...";
            sftSchedule1.Texts[ScheduleTextEnum.NewAllDayAppointment] = "New &All-Day Booking...";
            sftSchedule1.Texts[ScheduleTextEnum.NewAppointmentTitle] = "New Booking";
            sftSchedule1.Texts[ScheduleTextEnum.AppointmentTitle] = "{0} - Booking";
            sftSchedule1.Texts[ScheduleTextEnum.TimeTaken] = "The room is already booked at this time.";
            sftSchedule1.Categories.Add("Internal", Color.FromArgb(0, 95, 184));
            sftSchedule1.Categories.Add("Customer", Color.FromArgb(16, 124, 65));
            sftSchedule1.Categories.Add("Maintenance", Color.FromArgb(202, 80, 16));
        }

        private void Form1_Load(object sender, EventArgs e) {
            CreateTables();
            if (!ReadBookings())
                AddExamples();

            // The Mappings property names the columns, see the Properties window. The columns of the rooms have the names the
            // control expects: Id, Name and Color.
            sftSchedule1.ResourceDataSource = dataSet;
            sftSchedule1.ResourceDataMember = "Rooms";
            sftSchedule1.DataSource = dataSet;
            sftSchedule1.DataMember = "Bookings";
            gridRooms.DataSource = dataSet;
            gridRooms.DataMember = "Rooms";
            gridBookings.DataSource = dataSet;
            gridBookings.DataMember = "Bookings";
            ShowState();
        }

        // The tables

        private void CreateTables() {
            DataTable rooms = dataSet.Tables.Add("Rooms");
            rooms.Columns.Add("Id", typeof(string));
            rooms.Columns.Add("Name", typeof(string)).AllowDBNull = false;
            rooms.Columns.Add("Color", typeof(string));
            rooms.PrimaryKey = new DataColumn[] { rooms.Columns["Id"] };

            DataTable bookings = dataSet.Tables.Add("Bookings");
            // a text, because the ids of appointments in iCalendar files are texts
            bookings.Columns.Add("Id", typeof(string));
            // one id, or several with semicolons between them
            bookings.Columns.Add("RoomId", typeof(string));
            bookings.Columns.Add("StartTime", typeof(DateTime)).AllowDBNull = false;
            bookings.Columns.Add("EndTime", typeof(DateTime)).AllowDBNull = false;
            bookings.Columns.Add("WholeDay", typeof(bool)).DefaultValue = false;
            bookings.Columns.Add("Title", typeof(string)).MaxLength = 100;
            bookings.Columns.Add("Kind", typeof(string));
            bookings.Columns.Add("Notes", typeof(string));
            // a repeating booking: its rule and the starts of its deleted occurrences
            bookings.Columns.Add("Rule", typeof(string));
            bookings.Columns.Add("Deleted", typeof(string));
            // a changed occurrence has a row of its own: the id of the repeating booking and the start it had there
            bookings.Columns.Add("SeriesId", typeof(string));
            bookings.Columns.Add("OriginalStart", typeof(DateTime));
            bookings.PrimaryKey = new DataColumn[] { bookings.Columns["Id"] };
            // otherwise the times in the file would have an offset and change on a computer in another time zone
            foreach (string name in new string[] { "StartTime", "EndTime", "OriginalStart" })
                bookings.Columns[name].DateTimeMode = DataSetDateTime.Unspecified;
        }

        private void AddExamples() {
            DataTable rooms = dataSet.Tables["Rooms"], bookings = dataSet.Tables["Bookings"];
            // the changed occurrences before the rows they belong to, so the schedule never sees them without their series
            foreach (DataRow row in bookings.Select("SeriesId IS NOT NULL"))
                row.Delete();
            bookings.Clear();
            rooms.Clear();
            rooms.Rows.Add("board", "Boardroom", "#00788C");
            rooms.Rows.Add("training", "Training Room", "#BE3C6E");
            rooms.Rows.Add("studio", "Studio", "#8764B8");

            DateTime today = DateTime.Today, monday = today.AddDays(1 - (int)today.DayOfWeek);
            AddBooking("board", today.AddHours(9), today.AddHours(10.5), "Management meeting", "Internal");
            AddBooking("board", today.AddHours(13), today.AddHours(14), "Contoso: contract", "Customer");
            AddBooking("training", today.AddHours(10), today.AddHours(12), "Introduction for new customers", "Customer");
            AddBooking("board;training", today.AddDays(1).AddHours(14), today.AddDays(1).AddHours(17), "Company meeting", "Internal");
            AddBooking("studio", today.AddHours(15), today.AddHours(16), "Product photos", "Internal");
            AddBooking("studio", monday.AddDays(7), monday.AddDays(8), "New lights", "Maintenance")["WholeDay"] = true;

            // every week, with the occurrence in two weeks an hour later
            DataRow series = AddBooking("training", monday.AddDays(2).AddHours(8), monday.AddDays(2).AddHours(9), "Safety training", "Internal");
            series["Rule"] = "FREQ=WEEKLY;BYDAY=WE";
            DataRow changed = AddBooking("training", monday.AddDays(16).AddHours(9), monday.AddDays(16).AddHours(10), "Safety training", "Internal");
            changed["SeriesId"] = series["Id"];
            changed["OriginalStart"] = monday.AddDays(16).AddHours(8);
        }

        private DataRow AddBooking(string roomId, DateTime start, DateTime end, string title, string kind) {
            DataRow row = dataSet.Tables["Bookings"].NewRow();
            row["Id"] = Guid.NewGuid().ToString();
            row["RoomId"] = roomId;
            row["StartTime"] = start;
            row["EndTime"] = end;
            row["Title"] = title;
            row["Kind"] = kind;
            dataSet.Tables["Bookings"].Rows.Add(row);
            return row;
        }

        // The file

        private bool ReadBookings() {
            if (!File.Exists(fileName))
                return false;
            try {
                // the tables keep the columns CreateTables gave them, whatever the file says
                dataSet.ReadXml(fileName, XmlReadMode.IgnoreSchema);
                return dataSet.Tables["Rooms"].Rows.Count > 0;
            } catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is System.Xml.XmlException || e is DataException || e is FormatException || e is ArgumentException) {
                unreadable = true;
                MessageBox.Show(this, "The bookings could not be read, so the examples are shown.\r\n\r\n" + e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private bool SaveBookings() {
            // a subject that is still being typed and a cell that is still being edited belong to the bookings
            sftSchedule1.EndEdit(false);
            gridBookings.EndEdit();
            gridRooms.EndEdit();
            if (unreadable && MessageBox.Show(this, "This file could not be read. Replace it?\r\n\r\n" + fileName, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return false;
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(fileName));
                dataSet.WriteXml(fileName);
                unreadable = false;
                labelStatus.Text = "Saved in " + fileName;
                return true;
            } catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) {
                MessageBox.Show(this, "The bookings could not be saved.\r\n\r\n" + e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private void buttonSave_Click(object sender, EventArgs e) {
            SaveBookings();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e) {
            if (!SaveBookings() && e.CloseReason == CloseReason.UserClosing)
                e.Cancel = MessageBox.Show(this, "Close without saving the bookings?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No;
        }

        private void buttonStartOver_Click(object sender, EventArgs e) {
            if (MessageBox.Show(this, "Replace all bookings with the examples?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                AddExamples();
        }

        // Bookings

        private void buttonNew_Click(object sender, EventArgs e) {
            tabControl1.SelectedTab = tabSchedule;
            sftSchedule1.OpenNewAppointment();
        }

        private void buttonUndo_Click(object sender, EventArgs e) {
            sftSchedule1.Undo();
            ShowState();
        }

        private void buttonRedo_Click(object sender, EventArgs e) {
            sftSchedule1.Redo();
            ShowState();
        }

        // Every action of the user ends with another selection.
        private void sftSchedule1_SelectionChanged(object sender, EventArgs e) {
            ShowState();
        }

        // The calendar of a culture does not have all dates: the Hijri calendar ends in 2077, the Japanese one starts in 1868.
        private static string DateText(DateTime date, string format) {
            CultureInfo culture = CultureInfo.CurrentCulture;
            Calendar calendar = culture.DateTimeFormat.Calendar;
            if (date < calendar.MinSupportedDateTime || date > calendar.MaxSupportedDateTime)
                culture = CultureInfo.InvariantCulture;
            return date.ToString(format, culture);
        }
        private void ShowState() {
            buttonUndo.Enabled = sftSchedule1.CanUndo;
            buttonRedo.Enabled = sftSchedule1.CanRedo;
            OccurrenceClass occurrence = sftSchedule1.SelectedOccurrence;
            labelStatus.Text = occurrence != null ? occurrence.Appointment.Subject + ", " + DateText(occurrence.Start, "g") + " - " + DateText(occurrence.End, "g")
                : "Type a title to book the selected time. A room can be booked only once at a time.";
        }

        // A table can refuse a change, for example a title with more than 100 characters. The schedule has taken the change back.
        private void sftSchedule1_DataError(object sender, DataErrorEventArgs e) {
            e.Handled = true;
            MessageBox.Show(this, e.Exception.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void grid_DataError(object sender, DataGridViewDataErrorEventArgs e) {
            labelStatus.Text = e.Exception.Message;
        }

        // iCalendar files

        private void buttonImport_Click(object sender, EventArgs e) {
            using (OpenFileDialog dialog = new OpenFileDialog { Filter = "iCalendar files (*.ics)|*.ics|All files (*.*)|*.*" }) {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    Import(dialog.FileName);
            }
        }

        private void Import(string icsName) {
            ICalendarImportClass result;
            try {
                result = sftSchedule1.ImportICalendar(icsName);
            } catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is InvalidDataException) {
                MessageBox.Show(this, e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // appointments of other programs have no room
            string roomId = (sftSchedule1.SelectedResource ?? sftSchedule1.Resources[0]).Id;
            foreach (AppointmentClass appointment in result.Added.Where(a => a.ResourceIds.Count == 0))
                appointment.ResourceId = roomId;
            // the rooms have no tasks and notes: those of the file are left out
            int others = result.AddedTasks.Count + result.AddedNotes.Count;
            foreach (TaskClass task in result.AddedTasks)
                sftSchedule1.Tasks.Remove(task);
            foreach (NoteClass note in result.AddedNotes)
                sftSchedule1.Notes.Remove(note);

            StringBuilder text = new StringBuilder();
            text.AppendLine(result.Added.Count + " bookings added, " + result.Updated.Count + " updated.");
            if (others > 0)
                text.AppendLine(others + " tasks and notes left out.");
            if (result.Problems.Count > 0) {
                text.AppendLine().AppendLine("What could not be taken over as it is in the file:");
                foreach (ICalendarProblemClass problem in result.Problems.Take(15))
                    text.AppendLine("Line " + problem.Line + " " + problem.Subject + ": " + problem.Text);
                if (result.Problems.Count > 15)
                    text.AppendLine("and " + (result.Problems.Count - 15) + " more");
            }
            MessageBox.Show(this, text.ToString(), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonExport_Click(object sender, EventArgs e) {
            using (SaveFileDialog dialog = new SaveFileDialog { Filter = "iCalendar files (*.ics)|*.ics", FileName = "Bookings.ics" }) {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                try {
                    sftSchedule1.ExportICalendar(dialog.FileName);
                    labelStatus.Text = "Exported to " + dialog.FileName;
                } catch (Exception x) when (x is IOException || x is UnauthorizedAccessException) {
                    MessageBox.Show(this, x.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // Printing

        private SchedulePrintDocument CreateDocument() {
            SchedulePrintDocument document = sftSchedule1.CreatePrintDocument();
            document.HeaderText = "Room Bookings";
            document.FooterText = DateTime.Now.ToString("g");
            return document;
        }

        // The preview prints the pages and reports a missing printer itself.
        private void buttonPrint_Click(object sender, EventArgs e) {
            using (SchedulePrintDocument document = CreateDocument())
                sftSchedule1.ShowPrintPreview(document);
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
