namespace OrginizerApp.Forms
{
    partial class AddEditEvent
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
            this.labelTitle = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxNameEvent = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.DTPTimeStart = new System.Windows.Forms.DateTimePicker();
            this.DTPDate = new System.Windows.Forms.DateTimePicker();
            this.checkTime = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.DTPDateEnd = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxPlace = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBoxCategory = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.comboBoxPriorit = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.DTPTimeEnd = new System.Windows.Forms.DateTimePicker();
            this.textBoxDescr = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.buttonSaveEvent = new System.Windows.Forms.Button();
            this.buttonCancelEvent = new System.Windows.Forms.Button();
            this.checkBoxContact = new System.Windows.Forms.CheckBox();
            this.comboBoxContact = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Location = new System.Drawing.Point(76, 23);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(168, 20);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Создание события";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(80, 79);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(167, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Название события";
            // 
            // textBoxNameEvent
            // 
            this.textBoxNameEvent.Location = new System.Drawing.Point(288, 79);
            this.textBoxNameEvent.Name = "textBoxNameEvent";
            this.textBoxNameEvent.Size = new System.Drawing.Size(200, 26);
            this.textBoxNameEvent.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(103, 190);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Дата начала";
            // 
            // DTPTimeStart
            // 
            this.DTPTimeStart.Enabled = false;
            this.DTPTimeStart.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.DTPTimeStart.Location = new System.Drawing.Point(288, 339);
            this.DTPTimeStart.Name = "DTPTimeStart";
            this.DTPTimeStart.Size = new System.Drawing.Size(116, 26);
            this.DTPTimeStart.TabIndex = 4;
            this.DTPTimeStart.EnabledChanged += new System.EventHandler(this.checkTime_CheckedChanged);
            // 
            // DTPDate
            // 
            this.DTPDate.Location = new System.Drawing.Point(288, 190);
            this.DTPDate.Name = "DTPDate";
            this.DTPDate.Size = new System.Drawing.Size(200, 26);
            this.DTPDate.TabIndex = 5;
            this.DTPDate.ValueChanged += new System.EventHandler(this.DTPDate_ValueChanged);
            // 
            // checkTime
            // 
            this.checkTime.AutoSize = true;
            this.checkTime.Location = new System.Drawing.Point(84, 293);
            this.checkTime.Name = "checkTime";
            this.checkTime.Size = new System.Drawing.Size(157, 24);
            this.checkTime.TabIndex = 6;
            this.checkTime.Text = "Указать время";
            this.checkTime.UseVisualStyleBackColor = true;
            this.checkTime.CheckedChanged += new System.EventHandler(this.checkTime_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(103, 344);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 20);
            this.label3.TabIndex = 7;
            this.label3.Text = "Время начала";
            // 
            // DTPDateEnd
            // 
            this.DTPDateEnd.Location = new System.Drawing.Point(288, 242);
            this.DTPDateEnd.Name = "DTPDateEnd";
            this.DTPDateEnd.Size = new System.Drawing.Size(200, 26);
            this.DTPDateEnd.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(103, 242);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "Дата конца";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(80, 441);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(253, 20);
            this.label5.TabIndex = 10;
            this.label5.Text = "Дополнительные параметры";
            // 
            // textBoxPlace
            // 
            this.textBoxPlace.Location = new System.Drawing.Point(288, 491);
            this.textBoxPlace.Name = "textBoxPlace";
            this.textBoxPlace.Size = new System.Drawing.Size(200, 26);
            this.textBoxPlace.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(80, 491);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(169, 20);
            this.label6.TabIndex = 11;
            this.label6.Text = "Место проведения";
            // 
            // textBoxCategory
            // 
            this.textBoxCategory.Location = new System.Drawing.Point(288, 536);
            this.textBoxCategory.Name = "textBoxCategory";
            this.textBoxCategory.Size = new System.Drawing.Size(200, 26);
            this.textBoxCategory.TabIndex = 14;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(111, 536);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(98, 20);
            this.label7.TabIndex = 13;
            this.label7.Text = "Категория";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(111, 583);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(102, 20);
            this.label8.TabIndex = 15;
            this.label8.Text = "Приоритет";
            // 
            // comboBoxPriorit
            // 
            this.comboBoxPriorit.FormattingEnabled = true;
            this.comboBoxPriorit.Items.AddRange(new object[] {
            "Высокий",
            "Средний",
            "Низкий"});
            this.comboBoxPriorit.Location = new System.Drawing.Point(288, 580);
            this.comboBoxPriorit.Name = "comboBoxPriorit";
            this.comboBoxPriorit.Size = new System.Drawing.Size(200, 28);
            this.comboBoxPriorit.TabIndex = 16;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(103, 387);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(117, 20);
            this.label9.TabIndex = 18;
            this.label9.Text = "Время конца";
            // 
            // DTPTimeEnd
            // 
            this.DTPTimeEnd.Enabled = false;
            this.DTPTimeEnd.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.DTPTimeEnd.Location = new System.Drawing.Point(288, 382);
            this.DTPTimeEnd.Name = "DTPTimeEnd";
            this.DTPTimeEnd.Size = new System.Drawing.Size(116, 26);
            this.DTPTimeEnd.TabIndex = 17;
            // 
            // textBoxDescr
            // 
            this.textBoxDescr.Location = new System.Drawing.Point(288, 622);
            this.textBoxDescr.Multiline = true;
            this.textBoxDescr.Name = "textBoxDescr";
            this.textBoxDescr.Size = new System.Drawing.Size(200, 62);
            this.textBoxDescr.TabIndex = 20;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(111, 625);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(91, 20);
            this.label10.TabIndex = 19;
            this.label10.Text = "Описание";
            // 
            // buttonSaveEvent
            // 
            this.buttonSaveEvent.Location = new System.Drawing.Point(151, 725);
            this.buttonSaveEvent.Margin = new System.Windows.Forms.Padding(2);
            this.buttonSaveEvent.Name = "buttonSaveEvent";
            this.buttonSaveEvent.Size = new System.Drawing.Size(159, 49);
            this.buttonSaveEvent.TabIndex = 21;
            this.buttonSaveEvent.Text = "Сохранить";
            this.buttonSaveEvent.UseVisualStyleBackColor = true;
            this.buttonSaveEvent.Click += new System.EventHandler(this.buttonSaveEvent_Click);
            // 
            // buttonCancelEvent
            // 
            this.buttonCancelEvent.Location = new System.Drawing.Point(390, 725);
            this.buttonCancelEvent.Margin = new System.Windows.Forms.Padding(2);
            this.buttonCancelEvent.Name = "buttonCancelEvent";
            this.buttonCancelEvent.Size = new System.Drawing.Size(159, 49);
            this.buttonCancelEvent.TabIndex = 22;
            this.buttonCancelEvent.Text = "Отмена";
            this.buttonCancelEvent.UseVisualStyleBackColor = true;
            this.buttonCancelEvent.Click += new System.EventHandler(this.buttonCancelEvent_Click);
            // 
            // checkBoxContact
            // 
            this.checkBoxContact.AutoSize = true;
            this.checkBoxContact.Location = new System.Drawing.Point(84, 134);
            this.checkBoxContact.Name = "checkBoxContact";
            this.checkBoxContact.Size = new System.Drawing.Size(173, 24);
            this.checkBoxContact.TabIndex = 23;
            this.checkBoxContact.Text = "Указать контакт";
            this.checkBoxContact.UseVisualStyleBackColor = true;
            this.checkBoxContact.CheckedChanged += new System.EventHandler(this.checkBoxContact_CheckedChanged);
            // 
            // comboBoxContact
            // 
            this.comboBoxContact.Enabled = false;
            this.comboBoxContact.FormattingEnabled = true;
            this.comboBoxContact.Location = new System.Drawing.Point(288, 134);
            this.comboBoxContact.Name = "comboBoxContact";
            this.comboBoxContact.Size = new System.Drawing.Size(200, 28);
            this.comboBoxContact.TabIndex = 24;
            this.comboBoxContact.EnabledChanged += new System.EventHandler(this.checkBoxContact_CheckedChanged);
            // 
            // AddEditEvent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(216)))), ((int)(((byte)(180)))));
            this.ClientSize = new System.Drawing.Size(708, 826);
            this.Controls.Add(this.comboBoxContact);
            this.Controls.Add(this.checkBoxContact);
            this.Controls.Add(this.buttonCancelEvent);
            this.Controls.Add(this.buttonSaveEvent);
            this.Controls.Add(this.textBoxDescr);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.DTPTimeEnd);
            this.Controls.Add(this.comboBoxPriorit);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.textBoxCategory);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textBoxPlace);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.DTPDateEnd);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.checkTime);
            this.Controls.Add(this.DTPDate);
            this.Controls.Add(this.DTPTimeStart);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxNameEvent);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labelTitle);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "AddEditEvent";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Создание события";
            this.Load += new System.EventHandler(this.AddEditEvent_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxNameEvent;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker DTPTimeStart;
        private System.Windows.Forms.DateTimePicker DTPDate;
        private System.Windows.Forms.CheckBox checkTime;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker DTPDateEnd;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxPlace;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBoxCategory;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox comboBoxPriorit;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DateTimePicker DTPTimeEnd;
        private System.Windows.Forms.TextBox textBoxDescr;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button buttonSaveEvent;
        private System.Windows.Forms.Button buttonCancelEvent;
        private System.Windows.Forms.CheckBox checkBoxContact;
        private System.Windows.Forms.ComboBox comboBoxContact;
    }
}