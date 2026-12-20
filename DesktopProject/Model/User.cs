using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DesktopProject.Model
{
    public class Admin : User
    {
        public string Username
        {
            get { return UserName; }
            set { UserName = value; }
        }
        public Admin() { Role = "Admin"; }
        public Admin(string username, string password) : base(username, password, "Admin")
        {
        }
    }
}
