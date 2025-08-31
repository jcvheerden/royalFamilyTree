using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace royalFamily_Task
{
    public class royalMember
    {
       

        public string royalName {  get; set; }
        public bool aliveOrNah {  get; set; }
        public DateOnly DOB { get; set; }

        public royalMember(string rName, DateOnly dob)
        {

            rName = royalName;
            living = aliveOrNah;
            dob = DOB;

        }

    }
}
