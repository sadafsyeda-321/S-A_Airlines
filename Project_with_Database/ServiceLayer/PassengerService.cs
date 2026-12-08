using Project_with_Database.Model;
using Project_with_Database.RepositoryLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_with_Database.ServiceLayer
{
    public class PassengerService
    {
        private readonly PassengerRepository _repository;
        public PassengerService()
        {
            _repository = new PassengerRepository();
        }
        public List<Passenger> GetAllPassengers()
        {
            return _repository.GetAll();
        }
        public bool AddPassenger(Passenger passenger)
        {
            if (FindPassengersByCnic(passenger.CNIC) != null)
            {
                return false;
            }
            _repository.Save(passenger);
            return true;
        }
        public Passenger FindPassengersByCnic(string cnic)
        {
            List<Passenger> passengers = _repository.GetAll();
            foreach (Passenger passenger in passengers)
            {
                if (passenger.CNIC == cnic)
                {
                    return passenger;
                }
            }
            return null;
        }
        public Passenger FindPassengersByName(string name)
        {
            List<Passenger> passengers = _repository.GetAll();
            foreach (Passenger passenger in passengers)
            {
                if (passenger.Name == name)
                {
                    return passenger;
                }
            }
            return null;
        }
        /*public List<Passenger> FilterPassengersByName(string text)
        {
            List<Passenger> passengers = _repository.GetAll();
            List<Passenger> found = new List<Passenger>();
            foreach (Passenger passenger in passengers)
            {
                if (passenger.Name.Contains(text))
                {
                    found.Add(passenger);
                }
            }
            return found;
        }*/
        public bool DeletePassengerByName(string name)
        {
            List<Passenger> passengers = _repository.GetAll();
            for (int i = 0; i < passengers.Count; i++)
            {
                if (passengers[i].Name == name)
                {
                    passengers.RemoveAt(i);
                    _repository.SaveAll(passengers);
                    return true;
                }
            }
            return false;
        }
        public List<Passenger> GetTicketsSortedByCnic(bool ascending)
        {
            List<Passenger> passengers = _repository.GetAll();

            List<Passenger> newList;

            if (ascending == true)
            {
                newList = passengers.OrderBy(o => o.CNIC).ToList();
            }
            else
            {
                newList = passengers.OrderByDescending(o => o.CNIC).ToList();
            }

            return newList;
        }
        public List<Passenger> GetPassengersSorted(bool ascending)
        {
            List<Passenger> passengers = _repository.GetAll();

            List<Passenger> newList;

            if (ascending == true)
            {
                newList = passengers.OrderBy(n => n.Name).ToList();
            }
            else
            {
                newList = passengers.OrderByDescending(n => n.Name).ToList();
            }

            return newList;
        }
        public bool UpdatePassengers(string name, string newName, string newCnic, string newContact)
        {
            List<Passenger> passengers = _repository.GetAll();
            for (int i = 0; i < passengers.Count; i++)
            {
                if (passengers[i].Name == name)
                {
                    if (newName != "")
                    {
                        passengers[i].Name = newName;
                    }
                    if (newName != "")
                    {
                        passengers[i].CNIC = newCnic;
                    }
                    if (newContact != "")
                    {
                        passengers[i].ContactInfo = newContact;
                    }
                    _repository.SaveAll(passengers);
                    return true;
                }
            }
            return false;
        }
        public bool PassengerExists(string cnic)
        {
            List<Passenger> passengers = _repository.GetAll();
            foreach (Passenger p in passengers)
            {
                if (p.CNIC == cnic)
                {
                    return true;
                }
            }
            return false;
        }
        public void ClearAll()
        {
            _repository.ClearAll();
        }
    }
}
