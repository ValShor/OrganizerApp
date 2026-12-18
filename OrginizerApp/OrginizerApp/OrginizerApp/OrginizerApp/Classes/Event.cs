using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrginizerApp.Classes
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int? ContactId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool HasTime { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public string Location { get; set; }
        public string Category { get; set; }
        public string Priority { get; set; }
        public string Description { get; set; }
    }
}
