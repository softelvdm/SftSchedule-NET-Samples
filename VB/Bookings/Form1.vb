Imports System.Data
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Text
Imports Softelvdm.SftScheduleNET

' Meeting rooms and their bookings in two tables. The schedule writes what the user does to the rows, and shows what
' changes in the rows. Here the tables are saved in an XML file; with a database, a data adapter would fill and update them.
Public Class Form1

    Private ReadOnly dataSet As New DataSet("RoomBookings")
    Private unreadable As Boolean    ' the file exists, but could not be read
    Private fileName As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Softelvdm\SftSchedule NET 3.0 Samples\Bookings.xml")

    Public Sub New()
        InitializeComponent()

        ' the dialog of the control speaks of rooms and bookings
        SftSchedule1.Texts(ScheduleTextEnum.ResourcesLabel) = "R&ooms:"
        SftSchedule1.Texts(ScheduleTextEnum.NewAppointment) = "&New Booking..."
        SftSchedule1.Texts(ScheduleTextEnum.NewAllDayAppointment) = "New &All-Day Booking..."
        SftSchedule1.Texts(ScheduleTextEnum.NewAppointmentTitle) = "New Booking"
        SftSchedule1.Texts(ScheduleTextEnum.AppointmentTitle) = "{0} - Booking"
        SftSchedule1.Texts(ScheduleTextEnum.TimeTaken) = "The room is already booked at this time."
        SftSchedule1.Categories.Add("Internal", Color.FromArgb(0, 95, 184))
        SftSchedule1.Categories.Add("Customer", Color.FromArgb(16, 124, 65))
        SftSchedule1.Categories.Add("Maintenance", Color.FromArgb(202, 80, 16))
    End Sub

    Private Sub Form1_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        CreateTables()
        If Not ReadBookings() Then AddExamples()

        ' The Mappings property names the columns, see the Properties window. The columns of the rooms have the names the
        ' control expects: Id, Name and Color.
        SftSchedule1.ResourceDataSource = dataSet
        SftSchedule1.ResourceDataMember = "Rooms"
        SftSchedule1.DataSource = dataSet
        SftSchedule1.DataMember = "Bookings"
        GridRooms.DataSource = dataSet
        GridRooms.DataMember = "Rooms"
        GridBookings.DataSource = dataSet
        GridBookings.DataMember = "Bookings"
        ShowState()
    End Sub

    ' The tables

    Private Sub CreateTables()
        Dim rooms As DataTable = dataSet.Tables.Add("Rooms")
        rooms.Columns.Add("Id", GetType(String))
        rooms.Columns.Add("Name", GetType(String)).AllowDBNull = False
        rooms.Columns.Add("Color", GetType(String))
        rooms.PrimaryKey = New DataColumn() {rooms.Columns("Id")}

        Dim bookings As DataTable = dataSet.Tables.Add("Bookings")
        ' a text, because the ids of appointments in iCalendar files are texts
        bookings.Columns.Add("Id", GetType(String))
        ' one id, or several with semicolons between them
        bookings.Columns.Add("RoomId", GetType(String))
        bookings.Columns.Add("StartTime", GetType(DateTime)).AllowDBNull = False
        bookings.Columns.Add("EndTime", GetType(DateTime)).AllowDBNull = False
        bookings.Columns.Add("WholeDay", GetType(Boolean)).DefaultValue = False
        bookings.Columns.Add("Title", GetType(String)).MaxLength = 100
        bookings.Columns.Add("Kind", GetType(String))
        bookings.Columns.Add("Notes", GetType(String))
        ' a repeating booking: its rule and the starts of its deleted occurrences
        bookings.Columns.Add("Rule", GetType(String))
        bookings.Columns.Add("Deleted", GetType(String))
        ' a changed occurrence has a row of its own: the id of the repeating booking and the start it had there
        bookings.Columns.Add("SeriesId", GetType(String))
        bookings.Columns.Add("OriginalStart", GetType(DateTime))
        bookings.PrimaryKey = New DataColumn() {bookings.Columns("Id")}
        ' otherwise the times in the file would have an offset and change on a computer in another time zone
        For Each name As String In New String() {"StartTime", "EndTime", "OriginalStart"}
            bookings.Columns(name).DateTimeMode = DataSetDateTime.Unspecified
        Next
    End Sub

    Private Sub AddExamples()
        Dim rooms As DataTable = dataSet.Tables("Rooms"), bookings As DataTable = dataSet.Tables("Bookings")
        ' the changed occurrences before the rows they belong to, so the schedule never sees them without their series
        For Each row As DataRow In bookings.Select("SeriesId IS NOT NULL")
            row.Delete()
        Next
        bookings.Clear()
        rooms.Clear()
        rooms.Rows.Add("board", "Boardroom", "#00788C")
        rooms.Rows.Add("training", "Training Room", "#BE3C6E")
        rooms.Rows.Add("studio", "Studio", "#8764B8")

        Dim today As DateTime = DateTime.Today, monday As DateTime = today.AddDays(1 - today.DayOfWeek)
        AddBooking("board", today.AddHours(9), today.AddHours(10.5), "Management meeting", "Internal")
        AddBooking("board", today.AddHours(13), today.AddHours(14), "Contoso: contract", "Customer")
        AddBooking("training", today.AddHours(10), today.AddHours(12), "Introduction for new customers", "Customer")
        AddBooking("board;training", today.AddDays(1).AddHours(14), today.AddDays(1).AddHours(17), "Company meeting", "Internal")
        AddBooking("studio", today.AddHours(15), today.AddHours(16), "Product photos", "Internal")
        AddBooking("studio", monday.AddDays(7), monday.AddDays(8), "New lights", "Maintenance")("WholeDay") = True

        ' every week, with the occurrence in two weeks an hour later
        Dim series As DataRow = AddBooking("training", monday.AddDays(2).AddHours(8), monday.AddDays(2).AddHours(9), "Safety training", "Internal")
        series("Rule") = "FREQ=WEEKLY;BYDAY=WE"
        Dim changed As DataRow = AddBooking("training", monday.AddDays(16).AddHours(9), monday.AddDays(16).AddHours(10), "Safety training", "Internal")
        changed("SeriesId") = series("Id")
        changed("OriginalStart") = monday.AddDays(16).AddHours(8)
    End Sub

    Private Function AddBooking(ByVal roomId As String, ByVal startTime As DateTime, ByVal endTime As DateTime, ByVal title As String, ByVal kind As String) As DataRow
        Dim row As DataRow = dataSet.Tables("Bookings").NewRow()
        row("Id") = Guid.NewGuid().ToString()
        row("RoomId") = roomId
        row("StartTime") = startTime
        row("EndTime") = endTime
        row("Title") = title
        row("Kind") = kind
        dataSet.Tables("Bookings").Rows.Add(row)
        Return row
    End Function

    ' The file

    Private Function ReadBookings() As Boolean
        If Not File.Exists(fileName) Then Return False
        Try
            ' the tables keep the columns CreateTables gave them, whatever the file says
            dataSet.ReadXml(fileName, XmlReadMode.IgnoreSchema)
            Return dataSet.Tables("Rooms").Rows.Count > 0
        Catch e As Exception When TypeOf e Is IOException OrElse TypeOf e Is UnauthorizedAccessException OrElse TypeOf e Is System.Xml.XmlException OrElse TypeOf e Is DataException OrElse TypeOf e Is FormatException OrElse TypeOf e Is ArgumentException
            unreadable = True
            MessageBox.Show(Me, "The bookings could not be read, so the examples are shown." + vbCrLf + vbCrLf + e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End Try
    End Function

    Private Function SaveBookings() As Boolean
        ' a subject that is still being typed and a cell that is still being edited belong to the bookings
        SftSchedule1.EndEdit(False)
        GridBookings.EndEdit()
        GridRooms.EndEdit()
        If unreadable AndAlso MessageBox.Show(Me, "This file could not be read. Replace it?" + vbCrLf + vbCrLf + fileName, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then Return False
        Try
            Directory.CreateDirectory(Path.GetDirectoryName(fileName))
            dataSet.WriteXml(fileName)
            unreadable = False
            LabelStatus.Text = "Saved in " + fileName
            Return True
        Catch e As Exception When TypeOf e Is IOException OrElse TypeOf e Is UnauthorizedAccessException
            MessageBox.Show(Me, "The bookings could not be saved." + vbCrLf + vbCrLf + e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End Try
    End Function

    Private Sub ButtonSave_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonSave.Click
        SaveBookings()
    End Sub

    Private Sub Form1_FormClosing(ByVal sender As Object, ByVal e As FormClosingEventArgs) Handles Me.FormClosing
        If Not SaveBookings() AndAlso e.CloseReason = CloseReason.UserClosing Then
            e.Cancel = MessageBox.Show(Me, "Close without saving the bookings?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No
        End If
    End Sub

    Private Sub ButtonStartOver_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonStartOver.Click
        If MessageBox.Show(Me, "Replace all bookings with the examples?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then AddExamples()
    End Sub

    ' Bookings

    Private Sub ButtonNew_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonNew.Click
        TabControl1.SelectedTab = TabSchedule
        SftSchedule1.OpenNewAppointment()
    End Sub

    Private Sub ButtonUndo_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonUndo.Click
        SftSchedule1.Undo()
        ShowState()
    End Sub

    Private Sub ButtonRedo_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonRedo.Click
        SftSchedule1.Redo()
        ShowState()
    End Sub

    ' Every action of the user ends with another selection.
    Private Sub SftSchedule1_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftSchedule1.SelectionChanged
        ShowState()
    End Sub

    ' The calendar of a culture does not have all dates: the Hijri calendar ends in 2077, the Japanese one starts in 1868.
    Private Shared Function DateText(ByVal value As DateTime, ByVal format As String) As String
        Dim culture As CultureInfo = CultureInfo.CurrentCulture
        Dim calendar As Calendar = culture.DateTimeFormat.Calendar
        If value < calendar.MinSupportedDateTime OrElse value > calendar.MaxSupportedDateTime Then culture = CultureInfo.InvariantCulture
        Return value.ToString(format, culture)
    End Function

    Private Sub ShowState()
        ButtonUndo.Enabled = SftSchedule1.CanUndo
        ButtonRedo.Enabled = SftSchedule1.CanRedo
        Dim occurrence As OccurrenceClass = SftSchedule1.SelectedOccurrence
        If occurrence IsNot Nothing Then
            LabelStatus.Text = occurrence.Appointment.Subject + ", " + DateText(occurrence.Start, "g") + " - " + DateText(occurrence.End, "g")
        Else
            LabelStatus.Text = "Type a title to book the selected time. A room can be booked only once at a time."
        End If
    End Sub

    ' A table can refuse a change, for example a title with more than 100 characters. The schedule has taken the change back.
    Private Sub SftSchedule1_DataError(ByVal sender As Object, ByVal e As DataErrorEventArgs) Handles SftSchedule1.DataError
        e.Handled = True
        MessageBox.Show(Me, e.Exception.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Private Sub Grid_DataError(ByVal sender As Object, ByVal e As DataGridViewDataErrorEventArgs) Handles GridBookings.DataError, GridRooms.DataError
        LabelStatus.Text = e.Exception.Message
    End Sub

    ' iCalendar files

    Private Sub ButtonImport_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonImport.Click
        Using dialog As New OpenFileDialog() With {.Filter = "iCalendar files (*.ics)|*.ics|All files (*.*)|*.*"}
            If dialog.ShowDialog(Me) = DialogResult.OK Then Import(dialog.FileName)
        End Using
    End Sub

    Private Sub Import(ByVal icsName As String)
        Dim result As ICalendarImportClass
        Try
            result = SftSchedule1.ImportICalendar(icsName)
        Catch e As Exception When TypeOf e Is IOException OrElse TypeOf e Is UnauthorizedAccessException OrElse TypeOf e Is InvalidDataException
            MessageBox.Show(Me, e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End Try
        ' appointments of other programs have no room
        Dim roomId As String = If(SftSchedule1.SelectedResource, SftSchedule1.Resources(0)).Id
        For Each appointment As AppointmentClass In result.Added.Where(Function(a) a.ResourceIds.Count = 0)
            appointment.ResourceId = roomId
        Next
        ' the rooms have no tasks and notes: those of the file are left out
        Dim others As Integer = result.AddedTasks.Count + result.AddedNotes.Count
        For Each task As TaskClass In result.AddedTasks
            SftSchedule1.Tasks.Remove(task)
        Next
        For Each note As NoteClass In result.AddedNotes
            SftSchedule1.Notes.Remove(note)
        Next

        Dim message As New StringBuilder()
        message.AppendLine(result.Added.Count.ToString() + " bookings added, " + result.Updated.Count.ToString() + " updated.")
        If others > 0 Then
            message.AppendLine(others.ToString() + " tasks and notes left out.")
        End If
        If result.Problems.Count > 0 Then
            message.AppendLine().AppendLine("What could not be taken over as it is in the file:")
            For Each problem As ICalendarProblemClass In result.Problems.Take(15)
                message.AppendLine("Line " + problem.Line.ToString() + " " + problem.Subject + ": " + problem.Text)
            Next
            If result.Problems.Count > 15 Then message.AppendLine("and " + (result.Problems.Count - 15).ToString() + " more")
        End If
        MessageBox.Show(Me, message.ToString(), Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ButtonExport_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonExport.Click
        Using dialog As New SaveFileDialog() With {.Filter = "iCalendar files (*.ics)|*.ics", .FileName = "Bookings.ics"}
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                SftSchedule1.ExportICalendar(dialog.FileName)
                LabelStatus.Text = "Exported to " + dialog.FileName
            Catch x As Exception When TypeOf x Is IOException OrElse TypeOf x Is UnauthorizedAccessException
                MessageBox.Show(Me, x.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Using
    End Sub

    ' Printing

    Private Function CreateDocument() As SchedulePrintDocument
        Dim document As SchedulePrintDocument = SftSchedule1.CreatePrintDocument()
        document.HeaderText = "Room Bookings"
        document.FooterText = DateTime.Now.ToString("g")
        Return document
    End Function

    ' The preview prints the pages and reports a missing printer itself.
    Private Sub ButtonPrint_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonPrint.Click
        Using document As SchedulePrintDocument = CreateDocument()
            SftSchedule1.ShowPrintPreview(document)
        End Using
    End Sub

    ' Windows Forms on .NET Framework lays out a form that opens on a monitor whose scaling differs from the primary monitor's
    ' for the primary monitor and never scales it; the message it missed makes it scale for the monitor the window is on.
    ' It is sent before the Load event, whose handlers can then measure texts in the scaled font.
    Protected Overrides Sub OnLoad(e As EventArgs)
        Dim dpi As Integer = CInt(GetDpiForWindow(Handle))
        If dpi <> DeviceDpi Then
            Dim factor As Single = dpi / CSng(DeviceDpi)
            Dim size As Size = SizeFromClientSize(ClientSize)
            Dim bounds As New RECT With {.left = Me.Left, .top = Me.Top, .right = Me.Left + CInt(Math.Round(size.Width * factor)), .bottom = Me.Top + CInt(Math.Round(size.Height * factor))}
            SendMessage(Handle, WM_DPICHANGED, New IntPtr(dpi << 16 Or dpi), bounds)
        End If
        MyBase.OnLoad(e)
    End Sub

    ' The new window has the frame of its monitor, which leaves more or less room inside than the form was laid out for.
    Protected Overrides Sub CreateHandle()
        Dim client As Size = ClientSize
        SuspendLayout()
        MyBase.CreateHandle()
        If GetDpiForWindow(Handle) <> DeviceDpi AndAlso WindowState = FormWindowState.Normal Then
            Me.Size += client - ClientSize
        End If
        ResumeLayout()
    End Sub

    Private Const WM_DPICHANGED As Integer = &H2E0
    <StructLayout(LayoutKind.Sequential)>
    Private Structure RECT
        Public left, top, right, bottom As Integer
    End Structure
    <DllImport("user32.dll")>
    Private Shared Function GetDpiForWindow(hwnd As IntPtr) As UInteger
    End Function
    <DllImport("user32.dll")>
    Private Shared Function SendMessage(hwnd As IntPtr, msg As Integer, wParam As IntPtr, ByRef lParam As RECT) As IntPtr
    End Function
End Class
