using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assign_EF02
{
   public class Organizer
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? CompanyName { get; set; }

        public bool IsVerified { get; set; }
    }
}
