using DesktopProject.Model;
using DesktopProject.RepositoryLayer;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesktopProject.ServiceLayer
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
                if (string.Equals(flight.FlightNum, flightNum, StringComparison.OrdinalIgnoreCase))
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
