using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Coer1
{
    public class Students
    {
        public int Id { get; set; }     // Primary Key بالـ Convention
        public string Name { get; set; }
        public int Age { get; set; }
    }
}
