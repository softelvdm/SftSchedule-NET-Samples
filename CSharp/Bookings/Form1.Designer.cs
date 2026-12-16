namespace Bookings {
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabSchedule = new System.Windows.Forms.TabPage();
            this.sftSchedule1 = new Softelvdm.SftScheduleNET.SftSchedule();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.sftScheduleNavigator1 = new Softelvdm.SftScheduleNET.SftScheduleNavigator();
            this.tabRows = new System.Windows.Forms.TabPage();
            this.gridBookings = new System.Windows.Forms.DataGridView();
            this.labelBookings = new System.Windows.Forms.Label();
            this.panelRooms = new System.Windows.Forms.Panel();
            this.gridRooms = new System.Windows.Forms.DataGridView();
            this.labelRooms = new System.Windows.Forms.Label();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.buttonNew = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.buttonUndo = new System.Windows.Forms.ToolStripButton();
            this.buttonRedo = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.buttonImport = new System.Windows.Forms.ToolStripButton();
            this.buttonExport = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.buttonPreview = new System.Windows.Forms.ToolStripButton();
            this.buttonPrint = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.buttonSave = new System.Windows.Forms.ToolStripButton();
            this.buttonStartOver = new System.Windows.Forms.ToolStripButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.labelStatus = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.sftSchedule1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftScheduleNavigator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridBookings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridRooms)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabSchedule.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.tabRows.SuspendLayout();
            this.panelRooms.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabSchedule);
            this.tabControl1.Controls.Add(this.tabRows);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 25);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1100, 653);
            this.tabControl1.TabIndex = 0;
            // 
            // tabSchedule
            // 
            this.tabSchedule.Controls.Add(this.sftSchedule1);
            this.tabSchedule.Controls.Add(this.panelLeft);
            this.tabSchedule.Location = new System.Drawing.Point(4, 22);
            this.tabSchedule.Name = "tabSchedule";
            this.tabSchedule.Padding = new System.Windows.Forms.Padding(3);
            this.tabSchedule.Size = new System.Drawing.Size(1092, 627);
            this.tabSchedule.TabIndex = 0;
            this.tabSchedule.Text = "Schedule";
            this.tabSchedule.UseVisualStyleBackColor = true;
            // 
            // sftSchedule1
            // 
            this.sftSchedule1.AllowOverlapping = false;
            this.sftSchedule1.Contents = ((Softelvdm.SftScheduleNET.ContentsClass)(resources.GetObject("sftSchedule1.Contents")));
            this.sftSchedule1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sftSchedule1.Grouping = Softelvdm.SftScheduleNET.ResourceGroupingEnum.Resource;
            this.sftSchedule1.Location = new System.Drawing.Point(303, 3);
            this.sftSchedule1.Mappings.AllDay = "WholeDay";
            this.sftSchedule1.Mappings.Category = "Kind";
            this.sftSchedule1.Mappings.Description = "Notes";
            this.sftSchedule1.Mappings.End = "EndTime";
            this.sftSchedule1.Mappings.ExceptionDates = "Deleted";
            this.sftSchedule1.Mappings.RecurrenceRule = "Rule";
            this.sftSchedule1.Mappings.ResourceIds = "RoomId";
            this.sftSchedule1.Mappings.Start = "StartTime";
            this.sftSchedule1.Mappings.Subject = "Title";
            this.sftSchedule1.Name = "sftSchedule1";
            this.sftSchedule1.Size = new System.Drawing.Size(786, 621);
            this.sftSchedule1.TabIndex = 0;
            this.sftSchedule1.View = Softelvdm.SftScheduleNET.ScheduleViewEnum.Day;
            this.sftSchedule1.DataError += new Softelvdm.SftScheduleNET.DataErrorEventHandler(this.sftSchedule1_DataError);
            this.sftSchedule1.SelectionChanged += new System.EventHandler(this.sftSchedule1_SelectionChanged);
            // 
            // panelLeft
            // 
            this.panelLeft.Controls.Add(this.sftScheduleNavigator1);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(3, 3);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(300, 621);
            this.panelLeft.TabIndex = 1;
            // 
            // sftScheduleNavigator1
            // 
            this.sftScheduleNavigator1.Contents = ((Softelvdm.SftScheduleNET.ContentsClass)(resources.GetObject("sftScheduleNavigator1.Contents")));
            this.sftScheduleNavigator1.Location = new System.Drawing.Point(5, 5);
            this.sftScheduleNavigator1.Name = "sftScheduleNavigator1";
            this.sftScheduleNavigator1.Schedule = this.sftSchedule1;
            this.sftScheduleNavigator1.TabIndex = 0;
            // 
            // tabRows
            // 
            this.tabRows.Controls.Add(this.gridBookings);
            this.tabRows.Controls.Add(this.labelBookings);
            this.tabRows.Controls.Add(this.panelRooms);
            this.tabRows.Location = new System.Drawing.Point(4, 22);
            this.tabRows.Name = "tabRows";
            this.tabRows.Padding = new System.Windows.Forms.Padding(3);
            this.tabRows.Size = new System.Drawing.Size(1092, 627);
            this.tabRows.TabIndex = 1;
            this.tabRows.Text = "Rows";
            this.tabRows.UseVisualStyleBackColor = true;
            // 
            // gridBookings
            // 
            this.gridBookings.AllowUserToAddRows = false;
            this.gridBookings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.gridBookings.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridBookings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridBookings.Location = new System.Drawing.Point(3, 27);
            this.gridBookings.Name = "gridBookings";
            this.gridBookings.Size = new System.Drawing.Size(1086, 451);
            this.gridBookings.TabIndex = 0;
            this.gridBookings.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.grid_DataError);
            // 
            // labelBookings
            // 
            this.labelBookings.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelBookings.Location = new System.Drawing.Point(3, 3);
            this.labelBookings.Name = "labelBookings";
            this.labelBookings.Padding = new System.Windows.Forms.Padding(0, 6, 0, 4);
            this.labelBookings.Size = new System.Drawing.Size(1086, 24);
            this.labelBookings.TabIndex = 1;
            this.labelBookings.Text = "Bookings: a repeating booking is one row, each changed occurrence another one with the SeriesId of the first. The schedule shows what you change here.";
            this.labelBookings.UseMnemonic = false;
            // 
            // panelRooms
            // 
            this.panelRooms.Controls.Add(this.gridRooms);
            this.panelRooms.Controls.Add(this.labelRooms);
            this.panelRooms.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelRooms.Location = new System.Drawing.Point(3, 478);
            this.panelRooms.Name = "panelRooms";
            this.panelRooms.Size = new System.Drawing.Size(1086, 146);
            this.panelRooms.TabIndex = 2;
            // 
            // gridRooms
            // 
            this.gridRooms.AllowUserToAddRows = false;
            this.gridRooms.AllowUserToDeleteRows = false;
            this.gridRooms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.gridRooms.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRooms.Location = new System.Drawing.Point(0, 24);
            this.gridRooms.Name = "gridRooms";
            this.gridRooms.Size = new System.Drawing.Size(1086, 122);
            this.gridRooms.TabIndex = 0;
            this.gridRooms.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.grid_DataError);
            // 
            // labelRooms
            // 
            this.labelRooms.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelRooms.Location = new System.Drawing.Point(3, 3);
            this.labelRooms.Name = "labelRooms";
            this.labelRooms.Padding = new System.Windows.Forms.Padding(0, 6, 0, 4);
            this.labelRooms.Size = new System.Drawing.Size(1086, 24);
            this.labelRooms.TabIndex = 1;
            this.labelRooms.Text = "Rooms: the resources of the schedule.";
            this.labelRooms.UseMnemonic = false;
            // 
            // toolStrip1
            // 
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.buttonNew,
            this.toolStripSeparator1,
            this.buttonUndo,
            this.buttonRedo,
            this.toolStripSeparator2,
            this.buttonImport,
            this.buttonExport,
            this.toolStripSeparator3,
            this.buttonPreview,
            this.buttonPrint,
            this.toolStripSeparator4,
            this.buttonSave,
            this.buttonStartOver});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1100, 25);
            this.toolStrip1.TabIndex = 1;
            // 
            // buttonNew
            // 
            this.buttonNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonNew.Name = "buttonNew";
            this.buttonNew.Size = new System.Drawing.Size(60, 22);
            this.buttonNew.Text = "&New...";
            this.buttonNew.ToolTipText = "Book a room at the selected time";
            this.buttonNew.Click += new System.EventHandler(this.buttonNew_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // buttonUndo
            // 
            this.buttonUndo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonUndo.Name = "buttonUndo";
            this.buttonUndo.Size = new System.Drawing.Size(60, 22);
            this.buttonUndo.Text = "&Undo";
            this.buttonUndo.ToolTipText = "Take back the last change";
            this.buttonUndo.Click += new System.EventHandler(this.buttonUndo_Click);
            // 
            // buttonRedo
            // 
            this.buttonRedo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonRedo.Name = "buttonRedo";
            this.buttonRedo.Size = new System.Drawing.Size(60, 22);
            this.buttonRedo.Text = "&Redo";
            this.buttonRedo.ToolTipText = "Do it again";
            this.buttonRedo.Click += new System.EventHandler(this.buttonRedo_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // buttonImport
            // 
            this.buttonImport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonImport.Name = "buttonImport";
            this.buttonImport.Size = new System.Drawing.Size(60, 22);
            this.buttonImport.Text = "&Import...";
            this.buttonImport.ToolTipText = "Add the appointments of an iCalendar file";
            this.buttonImport.Click += new System.EventHandler(this.buttonImport_Click);
            // 
            // buttonExport
            // 
            this.buttonExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonExport.Name = "buttonExport";
            this.buttonExport.Size = new System.Drawing.Size(60, 22);
            this.buttonExport.Text = "&Export...";
            this.buttonExport.ToolTipText = "Write all bookings to an iCalendar file";
            this.buttonExport.Click += new System.EventHandler(this.buttonExport_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // buttonPreview
            // 
            this.buttonPreview.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonPreview.Name = "buttonPreview";
            this.buttonPreview.Size = new System.Drawing.Size(60, 22);
            this.buttonPreview.Text = "Print Pre&view...";
            this.buttonPreview.ToolTipText = "Show the printed pages";
            this.buttonPreview.Click += new System.EventHandler(this.buttonPreview_Click);
            // 
            // buttonPrint
            // 
            this.buttonPrint.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonPrint.Name = "buttonPrint";
            this.buttonPrint.Size = new System.Drawing.Size(60, 22);
            this.buttonPrint.Text = "&Print...";
            this.buttonPrint.ToolTipText = "Print the bookings shown";
            this.buttonPrint.Click += new System.EventHandler(this.buttonPrint_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
            // 
            // buttonSave
            // 
            this.buttonSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(60, 22);
            this.buttonSave.Text = "&Save";
            this.buttonSave.ToolTipText = "Save the bookings now; closing the window saves them too";
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonStartOver
            // 
            this.buttonStartOver.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonStartOver.Name = "buttonStartOver";
            this.buttonStartOver.Size = new System.Drawing.Size(60, 22);
            this.buttonStartOver.Text = "Start &Over";
            this.buttonStartOver.ToolTipText = "Replace all bookings with the examples";
            this.buttonStartOver.Click += new System.EventHandler(this.buttonStartOver_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.labelStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 678);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1100, 22);
            this.statusStrip1.TabIndex = 2;
            // 
            // labelStatus
            // 
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(39, 17);
            this.labelStatus.Text = "Ready";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip1);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Name = "Form1";
            this.Text = "SftSchedule/NET 3.0 - Bookings";
            ((System.ComponentModel.ISupportInitialize)(this.sftSchedule1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftScheduleNavigator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridBookings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridRooms)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabSchedule.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            this.tabRows.ResumeLayout(false);
            this.panelRooms.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabSchedule;
        private Softelvdm.SftScheduleNET.SftSchedule sftSchedule1;
        private System.Windows.Forms.Panel panelLeft;
        private Softelvdm.SftScheduleNET.SftScheduleNavigator sftScheduleNavigator1;
        private System.Windows.Forms.TabPage tabRows;
        private System.Windows.Forms.DataGridView gridBookings;
        private System.Windows.Forms.Label labelBookings;
        private System.Windows.Forms.Panel panelRooms;
        private System.Windows.Forms.DataGridView gridRooms;
        private System.Windows.Forms.Label labelRooms;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton buttonNew;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton buttonUndo;
        private System.Windows.Forms.ToolStripButton buttonRedo;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton buttonImport;
        private System.Windows.Forms.ToolStripButton buttonExport;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton buttonPreview;
        private System.Windows.Forms.ToolStripButton buttonPrint;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton buttonSave;
        private System.Windows.Forms.ToolStripButton buttonStartOver;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel labelStatus;
    }
}
