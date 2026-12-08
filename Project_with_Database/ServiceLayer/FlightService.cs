using Project_with_Database.Model;
using Project_with_Database.RepositoryLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_with_Database.ServiceLayer
{
    public class FlightService
    {
        private readonly FlightRepository _repository;

        public FlightService()
        {
            _repository = new FlightRepository();
        }

        public List<Flight> GetAllFlights()
        {
            return _repository.GetAll();
        }
        public Flight FindFlight(string flightNum)
        {
            List<Flight> flights = _repository.GetAll();
            foreach (Flight flight in flights)
            {
                if (flight.FlightNum == flightNum)
                {
                    return flight;
                }
            }
            return null;
        }
        public int GetSeats(string flightNum, string seatClass)
        {
            Flight flight = FindFlight(flightNum);
            if (flight == null)
            {
                return 0;
            }
            if (seatClass == "Premium")
            {
                return flight.PremiumSeats;
            }
            else if (seatClass == "Business")
            {
                return flight.BusinessSeats;
            }
            else if (seatClass == "Executive")
            {
                return flight.ExecutiveSeats;
            }
            else if (seatClass == "Economy")
            {
                return flight.EconomySeats;
            }
            else
            {
                return 0;
            }
        }
        public int GetTotalSeats(string flightNum)
        {
            Flight flight = FindFlight(flightNum);
            if (flight == null)
            {
                return 0;
            }
            return flight.PremiumSeats + flight.BusinessSeats + flight.ExecutiveSeats + flight.EconomySeats;
        }
        public bool AddFlight(Flight flight)
        {
            if (FindFlight(flight.FlightNum) != null)
            {
                return false;
            }
            _repository.Save(flight);
            return true;
        }
    }
}
