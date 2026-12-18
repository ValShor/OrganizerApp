using OrginizerApp.Classes;
using OrginizerApp.Forms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OrginizerApp.Forms
{
    public partial class MainForm : Form
    {
        private List<Contacts> _displayedContacts = new List<Contacts>();
        private List<Event> _displayedEvents = new List<Event>();

        public MainForm()
        {
            InitializeComponent();
            this.Load += MainForm_Load;
            this.Activated += MainForm_Activated;
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            monthCalendar.CalendarDimensions = new Size(4, 2);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            RefreshAll();
        }

        private void MainForm_Activated(object sender, EventArgs e)
        {
            RefreshAll();
        }

        private void RefreshAll()
        {
            LoadEventsToListBox();
            LoadContactsToListBox();
            LoadUpcomingEventsToListBox();
            UpdateCalendarBoldedDates();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonEditEvent_Click(object sender, EventArgs e)
        {
            tabControl.SelectedTab = tabPageEvent;
        }

        private void buttonEditContacts_Click(object sender, EventArgs e)
        {
            tabControl.SelectedTab = tabPageContact;
        }

        //СОБЫТИЯ

        private void buttonAddEvent_Click(object sender, EventArgs e)
        {
            using (var form = new AddEditEvent())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    RefreshAll();
            }
        }

        private void buttonEditEvent2_Click(object sender, EventArgs e)
        {
            if (listBoxAllEvents.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите событие для редактирования.", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ev = _displayedEvents[listBoxAllEvents.SelectedIndex];

            using (var form = new AddEditEvent(ev))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    RefreshAll();
            }
        }

        private void buttonDeleteEvent_Click(object sender, EventArgs e)
        {
            if (listBoxAllEvents.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите событие для удаления.");
                return;
            }

            var ev = _displayedEvents[listBoxAllEvents.SelectedIndex];
            string title = string.IsNullOrWhiteSpace(ev.Title) ? "Без названия" : ev.Title;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить событие «{title}»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            Db.DeleteEvent(ev.Id);
            RefreshAll();
        }

        private void LoadEventsToListBox()
        {
            listBoxAllEvents.Items.Clear();
            _displayedEvents.Clear();

            var events = Db.GetEvents();
            var contacts = Db.GetContacts();

            foreach (var ev in events)
            {
                _displayedEvents.Add(ev);

                string title = string.IsNullOrWhiteSpace(ev.Title) ? "Без названия" : ev.Title;
                string location = string.IsNullOrWhiteSpace(ev.Location) ? "—" : ev.Location;
                string priority = string.IsNullOrWhiteSpace(ev.Priority) ? "—" : ev.Priority;

                string contactName = "без контакта";
                if (ev.ContactId.HasValue)
                {
                    var c = contacts.Find(x => x.Id == ev.ContactId.Value);
                    if (c != null) contactName = c.Name;
                }

                string datePart;
                if (ev.HasTime && ev.StartTime.HasValue && ev.EndTime.HasValue)
                {
                    DateTime start = ev.StartDate + ev.StartTime.Value;
                    DateTime end = ev.EndDate + ev.EndTime.Value;
                    datePart = $"{start:dd.MM.yyyy HH:mm} — {end:dd.MM.yyyy HH:mm}";
                }
                else
                {
                    datePart = $"{ev.StartDate:dd.MM.yyyy} — {ev.EndDate:dd.MM.yyyy}";
                }

                listBoxAllEvents.Items.Add(
                    $"событие: {title} | Дата: {datePart} | Место: {location} | Приоритет: {priority} | Контакт: {contactName}");
            }
        }

        //КОНТАКТЫ

        private void buttonAddContact_Click(object sender, EventArgs e)
        {
            using (var form = new AddEditContactForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    RefreshAll();
            }
        }

        private void buttonEditContact_Click(object sender, EventArgs e)
        {
            if (listBoxContact.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите контакт для редактирования.");
                return;
            }

            var contact = _displayedContacts[listBoxContact.SelectedIndex];

            using (var form = new AddEditContactForm(contact))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    RefreshAll();
            }
        }

        private void buttonDeleteContact_Click(object sender, EventArgs e)
        {
            if (listBoxContact.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите контакт для удаления.");
                return;
            }

            var contact = _displayedContacts[listBoxContact.SelectedIndex];

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить контакт «{contact.Name}»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            Db.DeleteContact(contact.Id);
            RefreshAll();
        }

        private void LoadContactsToListBox()
        {
            listBoxContact.Items.Clear();
            _displayedContacts.Clear();

            var contacts = Db.GetContacts();
            foreach (var c in contacts)
            {
                _displayedContacts.Add(c);

                string name = string.IsNullOrWhiteSpace(c.Name) ? "Без имени" : c.Name;
                string type = string.IsNullOrWhiteSpace(c.Type) ? "—" : c.Type;
                string phoneWork = string.IsNullOrWhiteSpace(c.PhoneWork) ? "—" : c.PhoneWork;
                string phoneMobile = string.IsNullOrWhiteSpace(c.PhoneMobile) ? "—" : c.PhoneMobile;
                string phoneHome = string.IsNullOrWhiteSpace(c.PhoneHome) ? "—" : c.PhoneHome;
                string email = string.IsNullOrWhiteSpace(c.Email) ? "—" : c.Email;

                string phones = $"Раб.: {phoneWork} | Моб.: {phoneMobile} | Дом.: {phoneHome}";
                listBoxContact.Items.Add($"{name} ({type}) | {phones} | {email}");
            }
        }

        //ГЛАВНАЯ ВКЛАДКА: КАЛЕНДАРЬ И БЛИЖАЙШИЕ

        private void UpdateCalendarBoldedDates()
        {
            var events = Db.GetEvents();

            var dates = events
                .SelectMany(ev =>
                {
                    var list = new List<DateTime>();
                    DateTime d = ev.StartDate.Date;
                    DateTime end = ev.EndDate.Date;
                    while (d <= end)
                    {
                        list.Add(d);
                        d = d.AddDays(1);
                    }
                    return list;
                })
                .Distinct()
                .ToArray();

            monthCalendar.BoldedDates = dates;
        }

        private void LoadUpcomingEventsToListBox()
        {
            listBoxContacts.Items.Clear();
            DateTime today = DateTime.Today;

            var upcoming = Db.GetEvents()
                .Where(ev => ev.EndDate.Date >= today)
                .OrderBy(ev => ev.StartDate)
                .ThenBy(ev => ev.StartTime ?? TimeSpan.Zero)
                .ToList();

            if (upcoming.Count == 0)
            {
                listBoxContacts.Items.Add("Ближайших событий нет.");
                return;
            }

            foreach (var ev in upcoming)
            {
                string title = string.IsNullOrWhiteSpace(ev.Title) ? "Без названия" : ev.Title;
                string location = string.IsNullOrWhiteSpace(ev.Location) ? "—" : ev.Location;

                string datePart;
                if (ev.HasTime && ev.StartTime.HasValue && ev.EndTime.HasValue)
                {
                    DateTime start = ev.StartDate + ev.StartTime.Value;
                    DateTime end = ev.EndDate + ev.EndTime.Value;
                    datePart = $"{start:dd.MM.yyyy HH:mm} — {end:dd.MM.yyyy HH:mm}";
                }
                else
                {
                    datePart = $"{ev.StartDate:dd.MM.yyyy} — {ev.EndDate:dd.MM.yyyy}";
                }

                listBoxContacts.Items.Add($"{datePart} | {title} | {location}");
            }
        }

        private void monthCalendar_DateSelected(object sender, DateRangeEventArgs e)
        {
            DateTime selected = e.Start.Date;
            listBoxContacts.Items.Clear();

            var eventsOnDate = Db.GetEvents()
                .Where(ev => selected >= ev.StartDate.Date && selected <= ev.EndDate.Date)
                .OrderBy(ev => ev.StartTime ?? TimeSpan.Zero)
                .ToList();

            if (eventsOnDate.Count == 0)
            {
                listBoxContacts.Items.Add($"На {selected:dd.MM.yyyy} событий нет.");
                return;
            }

            foreach (var ev in eventsOnDate)
            {
                string title = string.IsNullOrWhiteSpace(ev.Title) ? "Без названия" : ev.Title;
                string location = string.IsNullOrWhiteSpace(ev.Location) ? "—" : ev.Location;
                listBoxContacts.Items.Add($"{title} | {location}");
            }
        }

        private void buttonSaveBD_Click(object sender, EventArgs e)
        {
            RefreshAll();
            MessageBox.Show("Данные сохранены и обновлены.", "Сохранение",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}