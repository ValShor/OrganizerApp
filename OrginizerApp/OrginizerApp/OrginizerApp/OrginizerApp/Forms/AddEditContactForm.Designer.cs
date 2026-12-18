namespace OrginizerApp.Forms
{
    partial class AddEditContactForm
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
            this.buttonCancelEvent = new System.Windows.Forms.Button();
            this.buttonSaveContact = new System.Windows.Forms.Button();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.radioButtonOrg = new System.Windows.Forms.RadioButton();
            this.radioButtonFiz = new System.Windows.Forms.RadioButton();
            this.labelName = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxEmail = new System.Windows.Forms.TextBox();
            this.maskedWorkNumb = new System.Windows.Forms.MaskedTextBox();
            this.maskedMobNumb = new System.Windows.Forms.MaskedTextBox();
            this.maskedHomeNumb = new System.Windows.Forms.MaskedTextBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonCancelEvent
            // 
            this.buttonCancelEvent.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.buttonCancelEvent.Location = new System.Drawing.Point(381, 469);
            this.buttonCancelEvent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonCancelEvent.Name = "buttonCancelEvent";
            this.buttonCancelEvent.Size = new System.Drawing.Size(212, 60);
            this.buttonCancelEvent.TabIndex = 45;
            this.buttonCancelEvent.Text = "Отмена";
            this.buttonCancelEvent.UseVisualStyleBackColor = true;
            this.buttonCancelEvent.Click += new System.EventHandler(this.buttonCancelEvent_Click);
            // 
            // buttonSaveContact
            // 
            this.buttonSaveContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.buttonSaveContact.Location = new System.Drawing.Point(63, 469);
            this.buttonSaveContact.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonSaveContact.Name = "buttonSaveContact";
            this.buttonSaveContact.Size = new System.Drawing.Size(212, 60);
            this.buttonSaveContact.TabIndex = 44;
            this.buttonSaveContact.Text = "Сохранить";
            this.buttonSaveContact.UseVisualStyleBackColor = true;
            this.buttonSaveContact.Click += new System.EventHandler(this.buttonSaveContact_Click);
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelTitle.Location = new System.Drawing.Point(115, 31);
            this.labelTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(184, 20);
            this.labelTitle.TabIndex = 23;
            this.labelTitle.Text = "Создание контактка";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.radioButtonOrg);
            this.panel1.Controls.Add(this.radioButtonFiz);
            this.panel1.Controls.Add(this.labelName);
            this.panel1.Controls.Add(this.textBoxName);
            this.panel1.Location = new System.Drawing.Point(119, 103);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(294, 140);
            this.panel1.TabIndex = 46;
            // 
            // radioButtonOrg
            // 
            this.radioButtonOrg.AutoSize = true;
            this.radioButtonOrg.Location = new System.Drawing.Point(19, 43);
            this.radioButtonOrg.Name = "radioButtonOrg";
            this.radioButtonOrg.Size = new System.Drawing.Size(140, 24);
            this.radioButtonOrg.TabIndex = 56;
            this.radioButtonOrg.TabStop = true;
            this.radioButtonOrg.Text = "Организация";
            this.radioButtonOrg.UseVisualStyleBackColor = true;
            this.radioButtonOrg.CheckedChanged += new System.EventHandler(this.radioButtonOrg_CheckedChanged);
            // 
            // radioButtonFiz
            // 
            this.radioButtonFiz.AutoSize = true;
            this.radioButtonFiz.Location = new System.Drawing.Point(19, 16);
            this.radioButtonFiz.Name = "radioButtonFiz";
            this.radioButtonFiz.Size = new System.Drawing.Size(178, 24);
            this.radioButtonFiz.TabIndex = 55;
            this.radioButtonFiz.TabStop = true;
            this.radioButtonFiz.Text = "Физическое лицо";
            this.radioButtonFiz.UseVisualStyleBackColor = true;
            this.radioButtonFiz.CheckedChanged += new System.EventHandler(this.radioButtonFiz_CheckedChanged);
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelName.Location = new System.Drawing.Point(16, 88);
            this.labelName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(42, 20);
            this.labelName.TabIndex = 48;
            this.labelName.Text = "Имя";
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(135, 88);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(146, 26);
            this.textBoxName.TabIndex = 48;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label1.Location = new System.Drawing.Point(115, 79);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(249, 20);
            this.label1.TabIndex = 47;
            this.label1.Text = "Физ. лицо или организация?";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label2.Location = new System.Drawing.Point(120, 273);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(136, 20);
            this.label2.TabIndex = 49;
            this.label2.Text = "Телефон (раб.)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label3.Location = new System.Drawing.Point(119, 311);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(138, 20);
            this.label3.TabIndex = 51;
            this.label3.Text = "Телефон (моб.)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label4.Location = new System.Drawing.Point(120, 352);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(140, 20);
            this.label4.TabIndex = 53;
            this.label4.Text = "Телефон (дом.)";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label5.Location = new System.Drawing.Point(135, 397);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(51, 20);
            this.label5.TabIndex = 55;
            this.label5.Text = "Email";
            // 
            // textBoxEmail
            // 
            this.textBoxEmail.Location = new System.Drawing.Point(254, 394);
            this.textBoxEmail.Name = "textBoxEmail";
            this.textBoxEmail.Size = new System.Drawing.Size(146, 26);
            this.textBoxEmail.TabIndex = 56;
            // 
            // maskedWorkNumb
            // 
            this.maskedWorkNumb.Location = new System.Drawing.Point(254, 270);
            this.maskedWorkNumb.Mask = "+0(000)000-00-00";
            this.maskedWorkNumb.Name = "maskedWorkNumb";
            this.maskedWorkNumb.Size = new System.Drawing.Size(146, 26);
            this.maskedWorkNumb.TabIndex = 57;
            // 
            // maskedMobNumb
            // 
            this.maskedMobNumb.Location = new System.Drawing.Point(254, 308);
            this.maskedMobNumb.Mask = "+0(000)000-00-00";
            this.maskedMobNumb.Name = "maskedMobNumb";
            this.maskedMobNumb.Size = new System.Drawing.Size(146, 26);
            this.maskedMobNumb.TabIndex = 58;
            // 
            // maskedHomeNumb
            // 
            this.maskedHomeNumb.Location = new System.Drawing.Point(254, 349);
            this.maskedHomeNumb.Mask = "+0(000)000-00-00";
            this.maskedHomeNumb.Name = "maskedHomeNumb";
            this.maskedHomeNumb.Size = new System.Drawing.Size(146, 26);
            this.maskedHomeNumb.TabIndex = 59;
            // 
            // AddEditContactForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(216)))), ((int)(((byte)(180)))));
            this.ClientSize = new System.Drawing.Size(747, 577);
            this.Controls.Add(this.maskedHomeNumb);
            this.Controls.Add(this.maskedMobNumb);
            this.Controls.Add(this.maskedWorkNumb);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBoxEmail);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.buttonCancelEvent);
            this.Controls.Add(this.buttonSaveContact);
            this.Controls.Add(this.labelTitle);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "AddEditContactForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Контакты";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonCancelEvent;
        private System.Windows.Forms.Button buttonSaveContact;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton radioButtonOrg;
        private System.Windows.Forms.RadioButton radioButtonFiz;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.MaskedTextBox maskedWorkNumb;
        private System.Windows.Forms.MaskedTextBox maskedMobNumb;
        private System.Windows.Forms.MaskedTextBox maskedHomeNumb;
    }
}