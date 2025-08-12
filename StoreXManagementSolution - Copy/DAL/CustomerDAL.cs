using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreXManagementSolution.DAL
{
    public class CustomerDAL : DBConnect
    {
        public DataTable FindCustomerByPhone(string phoneNumber)
        {
            try
            {
                _conn.Open();
                string sql = "SELECT CustomerID, CustomerName FROM Customers WHERE PhoneNumber = @PhoneNumber";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                _conn.Close();
            }
        }
        public DataTable GetAllCustomers()
        {
            try
            {
                _conn.Open();
                string sql = "SELECT CustomerID, CustomerName, PhoneNumber, Address FROM Customers";
                SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            catch { return null; }
            finally { _conn.Close(); }
        }

        public bool InsertCustomer(string name, string phone, string address)
        {
            try
            {
                _conn.Open();
                string sql = "INSERT INTO Customers (CustomerName, PhoneNumber, Address) VALUES (@Name, @Phone, @Address)";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@Address", address);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
            finally { _conn.Close(); }
        }

        public bool UpdateCustomer(int id, string name, string phone, string address)
        {
            try
            {
                _conn.Open();
                string sql = "UPDATE Customers SET CustomerName = @Name, PhoneNumber = @Phone, Address = @Address WHERE CustomerID = @ID";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@Address", address);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
            finally { _conn.Close(); }
        }

        public DataTable SearchCustomers(string keyword)
        {
            try
            {
                _conn.Open();
                string sql = "SELECT CustomerID, CustomerName, PhoneNumber, Address FROM Customers WHERE CustomerName LIKE @Keyword OR PhoneNumber LIKE @Keyword";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            catch { return null; }
            finally { _conn.Close(); }
        }
    }
}
