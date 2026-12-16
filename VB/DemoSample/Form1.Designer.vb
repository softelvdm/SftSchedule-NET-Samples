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
        Me.GroupResources = New System.Windows.Forms.GroupBox()
        Me.CheckedListResources = New System.Windows.Forms.CheckedListBox()
        Me.GroupUser = New System.Windows.Forms.GroupBox()
        Me.CheckAdd = New System.Windows.Forms.CheckBox()
        Me.CheckEdit = New System.Windows.Forms.CheckBox()
        Me.CheckMove = New System.Windows.Forms.CheckBox()
        Me.CheckResize = New System.Windows.Forms.CheckBox()
        Me.CheckDelete = New System.Windows.Forms.CheckBox()
        Me.CheckOverlap = New System.Windows.Forms.CheckBox()
        Me.SftScheduleTaskList1 = New Softelvdm.SftScheduleNET.SftScheduleTaskList()
        Me.SftSchedule1 = New Softelvdm.SftScheduleNET.SftSchedule()
        Me.LabelSelection = New System.Windows.Forms.Label()
        Me.GroupOptions = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ComboView = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ComboGrouping = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ComboCulture = New System.Windows.Forms.ComboBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.ComboLanguage = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.ComboDarkMode = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.ComboHighContrast = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.ComboInterval = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.ComboScale = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.ComboZone = New System.Windows.Forms.ComboBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.NumericStart = New System.Windows.Forms.NumericUpDown()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.NumericEnd = New System.Windows.Forms.NumericUpDown()
        Me.CheckRightToLeft = New System.Windows.Forms.CheckBox()
        Me.CheckWeekNumbers = New System.Windows.Forms.CheckBox()
        Me.CheckHolidays = New System.Windows.Forms.CheckBox()
        Me.CheckFormatting = New System.Windows.Forms.CheckBox()
        Me.CheckLunch = New System.Windows.Forms.CheckBox()
        Me.CheckItems = New System.Windows.Forms.CheckBox()
        CType(Me.SftScheduleNavigator1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftSchedule1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumericStart, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumericEnd, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupResources.SuspendLayout()
        Me.GroupUser.SuspendLayout()
        Me.GroupOptions.SuspendLayout()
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
        'GroupResources
        '
        Me.GroupResources.Controls.Add(Me.CheckedListResources)
        Me.GroupResources.Location = New System.Drawing.Point(12, 250)
        Me.GroupResources.Name = "GroupResources"
        Me.GroupResources.Size = New System.Drawing.Size(298, 112)
        Me.GroupResources.TabIndex = 1
        Me.GroupResources.TabStop = False
        Me.GroupResources.Text = "People and rooms"
        '
        'CheckedListResources
        '
        Me.CheckedListResources.CheckOnClick = True
        Me.CheckedListResources.FormattingEnabled = True
        Me.CheckedListResources.IntegralHeight = False
        Me.CheckedListResources.Location = New System.Drawing.Point(10, 19)
        Me.CheckedListResources.Name = "CheckedListResources"
        Me.CheckedListResources.Size = New System.Drawing.Size(278, 83)
        Me.CheckedListResources.TabIndex = 0
        '
        'GroupUser
        '
        Me.GroupUser.Controls.Add(Me.CheckAdd)
        Me.GroupUser.Controls.Add(Me.CheckEdit)
        Me.GroupUser.Controls.Add(Me.CheckMove)
        Me.GroupUser.Controls.Add(Me.CheckResize)
        Me.GroupUser.Controls.Add(Me.CheckDelete)
        Me.GroupUser.Controls.Add(Me.CheckOverlap)
        Me.GroupUser.Location = New System.Drawing.Point(12, 372)
        Me.GroupUser.Name = "GroupUser"
        Me.GroupUser.Size = New System.Drawing.Size(298, 95)
        Me.GroupUser.TabIndex = 2
        Me.GroupUser.TabStop = False
        Me.GroupUser.Text = "The user may"
        '
        'CheckAdd
        '
        Me.CheckAdd.AutoSize = True
        Me.CheckAdd.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckAdd.Checked = True
        Me.CheckAdd.Location = New System.Drawing.Point(13, 20)
        Me.CheckAdd.Name = "CheckAdd"
        Me.CheckAdd.Size = New System.Drawing.Size(45, 17)
        Me.CheckAdd.TabIndex = 0
        Me.CheckAdd.Text = "&Add"
        Me.CheckAdd.UseVisualStyleBackColor = True
        '
        'CheckEdit
        '
        Me.CheckEdit.AutoSize = True
        Me.CheckEdit.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckEdit.Checked = True
        Me.CheckEdit.Location = New System.Drawing.Point(153, 20)
        Me.CheckEdit.Name = "CheckEdit"
        Me.CheckEdit.Size = New System.Drawing.Size(44, 17)
        Me.CheckEdit.TabIndex = 1
        Me.CheckEdit.Text = "&Edit"
        Me.CheckEdit.UseVisualStyleBackColor = True
        '
        'CheckMove
        '
        Me.CheckMove.AutoSize = True
        Me.CheckMove.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckMove.Checked = True
        Me.CheckMove.Location = New System.Drawing.Point(13, 43)
        Me.CheckMove.Name = "CheckMove"
        Me.CheckMove.Size = New System.Drawing.Size(53, 17)
        Me.CheckMove.TabIndex = 2
        Me.CheckMove.Text = "&Move"
        Me.CheckMove.UseVisualStyleBackColor = True
        '
        'CheckResize
        '
        Me.CheckResize.AutoSize = True
        Me.CheckResize.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckResize.Checked = True
        Me.CheckResize.Location = New System.Drawing.Point(153, 43)
        Me.CheckResize.Name = "CheckResize"
        Me.CheckResize.Size = New System.Drawing.Size(58, 17)
        Me.CheckResize.TabIndex = 3
        Me.CheckResize.Text = "Resi&ze"
        Me.CheckResize.UseVisualStyleBackColor = True
        '
        'CheckDelete
        '
        Me.CheckDelete.AutoSize = True
        Me.CheckDelete.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckDelete.Checked = True
        Me.CheckDelete.Location = New System.Drawing.Point(13, 66)
        Me.CheckDelete.Name = "CheckDelete"
        Me.CheckDelete.Size = New System.Drawing.Size(57, 17)
        Me.CheckDelete.TabIndex = 4
        Me.CheckDelete.Text = "De&lete"
        Me.CheckDelete.UseVisualStyleBackColor = True
        '
        'CheckOverlap
        '
        Me.CheckOverlap.AutoSize = True
        Me.CheckOverlap.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckOverlap.Checked = True
        Me.CheckOverlap.Location = New System.Drawing.Point(153, 66)
        Me.CheckOverlap.Name = "CheckOverlap"
        Me.CheckOverlap.Size = New System.Drawing.Size(63, 17)
        Me.CheckOverlap.TabIndex = 5
        Me.CheckOverlap.Text = "Overla&p"
        Me.CheckOverlap.UseVisualStyleBackColor = True
        '
        'SftScheduleTaskList1
        '
        Me.SftScheduleTaskList1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.SftScheduleTaskList1.Contents = CType(resources.GetObject("SftScheduleTaskList1.Contents"), Softelvdm.SftScheduleNET.ContentsClass)
        Me.SftScheduleTaskList1.Location = New System.Drawing.Point(12, 477)
        Me.SftScheduleTaskList1.Name = "SftScheduleTaskList1"
        Me.SftScheduleTaskList1.Schedule = Me.SftSchedule1
        Me.SftScheduleTaskList1.Size = New System.Drawing.Size(298, 174)
        Me.SftScheduleTaskList1.TabIndex = 3
        '
        'SftSchedule1
        '
        Me.SftSchedule1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SftSchedule1.Contents = CType(resources.GetObject("SftSchedule1.Contents"), Softelvdm.SftScheduleNET.ContentsClass)
        Me.SftSchedule1.Location = New System.Drawing.Point(320, 12)
        Me.SftSchedule1.Name = "SftSchedule1"
        Me.SftSchedule1.ShowNotes = True
        Me.SftSchedule1.ShowTasks = True
        Me.SftSchedule1.Size = New System.Drawing.Size(622, 614)
        Me.SftSchedule1.TabIndex = 4
        Me.SftSchedule1.View = Softelvdm.SftScheduleNET.ScheduleViewEnum.WorkWeek
        '
        'LabelSelection
        '
        Me.LabelSelection.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelSelection.AutoEllipsis = True
        Me.LabelSelection.Location = New System.Drawing.Point(317, 635)
        Me.LabelSelection.Name = "LabelSelection"
        Me.LabelSelection.Size = New System.Drawing.Size(625, 16)
        Me.LabelSelection.TabIndex = 5
        Me.LabelSelection.Text = "Selected: (none)"
        Me.LabelSelection.UseMnemonic = False
        '
        'GroupOptions
        '
        Me.GroupOptions.Controls.Add(Me.Label1)
        Me.GroupOptions.Controls.Add(Me.ComboView)
        Me.GroupOptions.Controls.Add(Me.Label2)
        Me.GroupOptions.Controls.Add(Me.ComboGrouping)
        Me.GroupOptions.Controls.Add(Me.Label3)
        Me.GroupOptions.Controls.Add(Me.ComboCulture)
        Me.GroupOptions.Controls.Add(Me.Label11)
        Me.GroupOptions.Controls.Add(Me.ComboLanguage)
        Me.GroupOptions.Controls.Add(Me.Label4)
        Me.GroupOptions.Controls.Add(Me.ComboDarkMode)
        Me.GroupOptions.Controls.Add(Me.Label5)
        Me.GroupOptions.Controls.Add(Me.ComboHighContrast)
        Me.GroupOptions.Controls.Add(Me.Label6)
        Me.GroupOptions.Controls.Add(Me.ComboInterval)
        Me.GroupOptions.Controls.Add(Me.Label7)
        Me.GroupOptions.Controls.Add(Me.ComboScale)
        Me.GroupOptions.Controls.Add(Me.Label8)
        Me.GroupOptions.Controls.Add(Me.ComboZone)
        Me.GroupOptions.Controls.Add(Me.Label9)
        Me.GroupOptions.Controls.Add(Me.NumericStart)
        Me.GroupOptions.Controls.Add(Me.Label10)
        Me.GroupOptions.Controls.Add(Me.NumericEnd)
        Me.GroupOptions.Controls.Add(Me.CheckRightToLeft)
        Me.GroupOptions.Controls.Add(Me.CheckWeekNumbers)
        Me.GroupOptions.Controls.Add(Me.CheckHolidays)
        Me.GroupOptions.Controls.Add(Me.CheckFormatting)
        Me.GroupOptions.Controls.Add(Me.CheckLunch)
        Me.GroupOptions.Controls.Add(Me.CheckItems)
        Me.GroupOptions.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupOptions.Location = New System.Drawing.Point(950, 6)
        Me.GroupOptions.Name = "GroupOptions"
        Me.GroupOptions.Size = New System.Drawing.Size(230, 444)
        Me.GroupOptions.TabIndex = 6
        Me.GroupOptions.TabStop = False
        Me.GroupOptions.Text = "Options"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(10, 25)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(80, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "&View:"
        '
        'ComboView
        '
        Me.ComboView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboView.FormattingEnabled = True
        Me.ComboView.Location = New System.Drawing.Point(112, 22)
        Me.ComboView.Name = "ComboView"
        Me.ComboView.Size = New System.Drawing.Size(108, 21)
        Me.ComboView.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(10, 52)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(80, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "&Side by side:"
        '
        'ComboGrouping
        '
        Me.ComboGrouping.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboGrouping.FormattingEnabled = True
        Me.ComboGrouping.Location = New System.Drawing.Point(112, 49)
        Me.ComboGrouping.Name = "ComboGrouping"
        Me.ComboGrouping.Size = New System.Drawing.Size(108, 21)
        Me.ComboGrouping.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(10, 79)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(80, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "&Culture:"
        '
        'ComboCulture
        '
        Me.ComboCulture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboCulture.DropDownWidth = 230
        Me.ComboCulture.FormattingEnabled = True
        Me.ComboCulture.Location = New System.Drawing.Point(112, 76)
        Me.ComboCulture.Name = "ComboCulture"
        Me.ComboCulture.Size = New System.Drawing.Size(108, 21)
        Me.ComboCulture.TabIndex = 5
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(10, 106)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(80, 13)
        Me.Label11.TabIndex = 6
        Me.Label11.Text = "Lan&guage:"
        '
        'ComboLanguage
        '
        Me.ComboLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboLanguage.FormattingEnabled = True
        Me.ComboLanguage.Location = New System.Drawing.Point(112, 103)
        Me.ComboLanguage.Name = "ComboLanguage"
        Me.ComboLanguage.Size = New System.Drawing.Size(108, 21)
        Me.ComboLanguage.TabIndex = 7
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(10, 133)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(80, 13)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "&Dark mode:"
        '
        'ComboDarkMode
        '
        Me.ComboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboDarkMode.FormattingEnabled = True
        Me.ComboDarkMode.Location = New System.Drawing.Point(112, 130)
        Me.ComboDarkMode.Name = "ComboDarkMode"
        Me.ComboDarkMode.Size = New System.Drawing.Size(108, 21)
        Me.ComboDarkMode.TabIndex = 9
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(10, 160)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(80, 13)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "&High contrast:"
        '
        'ComboHighContrast
        '
        Me.ComboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboHighContrast.FormattingEnabled = True
        Me.ComboHighContrast.Location = New System.Drawing.Point(112, 157)
        Me.ComboHighContrast.Name = "ComboHighContrast"
        Me.ComboHighContrast.Size = New System.Drawing.Size(108, 21)
        Me.ComboHighContrast.TabIndex = 11
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(10, 187)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(80, 13)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "T&ime interval:"
        '
        'ComboInterval
        '
        Me.ComboInterval.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboInterval.FormattingEnabled = True
        Me.ComboInterval.Location = New System.Drawing.Point(112, 184)
        Me.ComboInterval.Name = "ComboInterval"
        Me.ComboInterval.Size = New System.Drawing.Size(108, 21)
        Me.ComboInterval.TabIndex = 13
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(10, 214)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(80, 13)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "&Timeline:"
        '
        'ComboScale
        '
        Me.ComboScale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboScale.FormattingEnabled = True
        Me.ComboScale.Location = New System.Drawing.Point(112, 211)
        Me.ComboScale.Name = "ComboScale"
        Me.ComboScale.Size = New System.Drawing.Size(108, 21)
        Me.ComboScale.TabIndex = 15
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(10, 241)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(80, 13)
        Me.Label8.TabIndex = 16
        Me.Label8.Text = "Sec&ond time zone:"
        '
        'ComboZone
        '
        Me.ComboZone.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboZone.DropDownWidth = 230
        Me.ComboZone.FormattingEnabled = True
        Me.ComboZone.Location = New System.Drawing.Point(112, 238)
        Me.ComboZone.Name = "ComboZone"
        Me.ComboZone.Size = New System.Drawing.Size(108, 21)
        Me.ComboZone.TabIndex = 17
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(10, 268)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(80, 13)
        Me.Label9.TabIndex = 18
        Me.Label9.Text = "&Working hours:"
        '
        'NumericStart
        '
        Me.NumericStart.Location = New System.Drawing.Point(112, 265)
        Me.NumericStart.Maximum = New Decimal(New Integer() {24, 0, 0, 0})
        Me.NumericStart.Name = "NumericStart"
        Me.NumericStart.Size = New System.Drawing.Size(45, 20)
        Me.NumericStart.TabIndex = 19
        Me.NumericStart.Value = New Decimal(New Integer() {8, 0, 0, 0})
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(160, 268)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(10, 13)
        Me.Label10.TabIndex = 20
        Me.Label10.Text = "-"
        '
        'NumericEnd
        '
        Me.NumericEnd.Location = New System.Drawing.Point(175, 265)
        Me.NumericEnd.Maximum = New Decimal(New Integer() {24, 0, 0, 0})
        Me.NumericEnd.Name = "NumericEnd"
        Me.NumericEnd.Size = New System.Drawing.Size(45, 20)
        Me.NumericEnd.TabIndex = 21
        Me.NumericEnd.Value = New Decimal(New Integer() {17, 0, 0, 0})
        '
        'CheckRightToLeft
        '
        Me.CheckRightToLeft.AutoSize = True
        Me.CheckRightToLeft.Location = New System.Drawing.Point(13, 298)
        Me.CheckRightToLeft.Name = "CheckRightToLeft"
        Me.CheckRightToLeft.Size = New System.Drawing.Size(80, 17)
        Me.CheckRightToLeft.TabIndex = 22
        Me.CheckRightToLeft.Text = "&Right to left"
        Me.CheckRightToLeft.UseVisualStyleBackColor = True
        '
        'CheckWeekNumbers
        '
        Me.CheckWeekNumbers.AutoSize = True
        Me.CheckWeekNumbers.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckWeekNumbers.Checked = True
        Me.CheckWeekNumbers.Location = New System.Drawing.Point(13, 321)
        Me.CheckWeekNumbers.Name = "CheckWeekNumbers"
        Me.CheckWeekNumbers.Size = New System.Drawing.Size(94, 17)
        Me.CheckWeekNumbers.TabIndex = 23
        Me.CheckWeekNumbers.Text = "Week &numbers"
        Me.CheckWeekNumbers.UseVisualStyleBackColor = True
        '
        'CheckHolidays
        '
        Me.CheckHolidays.AutoSize = True
        Me.CheckHolidays.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckHolidays.Checked = True
        Me.CheckHolidays.Location = New System.Drawing.Point(13, 344)
        Me.CheckHolidays.Name = "CheckHolidays"
        Me.CheckHolidays.Size = New System.Drawing.Size(66, 17)
        Me.CheckHolidays.TabIndex = 24
        Me.CheckHolidays.Text = "Holida&ys"
        Me.CheckHolidays.UseVisualStyleBackColor = True
        '
        'CheckFormatting
        '
        Me.CheckFormatting.AutoSize = True
        Me.CheckFormatting.Location = New System.Drawing.Point(13, 367)
        Me.CheckFormatting.Name = "CheckFormatting"
        Me.CheckFormatting.Size = New System.Drawing.Size(106, 17)
        Me.CheckFormatting.TabIndex = 25
        Me.CheckFormatting.Text = "&Formatting event"
        Me.CheckFormatting.UseVisualStyleBackColor = True
        '
        'CheckLunch
        '
        Me.CheckLunch.AutoSize = True
        Me.CheckLunch.Location = New System.Drawing.Point(13, 390)
        Me.CheckLunch.Name = "CheckLunch"
        Me.CheckLunch.Size = New System.Drawing.Size(126, 17)
        Me.CheckLunch.TabIndex = 26
        Me.CheckLunch.Text = "Shade the l&unch hour"
        Me.CheckLunch.UseVisualStyleBackColor = True
        '
        'CheckItems
        '
        Me.CheckItems.AutoSize = True
        Me.CheckItems.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckItems.Checked = True
        Me.CheckItems.Location = New System.Drawing.Point(13, 413)
        Me.CheckItems.Name = "CheckItems"
        Me.CheckItems.Size = New System.Drawing.Size(105, 17)
        Me.CheckItems.TabIndex = 27
        Me.CheckItems.Text = "Notes and tas&ks"
        Me.CheckItems.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1190, 660)
        Me.Controls.Add(Me.SftScheduleNavigator1)
        Me.Controls.Add(Me.GroupResources)
        Me.Controls.Add(Me.GroupUser)
        Me.Controls.Add(Me.SftScheduleTaskList1)
        Me.Controls.Add(Me.SftSchedule1)
        Me.Controls.Add(Me.LabelSelection)
        Me.Controls.Add(Me.GroupOptions)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "SftSchedule/NET 3.0 - Demo Sample"
        CType(Me.SftScheduleNavigator1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftSchedule1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumericStart, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumericEnd, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupResources.ResumeLayout(False)
        Me.GroupUser.ResumeLayout(False)
        Me.GroupUser.PerformLayout()
        Me.GroupOptions.ResumeLayout(False)
        Me.GroupOptions.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents SftScheduleNavigator1 As Softelvdm.SftScheduleNET.SftScheduleNavigator
    Friend WithEvents GroupResources As System.Windows.Forms.GroupBox
    Friend WithEvents CheckedListResources As System.Windows.Forms.CheckedListBox
    Friend WithEvents GroupUser As System.Windows.Forms.GroupBox
    Friend WithEvents CheckAdd As System.Windows.Forms.CheckBox
    Friend WithEvents CheckEdit As System.Windows.Forms.CheckBox
    Friend WithEvents CheckMove As System.Windows.Forms.CheckBox
    Friend WithEvents CheckResize As System.Windows.Forms.CheckBox
    Friend WithEvents CheckDelete As System.Windows.Forms.CheckBox
    Friend WithEvents CheckOverlap As System.Windows.Forms.CheckBox
    Friend WithEvents SftScheduleTaskList1 As Softelvdm.SftScheduleNET.SftScheduleTaskList
    Friend WithEvents SftSchedule1 As Softelvdm.SftScheduleNET.SftSchedule
    Friend WithEvents LabelSelection As System.Windows.Forms.Label
    Friend WithEvents GroupOptions As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ComboView As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ComboGrouping As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents ComboCulture As System.Windows.Forms.ComboBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents ComboLanguage As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents ComboDarkMode As System.Windows.Forms.ComboBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents ComboHighContrast As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents ComboInterval As System.Windows.Forms.ComboBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents ComboScale As System.Windows.Forms.ComboBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents ComboZone As System.Windows.Forms.ComboBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents NumericStart As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents NumericEnd As System.Windows.Forms.NumericUpDown
    Friend WithEvents CheckRightToLeft As System.Windows.Forms.CheckBox
    Friend WithEvents CheckWeekNumbers As System.Windows.Forms.CheckBox
    Friend WithEvents CheckHolidays As System.Windows.Forms.CheckBox
    Friend WithEvents CheckFormatting As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLunch As System.Windows.Forms.CheckBox
    Friend WithEvents CheckItems As System.Windows.Forms.CheckBox

End Class
