Imports System.Globalization
Imports System.Linq
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports Softelvdm.SftScheduleNET

Public Class Form1

    Private strLastEvent As String = ""
    Private fLastEventDup As Boolean = False

    Public Sub New()
        InitializeComponent()

        ' a few appointments in the current week
        Dim monday As DateTime = DateTime.Today.AddDays(1 - DateTime.Today.DayOfWeek)
        Dim standup As AppointmentClass = SftSchedule1.Appointments.Add(monday.AddHours(9), monday.AddHours(9.5), "Stand-up")
        standup.RecurrenceRule = RecurrenceRuleClass.Parse("FREQ=WEEKLY;BYDAY=MO,WE,FR")
        SftSchedule1.Appointments.Add(monday.AddDays(1).AddHours(10), monday.AddDays(1).AddHours(12), "Workshop")
        SftSchedule1.Appointments.Add(monday.AddDays(3).AddHours(14), monday.AddDays(3).AddHours(15), "Phone call")
        SftSchedule1.Appointments.Add(monday.AddDays(2), monday.AddDays(4), "Trade show").AllDay = True

        ' a note and a few tasks
        SftSchedule1.Notes.Add(monday.AddDays(1), "Release day")
        SftSchedule1.Tasks.Add(monday.AddDays(1), "Write the release notes")
        SftSchedule1.Tasks.Add(monday.AddDays(3), "Call the customer").Priority = TaskPriorityEnum.High
        SftSchedule1.Tasks.Add(monday.AddDays(4), "Weekly report").RecurrenceRule = RecurrenceRuleClass.Parse("FREQ=WEEKLY;BYDAY=FR")
    End Sub

    ' This is a small helper routine to show all properties and fields of an object
    Private Sub DumpValues(ByVal title As String, ByVal o As Object)

        Dim s As String = ""

        If strLastEvent = title Then
            If Not fLastEventDup Then
                s = "Additional " + title + " events ... now suppressed"
                fLastEventDup = True
            Else
                Return
            End If
        Else
            strLastEvent = title
            fLastEventDup = False

            Dim api() As PropertyInfo = o.GetType().GetProperties()
            For Each pi As PropertyInfo In api
                s += pi.Name + "=" + Describe(pi.GetValue(o, New Object() {})) + " "
            Next
            Dim afi() As FieldInfo = o.GetType().GetFields()
            For Each fi As FieldInfo In afi
                s += fi.Name + "=" + Describe(fi.GetValue(o)) + " "
            Next
        End If

        Dim item As ListViewItem = ListView1.Items.Add(New ListViewItem(New String() {title, s}))
        ListView1.SelectedItems.Clear()
        item.Selected = True
        item.EnsureVisible()
    End Sub

    Private Function Describe(ByVal value As Object) As String
        If value Is Nothing Then
            Return "Nothing"
        End If
        If TypeOf value Is DateTime Then Return DateText(CType(value, DateTime), "g")
        Return value.ToString()
    End Function

    ' The calendar of a culture does not have all dates: the Hijri calendar ends in 2077, the Japanese one starts in 1868.
    Private Shared Function DateText(ByVal value As DateTime, ByVal format As String) As String
        Dim culture As CultureInfo = CultureInfo.CurrentCulture
        Dim calendar As Calendar = culture.DateTimeFormat.Calendar
        If value < calendar.MinSupportedDateTime OrElse value > calendar.MaxSupportedDateTime Then culture = CultureInfo.InvariantCulture
        Return value.ToString(format, culture)
    End Function

    Private Sub ButtonClear_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ButtonClear.Click
        ListView1.Items.Clear()
        strLastEvent = ""
        fLastEventDup = False
    End Sub

    ' True if the appointment lies within the working hours of its day. All-day appointments are accepted.
    Private Function InWorkingHours(ByVal appointment As AppointmentClass) As Boolean
        If appointment.AllDay Then Return True
        Dim day As DateTime = appointment.Start.Date
        Dim flag As DaysOfWeekEnum = CType(1 << day.DayOfWeek, DaysOfWeekEnum)
        Return SftSchedule1.WorkingHours.Any(Function(w) (w.Days And flag) <> 0 AndAlso appointment.Start >= day + w.Start AndAlso appointment.End <= day + w.End)
    End Function

    ' SftSchedule1 - the events before a change can refuse it

    Private Sub SftSchedule1_AppointmentAdding(ByVal sender As Object, ByVal e As AppointmentCancelEventArgs) Handles SftSchedule1.AppointmentAdding
        If CheckWorkingHours.Checked AndAlso Not InWorkingHours(e.Appointment) Then
            e.Cancel = True
            DumpValues("SftSchedule1.AppointmentAdding (canceled, outside of the working hours)", e)
        Else
            DumpValues("SftSchedule1.AppointmentAdding", e)
        End If
    End Sub

    Private Sub SftSchedule1_AppointmentAdded(ByVal sender As Object, ByVal e As AppointmentEventArgs) Handles SftSchedule1.AppointmentAdded
        DumpValues("SftSchedule1.AppointmentAdded", e)
    End Sub

    Private Sub SftSchedule1_AppointmentChanging(ByVal sender As Object, ByVal e As AppointmentChangingEventArgs) Handles SftSchedule1.AppointmentChanging
        ' e.Appointment still has the old values, e.NewValues has the new ones
        If CheckWorkingHours.Checked AndAlso Not InWorkingHours(e.NewValues) Then
            e.Cancel = True
            DumpValues("SftSchedule1.AppointmentChanging (canceled, outside of the working hours)", e)
        Else
            DumpValues("SftSchedule1.AppointmentChanging", e)
        End If
    End Sub

    Private Sub SftSchedule1_AppointmentChanged(ByVal sender As Object, ByVal e As AppointmentEventArgs) Handles SftSchedule1.AppointmentChanged
        DumpValues("SftSchedule1.AppointmentChanged", e)
    End Sub

    Private Sub SftSchedule1_AppointmentDeleting(ByVal sender As Object, ByVal e As AppointmentCancelEventArgs) Handles SftSchedule1.AppointmentDeleting
        DumpValues("SftSchedule1.AppointmentDeleting", e)

        ' e.Cancel = True would keep the appointment
    End Sub

    Private Sub SftSchedule1_AppointmentDeleted(ByVal sender As Object, ByVal e As AppointmentEventArgs) Handles SftSchedule1.AppointmentDeleted
        DumpValues("SftSchedule1.AppointmentDeleted", e)
    End Sub

    Private Sub SftSchedule1_AppointmentEditing(ByVal sender As Object, ByVal e As AppointmentEditingEventArgs) Handles SftSchedule1.AppointmentEditing
        DumpValues("SftSchedule1.AppointmentEditing", e)

        ' an application can show its own dialog for e.Appointment here and set e.DialogResult
    End Sub

    Private Sub SftSchedule1_AppointmentClick(ByVal sender As Object, ByVal e As AppointmentMouseEventArgs) Handles SftSchedule1.AppointmentClick
        DumpValues("SftSchedule1.AppointmentClick", e)
    End Sub

    Private Sub SftSchedule1_AppointmentDoubleClick(ByVal sender As Object, ByVal e As AppointmentMouseEventArgs) Handles SftSchedule1.AppointmentDoubleClick
        DumpValues("SftSchedule1.AppointmentDoubleClick", e)
    End Sub

    Private Sub SftSchedule1_AppointmentFormatting(ByVal sender As Object, ByVal e As AppointmentFormattingEventArgs) Handles SftSchedule1.AppointmentFormatting
        ' DumpValues("SftSchedule1.AppointmentFormatting", e)  ' deliberately suppressed, it occurs for every appointment shown
    End Sub

    Private Sub SftSchedule1_CellFormatting(ByVal sender As Object, ByVal e As CellFormattingEventArgs) Handles SftSchedule1.CellFormatting
        ' DumpValues("SftSchedule1.CellFormatting", e)  ' deliberately suppressed, it occurs for every time shown
    End Sub

    Private Sub SftSchedule1_ContextMenuOpening(ByVal sender As Object, ByVal e As ScheduleMenuEventArgs) Handles SftSchedule1.ContextMenuOpening
        DumpValues("SftSchedule1.ContextMenuOpening", e)

        ' e.Menu.Items can be changed here, e.Cancel = True would show no menu
    End Sub

    Private Sub SftSchedule1_LoadAppointments(ByVal sender As Object, ByVal e As LoadAppointmentsEventArgs) Handles SftSchedule1.LoadAppointments
        DumpValues("SftSchedule1.LoadAppointments (" + DateText(e.Start, "d") + " - " + DateText(e.End, "d") + ")", e)

        ' an application can read the appointments of the period from a database here and add them with e.AddRange
    End Sub

    Private Sub SftSchedule1_ReminderDue(ByVal sender As Object, ByVal e As ReminderEventArgs) Handles SftSchedule1.ReminderDue
        DumpValues("SftSchedule1.ReminderDue", e)
    End Sub

    ' SftSchedule1 - notes and tasks

    Private Sub SftSchedule1_NoteChanging(ByVal sender As Object, ByVal e As NoteChangingEventArgs) Handles SftSchedule1.NoteChanging
        DumpValues("SftSchedule1.NoteChanging", e)

        ' e.NewValues has the new values, or is Nothing if the note is deleted; e.Cancel = True would keep the note as it is
    End Sub

    Private Sub SftSchedule1_NoteChanged(ByVal sender As Object, ByVal e As NoteEventArgs) Handles SftSchedule1.NoteChanged
        DumpValues("SftSchedule1.NoteChanged", e)
    End Sub

    Private Sub SftSchedule1_NoteEditing(ByVal sender As Object, ByVal e As NoteEditingEventArgs) Handles SftSchedule1.NoteEditing
        DumpValues("SftSchedule1.NoteEditing", e)

        ' an application can show its own dialog for e.Note here and set e.DialogResult
    End Sub

    Private Sub SftSchedule1_TaskChanging(ByVal sender As Object, ByVal e As TaskChangingEventArgs) Handles SftSchedule1.TaskChanging
        DumpValues("SftSchedule1.TaskChanging", e)

        ' checking a task is a change too; e.Cancel = True would keep the task as it is
    End Sub

    Private Sub SftSchedule1_TaskChanged(ByVal sender As Object, ByVal e As TaskEventArgs) Handles SftSchedule1.TaskChanged
        DumpValues("SftSchedule1.TaskChanged", e)
    End Sub

    Private Sub SftSchedule1_TaskEditing(ByVal sender As Object, ByVal e As TaskEditingEventArgs) Handles SftSchedule1.TaskEditing
        DumpValues("SftSchedule1.TaskEditing", e)

        ' an application can show its own dialog for e.Task here and set e.DialogResult
    End Sub

    ' SftSchedule1 - other events

    Private Sub SftSchedule1_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftSchedule1.SelectionChanged
        DumpValues("SftSchedule1.SelectionChanged (" + If(SftSchedule1.SelectedOccurrence IsNot Nothing, SftSchedule1.SelectedOccurrence.ToString(), Describe(SftSchedule1.SelectionStart)) + ")", e)
    End Sub

    Private Sub SftSchedule1_ViewChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftSchedule1.ViewChanged
        DumpValues("SftSchedule1.ViewChanged (" + SftSchedule1.View.ToString() + ")", e)
    End Sub

    Private Sub SftSchedule1_VisibleRangeChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftSchedule1.VisibleRangeChanged
        DumpValues("SftSchedule1.VisibleRangeChanged (" + DateText(SftSchedule1.VisibleStart, "d") + " - " + DateText(SftSchedule1.VisibleEnd, "d") + ")", e)
    End Sub

    Private Sub SftSchedule1_Enter(ByVal sender As Object, ByVal e As EventArgs) Handles SftSchedule1.Enter
        DumpValues("SftSchedule1.Enter", e)
    End Sub

    Private Sub SftSchedule1_Leave(ByVal sender As Object, ByVal e As EventArgs) Handles SftSchedule1.Leave
        DumpValues("SftSchedule1.Leave", e)
    End Sub

    Private Sub SftSchedule1_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles SftSchedule1.KeyDown
        DumpValues("SftSchedule1.KeyDown", e)
    End Sub

    ' SftScheduleNavigator1

    Private Sub SftScheduleNavigator1_SelectedDateChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftScheduleNavigator1.SelectedDateChanged
        DumpValues("SftScheduleNavigator1.SelectedDateChanged (" + DateText(SftScheduleNavigator1.SelectedDate, "d") + ")", e)
    End Sub

    Private Sub SftScheduleNavigator1_DayFormatting(ByVal sender As Object, ByVal e As DayFormattingEventArgs) Handles SftScheduleNavigator1.DayFormatting
        ' DumpValues("SftScheduleNavigator1.DayFormatting", e)  ' deliberately suppressed, it occurs for every day shown
    End Sub

    Private Sub SftScheduleNavigator1_Enter(ByVal sender As Object, ByVal e As EventArgs) Handles SftScheduleNavigator1.Enter
        DumpValues("SftScheduleNavigator1.Enter", e)
    End Sub

    Private Sub SftScheduleNavigator1_Leave(ByVal sender As Object, ByVal e As EventArgs) Handles SftScheduleNavigator1.Leave
        DumpValues("SftScheduleNavigator1.Leave", e)
    End Sub

    Private Sub SftScheduleNavigator1_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles SftScheduleNavigator1.KeyDown
        DumpValues("SftScheduleNavigator1.KeyDown", e)
    End Sub

    Private Sub SftScheduleNavigator1_MouseDown(ByVal sender As Object, ByVal e As MouseEventArgs) Handles SftScheduleNavigator1.MouseDown
        DumpValues("SftScheduleNavigator1.MouseDown", e)
    End Sub

    ' SftScheduleTaskList1

    Private Sub SftScheduleTaskList1_SelectedTaskChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SftScheduleTaskList1.SelectedTaskChanged
        DumpValues("SftScheduleTaskList1.SelectedTaskChanged (" + Describe(SftScheduleTaskList1.SelectedTask) + ")", e)
    End Sub

    Private Sub SftScheduleTaskList1_ContextMenuOpening(ByVal sender As Object, ByVal e As TaskListMenuEventArgs) Handles SftScheduleTaskList1.ContextMenuOpening
        DumpValues("SftScheduleTaskList1.ContextMenuOpening", e)

        ' e.Menu.Items can be changed here, e.Cancel = True would show no menu
    End Sub

    Private Sub SftScheduleTaskList1_Enter(ByVal sender As Object, ByVal e As EventArgs) Handles SftScheduleTaskList1.Enter
        DumpValues("SftScheduleTaskList1.Enter", e)
    End Sub

    Private Sub SftScheduleTaskList1_Leave(ByVal sender As Object, ByVal e As EventArgs) Handles SftScheduleTaskList1.Leave
        DumpValues("SftScheduleTaskList1.Leave", e)
    End Sub

    Private Sub SftScheduleTaskList1_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles SftScheduleTaskList1.KeyDown
        DumpValues("SftScheduleTaskList1.KeyDown", e)
    End Sub

    ' Windows Forms scales a ListView with its form, but not the widths of its columns.
    Private Sub Form1_DpiChanged(ByVal sender As Object, ByVal e As DpiChangedEventArgs) Handles Me.DpiChanged
        For Each column As ColumnHeader In ListView1.Columns
            column.Width = CInt(Math.Round(column.Width * e.DeviceDpiNew / CSng(e.DeviceDpiOld)))
        Next
    End Sub

    ' Windows Forms gives a ListView its new font without drawing it again.
    Private Sub ListView1_DpiChangedAfterParent(ByVal sender As Object, ByVal e As EventArgs) Handles ListView1.DpiChangedAfterParent
        ListView1.Invalidate(True)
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
