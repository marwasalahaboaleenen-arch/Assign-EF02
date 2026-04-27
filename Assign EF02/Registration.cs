using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assign_EF02
{
   public class Registration
    {
        public int AttendeeId { get; set; }

        public int EventId { get; set; }

        public string? Note { get; set; }

        public DateTime RegistrationDateTime { get; set; }
    }
}
