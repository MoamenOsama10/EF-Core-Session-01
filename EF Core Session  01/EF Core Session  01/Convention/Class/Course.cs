using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Session__01.EF_Core_Session__01
{
    internal class Course
    {
        public int ID { get; set; }
        public int Duration { get; set; }
        public string? Description { get; set; }
        public string? Name { get; set; }
        public int Top_ID { get; set; }


    }
}
