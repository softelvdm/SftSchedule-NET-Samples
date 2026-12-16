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
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabSchedule = New System.Windows.Forms.TabPage()
        Me.SftSchedule1 = New Softelvdm.SftScheduleNET.SftSchedule()
        Me.PanelLeft = New System.Windows.Forms.Panel()
        Me.SftScheduleNavigator1 = New Softelvdm.SftScheduleNET.SftScheduleNavigator()
        Me.TabRows = New System.Windows.Forms.TabPage()
        Me.GridBookings = New System.Windows.Forms.DataGridView()
        Me.LabelBookings = New System.Windows.Forms.Label()
        Me.PanelRooms = New System.Windows.Forms.Panel()
        Me.GridRooms = New System.Windows.Forms.DataGridView()
        Me.LabelRooms = New System.Windows.Forms.Label()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.ButtonNew = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.ButtonUndo = New System.Windows.Forms.ToolStripButton()
        Me.ButtonRedo = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.ButtonImport = New System.Windows.Forms.ToolStripButton()
        Me.ButtonExport = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.ButtonPreview = New System.Windows.Forms.ToolStripButton()
        Me.ButtonPrint = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.ButtonSave = New System.Windows.Forms.ToolStripButton()
        Me.ButtonStartOver = New System.Windows.Forms.ToolStripButton()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.LabelStatus = New System.Windows.Forms.ToolStripStatusLabel()
        CType(Me.SftSchedule1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftScheduleNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridBookings, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridRooms, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl1.SuspendLayout()
        Me.TabSchedule.SuspendLayout()
        Me.PanelLeft.SuspendLayout()
        Me.TabRows.SuspendLayout()
        Me.PanelRooms.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabSchedule)
        Me.TabControl1.Controls.Add(Me.TabRows)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 25)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(1100, 653)
        Me.TabControl1.TabIndex = 0
        '
        'TabSchedule
        '
        Me.TabSchedule.Controls.Add(Me.SftSchedule1)
        Me.TabSchedule.Controls.Add(Me.PanelLeft)
        Me.TabSchedule.Location = New System.Drawing.Point(4, 22)
        Me.TabSchedule.Name = "TabSchedule"
        Me.TabSchedule.Padding = New System.Windows.Forms.Padding(3)
        Me.TabSchedule.Size = New System.Drawing.Size(1092, 627)
        Me.TabSchedule.TabIndex = 0
        Me.TabSchedule.Text = "Schedule"
        Me.TabSchedule.UseVisualStyleBackColor = True
        '
        'SftSchedule1
        '
        Me.SftSchedule1.AllowOverlapping = False
        Me.SftSchedule1.Contents = CType(resources.GetObject("SftSchedule1.Contents"), Softelvdm.SftScheduleNET.ContentsClass)
        Me.SftSchedule1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SftSchedule1.Grouping = Softelvdm.SftScheduleNET.ResourceGroupingEnum.Resource
        Me.SftSchedule1.Location = New System.Drawing.Point(303, 3)
        Me.SftSchedule1.Mappings.AllDay = "WholeDay"
        Me.SftSchedule1.Mappings.Category = "Kind"
        Me.SftSchedule1.Mappings.Description = "Notes"
        Me.SftSchedule1.Mappings.End = "EndTime"
        Me.SftSchedule1.Mappings.ExceptionDates = "Deleted"
        Me.SftSchedule1.Mappings.RecurrenceRule = "Rule"
        Me.SftSchedule1.Mappings.ResourceIds = "RoomId"
        Me.SftSchedule1.Mappings.Start = "StartTime"
        Me.SftSchedule1.Mappings.Subject = "Title"
        Me.SftSchedule1.Name = "SftSchedule1"
        Me.SftSchedule1.Size = New System.Drawing.Size(786, 621)
        Me.SftSchedule1.TabIndex = 0
        Me.SftSchedule1.View = Softelvdm.SftScheduleNET.ScheduleViewEnum.Day
        '
        'PanelLeft
        '
        Me.PanelLeft.Controls.Add(Me.SftScheduleNavigator1)
        Me.PanelLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.PanelLeft.Location = New System.Drawing.Point(3, 3)
        Me.PanelLeft.Name = "PanelLeft"
        Me.PanelLeft.Size = New System.Drawing.Size(300, 621)
        Me.PanelLeft.TabIndex = 1
        '
        'SftScheduleNavigator1
        '
        Me.SftScheduleNavigator1.Contents = CType(resources.GetObject("SftScheduleNavigator1.Contents"), Softelvdm.SftScheduleNET.ContentsClass)
        Me.SftScheduleNavigator1.Location = New System.Drawing.Point(5, 5)
        Me.SftScheduleNavigator1.Name = "SftScheduleNavigator1"
        Me.SftScheduleNavigator1.Schedule = Me.SftSchedule1
        Me.SftScheduleNavigator1.TabIndex = 0
        '
        'TabRows
        '
        Me.TabRows.Controls.Add(Me.GridBookings)
        Me.TabRows.Controls.Add(Me.LabelBookings)
        Me.TabRows.Controls.Add(Me.PanelRooms)
        Me.TabRows.Location = New System.Drawing.Point(4, 22)
        Me.TabRows.Name = "TabRows"
        Me.TabRows.Padding = New System.Windows.Forms.Padding(3)
        Me.TabRows.Size = New System.Drawing.Size(1092, 627)
        Me.TabRows.TabIndex = 1
        Me.TabRows.Text = "Rows"
        Me.TabRows.UseVisualStyleBackColor = True
        '
        'GridBookings
        '
        Me.GridBookings.AllowUserToAddRows = False
        Me.GridBookings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells
        Me.GridBookings.BackgroundColor = System.Drawing.SystemColors.Window
        Me.GridBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.GridBookings.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridBookings.Location = New System.Drawing.Point(3, 27)
        Me.GridBookings.Name = "GridBookings"
        Me.GridBookings.Size = New System.Drawing.Size(1086, 451)
        Me.GridBookings.TabIndex = 0
        '
        'LabelBookings
        '
        Me.LabelBookings.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelBookings.Location = New System.Drawing.Point(3, 3)
        Me.LabelBookings.Name = "LabelBookings"
        Me.LabelBookings.Padding = New System.Windows.Forms.Padding(0, 6, 0, 4)
        Me.LabelBookings.Size = New System.Drawing.Size(1086, 24)
        Me.LabelBookings.TabIndex = 1
        Me.LabelBookings.Text = "Bookings: a repeating booking is one row, each changed occurrence another one with the SeriesId of the first. The schedule shows what you change here."
        Me.LabelBookings.UseMnemonic = False
        '
        'PanelRooms
        '
        Me.PanelRooms.Controls.Add(Me.GridRooms)
        Me.PanelRooms.Controls.Add(Me.LabelRooms)
        Me.PanelRooms.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelRooms.Location = New System.Drawing.Point(3, 478)
        Me.PanelRooms.Name = "PanelRooms"
        Me.PanelRooms.Size = New System.Drawing.Size(1086, 146)
        Me.PanelRooms.TabIndex = 2
        '
        'GridRooms
        '
        Me.GridRooms.AllowUserToAddRows = False
        Me.GridRooms.AllowUserToDeleteRows = False
        Me.GridRooms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells
        Me.GridRooms.BackgroundColor = System.Drawing.SystemColors.Window
        Me.GridRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.GridRooms.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridRooms.Location = New System.Drawing.Point(0, 24)
        Me.GridRooms.Name = "GridRooms"
        Me.GridRooms.Size = New System.Drawing.Size(1086, 122)
        Me.GridRooms.TabIndex = 0
        '
        'LabelRooms
        '
        Me.LabelRooms.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelRooms.Location = New System.Drawing.Point(3, 3)
        Me.LabelRooms.Name = "LabelRooms"
        Me.LabelRooms.Padding = New System.Windows.Forms.Padding(0, 6, 0, 4)
        Me.LabelRooms.Size = New System.Drawing.Size(1086, 24)
        Me.LabelRooms.TabIndex = 1
        Me.LabelRooms.Text = "Rooms: the resources of the schedule."
        Me.LabelRooms.UseMnemonic = False
        '
        'ToolStrip1
        '
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ButtonNew, Me.ToolStripSeparator1, Me.ButtonUndo, Me.ButtonRedo, Me.ToolStripSeparator2, Me.ButtonImport, Me.ButtonExport, Me.ToolStripSeparator3, Me.ButtonPreview, Me.ButtonPrint, Me.ToolStripSeparator4, Me.ButtonSave, Me.ButtonStartOver})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(1100, 25)
        Me.ToolStrip1.TabIndex = 1
        '
        'ButtonNew
        '
        Me.ButtonNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonNew.Name = "ButtonNew"
        Me.ButtonNew.Size = New System.Drawing.Size(60, 22)
        Me.ButtonNew.Text = "&New..."
        Me.ButtonNew.ToolTipText = "Book a room at the selected time"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'ButtonUndo
        '
        Me.ButtonUndo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonUndo.Name = "ButtonUndo"
        Me.ButtonUndo.Size = New System.Drawing.Size(60, 22)
        Me.ButtonUndo.Text = "&Undo"
        Me.ButtonUndo.ToolTipText = "Take back the last change"
        '
        'ButtonRedo
        '
        Me.ButtonRedo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonRedo.Name = "ButtonRedo"
        Me.ButtonRedo.Size = New System.Drawing.Size(60, 22)
        Me.ButtonRedo.Text = "&Redo"
        Me.ButtonRedo.ToolTipText = "Do it again"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'ButtonImport
        '
        Me.ButtonImport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonImport.Name = "ButtonImport"
        Me.ButtonImport.Size = New System.Drawing.Size(60, 22)
        Me.ButtonImport.Text = "&Import..."
        Me.ButtonImport.ToolTipText = "Add the appointments of an iCalendar file"
        '
        'ButtonExport
        '
        Me.ButtonExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonExport.Name = "ButtonExport"
        Me.ButtonExport.Size = New System.Drawing.Size(60, 22)
        Me.ButtonExport.Text = "&Export..."
        Me.ButtonExport.ToolTipText = "Write all bookings to an iCalendar file"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 25)
        '
        'ButtonPreview
        '
        Me.ButtonPreview.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonPreview.Name = "ButtonPreview"
        Me.ButtonPreview.Size = New System.Drawing.Size(60, 22)
        Me.ButtonPreview.Text = "Print Pre&view..."
        Me.ButtonPreview.ToolTipText = "Show the printed pages"
        '
        'ButtonPrint
        '
        Me.ButtonPrint.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonPrint.Name = "ButtonPrint"
        Me.ButtonPrint.Size = New System.Drawing.Size(60, 22)
        Me.ButtonPrint.Text = "&Print..."
        Me.ButtonPrint.ToolTipText = "Print the bookings shown"
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 25)
        '
        'ButtonSave
        '
        Me.ButtonSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonSave.Name = "ButtonSave"
        Me.ButtonSave.Size = New System.Drawing.Size(60, 22)
        Me.ButtonSave.Text = "&Save"
        Me.ButtonSave.ToolTipText = "Save the bookings now; closing the window saves them too"
        '
        'ButtonStartOver
        '
        Me.ButtonStartOver.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text
        Me.ButtonStartOver.Name = "ButtonStartOver"
        Me.ButtonStartOver.Size = New System.Drawing.Size(60, 22)
        Me.ButtonStartOver.Text = "Start &Over"
        Me.ButtonStartOver.ToolTipText = "Replace all bookings with the examples"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LabelStatus})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 678)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1100, 22)
        Me.StatusStrip1.TabIndex = 2
        '
        'LabelStatus
        '
        Me.LabelStatus.Name = "LabelStatus"
        Me.LabelStatus.Size = New System.Drawing.Size(39, 17)
        Me.LabelStatus.Text = "Ready"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1100, 700)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "SftSchedule/NET 3.0 - Bookings"
        CType(Me.SftSchedule1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftScheduleNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridBookings, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridRooms, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl1.ResumeLayout(False)
        Me.TabSchedule.ResumeLayout(False)
        Me.PanelLeft.ResumeLayout(False)
        Me.PanelLeft.PerformLayout()
        Me.TabRows.ResumeLayout(False)
        Me.PanelRooms.ResumeLayout(False)
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents TabSchedule As System.Windows.Forms.TabPage
    Friend WithEvents SftSchedule1 As Softelvdm.SftScheduleNET.SftSchedule
    Friend WithEvents PanelLeft As System.Windows.Forms.Panel
    Friend WithEvents SftScheduleNavigator1 As Softelvdm.SftScheduleNET.SftScheduleNavigator
    Friend WithEvents TabRows As System.Windows.Forms.TabPage
    Friend WithEvents GridBookings As System.Windows.Forms.DataGridView
    Friend WithEvents LabelBookings As System.Windows.Forms.Label
    Friend WithEvents PanelRooms As System.Windows.Forms.Panel
    Friend WithEvents GridRooms As System.Windows.Forms.DataGridView
    Friend WithEvents LabelRooms As System.Windows.Forms.Label
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents ButtonNew As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ButtonUndo As System.Windows.Forms.ToolStripButton
    Friend WithEvents ButtonRedo As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ButtonImport As System.Windows.Forms.ToolStripButton
    Friend WithEvents ButtonExport As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator3 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ButtonPreview As System.Windows.Forms.ToolStripButton
    Friend WithEvents ButtonPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ButtonSave As System.Windows.Forms.ToolStripButton
    Friend WithEvents ButtonStartOver As System.Windows.Forms.ToolStripButton
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents LabelStatus As System.Windows.Forms.ToolStripStatusLabel

End Class
