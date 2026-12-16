<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.SftScheduleNavigator1 = New Softelvdm.SftScheduleNET.SftScheduleNavigator()
        Me.CheckWorkingHours = New System.Windows.Forms.CheckBox()
        Me.ButtonClear = New System.Windows.Forms.Button()
        Me.SftScheduleTaskList1 = New Softelvdm.SftScheduleNET.SftScheduleTaskList()
        Me.SftSchedule1 = New Softelvdm.SftScheduleNET.SftSchedule()
        Me.ListView1 = New System.Windows.Forms.ListView()
        Me.ColumnEvent = New System.Windows.Forms.ColumnHeader()
        Me.ColumnValues = New System.Windows.Forms.ColumnHeader()
        CType(Me.SftScheduleNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftSchedule1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SftScheduleNavigator1
        '
        Me.SftScheduleNavigator1.Contents = CType(resources.GetObject("SftScheduleNavigator1.Contents"), Softelvdm.SftScheduleNET.ContentsClass)
        Me.SftScheduleNavigator1.Location = New System.Drawing.Point(12, 12)
        Me.SftScheduleNavigator1.Name = "SftScheduleNavigator1"
        Me.SftScheduleNavigator1.Schedule = Me.SftSchedule1
        Me.SftScheduleNavigator1.TabIndex = 0
        '
        'CheckWorkingHours
        '
        Me.CheckWorkingHours.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckWorkingHours.Checked = True
        Me.CheckWorkingHours.Location = New System.Drawing.Point(15, 248)
        Me.CheckWorkingHours.Name = "CheckWorkingHours"
        Me.CheckWorkingHours.Size = New System.Drawing.Size(270, 34)
        Me.CheckWorkingHours.TabIndex = 1
        Me.CheckWorkingHours.Text = "&Refuse appointments outside of the working hours"
        Me.CheckWorkingHours.UseVisualStyleBackColor = True
        '
        'ButtonClear
        '
        Me.ButtonClear.Location = New System.Drawing.Point(12, 290)
        Me.ButtonClear.Name = "ButtonClear"
        Me.ButtonClear.Size = New System.Drawing.Size(100, 25)
        Me.ButtonClear.TabIndex = 2
        Me.ButtonClear.Text = "&Clear Events"
        Me.ButtonClear.UseVisualStyleBackColor = True
        '
        'SftScheduleTaskList1
        '
        Me.SftScheduleTaskList1.Contents = CType(resources.GetObject("SftScheduleTaskList1.Contents"), Softelvdm.SftScheduleNET.ContentsClass)
        Me.SftScheduleTaskList1.Location = New System.Drawing.Point(12, 322)
        Me.SftScheduleTaskList1.Name = "SftScheduleTaskList1"
        Me.SftScheduleTaskList1.Schedule = Me.SftSchedule1
        Me.SftScheduleTaskList1.Size = New System.Drawing.Size(286, 110)
        Me.SftScheduleTaskList1.TabIndex = 3
        '
        'SftSchedule1
        '
        Me.SftSchedule1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SftSchedule1.Contents = CType(resources.GetObject("SftSchedule1.Contents"), Softelvdm.SftScheduleNET.ContentsClass)
        Me.SftSchedule1.Location = New System.Drawing.Point(310, 12)
        Me.SftSchedule1.Name = "SftSchedule1"
        Me.SftSchedule1.ShowNotes = True
        Me.SftSchedule1.ShowTasks = True
        Me.SftSchedule1.Size = New System.Drawing.Size(678, 420)
        Me.SftSchedule1.TabIndex = 4
        '
        'ListView1
        '
        Me.ListView1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListView1.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnEvent, Me.ColumnValues})
        Me.ListView1.FullRowSelect = True
        Me.ListView1.HideSelection = False
        Me.ListView1.Location = New System.Drawing.Point(12, 442)
        Me.ListView1.Name = "ListView1"
        Me.ListView1.Size = New System.Drawing.Size(976, 266)
        Me.ListView1.TabIndex = 5
        Me.ListView1.UseCompatibleStateImageBehavior = False
        Me.ListView1.View = System.Windows.Forms.View.Details
        '
        'ColumnEvent
        '
        Me.ColumnEvent.Text = "Event"
        Me.ColumnEvent.Width = 300
        '
        'ColumnValues
        '
        Me.ColumnValues.Text = "Event Data"
        Me.ColumnValues.Width = 650
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1000, 720)
        Me.Controls.Add(Me.SftScheduleNavigator1)
        Me.Controls.Add(Me.CheckWorkingHours)
        Me.Controls.Add(Me.ButtonClear)
        Me.Controls.Add(Me.SftScheduleTaskList1)
        Me.Controls.Add(Me.SftSchedule1)
        Me.Controls.Add(Me.ListView1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "SftSchedule/NET 3.0 - Event Viewer"
        CType(Me.SftScheduleNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftSchedule1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents SftScheduleNavigator1 As Softelvdm.SftScheduleNET.SftScheduleNavigator
    Friend WithEvents CheckWorkingHours As System.Windows.Forms.CheckBox
    Friend WithEvents ButtonClear As System.Windows.Forms.Button
    Friend WithEvents SftScheduleTaskList1 As Softelvdm.SftScheduleNET.SftScheduleTaskList
    Friend WithEvents SftSchedule1 As Softelvdm.SftScheduleNET.SftSchedule
    Friend WithEvents ListView1 As System.Windows.Forms.ListView
    Friend WithEvents ColumnEvent As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnValues As System.Windows.Forms.ColumnHeader

End Class
