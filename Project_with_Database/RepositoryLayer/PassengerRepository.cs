using Project_with_Database.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_with_Database.RepositoryLayer
{
    public class PassengerRepository
    {
        public readonly string DbConnection = "Server=SHAH\\SQLEXPRESS;Database=S&AAirlines;Trusted_Connection=True";
        public bool Save(Passenger passenger)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO Passenger (CNIC, Name, ContactInfo) " +
                               "VALUES (@CNIC, @Name, @ContactInfo)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CNIC", passenger.CNIC);
                cmd.Parameters.AddWithValue("@Name", passenger.Name);
                cmd.Parameters.AddWithValue("@ContactInfo", passenger.ContactInfo);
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
        public bool Update(Passenger passenger)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "UPDATE Passenger SET Name = @Name, ContactInfo = @ContactInfo " +
                               "WHERE CNIC = @CNIC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", passenger.Name);
                cmd.Parameters.AddWithValue("@ContactInfo", passenger.ContactInfo);
                cmd.Parameters.AddWithValue("@CNIC", passenger.CNIC);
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
        public bool Delete(string cnic)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM Passenger WHERE CNIC = @CNIC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CNIC", cnic);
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
        public List<Passenger> GetAll()
        {
            List<Passenger> passengers = new List<Passenger>();
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT Name, CNIC, ContactInfo FROM Passenger";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string name = reader["Name"].ToString();
                    string cnic = reader["CNIC"].ToString();
                    string contact = reader["ContactInfo"].ToString();
                    Passenger passenger = new Passenger(name, cnic, contact);
                    passengers.Add(passenger);
                }
                reader.Close();
            }
            return passengers;
        }
        public void ClearAll()
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM Passenger";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
