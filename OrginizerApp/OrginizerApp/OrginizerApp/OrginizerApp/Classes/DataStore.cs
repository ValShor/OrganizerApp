using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace OrginizerApp.Classes
{
    public static class DataStore
    {
        public static List<Contacts> Contacts { get; } = new List<Contacts>();
        public static List<Event> Events { get; } = new List<Event>();

        private static int _nextContactId = 1;
        private static int _nextEventId = 1;

        public static int GetNextContactId() => _nextContactId++;
        public static int GetNextEventId() => _nextEventId++;
    }
}
