using DesktopProject.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace DesktopProject.RepositoryLayer
{
    public class FlightRepository
    {
        public readonly string DbConnection = "Server=SHAH\\SQLEXPRESS;Database=S&AAirlines;Trusted_Connection=True";
        public bool Save(Flight flight)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO Flight (FlightNum, OriginCountry, DestinationCountry, " +
                               "PremiumSeats, BusinessSeats, ExecutiveSeats, EconomySeats, TotalSeats) " +
                               "VALUES (@FlightNum, @Origin, @Destination, @Premium, @Business, @Executive, @Economy, @Total)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FlightNum", flight.FlightNum);
                cmd.Parameters.AddWithValue("@Origin", flight.OriginCountry);
                cmd.Parameters.AddWithValue("@Destination", flight.DestinationCountry);
                cmd.Parameters.AddWithValue("@Premium", flight.PremiumSeats);
                cmd.Parameters.AddWithValue("@Business", flight.BusinessSeats);
                cmd.Parameters.AddWithValue("@Executive", flight.ExecutiveSeats);
                cmd.Parameters.AddWithValue("@Economy", flight.EconomySeats);
                int total = flight.PremiumSeats + flight.BusinessSeats + flight.ExecutiveSeats + flight.EconomySeats;
                cmd.Parameters.AddWithValue("@Total", total);
                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        public List<Flight> GetAll()
        {
            List<Flight> flights = new List<Flight>();
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT FlightNum, OriginCountry, DestinationCountry, " +
                               "PremiumSeats, BusinessSeats, ExecutiveSeats, EconomySeats FROM Flight";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string flightNum = reader["FlightNum"].ToString();
                    string origin = reader["OriginCountry"].ToString();
                    string destination = reader["DestinationCountry"].ToString();
                    int premium = Convert.ToInt32(reader["PremiumSeats"]);
                    int business = Convert.ToInt32(reader["BusinessSeats"]);
                    int executive = Convert.ToInt32(reader["ExecutiveSeats"]);
                    int economy = Convert.ToInt32(reader["EconomySeats"]);
                    Flight flight = new Flight(flightNum, origin, destination, premium, business, executive, economy);
                    flights.Add(flight);
                }
                reader.Close();
            }
            return flights;
        }
        public bool Update(Flight flight)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "UPDATE Flight SET OriginCountry = @Origin, DestinationCountry = @Destination, " +
                               "PremiumSeats = @Premium, BusinessSeats = @Business, " +
                               "ExecutiveSeats = @Executive, EconomySeats = @Economy, " + "TotalSeats = @Total " +
                               "WHERE FlightNum = @FlightNum";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Origin", flight.OriginCountry);
                cmd.Parameters.AddWithValue("@Destination", flight.DestinationCountry);
                cmd.Parameters.AddWithValue("@Premium", flight.PremiumSeats);
                cmd.Parameters.AddWithValue("@Business", flight.BusinessSeats);
                cmd.Parameters.AddWithValue("@Executive", flight.ExecutiveSeats);
                cmd.Parameters.AddWithValue("@Economy", flight.EconomySeats);
                int total = flight.PremiumSeats + flight.BusinessSeats + flight.ExecutiveSeats + flight.EconomySeats;
                cmd.Parameters.AddWithValue("@Total", total);
                cmd.Parameters.AddWithValue("@FlightNum", flight.FlightNum);
                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        public void ClearAll()
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM Flight";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
