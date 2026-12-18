using OrginizerApp.Classes;
using System;
using System.Windows.Forms;

namespace OrginizerApp.Forms
{
    public partial class AddEditContactForm : Form
    {
        private Contacts _editingContact;

        public AddEditContactForm()
        {
            InitializeComponent();
            Text = "Создание контакта";
        }

        public AddEditContactForm(Contacts contact)
        {
            InitializeComponent();
            _editingContact = contact;
            Text = "Редактирование контакта";

            textBoxName.Text = contact.Name ?? "";
            maskedWorkNumb.Text = contact.PhoneWork ?? "";
            maskedMobNumb.Text = contact.PhoneMobile ?? "";
            maskedHomeNumb.Text = contact.PhoneHome ?? "";
            textBoxEmail.Text = contact.Email ?? "";

            if (contact.Type == "Организация")
                radioButtonOrg.Checked = true;
            else
                radioButtonFiz.Checked = true;
        }

        private void radioButtonFiz_CheckedChanged(object sender, EventArgs e)
        {
            labelName.Text = radioButtonFiz.Checked ? "Имя" : "Организация";
        }

        private void radioButtonOrg_CheckedChanged(object sender, EventArgs e)
        {
            labelName.Text = radioButtonOrg.Checked ? "Организация" : "Имя";
        }

        private void buttonCancelEvent_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonSaveContact_Click(object sender, EventArgs e)
        {
            if (!radioButtonFiz.Checked && !radioButtonOrg.Checked)
            {
                MessageBox.Show("Выберите тип контакта.");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите имя/организацию.");
                return;
            }

            string type = radioButtonFiz.Checked ? "Физическое лицо" : "Организация";

            if (_editingContact == null)
            {
                var contact = new Contacts
                {
                    Type = type,
                    Name = textBoxName.Text.Trim(),
                    PhoneWork = maskedWorkNumb.Text.Trim(),
                    PhoneMobile = maskedMobNumb.Text.Trim(),
                    PhoneHome = maskedHomeNumb.Text.Trim(),
                    Email = textBoxEmail.Text.Trim()
                };

                int id = Db.InsertContact(contact);
                contact.Id = id;
                MessageBox.Show("Контакт сохранён.");
            }
            else
            {
                _editingContact.Type = type;
                _editingContact.Name = textBoxName.Text.Trim();
                _editingContact.PhoneWork = maskedWorkNumb.Text.Trim();
                _editingContact.PhoneMobile = maskedMobNumb.Text.Trim();
                _editingContact.PhoneHome = maskedHomeNumb.Text.Trim();
                _editingContact.Email = textBoxEmail.Text.Trim();

                Db.UpdateContact(_editingContact);
                MessageBox.Show("Контакт обновлён.");
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}