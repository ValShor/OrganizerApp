using OrginizerApp.Classes;
using System;
using System.Windows.Forms;

namespace OrginizerApp.Forms
{
    public partial class AddEditEvent : Form
    {
        private Event _editingEvent;

        public AddEditEvent()
        {
            InitializeComponent();
            Text = "Создание события";
        }

        public AddEditEvent(Event ev)
        {
            InitializeComponent();
            _editingEvent = ev;
            Text = "Редактирование события";

            textBoxNameEvent.Text = ev.Title ?? "";
            textBoxPlace.Text = ev.Location ?? "";
            textBoxCategory.Text = ev.Category ?? "";
            comboBoxPriorit.Text = ev.Priority ?? "";
            textBoxDescr.Text = ev.Description ?? "";

            DTPDate.Value = ev.StartDate;
            DTPDateEnd.Value = ev.EndDate;

            checkTime.Checked = ev.HasTime;
            DTPTimeStart.Enabled = ev.HasTime;
            DTPTimeEnd.Enabled = ev.HasTime;

            if (ev.HasTime && ev.StartTime.HasValue)
                DTPTimeStart.Value = DateTime.Today + ev.StartTime.Value;
            if (ev.HasTime && ev.EndTime.HasValue)
                DTPTimeEnd.Value = DateTime.Today + ev.EndTime.Value;

            if (ev.ContactId.HasValue)
            {
                checkBoxContact.Checked = true;
                comboBoxContact.Enabled = true;
            }
            else
            {
                checkBoxContact.Checked = false;
                comboBoxContact.Enabled = false;
            }
        }

        private void AddEditEvent_Load(object sender, EventArgs e)
        {
            LoadContacts();

            DateTime today = DateTime.Today;
            DTPDate.MinDate = today;
            DTPDateEnd.MinDate = today;

            if (DTPDate.Value < today) DTPDate.Value = today;
            if (DTPDateEnd.Value < today) DTPDateEnd.Value = today;

            DTPTimeStart.Enabled = checkTime.Checked;
            DTPTimeEnd.Enabled = checkTime.Checked;
            comboBoxContact.Enabled = checkBoxContact.Checked;

            if (_editingEvent != null && _editingEvent.ContactId.HasValue)
                comboBoxContact.SelectedValue = _editingEvent.ContactId.Value;
        }

        private void LoadContacts()
        {
            comboBoxContact.DataSource = null;
            comboBoxContact.DataSource = Db.GetContacts();
            comboBoxContact.DisplayMember = "Name";
            comboBoxContact.ValueMember = "Id";
        }

        private void checkBoxContact_CheckedChanged(object sender, EventArgs e)
        {
            comboBoxContact.Enabled = checkBoxContact.Checked;
        }

        private void checkTime_CheckedChanged(object sender, EventArgs e)
        {
            DTPTimeStart.Enabled = checkTime.Checked;
            DTPTimeEnd.Enabled = checkTime.Checked;
        }

        private void buttonCancelEvent_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonSaveEvent_Click(object sender, EventArgs e)
        {
            DateTime startDate = DTPDate.Value.Date;
            DateTime endDate = DTPDateEnd.Value.Date;

            if (startDate < DateTime.Today)
            {
                MessageBox.Show("Дата начала не может быть раньше сегодняшней.");
                return;
            }

            if (endDate < startDate)
            {
                MessageBox.Show("Дата окончания не может быть раньше даты начала.");
                return;
            }

            TimeSpan? startTime = null;
            TimeSpan? endTime = null;

            if (checkTime.Checked)
            {
                startTime = DTPTimeStart.Value.TimeOfDay;
                endTime = DTPTimeEnd.Value.TimeOfDay;

                DateTime startFull = startDate + startTime.Value;
                DateTime endFull = endDate + endTime.Value;

                if (startFull < DateTime.Now)
                {
                    MessageBox.Show("Время начала не может быть в прошлом.");
                    return;
                }

                if (endFull < startFull)
                {
                    MessageBox.Show("Время окончания не может быть раньше времени начала.");
                    return;
                }
            }

            int? contactId = null;
            if (checkBoxContact.Checked && comboBoxContact.SelectedValue != null)
                contactId = Convert.ToInt32(comboBoxContact.SelectedValue);

            if (_editingEvent == null)
            {
                var ev = new Event
                {
                    Title = textBoxNameEvent.Text.Trim(),
                    ContactId = contactId,
                    StartDate = startDate,
                    EndDate = endDate,
                    HasTime = checkTime.Checked,
                    StartTime = startTime,
                    EndTime = endTime,
                    Location = textBoxPlace.Text.Trim(),
                    Category = textBoxCategory.Text.Trim(),
                    Priority = comboBoxPriorit.Text,
                    Description = textBoxDescr.Text.Trim()
                };

                int id = Db.InsertEvent(ev);
                ev.Id = id;
                MessageBox.Show("Событие сохранено.");
            }
            else
            {
                _editingEvent.Title = textBoxNameEvent.Text.Trim();
                _editingEvent.ContactId = contactId;
                _editingEvent.StartDate = startDate;
                _editingEvent.EndDate = endDate;
                _editingEvent.HasTime = checkTime.Checked;
                _editingEvent.StartTime = startTime;
                _editingEvent.EndTime = endTime;
                _editingEvent.Location = textBoxPlace.Text.Trim();
                _editingEvent.Category = textBoxCategory.Text.Trim();
                _editingEvent.Priority = comboBoxPriorit.Text;
                _editingEvent.Description = textBoxDescr.Text.Trim();

                Db.UpdateEvent(_editingEvent);
                MessageBox.Show("Событие обновлено.");
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void DTPDate_ValueChanged(object sender, EventArgs e)
        {
            DTPDateEnd.MinDate = DTPDate.Value.Date;

            if (DTPDateEnd.Value.Date < DTPDate.Value.Date)
                DTPDateEnd.Value = DTPDate.Value.Date;
        }
    }
}