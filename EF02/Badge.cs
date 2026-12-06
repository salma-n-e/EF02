using System;
using System.Collections.Generic;
using System.Text;

namespace EF02
{
    public class Badge
    {
        public int Id { get; set; }
        public int BadgeNumber { get; set; }
        public DateTime IssuedDate { get; set; }
        public String Tier { get; set; } = string.Empty;

        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; } = null!;
    }
}
