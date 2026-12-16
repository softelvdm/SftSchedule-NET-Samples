namespace DemoSample {
    partial class Form1 {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.sftScheduleNavigator1 = new Softelvdm.SftScheduleNET.SftScheduleNavigator();
            this.groupResources = new System.Windows.Forms.GroupBox();
            this.checkedListResources = new System.Windows.Forms.CheckedListBox();
            this.groupUser = new System.Windows.Forms.GroupBox();
            this.checkAdd = new System.Windows.Forms.CheckBox();
            this.checkEdit = new System.Windows.Forms.CheckBox();
            this.checkMove = new System.Windows.Forms.CheckBox();
            this.checkResize = new System.Windows.Forms.CheckBox();
            this.checkDelete = new System.Windows.Forms.CheckBox();
            this.checkOverlap = new System.Windows.Forms.CheckBox();
            this.sftScheduleTaskList1 = new Softelvdm.SftScheduleNET.SftScheduleTaskList();
            this.sftSchedule1 = new Softelvdm.SftScheduleNET.SftSchedule();
            this.labelSelection = new System.Windows.Forms.Label();
            this.groupOptions = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.comboView = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.comboGrouping = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.comboCulture = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.comboLanguage = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.comboDarkMode = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.comboHighContrast = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.comboInterval = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.comboScale = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.comboZone = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.numericStart = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.numericEnd = new System.Windows.Forms.NumericUpDown();
            this.checkRightToLeft = new System.Windows.Forms.CheckBox();
            this.checkWeekNumbers = new System.Windows.Forms.CheckBox();
            this.checkHolidays = new System.Windows.Forms.CheckBox();
            this.checkFormatting = new System.Windows.Forms.CheckBox();
            this.checkLunch = new System.Windows.Forms.CheckBox();
            this.checkItems = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.sftScheduleNavigator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftSchedule1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericEnd)).BeginInit();
            this.groupResources.SuspendLayout();
            this.groupUser.SuspendLayout();
            this.groupOptions.SuspendLayout();
            this.SuspendLayout();
            // 
            // sftScheduleNavigator1
            // 
            this.sftScheduleNavigator1.Contents = ((Softelvdm.SftScheduleNET.ContentsClass)(resources.GetObject("sftScheduleNavigator1.Contents")));
            this.sftScheduleNavigator1.Location = new System.Drawing.Point(12, 12);
            this.sftScheduleNavigator1.Name = "sftScheduleNavigator1";
            this.sftScheduleNavigator1.Schedule = this.sftSchedule1;
            this.sftScheduleNavigator1.TabIndex = 0;
            // 
            // groupResources
            // 
            this.groupResources.Controls.Add(this.checkedListResources);
            this.groupResources.Location = new System.Drawing.Point(12, 250);
            this.groupResources.Name = "groupResources";
            this.groupResources.Size = new System.Drawing.Size(298, 112);
            this.groupResources.TabIndex = 1;
            this.groupResources.TabStop = false;
            this.groupResources.Text = "People and rooms";
            // 
            // checkedListResources
            // 
            this.checkedListResources.CheckOnClick = true;
            this.checkedListResources.FormattingEnabled = true;
            this.checkedListResources.IntegralHeight = false;
            this.checkedListResources.Location = new System.Drawing.Point(10, 19);
            this.checkedListResources.Name = "checkedListResources";
            this.checkedListResources.Size = new System.Drawing.Size(278, 83);
            this.checkedListResources.TabIndex = 0;
            this.checkedListResources.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.checkedListResources_ItemCheck);
            // 
            // groupUser
            // 
            this.groupUser.Controls.Add(this.checkAdd);
            this.groupUser.Controls.Add(this.checkEdit);
            this.groupUser.Controls.Add(this.checkMove);
            this.groupUser.Controls.Add(this.checkResize);
            this.groupUser.Controls.Add(this.checkDelete);
            this.groupUser.Controls.Add(this.checkOverlap);
            this.groupUser.Location = new System.Drawing.Point(12, 372);
            this.groupUser.Name = "groupUser";
            this.groupUser.Size = new System.Drawing.Size(298, 95);
            this.groupUser.TabIndex = 2;
            this.groupUser.TabStop = false;
            this.groupUser.Text = "The user may";
            // 
            // checkAdd
            // 
            this.checkAdd.AutoSize = true;
            this.checkAdd.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkAdd.Checked = true;
            this.checkAdd.Location = new System.Drawing.Point(13, 20);
            this.checkAdd.Name = "checkAdd";
            this.checkAdd.Size = new System.Drawing.Size(45, 17);
            this.checkAdd.TabIndex = 0;
            this.checkAdd.Text = "&Add";
            this.checkAdd.UseVisualStyleBackColor = true;
            this.checkAdd.CheckedChanged += new System.EventHandler(this.checkUser_CheckedChanged);
            // 
            // checkEdit
            // 
            this.checkEdit.AutoSize = true;
            this.checkEdit.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkEdit.Checked = true;
            this.checkEdit.Location = new System.Drawing.Point(153, 20);
            this.checkEdit.Name = "checkEdit";
            this.checkEdit.Size = new System.Drawing.Size(44, 17);
            this.checkEdit.TabIndex = 1;
            this.checkEdit.Text = "&Edit";
            this.checkEdit.UseVisualStyleBackColor = true;
            this.checkEdit.CheckedChanged += new System.EventHandler(this.checkUser_CheckedChanged);
            // 
            // checkMove
            // 
            this.checkMove.AutoSize = true;
            this.checkMove.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkMove.Checked = true;
            this.checkMove.Location = new System.Drawing.Point(13, 43);
            this.checkMove.Name = "checkMove";
            this.checkMove.Size = new System.Drawing.Size(53, 17);
            this.checkMove.TabIndex = 2;
            this.checkMove.Text = "&Move";
            this.checkMove.UseVisualStyleBackColor = true;
            this.checkMove.CheckedChanged += new System.EventHandler(this.checkUser_CheckedChanged);
            // 
            // checkResize
            // 
            this.checkResize.AutoSize = true;
            this.checkResize.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkResize.Checked = true;
            this.checkResize.Location = new System.Drawing.Point(153, 43);
            this.checkResize.Name = "checkResize";
            this.checkResize.Size = new System.Drawing.Size(58, 17);
            this.checkResize.TabIndex = 3;
            this.checkResize.Text = "Resi&ze";
            this.checkResize.UseVisualStyleBackColor = true;
            this.checkResize.CheckedChanged += new System.EventHandler(this.checkUser_CheckedChanged);
            // 
            // checkDelete
            // 
            this.checkDelete.AutoSize = true;
            this.checkDelete.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkDelete.Checked = true;
            this.checkDelete.Location = new System.Drawing.Point(13, 66);
            this.checkDelete.Name = "checkDelete";
            this.checkDelete.Size = new System.Drawing.Size(57, 17);
            this.checkDelete.TabIndex = 4;
            this.checkDelete.Text = "De&lete";
            this.checkDelete.UseVisualStyleBackColor = true;
            this.checkDelete.CheckedChanged += new System.EventHandler(this.checkUser_CheckedChanged);
            // 
            // checkOverlap
            // 
            this.checkOverlap.AutoSize = true;
            this.checkOverlap.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkOverlap.Checked = true;
            this.checkOverlap.Location = new System.Drawing.Point(153, 66);
            this.checkOverlap.Name = "checkOverlap";
            this.checkOverlap.Size = new System.Drawing.Size(63, 17);
            this.checkOverlap.TabIndex = 5;
            this.checkOverlap.Text = "Overla&p";
            this.checkOverlap.UseVisualStyleBackColor = true;
            this.checkOverlap.CheckedChanged += new System.EventHandler(this.checkUser_CheckedChanged);
            // 
            // sftScheduleTaskList1
            // 
            this.sftScheduleTaskList1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.sftScheduleTaskList1.Contents = ((Softelvdm.SftScheduleNET.ContentsClass)(resources.GetObject("sftScheduleTaskList1.Contents")));
            this.sftScheduleTaskList1.Location = new System.Drawing.Point(12, 477);
            this.sftScheduleTaskList1.Name = "sftScheduleTaskList1";
            this.sftScheduleTaskList1.Schedule = this.sftSchedule1;
            this.sftScheduleTaskList1.Size = new System.Drawing.Size(298, 174);
            this.sftScheduleTaskList1.TabIndex = 3;
            // 
            // sftSchedule1
            // 
            this.sftSchedule1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.sftSchedule1.Contents = ((Softelvdm.SftScheduleNET.ContentsClass)(resources.GetObject("sftSchedule1.Contents")));
            this.sftSchedule1.Location = new System.Drawing.Point(320, 12);
            this.sftSchedule1.Name = "sftSchedule1";
            this.sftSchedule1.ShowNotes = true;
            this.sftSchedule1.ShowTasks = true;
            this.sftSchedule1.Size = new System.Drawing.Size(622, 614);
            this.sftSchedule1.TabIndex = 4;
            this.sftSchedule1.View = Softelvdm.SftScheduleNET.ScheduleViewEnum.WorkWeek;
            this.sftSchedule1.AppointmentFormatting += new Softelvdm.SftScheduleNET.AppointmentFormattingEventHandler(this.sftSchedule1_AppointmentFormatting);
            this.sftSchedule1.CellFormatting += new Softelvdm.SftScheduleNET.CellFormattingEventHandler(this.sftSchedule1_CellFormatting);
            this.sftSchedule1.SelectionChanged += new System.EventHandler(this.sftSchedule1_SelectionChanged);
            this.sftSchedule1.ViewChanged += new System.EventHandler(this.sftSchedule1_ViewChanged);
            // 
            // labelSelection
            // 
            this.labelSelection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.labelSelection.AutoEllipsis = true;
            this.labelSelection.Location = new System.Drawing.Point(317, 635);
            this.labelSelection.Name = "labelSelection";
            this.labelSelection.Size = new System.Drawing.Size(625, 16);
            this.labelSelection.TabIndex = 5;
            this.labelSelection.Text = "Selected: (none)";
            this.labelSelection.UseMnemonic = false;
            // 
            // groupOptions
            // 
            this.groupOptions.Controls.Add(this.label1);
            this.groupOptions.Controls.Add(this.comboView);
            this.groupOptions.Controls.Add(this.label2);
            this.groupOptions.Controls.Add(this.comboGrouping);
            this.groupOptions.Controls.Add(this.label3);
            this.groupOptions.Controls.Add(this.comboCulture);
            this.groupOptions.Controls.Add(this.label11);
            this.groupOptions.Controls.Add(this.comboLanguage);
            this.groupOptions.Controls.Add(this.label4);
            this.groupOptions.Controls.Add(this.comboDarkMode);
            this.groupOptions.Controls.Add(this.label5);
            this.groupOptions.Controls.Add(this.comboHighContrast);
            this.groupOptions.Controls.Add(this.label6);
            this.groupOptions.Controls.Add(this.comboInterval);
            this.groupOptions.Controls.Add(this.label7);
            this.groupOptions.Controls.Add(this.comboScale);
            this.groupOptions.Controls.Add(this.label8);
            this.groupOptions.Controls.Add(this.comboZone);
            this.groupOptions.Controls.Add(this.label9);
            this.groupOptions.Controls.Add(this.numericStart);
            this.groupOptions.Controls.Add(this.label10);
            this.groupOptions.Controls.Add(this.numericEnd);
            this.groupOptions.Controls.Add(this.checkRightToLeft);
            this.groupOptions.Controls.Add(this.checkWeekNumbers);
            this.groupOptions.Controls.Add(this.checkHolidays);
            this.groupOptions.Controls.Add(this.checkFormatting);
            this.groupOptions.Controls.Add(this.checkLunch);
            this.groupOptions.Controls.Add(this.checkItems);
            this.groupOptions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupOptions.Location = new System.Drawing.Point(950, 6);
            this.groupOptions.Name = "groupOptions";
            this.groupOptions.Size = new System.Drawing.Size(230, 444);
            this.groupOptions.TabIndex = 6;
            this.groupOptions.TabStop = false;
            this.groupOptions.Text = "Options";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "&View:";
            // 
            // comboView
            // 
            this.comboView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboView.FormattingEnabled = true;
            this.comboView.Location = new System.Drawing.Point(112, 22);
            this.comboView.Name = "comboView";
            this.comboView.Size = new System.Drawing.Size(108, 21);
            this.comboView.TabIndex = 1;
            this.comboView.SelectedIndexChanged += new System.EventHandler(this.comboView_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "&Side by side:";
            // 
            // comboGrouping
            // 
            this.comboGrouping.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboGrouping.FormattingEnabled = true;
            this.comboGrouping.Location = new System.Drawing.Point(112, 49);
            this.comboGrouping.Name = "comboGrouping";
            this.comboGrouping.Size = new System.Drawing.Size(108, 21);
            this.comboGrouping.TabIndex = 3;
            this.comboGrouping.SelectedIndexChanged += new System.EventHandler(this.comboGrouping_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 79);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "&Culture:";
            // 
            // comboCulture
            // 
            this.comboCulture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCulture.DropDownWidth = 230;
            this.comboCulture.FormattingEnabled = true;
            this.comboCulture.Location = new System.Drawing.Point(112, 76);
            this.comboCulture.Name = "comboCulture";
            this.comboCulture.Size = new System.Drawing.Size(108, 21);
            this.comboCulture.TabIndex = 5;
            this.comboCulture.SelectedIndexChanged += new System.EventHandler(this.comboCulture_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(10, 106);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(80, 13);
            this.label11.TabIndex = 6;
            this.label11.Text = "Lan&guage:";
            // 
            // comboLanguage
            // 
            this.comboLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboLanguage.FormattingEnabled = true;
            this.comboLanguage.Location = new System.Drawing.Point(112, 103);
            this.comboLanguage.Name = "comboLanguage";
            this.comboLanguage.Size = new System.Drawing.Size(108, 21);
            this.comboLanguage.TabIndex = 7;
            this.comboLanguage.SelectedIndexChanged += new System.EventHandler(this.comboLanguage_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 133);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "&Dark mode:";
            // 
            // comboDarkMode
            // 
            this.comboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDarkMode.FormattingEnabled = true;
            this.comboDarkMode.Location = new System.Drawing.Point(112, 130);
            this.comboDarkMode.Name = "comboDarkMode";
            this.comboDarkMode.Size = new System.Drawing.Size(108, 21);
            this.comboDarkMode.TabIndex = 9;
            this.comboDarkMode.SelectedIndexChanged += new System.EventHandler(this.comboDarkMode_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 160);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "&High contrast:";
            // 
            // comboHighContrast
            // 
            this.comboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboHighContrast.FormattingEnabled = true;
            this.comboHighContrast.Location = new System.Drawing.Point(112, 157);
            this.comboHighContrast.Name = "comboHighContrast";
            this.comboHighContrast.Size = new System.Drawing.Size(108, 21);
            this.comboHighContrast.TabIndex = 11;
            this.comboHighContrast.SelectedIndexChanged += new System.EventHandler(this.comboHighContrast_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(10, 187);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(80, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "T&ime interval:";
            // 
            // comboInterval
            // 
            this.comboInterval.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboInterval.FormattingEnabled = true;
            this.comboInterval.Location = new System.Drawing.Point(112, 184);
            this.comboInterval.Name = "comboInterval";
            this.comboInterval.Size = new System.Drawing.Size(108, 21);
            this.comboInterval.TabIndex = 13;
            this.comboInterval.SelectedIndexChanged += new System.EventHandler(this.comboInterval_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(10, 214);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(80, 13);
            this.label7.TabIndex = 14;
            this.label7.Text = "&Timeline:";
            // 
            // comboScale
            // 
            this.comboScale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboScale.FormattingEnabled = true;
            this.comboScale.Location = new System.Drawing.Point(112, 211);
            this.comboScale.Name = "comboScale";
            this.comboScale.Size = new System.Drawing.Size(108, 21);
            this.comboScale.TabIndex = 15;
            this.comboScale.SelectedIndexChanged += new System.EventHandler(this.comboScale_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(10, 241);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(80, 13);
            this.label8.TabIndex = 16;
            this.label8.Text = "Sec&ond time zone:";
            // 
            // comboZone
            // 
            this.comboZone.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboZone.DropDownWidth = 230;
            this.comboZone.FormattingEnabled = true;
            this.comboZone.Location = new System.Drawing.Point(112, 238);
            this.comboZone.Name = "comboZone";
            this.comboZone.Size = new System.Drawing.Size(108, 21);
            this.comboZone.TabIndex = 17;
            this.comboZone.SelectedIndexChanged += new System.EventHandler(this.comboZone_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(10, 268);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(80, 13);
            this.label9.TabIndex = 18;
            this.label9.Text = "&Working hours:";
            // 
            // numericStart
            // 
            this.numericStart.Location = new System.Drawing.Point(112, 265);
            this.numericStart.Maximum = new decimal(new int[] {
            24,
            0,
            0,
            0});
            this.numericStart.Name = "numericStart";
            this.numericStart.Size = new System.Drawing.Size(45, 20);
            this.numericStart.TabIndex = 19;
            this.numericStart.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            this.numericStart.ValueChanged += new System.EventHandler(this.workingHours_ValueChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(160, 268);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(10, 13);
            this.label10.TabIndex = 20;
            this.label10.Text = "-";
            // 
            // numericEnd
            // 
            this.numericEnd.Location = new System.Drawing.Point(175, 265);
            this.numericEnd.Maximum = new decimal(new int[] {
            24,
            0,
            0,
            0});
            this.numericEnd.Name = "numericEnd";
            this.numericEnd.Size = new System.Drawing.Size(45, 20);
            this.numericEnd.TabIndex = 21;
            this.numericEnd.Value = new decimal(new int[] {
            17,
            0,
            0,
            0});
            this.numericEnd.ValueChanged += new System.EventHandler(this.workingHours_ValueChanged);
            // 
            // checkRightToLeft
            // 
            this.checkRightToLeft.AutoSize = true;
            this.checkRightToLeft.Location = new System.Drawing.Point(13, 298);
            this.checkRightToLeft.Name = "checkRightToLeft";
            this.checkRightToLeft.Size = new System.Drawing.Size(80, 17);
            this.checkRightToLeft.TabIndex = 22;
            this.checkRightToLeft.Text = "&Right to left";
            this.checkRightToLeft.UseVisualStyleBackColor = true;
            this.checkRightToLeft.CheckedChanged += new System.EventHandler(this.checkRightToLeft_CheckedChanged);
            // 
            // checkWeekNumbers
            // 
            this.checkWeekNumbers.AutoSize = true;
            this.checkWeekNumbers.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkWeekNumbers.Checked = true;
            this.checkWeekNumbers.Location = new System.Drawing.Point(13, 321);
            this.checkWeekNumbers.Name = "checkWeekNumbers";
            this.checkWeekNumbers.Size = new System.Drawing.Size(94, 17);
            this.checkWeekNumbers.TabIndex = 23;
            this.checkWeekNumbers.Text = "Week &numbers";
            this.checkWeekNumbers.UseVisualStyleBackColor = true;
            this.checkWeekNumbers.CheckedChanged += new System.EventHandler(this.checkWeekNumbers_CheckedChanged);
            // 
            // checkHolidays
            // 
            this.checkHolidays.AutoSize = true;
            this.checkHolidays.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkHolidays.Checked = true;
            this.checkHolidays.Location = new System.Drawing.Point(13, 344);
            this.checkHolidays.Name = "checkHolidays";
            this.checkHolidays.Size = new System.Drawing.Size(66, 17);
            this.checkHolidays.TabIndex = 24;
            this.checkHolidays.Text = "Holida&ys";
            this.checkHolidays.UseVisualStyleBackColor = true;
            this.checkHolidays.CheckedChanged += new System.EventHandler(this.checkHolidays_CheckedChanged);
            // 
            // checkFormatting
            // 
            this.checkFormatting.AutoSize = true;
            this.checkFormatting.Location = new System.Drawing.Point(13, 367);
            this.checkFormatting.Name = "checkFormatting";
            this.checkFormatting.Size = new System.Drawing.Size(106, 17);
            this.checkFormatting.TabIndex = 25;
            this.checkFormatting.Text = "&Formatting event";
            this.checkFormatting.UseVisualStyleBackColor = true;
            this.checkFormatting.CheckedChanged += new System.EventHandler(this.checkFormatting_CheckedChanged);
            // 
            // checkLunch
            // 
            this.checkLunch.AutoSize = true;
            this.checkLunch.Location = new System.Drawing.Point(13, 390);
            this.checkLunch.Name = "checkLunch";
            this.checkLunch.Size = new System.Drawing.Size(126, 17);
            this.checkLunch.TabIndex = 26;
            this.checkLunch.Text = "Shade the l&unch hour";
            this.checkLunch.UseVisualStyleBackColor = true;
            this.checkLunch.CheckedChanged += new System.EventHandler(this.checkLunch_CheckedChanged);
            // 
            // checkItems
            // 
            this.checkItems.AutoSize = true;
            this.checkItems.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkItems.Checked = true;
            this.checkItems.Location = new System.Drawing.Point(13, 413);
            this.checkItems.Name = "checkItems";
            this.checkItems.Size = new System.Drawing.Size(105, 17);
            this.checkItems.TabIndex = 27;
            this.checkItems.Text = "Notes and tas&ks";
            this.checkItems.UseVisualStyleBackColor = true;
            this.checkItems.CheckedChanged += new System.EventHandler(this.checkItems_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1190, 660);
            this.Controls.Add(this.sftScheduleNavigator1);
            this.Controls.Add(this.groupResources);
            this.Controls.Add(this.groupUser);
            this.Controls.Add(this.sftScheduleTaskList1);
            this.Controls.Add(this.sftSchedule1);
            this.Controls.Add(this.labelSelection);
            this.Controls.Add(this.groupOptions);
            this.DpiChanged += new System.Windows.Forms.DpiChangedEventHandler(this.Form1_DpiChanged);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "SftSchedule/NET 3.0 - Demo Sample";
            ((System.ComponentModel.ISupportInitialize)(this.sftScheduleNavigator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftSchedule1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericEnd)).EndInit();
            this.groupResources.ResumeLayout(false);
            this.groupUser.ResumeLayout(false);
            this.groupUser.PerformLayout();
            this.groupOptions.ResumeLayout(false);
            this.groupOptions.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Softelvdm.SftScheduleNET.SftScheduleNavigator sftScheduleNavigator1;
        private System.Windows.Forms.GroupBox groupResources;
        private System.Windows.Forms.CheckedListBox checkedListResources;
        private System.Windows.Forms.GroupBox groupUser;
        private System.Windows.Forms.CheckBox checkAdd;
        private System.Windows.Forms.CheckBox checkEdit;
        private System.Windows.Forms.CheckBox checkMove;
        private System.Windows.Forms.CheckBox checkResize;
        private System.Windows.Forms.CheckBox checkDelete;
        private System.Windows.Forms.CheckBox checkOverlap;
        private Softelvdm.SftScheduleNET.SftScheduleTaskList sftScheduleTaskList1;
        private Softelvdm.SftScheduleNET.SftSchedule sftSchedule1;
        private System.Windows.Forms.Label labelSelection;
        private System.Windows.Forms.GroupBox groupOptions;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboView;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboGrouping;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboCulture;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox comboLanguage;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboDarkMode;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comboHighContrast;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comboInterval;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox comboScale;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox comboZone;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown numericStart;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown numericEnd;
        private System.Windows.Forms.CheckBox checkRightToLeft;
        private System.Windows.Forms.CheckBox checkWeekNumbers;
        private System.Windows.Forms.CheckBox checkHolidays;
        private System.Windows.Forms.CheckBox checkFormatting;
        private System.Windows.Forms.CheckBox checkLunch;
        private System.Windows.Forms.CheckBox checkItems;
    }
}
