namespace EventViewer {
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
            this.checkWorkingHours = new System.Windows.Forms.CheckBox();
            this.buttonClear = new System.Windows.Forms.Button();
            this.sftScheduleTaskList1 = new Softelvdm.SftScheduleNET.SftScheduleTaskList();
            this.sftSchedule1 = new Softelvdm.SftScheduleNET.SftSchedule();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnEvent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnValues = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            ((System.ComponentModel.ISupportInitialize)(this.sftScheduleNavigator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftSchedule1)).BeginInit();
            this.SuspendLayout();
            // 
            // sftScheduleNavigator1
            // 
            this.sftScheduleNavigator1.Contents = ((Softelvdm.SftScheduleNET.ContentsClass)(resources.GetObject("sftScheduleNavigator1.Contents")));
            this.sftScheduleNavigator1.Location = new System.Drawing.Point(12, 12);
            this.sftScheduleNavigator1.Name = "sftScheduleNavigator1";
            this.sftScheduleNavigator1.Schedule = this.sftSchedule1;
            this.sftScheduleNavigator1.TabIndex = 0;
            this.sftScheduleNavigator1.SelectedDateChanged += new System.EventHandler(this.sftScheduleNavigator1_SelectedDateChanged);
            this.sftScheduleNavigator1.DayFormatting += new Softelvdm.SftScheduleNET.DayFormattingEventHandler(this.sftScheduleNavigator1_DayFormatting);
            this.sftScheduleNavigator1.Enter += new System.EventHandler(this.sftScheduleNavigator1_Enter);
            this.sftScheduleNavigator1.Leave += new System.EventHandler(this.sftScheduleNavigator1_Leave);
            this.sftScheduleNavigator1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.sftScheduleNavigator1_KeyDown);
            this.sftScheduleNavigator1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sftScheduleNavigator1_MouseDown);
            // 
            // checkWorkingHours
            // 
            this.checkWorkingHours.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkWorkingHours.Checked = true;
            this.checkWorkingHours.Location = new System.Drawing.Point(15, 248);
            this.checkWorkingHours.Name = "checkWorkingHours";
            this.checkWorkingHours.Size = new System.Drawing.Size(270, 34);
            this.checkWorkingHours.TabIndex = 1;
            this.checkWorkingHours.Text = "&Refuse appointments outside of the working hours";
            this.checkWorkingHours.UseVisualStyleBackColor = true;
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(12, 290);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(100, 25);
            this.buttonClear.TabIndex = 2;
            this.buttonClear.Text = "&Clear Events";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // sftScheduleTaskList1
            // 
            this.sftScheduleTaskList1.Contents = ((Softelvdm.SftScheduleNET.ContentsClass)(resources.GetObject("sftScheduleTaskList1.Contents")));
            this.sftScheduleTaskList1.Location = new System.Drawing.Point(12, 322);
            this.sftScheduleTaskList1.Name = "sftScheduleTaskList1";
            this.sftScheduleTaskList1.Schedule = this.sftSchedule1;
            this.sftScheduleTaskList1.Size = new System.Drawing.Size(286, 110);
            this.sftScheduleTaskList1.TabIndex = 3;
            this.sftScheduleTaskList1.SelectedTaskChanged += new System.EventHandler(this.sftScheduleTaskList1_SelectedTaskChanged);
            this.sftScheduleTaskList1.ContextMenuOpening += new Softelvdm.SftScheduleNET.TaskListMenuEventHandler(this.sftScheduleTaskList1_ContextMenuOpening);
            this.sftScheduleTaskList1.Enter += new System.EventHandler(this.sftScheduleTaskList1_Enter);
            this.sftScheduleTaskList1.Leave += new System.EventHandler(this.sftScheduleTaskList1_Leave);
            this.sftScheduleTaskList1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.sftScheduleTaskList1_KeyDown);
            // 
            // sftSchedule1
            // 
            this.sftSchedule1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.sftSchedule1.Contents = ((Softelvdm.SftScheduleNET.ContentsClass)(resources.GetObject("sftSchedule1.Contents")));
            this.sftSchedule1.Location = new System.Drawing.Point(310, 12);
            this.sftSchedule1.Name = "sftSchedule1";
            this.sftSchedule1.ShowNotes = true;
            this.sftSchedule1.ShowTasks = true;
            this.sftSchedule1.Size = new System.Drawing.Size(678, 420);
            this.sftSchedule1.TabIndex = 4;
            this.sftSchedule1.AppointmentAdding += new Softelvdm.SftScheduleNET.AppointmentCancelEventHandler(this.sftSchedule1_AppointmentAdding);
            this.sftSchedule1.AppointmentAdded += new Softelvdm.SftScheduleNET.AppointmentEventHandler(this.sftSchedule1_AppointmentAdded);
            this.sftSchedule1.AppointmentChanging += new Softelvdm.SftScheduleNET.AppointmentChangingEventHandler(this.sftSchedule1_AppointmentChanging);
            this.sftSchedule1.AppointmentChanged += new Softelvdm.SftScheduleNET.AppointmentEventHandler(this.sftSchedule1_AppointmentChanged);
            this.sftSchedule1.AppointmentDeleting += new Softelvdm.SftScheduleNET.AppointmentCancelEventHandler(this.sftSchedule1_AppointmentDeleting);
            this.sftSchedule1.AppointmentDeleted += new Softelvdm.SftScheduleNET.AppointmentEventHandler(this.sftSchedule1_AppointmentDeleted);
            this.sftSchedule1.AppointmentEditing += new Softelvdm.SftScheduleNET.AppointmentEditingEventHandler(this.sftSchedule1_AppointmentEditing);
            this.sftSchedule1.AppointmentClick += new Softelvdm.SftScheduleNET.AppointmentMouseEventHandler(this.sftSchedule1_AppointmentClick);
            this.sftSchedule1.AppointmentDoubleClick += new Softelvdm.SftScheduleNET.AppointmentMouseEventHandler(this.sftSchedule1_AppointmentDoubleClick);
            this.sftSchedule1.AppointmentFormatting += new Softelvdm.SftScheduleNET.AppointmentFormattingEventHandler(this.sftSchedule1_AppointmentFormatting);
            this.sftSchedule1.CellFormatting += new Softelvdm.SftScheduleNET.CellFormattingEventHandler(this.sftSchedule1_CellFormatting);
            this.sftSchedule1.ContextMenuOpening += new Softelvdm.SftScheduleNET.ScheduleMenuEventHandler(this.sftSchedule1_ContextMenuOpening);
            this.sftSchedule1.LoadAppointments += new Softelvdm.SftScheduleNET.LoadAppointmentsEventHandler(this.sftSchedule1_LoadAppointments);
            this.sftSchedule1.ReminderDue += new Softelvdm.SftScheduleNET.ReminderEventHandler(this.sftSchedule1_ReminderDue);
            this.sftSchedule1.NoteChanging += new Softelvdm.SftScheduleNET.NoteChangingEventHandler(this.sftSchedule1_NoteChanging);
            this.sftSchedule1.NoteChanged += new Softelvdm.SftScheduleNET.NoteEventHandler(this.sftSchedule1_NoteChanged);
            this.sftSchedule1.NoteEditing += new Softelvdm.SftScheduleNET.NoteEditingEventHandler(this.sftSchedule1_NoteEditing);
            this.sftSchedule1.TaskChanging += new Softelvdm.SftScheduleNET.TaskChangingEventHandler(this.sftSchedule1_TaskChanging);
            this.sftSchedule1.TaskChanged += new Softelvdm.SftScheduleNET.TaskEventHandler(this.sftSchedule1_TaskChanged);
            this.sftSchedule1.TaskEditing += new Softelvdm.SftScheduleNET.TaskEditingEventHandler(this.sftSchedule1_TaskEditing);
            this.sftSchedule1.SelectionChanged += new System.EventHandler(this.sftSchedule1_SelectionChanged);
            this.sftSchedule1.ViewChanged += new System.EventHandler(this.sftSchedule1_ViewChanged);
            this.sftSchedule1.VisibleRangeChanged += new System.EventHandler(this.sftSchedule1_VisibleRangeChanged);
            this.sftSchedule1.Enter += new System.EventHandler(this.sftSchedule1_Enter);
            this.sftSchedule1.Leave += new System.EventHandler(this.sftSchedule1_Leave);
            this.sftSchedule1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.sftSchedule1_KeyDown);
            // 
            // listView1
            // 
            this.listView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnEvent,
            this.columnValues});
            this.listView1.FullRowSelect = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(12, 442);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(976, 266);
            this.listView1.TabIndex = 5;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnEvent
            // 
            this.columnEvent.Text = "Event";
            this.columnEvent.Width = 300;
            // 
            // columnValues
            // 
            this.columnValues.Text = "Event Data";
            this.columnValues.Width = 650;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 720);
            this.Controls.Add(this.sftScheduleNavigator1);
            this.Controls.Add(this.checkWorkingHours);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.sftScheduleTaskList1);
            this.Controls.Add(this.sftSchedule1);
            this.Controls.Add(this.listView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "SftSchedule/NET 3.0 - Event Viewer";
            ((System.ComponentModel.ISupportInitialize)(this.sftScheduleNavigator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftSchedule1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Softelvdm.SftScheduleNET.SftScheduleNavigator sftScheduleNavigator1;
        private System.Windows.Forms.CheckBox checkWorkingHours;
        private System.Windows.Forms.Button buttonClear;
        private Softelvdm.SftScheduleNET.SftScheduleTaskList sftScheduleTaskList1;
        private Softelvdm.SftScheduleNET.SftSchedule sftSchedule1;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnEvent;
        private System.Windows.Forms.ColumnHeader columnValues;
    }
}
