using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace DesktopProject.RepositoryLayer
{
    public class PriceRepository
    {
        public readonly string DbConnection = "Server=SHAH\\SQLEXPRESS;Database=S&AAirlines;Trusted_Connection=True";
        private string[] seatClasses = { "Premium", "Business", "Executive", "Economy" };
        private readonly string[] priceColumns = { "PremiumPrice", "BusinessPrice", "ExecutivePrice", "EconomyPrice" };
        public double[] GetAll(string flightNum)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT PremiumPrice, BusinessPrice, ExecutivePrice, EconomyPrice " + "FROM Flight WHERE FlightNum = @FlightNum";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FlightNum", flightNum);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                double[] prices = null;
                if (reader.Read())
                {
                    prices = new double[4];
                    for (int i = 0; i < 4; i++)
                    {
                        prices[i] = Convert.ToDouble(reader[priceColumns[i]]);
                    }
                }
                reader.Close();
                return prices;
            }
        }
        public bool Update(string flightNum, string seatClass, double newPrice)
        {
            int index = -1;
            for (int i = 0; i < 4; i++)
            {
                if (seatClasses[i] == seatClass)
                {
                    index = i;
                }
            }
            if (index == -1)
            {
                return false;
            }
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "UPDATE Flight SET " + priceColumns[index] + " = @Price WHERE FlightNum = @FlightNum";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Price", newPrice);
                cmd.Parameters.AddWithValue("@FlightNum", flightNum);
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
    }
}
