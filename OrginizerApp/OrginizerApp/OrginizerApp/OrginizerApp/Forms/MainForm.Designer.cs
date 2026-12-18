namespace OrginizerApp.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPageCalendar = new System.Windows.Forms.TabPage();
            this.buttonExit = new System.Windows.Forms.Button();
            this.buttonSaveBD = new System.Windows.Forms.Button();
            this.buttonEditContacts = new System.Windows.Forms.Button();
            this.buttonEditEvent = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.listBoxContacts = new System.Windows.Forms.ListBox();
            this.monthCalendar = new System.Windows.Forms.MonthCalendar();
            this.tabPageEvent = new System.Windows.Forms.TabPage();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonDeleteEvent = new System.Windows.Forms.Button();
            this.buttonEditEvent2 = new System.Windows.Forms.Button();
            this.buttonAddEvent = new System.Windows.Forms.Button();
            this.listBoxAllEvents = new System.Windows.Forms.ListBox();
            this.tabPageContact = new System.Windows.Forms.TabPage();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.buttonDeleteContact = new System.Windows.Forms.Button();
            this.buttonEditContact = new System.Windows.Forms.Button();
            this.buttonAddContact = new System.Windows.Forms.Button();
            this.listBoxContact = new System.Windows.Forms.ListBox();
            this.tabControl.SuspendLayout();
            this.tabPageCalendar.SuspendLayout();
            this.tabPageEvent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tabPageContact.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPageCalendar);
            this.tabControl.Controls.Add(this.tabPageEvent);
            this.tabControl.Controls.Add(this.tabPageContact);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(981, 853);
            this.tabControl.TabIndex = 0;
            // 
            // tabPageCalendar
            // 
            this.tabPageCalendar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(216)))), ((int)(((byte)(180)))));
            this.tabPageCalendar.Controls.Add(this.buttonExit);
            this.tabPageCalendar.Controls.Add(this.buttonSaveBD);
            this.tabPageCalendar.Controls.Add(this.buttonEditContacts);
            this.tabPageCalendar.Controls.Add(this.buttonEditEvent);
            this.tabPageCalendar.Controls.Add(this.label1);
            this.tabPageCalendar.Controls.Add(this.listBoxContacts);
            this.tabPageCalendar.Controls.Add(this.monthCalendar);
            this.tabPageCalendar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tabPageCalendar.Location = new System.Drawing.Point(4, 25);
            this.tabPageCalendar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPageCalendar.Name = "tabPageCalendar";
            this.tabPageCalendar.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPageCalendar.Size = new System.Drawing.Size(973, 824);
            this.tabPageCalendar.TabIndex = 0;
            this.tabPageCalendar.Text = "Ближайшие события";
            // 
            // buttonExit
            // 
            this.buttonExit.Location = new System.Drawing.Point(323, 698);
            this.buttonExit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(321, 57);
            this.buttonExit.TabIndex = 6;
            this.buttonExit.Text = "Выйти";
            this.buttonExit.UseVisualStyleBackColor = true;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // buttonSaveBD
            // 
            this.buttonSaveBD.Location = new System.Drawing.Point(647, 610);
            this.buttonSaveBD.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonSaveBD.Name = "buttonSaveBD";
            this.buttonSaveBD.Size = new System.Drawing.Size(212, 60);
            this.buttonSaveBD.TabIndex = 5;
            this.buttonSaveBD.Text = "Сохранить БД";
            this.buttonSaveBD.UseVisualStyleBackColor = true;
            this.buttonSaveBD.Click += new System.EventHandler(this.buttonSaveBD_Click);
            // 
            // buttonEditContacts
            // 
            this.buttonEditContacts.Location = new System.Drawing.Point(392, 610);
            this.buttonEditContacts.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonEditContacts.Name = "buttonEditContacts";
            this.buttonEditContacts.Size = new System.Drawing.Size(212, 60);
            this.buttonEditContacts.TabIndex = 4;
            this.buttonEditContacts.Text = "Перейти к контактам";
            this.buttonEditContacts.UseVisualStyleBackColor = true;
            this.buttonEditContacts.Click += new System.EventHandler(this.buttonEditContacts_Click);
            // 
            // buttonEditEvent
            // 
            this.buttonEditEvent.Location = new System.Drawing.Point(143, 610);
            this.buttonEditEvent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonEditEvent.Name = "buttonEditEvent";
            this.buttonEditEvent.Size = new System.Drawing.Size(212, 60);
            this.buttonEditEvent.TabIndex = 3;
            this.buttonEditEvent.Text = "Перейти к событиям";
            this.buttonEditEvent.UseVisualStyleBackColor = true;
            this.buttonEditEvent.Click += new System.EventHandler(this.buttonEditEvent_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(51, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(282, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Календарь ближайших событий:";
            // 
            // listBoxContacts
            // 
            this.listBoxContacts.FormattingEnabled = true;
            this.listBoxContacts.ItemHeight = 20;
            this.listBoxContacts.Location = new System.Drawing.Point(76, 449);
            this.listBoxContacts.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.listBoxContacts.Name = "listBoxContacts";
            this.listBoxContacts.Size = new System.Drawing.Size(843, 84);
            this.listBoxContacts.TabIndex = 1;
            // 
            // monthCalendar
            // 
            this.monthCalendar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.monthCalendar.CalendarDimensions = new System.Drawing.Size(4, 2);
            this.monthCalendar.Location = new System.Drawing.Point(55, 60);
            this.monthCalendar.MinDate = new System.DateTime(2025, 12, 11, 0, 0, 0, 0);
            this.monthCalendar.Name = "monthCalendar";
            this.monthCalendar.TabIndex = 0;
            this.monthCalendar.DateSelected += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendar_DateSelected);
            // 
            // tabPageEvent
            // 
            this.tabPageEvent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(216)))), ((int)(((byte)(180)))));
            this.tabPageEvent.Controls.Add(this.splitContainer1);
            this.tabPageEvent.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tabPageEvent.Location = new System.Drawing.Point(4, 25);
            this.tabPageEvent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPageEvent.Name = "tabPageEvent";
            this.tabPageEvent.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPageEvent.Size = new System.Drawing.Size(973, 824);
            this.tabPageEvent.TabIndex = 1;
            this.tabPageEvent.Text = "Управление событиями ";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.IsSplitterFixed = true;
            this.splitContainer1.Location = new System.Drawing.Point(3, 2);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.label3);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.buttonDeleteEvent);
            this.splitContainer1.Panel1.Controls.Add(this.buttonEditEvent2);
            this.splitContainer1.Panel1.Controls.Add(this.buttonAddEvent);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.listBoxAllEvents);
            this.splitContainer1.Size = new System.Drawing.Size(967, 820);
            this.splitContainer1.SplitterDistance = 320;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(59, 276);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(192, 20);
            this.label3.TabIndex = 8;
            this.label3.Text = "Список всех событий:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(77, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 20);
            this.label2.TabIndex = 7;
            this.label2.Text = "Действие:";
            // 
            // buttonDeleteEvent
            // 
            this.buttonDeleteEvent.Location = new System.Drawing.Point(611, 65);
            this.buttonDeleteEvent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonDeleteEvent.Name = "buttonDeleteEvent";
            this.buttonDeleteEvent.Size = new System.Drawing.Size(212, 60);
            this.buttonDeleteEvent.TabIndex = 6;
            this.buttonDeleteEvent.Text = "Удалить событие";
            this.buttonDeleteEvent.UseVisualStyleBackColor = true;
            this.buttonDeleteEvent.Click += new System.EventHandler(this.buttonDeleteEvent_Click);
            // 
            // buttonEditEvent2
            // 
            this.buttonEditEvent2.Location = new System.Drawing.Point(353, 65);
            this.buttonEditEvent2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonEditEvent2.Name = "buttonEditEvent2";
            this.buttonEditEvent2.Size = new System.Drawing.Size(212, 60);
            this.buttonEditEvent2.TabIndex = 5;
            this.buttonEditEvent2.Text = "Редактировать событие";
            this.buttonEditEvent2.UseVisualStyleBackColor = true;
            this.buttonEditEvent2.Click += new System.EventHandler(this.buttonEditEvent2_Click);
            // 
            // buttonAddEvent
            // 
            this.buttonAddEvent.Location = new System.Drawing.Point(83, 65);
            this.buttonAddEvent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonAddEvent.Name = "buttonAddEvent";
            this.buttonAddEvent.Size = new System.Drawing.Size(212, 60);
            this.buttonAddEvent.TabIndex = 4;
            this.buttonAddEvent.Text = "Добавить событие";
            this.buttonAddEvent.UseVisualStyleBackColor = true;
            this.buttonAddEvent.Click += new System.EventHandler(this.buttonAddEvent_Click);
            // 
            // listBoxAllEvents
            // 
            this.listBoxAllEvents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBoxAllEvents.FormattingEnabled = true;
            this.listBoxAllEvents.ItemHeight = 20;
            this.listBoxAllEvents.Location = new System.Drawing.Point(0, 0);
            this.listBoxAllEvents.Margin = new System.Windows.Forms.Padding(4);
            this.listBoxAllEvents.Name = "listBoxAllEvents";
            this.listBoxAllEvents.Size = new System.Drawing.Size(967, 495);
            this.listBoxAllEvents.TabIndex = 0;
            // 
            // tabPageContact
            // 
            this.tabPageContact.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(216)))), ((int)(((byte)(180)))));
            this.tabPageContact.Controls.Add(this.splitContainer2);
            this.tabPageContact.Location = new System.Drawing.Point(4, 25);
            this.tabPageContact.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPageContact.Name = "tabPageContact";
            this.tabPageContact.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPageContact.Size = new System.Drawing.Size(973, 824);
            this.tabPageContact.TabIndex = 2;
            this.tabPageContact.Text = "Управление контактами ";
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.splitContainer2.IsSplitterFixed = true;
            this.splitContainer2.Location = new System.Drawing.Point(3, 2);
            this.splitContainer2.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.label4);
            this.splitContainer2.Panel1.Controls.Add(this.label5);
            this.splitContainer2.Panel1.Controls.Add(this.buttonDeleteContact);
            this.splitContainer2.Panel1.Controls.Add(this.buttonEditContact);
            this.splitContainer2.Panel1.Controls.Add(this.buttonAddContact);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.listBoxContact);
            this.splitContainer2.Size = new System.Drawing.Size(967, 820);
            this.splitContainer2.SplitterDistance = 298;
            this.splitContainer2.SplitterWidth = 5;
            this.splitContainer2.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(59, 276);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(209, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "Список всех контактов:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(77, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(96, 20);
            this.label5.TabIndex = 7;
            this.label5.Text = "Действие:";
            // 
            // buttonDeleteContact
            // 
            this.buttonDeleteContact.Location = new System.Drawing.Point(611, 65);
            this.buttonDeleteContact.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonDeleteContact.Name = "buttonDeleteContact";
            this.buttonDeleteContact.Size = new System.Drawing.Size(212, 60);
            this.buttonDeleteContact.TabIndex = 6;
            this.buttonDeleteContact.Text = "Удалить контакт";
            this.buttonDeleteContact.UseVisualStyleBackColor = true;
            this.buttonDeleteContact.Click += new System.EventHandler(this.buttonDeleteContact_Click);
            // 
            // buttonEditContact
            // 
            this.buttonEditContact.Location = new System.Drawing.Point(353, 65);
            this.buttonEditContact.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonEditContact.Name = "buttonEditContact";
            this.buttonEditContact.Size = new System.Drawing.Size(212, 60);
            this.buttonEditContact.TabIndex = 5;
            this.buttonEditContact.Text = "Редактировать контакт";
            this.buttonEditContact.UseVisualStyleBackColor = true;
            this.buttonEditContact.Click += new System.EventHandler(this.buttonEditContact_Click);
            // 
            // buttonAddContact
            // 
            this.buttonAddContact.Location = new System.Drawing.Point(83, 65);
            this.buttonAddContact.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonAddContact.Name = "buttonAddContact";
            this.buttonAddContact.Size = new System.Drawing.Size(212, 60);
            this.buttonAddContact.TabIndex = 4;
            this.buttonAddContact.Text = "Добавить контакт";
            this.buttonAddContact.UseVisualStyleBackColor = true;
            this.buttonAddContact.Click += new System.EventHandler(this.buttonAddContact_Click);
            // 
            // listBoxContact
            // 
            this.listBoxContact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBoxContact.FormattingEnabled = true;
            this.listBoxContact.ItemHeight = 20;
            this.listBoxContact.Location = new System.Drawing.Point(0, 0);
            this.listBoxContact.Margin = new System.Windows.Forms.Padding(4);
            this.listBoxContact.Name = "listBoxContact";
            this.listBoxContact.Size = new System.Drawing.Size(967, 517);
            this.listBoxContact.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(216)))), ((int)(((byte)(180)))));
            this.ClientSize = new System.Drawing.Size(981, 853);
            this.Controls.Add(this.tabControl);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Главная страница";
            this.Activated += new System.EventHandler(this.MainForm_Activated);
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.tabControl.ResumeLayout(false);
            this.tabPageCalendar.ResumeLayout(false);
            this.tabPageCalendar.PerformLayout();
            this.tabPageEvent.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tabPageContact.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel1.PerformLayout();
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPageCalendar;
        private System.Windows.Forms.TabPage tabPageEvent;
        private System.Windows.Forms.TabPage tabPageContact;
        private System.Windows.Forms.Button buttonEditEvent;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox listBoxContacts;
        private System.Windows.Forms.MonthCalendar monthCalendar;
        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.Button buttonSaveBD;
        private System.Windows.Forms.Button buttonEditContacts;
        protected System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ListBox listBoxAllEvents;
        private System.Windows.Forms.Button buttonEditEvent2;
        private System.Windows.Forms.Button buttonAddEvent;
        private System.Windows.Forms.Button buttonDeleteEvent;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        protected System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button buttonDeleteContact;
        private System.Windows.Forms.Button buttonEditContact;
        private System.Windows.Forms.Button buttonAddContact;
        private System.Windows.Forms.ListBox listBoxContact;
    }
}