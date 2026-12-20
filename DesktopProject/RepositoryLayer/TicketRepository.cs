using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using DesktopProject.Model;

namespace DesktopProject.Repo
{
    public class TicketRepository
    {
        public readonly string DbConnection = "Server=SHAH\\SQLEXPRESS;Database=S&AAirlines;Trusted_Connection=True";
        public int Save(Tickets ticket)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO Ticket (TicketNum, FlightNum, CNIC, Price, SeatClass) " +
                               "VALUES (@TicketNum, @FlightNum, @CNIC, @Price, @SeatClass); " +
                               "SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TicketNum", ticket.TicketNum);
                cmd.Parameters.AddWithValue("@FlightNum", ticket.FlightNum);
                cmd.Parameters.AddWithValue("@CNIC", ticket.CNIC);
                cmd.Parameters.AddWithValue("@Price", ticket.Price);
                cmd.Parameters.AddWithValue("@SeatClass", ticket.SeatClass);
                conn.Open();
                cmd.ExecuteNonQuery();
                return ticket.TicketNum;
            }
        }
        public bool Update(Tickets ticket)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "UPDATE Ticket SET FlightNum = @FlightNum, SeatClass = @SeatClass, Price = @Price " +
                               "WHERE TicketNum = @TicketNum";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FlightNum", ticket.FlightNum);
                cmd.Parameters.AddWithValue("@SeatClass", ticket.SeatClass);
                cmd.Parameters.AddWithValue("@Price", ticket.Price);
                cmd.Parameters.AddWithValue("@TicketNum", ticket.TicketNum);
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
        public bool Delete(int ticketNum)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM Ticket WHERE TicketNum = @TicketNum";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TicketNum", ticketNum);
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
        public void DeleteByCnic(string cnic)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM Ticket WHERE CNIC = @CNIC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CNIC", cnic);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public List<Tickets> GetAll()
        {
            List<Tickets> tickets = new List<Tickets>();
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "SELECT TicketNum, FlightNum, CNIC, Price, SeatClass FROM Ticket";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int ticketNum = Convert.ToInt32(reader["TicketNum"]);
                    string flightNum = reader["FlightNum"].ToString().Trim();
                    string cnic = reader["CNIC"].ToString().Trim();
                    double price = Convert.ToDouble(reader["Price"]);
                    string seatClass = reader["SeatClass"].ToString().Trim();
                    Tickets ticket = new Tickets(ticketNum, flightNum, cnic, price, seatClass);
                    tickets.Add(ticket);
                }
                reader.Close();
            }
            return tickets;
        }
        public void ClearAll()
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "DELETE FROM Ticket";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
