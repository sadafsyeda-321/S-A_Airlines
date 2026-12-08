using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_with_Database.Model
{
    public class Passenger
    {
        public string Name;
        public string CNIC;
        public string ContactInfo;
        public Passenger() { }
        public Passenger(string name, string cnic, string contactInfo)
        {
            Name = name;
            CNIC = cnic;
            ContactInfo = contactInfo;
        }

        public override string ToString()
        {
            return $"{Name},{CNIC},{ContactInfo}";
        }
    }
}
