using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assign_EF02
{
    public class Badge
    {
        public int Id { get; set; }

        public string Number { get; set; } = null!;

        public DateTime IssueDate { get; set; }

        public string Tier { get; set; } = null!;

        public int AttendeeId{get; set;}
    }
}
