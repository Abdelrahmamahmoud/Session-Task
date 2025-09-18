using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_Task.RelationShips
{
    internal class Instructor
    {
        public int Id { get; set; }
        public String  name { get; set; }
        public int Bounus { get; set; }
        public Address  Address { get; set; }

        public int Salary { get; set; }
        public int HourRate { get; set; }
    }
}
