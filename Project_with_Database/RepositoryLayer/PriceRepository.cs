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
    public class PriceRepository
    {
        public readonly string DbConnection = "Server=SHAH\\SQLEXPRESS;Database=S&AAirlines;Trusted_Connection=True";
        private string[] seatClasses = { "Premium", "Business", "Executive", "Economy" };
        public double[] GetAll()
        {
            double[] prices = { 250000, 180000, 150000, 110000 };
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT SeatClass, Price FROM SeatPrice";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string seatClass = reader["SeatClass"].ToString();
                    double price = Convert.ToDouble(reader["Price"]);
                    for (int i = 0; i < 4; i++)
                    {
                        if (seatClasses[i] == seatClass)
                        {
                            prices[i] = price;
                        }
                    }
                }
                reader.Close();
            }
            return prices;
        }
        public void SaveAll(double[] prices)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                conn.Open();
                for (int i = 0; i < 4; i++)
                {
                    string query = "UPDATE SeatPrice SET Price = @Price WHERE SeatClass = @SeatClass";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Price", prices[i]);
                    cmd.Parameters.AddWithValue("@SeatClass", seatClasses[i]);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public bool Update(string seatClass, double newPrice)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "UPDATE SeatPrice SET Price = @Price WHERE SeatClass = @SeatClass";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Price", newPrice);
                cmd.Parameters.AddWithValue("@SeatClass", seatClass);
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
            double[] defaults = { 250000, 180000, 150000, 110000 };
            SaveAll(defaults);
        }
    }
}
