Imports System.Globalization
Imports System.Linq
Imports System.Runtime.InteropServices
Imports Softelvdm.SftScheduleNET
Imports Softelvdm.SftScheduleNET.Controls

Public Class Form1

    ' the time zones in ComboZone
    Private ReadOnly zones() As String = {"", "UTC", "America/New_York", "Europe/London", "Europe/Berlin", "Asia/Tokyo"}

    Public Sub New()
        InitializeComponent()

        AddAppointments()
        AddNotesAndTasks()
        For Each resource As ResourceClass In SftSchedule1.Resources
            CheckedListResources.Items.Add(resource, resource.Visible)
        Next

        FillCombo(ComboView, GetType(ScheduleViewEnum), SftSchedule1.View)
        FillCombo(ComboGrouping, GetType(ResourceGroupingEnum), SftSchedule1.Grouping)
        ComboCulture.Items.AddRange(New Object() {
            "(Windows setting)",
            "English (United States)",
            "German (Germany)",
            "French (France)",
            "Japanese (Japan), Japanese calendar",
            "Arabic (Saudi Arabia), Hijri calendar",
            "Hebrew (Israel)",
            "Thai (Thailand), Buddhist calendar",
            "Persian (Iran), Persian calendar",
            "Spanish (Spain)"})
        ComboCulture.SelectedIndex = 0
        ComboLanguage.Items.AddRange(New Object() {"English", "Fran" & ChrW(&HE7) & "ais", "Deutsch", "Espa" & ChrW(&HF1) & "ol"})
        ComboLanguage.SelectedIndex = 0
        FillCombo(ComboDarkMode, GetType(DarkModeEnum), SftSchedule1.DarkMode)
        FillCombo(ComboHighContrast, GetType(HighContrastModeEnum), SftSchedule1.HighContrastMode)
        ComboInterval.Items.AddRange(New Object() {5, 10, 15, 30, 60})
        ComboInterval.SelectedItem = CInt(SftSchedule1.DayView.TimeInterval.TotalMinutes)
        FillCombo(ComboScale, GetType(TimelineScaleEnum), SftSchedule1.TimelineView.Scale)
        ComboZone.Items.Add("(none)")
        ComboZone.Items.AddRange(zones.Skip(1).ToArray())
        ComboZone.SelectedIndex = 0
        CheckHolidays_CheckedChanged(CheckHolidays, EventArgs.Empty)
        CheckWeekNumbers_CheckedChanged(CheckWeekNumbers, EventArgs.Empty)
        ShowSelection()
    End Sub

    ' On the .NET Framework, a ComboBox in a container and a NumericUpDown keep their old font, and a CheckedListBox the height
    ' of its rows, when the window moves to a monitor with another scale. Setting another font and then the inherited one
    ' again makes them use the new one.
    Private Sub Form1_DpiChanged(ByVal sender As Object, ByVal e As DpiChangedEventArgs) Handles Me.DpiChanged
        BeginInvoke(New MethodInvoker(
            Sub()
                For Each c As Control In GroupOptions.Controls.Cast(Of Control)().Concat(GroupResources.Controls.Cast(Of Control)())
                    If Not TypeOf c Is ComboBox AndAlso Not TypeOf c Is NumericUpDown AndAlso Not TypeOf c Is CheckedListBox Then Continue For
                    Using other As New Font(Font.FontFamily, Font.Size + 1, Font.Style, Font.Unit)
                        c.Font = other
                        c.Font = Nothing
                    End Using
                Next
            End Sub))
    End Sub

    Private Sub FillCombo(ByVal combo As ComboBox, ByVal enumType As Type, ByVal current As Object)
        For Each value As Object In [Enum].GetValues(enumType)
            combo.Items.Add(value)
        Next
        combo.SelectedItem = current
    End Sub

    ' Appointments

    Private Sub AddAppointments()
        SftSchedule1.Resources.Add("anna", "Anna Weber").Color = Color.FromArgb(0, 120, 140)
        SftSchedule1.Resources.Add("ben", "Ben Ortiz").Color = Color.FromArgb(190, 60, 110)
        SftSchedule1.Resources.Add("room", "Meeting Room").Color = Color.FromArgb(110, 110, 120)
        SftSchedule1.Categories.Add("Customer", Color.FromArgb(16, 124, 65))
        SftSchedule1.Categories.Add("Internal", Color.FromArgb(0, 95, 184))
        SftSchedule1.Categories.Add("Travel", Color.FromArgb(202, 80, 16))
        SftSchedule1.Categories.Add("Personal", Color.FromArgb(135, 100, 184))

        ' the Monday of this week; on a Sunday, the next day
        Dim monday As DateTime = DateTime.Today.AddDays(1 - DateTime.Today.DayOfWeek)

        ' a repeating appointment, with a deleted occurrence on Thursday and a changed one on Wednesday
        Dim standup As AppointmentClass = AddAppointment(monday.AddDays(-28), 9, 0, 15, "Stand-up", "Online", "Internal", "anna", "ben")
        standup.RecurrenceRule = RecurrenceRuleClass.Parse("FREQ=WEEKLY;BYDAY=MO,TU,WE,TH,FR")
        standup.ExceptionDates.Add(monday.AddDays(3).AddHours(9))
        Dim late As New AppointmentClass(monday.AddDays(2).AddHours(9.5), monday.AddDays(2).AddHours(10), "Stand-up (later and longer)")
        late.OriginalStart = monday.AddDays(2).AddHours(9)
        late.Category = "Internal"
        late.ResourceIds.Add("anna")
        late.ResourceIds.Add("ben")
        standup.ChangedOccurrences.Add(late)
        ' a series starts on an occurrence: the last Friday of the month before
        Dim lastFriday As DateTime = New DateTime(monday.Year, monday.Month, 1).AddDays(-1)
        While lastFriday.DayOfWeek <> DayOfWeek.Friday
            lastFriday = lastFriday.AddDays(-1)
        End While
        AddAppointment(lastFriday, 16, 0, 60, "Review of the month", "", "Internal", "anna", "ben", "room").RecurrenceRule = RecurrenceRuleClass.Parse("FREQ=MONTHLY;BYDAY=-1FR")

        AddAppointment(monday, 10, 0, 90, "Project review with Contoso", "Meeting Room", "Customer", "anna", "room").ReminderTime = TimeSpan.FromMinutes(15)
        AddAppointment(monday, 10, 30, 60, "Phone call", "", "Customer", "ben").BusyStatus = BusyStatusEnum.Tentative
        AddAppointment(monday, 13, 0, 120, "Prepare the release notes", "", "Internal", "ben")
        AddAppointment(monday.AddDays(1), 10, 0, 180, "Workshop", "Meeting Room", "Customer", "anna", "ben", "room")
        AddAppointment(monday.AddDays(1), 14, 30, 60, "Interview", "", "Internal", "anna").BusyStatus = BusyStatusEnum.Tentative
        AddAppointment(monday.AddDays(2), 11, 0, 60, "Support case 4711", "", "Customer", "ben")
        AddAppointment(monday.AddDays(2), 11, 30, 90, "Support case 4712", "", "Customer", "ben")
        AddAppointment(monday.AddDays(2), 12, 0, 60, "Lunch with Carla", "Main Street 5", "Personal", "anna").BusyStatus = BusyStatusEnum.Free
        AddAppointment(monday.AddDays(3), 15, 0, 45, "Dentist", "Main Street 5", "Personal", "anna").BusyStatus = BusyStatusEnum.OutOfOffice
        AddAppointment(monday.AddDays(3), 10, 0, 120, "Planning", "Meeting Room", "Internal", "ben", "room")
        AddAppointment(monday.AddDays(4), 9, 30, 150, "Training", "Meeting Room", "Internal", "anna", "ben", "room").BackColor = Color.FromArgb(255, 236, 160)

        ' all day: the end is the midnight after the last day
        AddDays(monday.AddDays(3), 2, "Trade show", "Orlando", "Travel", "ben")
        AddDays(monday.AddDays(7), 5, "Vacation", "", "Personal", "anna").BusyStatus = BusyStatusEnum.OutOfOffice
    End Sub

    ' Notes and tasks

    ' A note belongs to a day and to one resource, or to all of them. A task is shown on its due date and in the task list.
    Private Sub AddNotesAndTasks()
        Dim monday As DateTime = DateTime.Today.AddDays(1 - DateTime.Today.DayOfWeek)

        SftSchedule1.Notes.Add(monday, "Release week: no changes to the build server")
        SftSchedule1.Notes.Add(monday.AddDays(1), "Works from home").ResourceId = "anna"
        SftSchedule1.Notes.Add(monday.AddDays(4), "The office closes at 3 PM")

        Dim offer As TaskClass = AddTask(monday.AddDays(1), "Send the offer to Contoso", "Customer", "anna")
        offer.Priority = TaskPriorityEnum.High
        offer.ReminderDate = monday.AddDays(1).AddHours(9)
        AddTask(monday.AddDays(2), "Book the hotel for the trade show", "Travel", "ben").PercentComplete = 50
        ' due before this week and not completed: overdue
        AddTask(monday.AddDays(-3), "Update the price list", "Internal", "ben")
        AddTask(monday.AddDays(-4), "Renew the domain", "Internal", "anna").Completed = True
        ' completing a repeating task adds a completed copy and moves the task to its next date
        AddTask(monday.AddDays(4), "Weekly report", "Internal", "anna").RecurrenceRule = RecurrenceRuleClass.Parse("FREQ=WEEKLY;BYDAY=FR")
        ' without a due date, a task is only in the task list
        Dim chairs As New TaskClass With {.Subject = "Order new chairs", .Priority = TaskPriorityEnum.Low}
        chairs.ResourceIds.Add("room")
        SftSchedule1.Tasks.Add(chairs)
    End Sub

    Private Function AddTask(ByVal due As DateTime, ByVal subject As String, ByVal category As String, ByVal resourceId As String) As TaskClass
        Dim task As TaskClass = SftSchedule1.Tasks.Add(due, subject)
        task.Category = category
        task.ResourceIds.Add(resourceId)
        Return task
    End Function

    Private Sub CheckItems_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckItems.CheckedChanged
        SftSchedule1.ShowNotes = CheckItems.Checked
        SftSchedule1.ShowTasks = CheckItems.Checked
    End Sub

    Private Function AddAppointment(ByVal day As DateTime, ByVal hour As Integer, ByVal minute As Integer, ByVal minutes As Integer, ByVal subject As String, ByVal location As String, ByVal category As String, ByVal ParamArray resourceIds() As String) As AppointmentClass
        Dim start As DateTime = day.AddHours(hour).AddMinutes(minute)
        Dim appointment As AppointmentClass = SftSchedule1.Appointments.Add(start, start.AddMinutes(minutes), subject)
        appointment.Location = location
        appointment.Category = category
        For Each id As String In resourceIds
            appointment.ResourceIds.Add(id)
        Next
        Return appointment
    End Function

    Private Function AddDays(ByVal first As DateTime, ByVal days As Integer, ByVal subject As String, ByVal location As String, ByVal category As String, ByVal ParamArray resourceIds() As String) As AppointmentClass
        Dim appointment As AppointmentClass = AddAppointment(first, 0, 0, days * 24 * 60, subject, location, category, resourceIds)
        appointment.AllDay = True
        Return appointment
    End Function

    Private Sub CheckedListResources_ItemCheck(ByVal sender As Object, ByVal e As ItemCheckEventArgs) Handles CheckedListResources.ItemCheck
        CType(CheckedListResources.Items(e.Index), ResourceClass).Visible = e.NewValue = CheckState.Checked
    End Sub

    ' Options

    Private Sub ComboView_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboView.SelectedIndexChanged
        SftSchedule1.View = CType(ComboView.SelectedItem, ScheduleViewEnum)
    End Sub

    Private Sub SftSchedule1_ViewChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftSchedule1.ViewChanged
        ComboView.SelectedItem = SftSchedule1.View
    End Sub

    Private Sub ComboGrouping_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboGrouping.SelectedIndexChanged
        SftSchedule1.Grouping = CType(ComboGrouping.SelectedItem, ResourceGroupingEnum)
    End Sub

    Private Function SelectedCulture() As CultureInfo
        Dim culture As CultureInfo
        Select Case ComboCulture.SelectedIndex
            Case 1 : Return New CultureInfo("en-US")
            Case 2 : Return New CultureInfo("de-DE")
            Case 3 : Return New CultureInfo("fr-FR")
            Case 4
                culture = New CultureInfo("ja-JP")
                culture.DateTimeFormat.Calendar = New JapaneseCalendar()
                Return culture
            Case 5 : Return New CultureInfo("ar-SA")
            Case 6 : Return New CultureInfo("he-IL")
            Case 7 : Return New CultureInfo("th-TH")
            Case 8 : Return New CultureInfo("fa-IR")
            Case 9 : Return New CultureInfo("es-ES")
            Case Else : Return Nothing
        End Select
    End Function

    ' The navigator and the task list take the culture, the colors and the time zone from the schedule.
    Private Sub ComboCulture_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboCulture.SelectedIndexChanged
        Dim culture As CultureInfo = SelectedCulture()
        SftSchedule1.Culture = culture
        CheckRightToLeft.Checked = culture IsNot Nothing AndAlso culture.TextInfo.IsRightToLeft
        ShowSelection()
    End Sub

    ' The texts of a language come from the texts files of SftSchedule/NET, which the project embeds.
    Private Sub ComboLanguage_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboLanguage.SelectedIndexChanged
        Dim files() As String = {"en", "fr", "de", "es"}
        Using stream As IO.Stream = GetType(Form1).Assembly.GetManifestResourceStream("SftScheduleTexts." & files(ComboLanguage.SelectedIndex) & ".txt")
            Using reader As New IO.StreamReader(stream)
                SftSchedule1.Texts.Import(reader.ReadToEnd())
            End Using
        End Using
    End Sub

    Private Sub CheckRightToLeft_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckRightToLeft.CheckedChanged
        SftSchedule1.RightToLeft = If(CheckRightToLeft.Checked, RightToLeft.Yes, RightToLeft.No)
        SftScheduleNavigator1.RightToLeft = SftSchedule1.RightToLeft
        SftScheduleTaskList1.RightToLeft = SftSchedule1.RightToLeft
    End Sub

    Private Sub ComboDarkMode_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboDarkMode.SelectedIndexChanged
        SftSchedule1.DarkMode = CType(ComboDarkMode.SelectedItem, DarkModeEnum)
        SftScheduleNavigator1.DarkMode = SftSchedule1.DarkMode
        SftScheduleTaskList1.DarkMode = SftSchedule1.DarkMode
    End Sub

    Private Sub ComboHighContrast_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboHighContrast.SelectedIndexChanged
        SftSchedule1.HighContrastMode = CType(ComboHighContrast.SelectedItem, HighContrastModeEnum)
        SftScheduleNavigator1.HighContrastMode = SftSchedule1.HighContrastMode
        SftScheduleTaskList1.HighContrastMode = SftSchedule1.HighContrastMode
    End Sub

    Private Sub ComboInterval_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboInterval.SelectedIndexChanged
        SftSchedule1.DayView.TimeInterval = TimeSpan.FromMinutes(CInt(ComboInterval.SelectedItem))
    End Sub

    Private Sub ComboScale_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboScale.SelectedIndexChanged
        SftSchedule1.TimelineView.Scale = CType(ComboScale.SelectedItem, TimelineScaleEnum)
    End Sub

    Private Sub ComboZone_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ComboZone.SelectedIndexChanged
        Dim zone As String = zones(ComboZone.SelectedIndex)
        SftSchedule1.DayView.SecondTimeZoneId = zone
        SftSchedule1.DayView.SecondTimeZoneLabel = zone.Substring(zone.IndexOf("/"c) + 1).Replace("_"c, " "c)
    End Sub

    ' Handles clauses run while InitializeComponent sets the designer values
    Private Sub WorkingHours_ValueChanged(ByVal sender As Object, ByVal e As EventArgs) Handles NumericStart.ValueChanged, NumericEnd.ValueChanged
        If NumericStart.Value >= NumericEnd.Value OrElse SftSchedule1.WorkingHours.Count = 0 Then Return
        SftSchedule1.WorkingHours(0).Start = TimeSpan.FromHours(CInt(NumericStart.Value))
        SftSchedule1.WorkingHours(0).End = TimeSpan.FromHours(CInt(NumericEnd.Value))
    End Sub

    Private Sub CheckWeekNumbers_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckWeekNumbers.CheckedChanged
        SftSchedule1.MonthView.ShowWeekNumbers = CheckWeekNumbers.Checked
        SftSchedule1.YearView.ShowWeekNumbers = CheckWeekNumbers.Checked
        SftScheduleNavigator1.Calendar.ShowWeekNumbers = CheckWeekNumbers.Checked
    End Sub

    ' Special dates repeat every year, month or week, and can be bold, colored or show a tooltip.
    Private Sub CheckHolidays_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckHolidays.CheckedChanged
        SftSchedule1.SpecialDates.Clear()
        If Not CheckHolidays.Checked Then Return
        Dim year As Integer = DateTime.Today.Year
        AddHoliday(New DateTime(year, 1, 1), "New Year's Day")
        AddHoliday(New DateTime(year, 7, 4), "Independence Day")
        AddHoliday(New DateTime(year, 12, 25), "Christmas Day")
        Dim payday As SpecialDateClass = SftSchedule1.SpecialDates.Add(New DateTime(year, 1, 15), RecurrenceEnum.Monthly)
        payday.ForeColor = Color.SeaGreen
        payday.ToolTip = "Payday"
    End Sub

    Private Sub AddHoliday(ByVal holidayDate As DateTime, ByVal name As String)
        Dim holiday As SpecialDateClass = SftSchedule1.SpecialDates.Add(holidayDate, RecurrenceEnum.Annually)
        holiday.Bold = True
        holiday.ForeColor = Color.Firebrick
        holiday.ToolTip = name
    End Sub

    Private Sub CheckUser_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckAdd.CheckedChanged, CheckEdit.CheckedChanged, CheckMove.CheckedChanged, CheckResize.CheckedChanged, CheckDelete.CheckedChanged, CheckOverlap.CheckedChanged
        SftSchedule1.AllowAdd = CheckAdd.Checked
        SftSchedule1.AllowEdit = CheckEdit.Checked
        SftSchedule1.AllowMove = CheckMove.Checked
        SftSchedule1.AllowResize = CheckResize.Checked
        SftSchedule1.AllowDelete = CheckDelete.Checked
        SftSchedule1.AllowOverlapping = CheckOverlap.Checked
    End Sub

    ' The AppointmentFormatting event can change how any appointment is shown; here it adds the names of the people and
    ' the room, and shows past appointments in gray.
    Private Sub SftSchedule1_AppointmentFormatting(ByVal sender As Object, ByVal e As AppointmentFormattingEventArgs) Handles SftSchedule1.AppointmentFormatting
        If Not CheckFormatting.Checked Then Return
        Dim names As String = String.Join(", ", SftSchedule1.Resources.Where(Function(r) e.Occurrence.Appointment.ResourceIds.Contains(r.Id)).Select(Function(r) r.Name))
        e.Details = If(String.IsNullOrEmpty(e.Details), names, e.Details + " - " + names)
        If e.Occurrence.End < DateTime.Now Then
            e.ForeColor = Color.Gray
            e.BarColor = Color.Gray
        End If
    End Sub

    Private Sub CheckFormatting_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckFormatting.CheckedChanged
        SftSchedule1.RefreshAppointments()
    End Sub

    ' The CellFormatting event can change the background of any time; here the lunch hour does not belong to the working hours.
    Private Sub SftSchedule1_CellFormatting(ByVal sender As Object, ByVal e As CellFormattingEventArgs) Handles SftSchedule1.CellFormatting
        If CheckLunch.Checked AndAlso Not e.AllDay AndAlso e.Start.Hour = 12 Then e.IsWorkingTime = False
    End Sub

    Private Sub CheckLunch_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles CheckLunch.CheckedChanged
        SftSchedule1.RefreshAppointments()
    End Sub

    ' Selection

    Private Sub SftSchedule1_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftSchedule1.SelectionChanged
        ShowSelection()
    End Sub

    Private Sub ShowSelection()
        Dim text As String = "(none)"
        Dim occurrence As OccurrenceClass = SftSchedule1.SelectedOccurrence
        If occurrence IsNot Nothing Then
            text = occurrence.Appointment.Subject + ", " + DateText(occurrence.Start) + If(occurrence.IsRecurring, " (repeating)", "")
        ElseIf SftSchedule1.SelectedNote IsNot Nothing Then
            text = "note, " + SftSchedule1.SelectedNote.Text
        ElseIf SftSchedule1.SelectedTask IsNot Nothing Then
            text = "task, " + SftSchedule1.SelectedTask.Subject
        ElseIf SftSchedule1.SelectionStart.HasValue Then
            text = DateText(SftSchedule1.SelectionStart.Value) + " - " + DateText(SftSchedule1.SelectionEnd.Value)
            If SftSchedule1.SelectedResource IsNot Nothing Then text += ", " + SftSchedule1.SelectedResource.Name
        End If
        LabelSelection.Text = "Selected: " + text
    End Sub

    ' The calendar of a culture does not have all dates: the Hijri calendar ends in 2077, the Japanese one starts in 1868.
    Private Function DateText(ByVal value As DateTime) As String
        Dim culture As CultureInfo = If(SftSchedule1.Culture, CultureInfo.CurrentCulture)
        Dim calendar As Calendar = culture.DateTimeFormat.Calendar
        If value < calendar.MinSupportedDateTime OrElse value > calendar.MaxSupportedDateTime Then culture = CultureInfo.InvariantCulture
        Return value.ToString("f", culture)
    End Function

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
