using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Event
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public int TotalSeats { get; set; }

        public DateTime EventDate { get; set; }

        public ICollection<Registration>? Registrations{ get; set; }
    }
}
