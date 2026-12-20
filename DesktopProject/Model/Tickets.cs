using System;
using System.Collections.Generic;
using System.Text;

namespace DesktopProject.Model
{
    public class Tickets
    {
        public int TicketNum;
        public string FlightNum;
        public string CNIC;
        public double Price;
        public string SeatClass;
        public Tickets() { }
        public static List<Flight> flights = new List<Flight>();
        public Tickets(int ticketNum, string flightNum, string cNIC, double price, string seatClass)
        {
            TicketNum = ticketNum;
            FlightNum = flightNum;
            CNIC = cNIC;
            Price = price;
            SeatClass = seatClass;
        }
        public override string ToString()
        {
            return $"{TicketNum},{FlightNum},{CNIC},{Price},{SeatClass}";
        }
    }
}
