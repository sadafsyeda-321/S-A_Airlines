using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DesktopProject.Model
{
    public class Passenger : User
    {
        public string CNIC;
        public string ContactInfo;
        public string Name
        {
            get { return UserName; }
            set { UserName = value; }
        }
        public Passenger() { Role = "Passenger"; }
        public Passenger(string name, string cnic, string contactInfo) : base(name, null, "Passenger")
        {
            CNIC = cnic;
            ContactInfo = contactInfo;
        }
        public override string ToString()
        {
            return $"{Name},{CNIC},{ContactInfo}";
        }
    }
}
