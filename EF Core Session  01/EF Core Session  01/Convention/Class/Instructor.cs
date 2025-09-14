using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Session__01.EF_Core_Session__01
{
    internal class Instructor
    {
        public int ID { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public int Salary { get; set; }
        public int HourRate { get; set; }
        public int Bouns { get; set; }
        public int Dept_ID { get; set; }
    }
}
