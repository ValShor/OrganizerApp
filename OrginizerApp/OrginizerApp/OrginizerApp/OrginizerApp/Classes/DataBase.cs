using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace OrginizerApp.Classes
{
    public static class Db
    {
        private static readonly string connStr =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\Misha\Desktop\Работа\Колледж\3 курс\OrginizerApp\OrginizerApp\OrginizerApp\Forms\OrgDataBase.mdf"";Integrated Security=True";

        //  КОНТАКТЫ

        public static List<Contacts> GetContacts()
        {
            var list = new List<Contacts>();
            string sql = @"SELECT Id_Contact, ContactName, Type, PhoneWork, PhoneMobile, PhoneHome, Email
                           FROM Contact ORDER BY ContactName";

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Contacts
                        {
                            Id = r.GetInt32(0),
                            Name = r.IsDBNull(1) ? "" : r.GetString(1),
                            Type = r.IsDBNull(2) ? "" : r.GetString(2),
                            PhoneWork = r.IsDBNull(3) ? "" : r.GetString(3),
                            PhoneMobile = r.IsDBNull(4) ? "" : r.GetString(4),
                            PhoneHome = r.IsDBNull(5) ? "" : r.GetString(5),
                            Email = r.IsDBNull(6) ? "" : r.GetString(6)
                        });
                    }
                }
            }
            return list;
        }

        public static int InsertContact(Contacts c)
        {
            string sql = @"INSERT INTO Contact (ContactName, Type, PhoneWork, PhoneMobile, PhoneHome, Email)
                           OUTPUT INSERTED.Id_Contact
                           VALUES (@Name, @Type, @PhoneWork, @PhoneMobile, @PhoneHome, @Email)";

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Name", (object)c.Name ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Type", (object)c.Type ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PhoneWork", (object)c.PhoneWork ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PhoneMobile", (object)c.PhoneMobile ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PhoneHome", (object)c.PhoneHome ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)c.Email ?? DBNull.Value);

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static void UpdateContact(Contacts c)
        {
            string sql = @"UPDATE Contact
                           SET ContactName = @Name, Type = @Type,
                               PhoneWork = @PhoneWork, PhoneMobile = @PhoneMobile,
                               PhoneHome = @PhoneHome, Email = @Email
                           WHERE Id_Contact = @Id";

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Id", c.Id);
                cmd.Parameters.AddWithValue("@Name", (object)c.Name ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Type", (object)c.Type ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PhoneWork", (object)c.PhoneWork ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PhoneMobile", (object)c.PhoneMobile ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PhoneHome", (object)c.PhoneHome ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)c.Email ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteContact(int id)
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand("UPDATE Event SET ContactID = NULL WHERE ContactID = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = new SqlCommand("DELETE FROM Contact WHERE Id_Contact = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        //СОБЫТИЯ

        public static List<Event> GetEvents()
        {
            var list = new List<Event>();
            string sql = @"
                SELECT Id_Event, ContactID, Title, StartDT, EndDT,
                       TimeStart, TimeEnd, Place, Category, Prioritet, Descript
                FROM Event
                ORDER BY StartDT";

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Event
                        {
                            Id = r.GetInt32(0),
                            ContactId = r.IsDBNull(1) ? (int?)null : r.GetInt32(1),
                            Title = r.IsDBNull(2) ? "" : r.GetString(2),
                            StartDate = r.GetDateTime(3),
                            EndDate = r.GetDateTime(4),
                            StartTime = r.IsDBNull(5) ? (TimeSpan?)null : r.GetTimeSpan(5),
                            EndTime = r.IsDBNull(6) ? (TimeSpan?)null : r.GetTimeSpan(6),
                            Location = r.IsDBNull(7) ? "" : r.GetString(7),
                            Category = r.IsDBNull(8) ? "" : r.GetString(8),
                            Priority = r.IsDBNull(9) ? "" : r.GetString(9),
                            Description = r.IsDBNull(10) ? "" : r.GetString(10)
                        });
                    }
                }
            }
            return list;
        }

        public static int InsertEvent(Event ev)
        {
            string sql = @"
                INSERT INTO Event
                    (ContactID, Title, StartDT, EndDT, TimeStart, TimeEnd,
                     Place, Category, Prioritet, Descript)
                OUTPUT INSERTED.Id_Event
                VALUES
                    (@ContactId, @Title, @StartDate, @EndDate, @StartTime, @EndTime,
                     @Location, @Category, @Priority, @Description)";

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ContactId", ev.ContactId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Title", (object)ev.Title ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StartDate", ev.StartDate.Date);
                cmd.Parameters.AddWithValue("@EndDate", ev.EndDate.Date);
                cmd.Parameters.AddWithValue("@StartTime", ev.StartTime ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@EndTime", ev.EndTime ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Location", (object)ev.Location ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Category", (object)ev.Category ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Priority", (object)ev.Priority ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object)ev.Description ?? DBNull.Value);

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static void UpdateEvent(Event ev)
        {
            string sql = @"
                UPDATE Event
                SET ContactID = @ContactId,
                    Title = @Title,
                    StartDT = @StartDate,
                    EndDT = @EndDate,
                    TimeStart = @StartTime,
                    TimeEnd = @EndTime,
                    Place = @Location,
                    Category = @Category,
                    Prioritet = @Priority,
                    Descript = @Description
                WHERE Id_Event = @Id";

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Id", ev.Id);
                cmd.Parameters.AddWithValue("@ContactId", ev.ContactId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Title", (object)ev.Title ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StartDate", ev.StartDate.Date);
                cmd.Parameters.AddWithValue("@EndDate", ev.EndDate.Date);
                cmd.Parameters.AddWithValue("@StartTime", ev.StartTime ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@EndTime", ev.EndTime ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Location", (object)ev.Location ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Category", (object)ev.Category ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Priority", (object)ev.Priority ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object)ev.Description ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteEvent(int id)
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("DELETE FROM Event WHERE Id_Event = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}