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
    public class ProductDAL : DBConnect
    {
        // Method to get all products
        public DataTable GetAllProducts()
        {
            try
            {
                _conn.Open();
                // We select ProductImage as well to display it
                string sql = "SELECT ProductID, ProductName, SellingPrice, InventoryQuantity, Description, ProductImage FROM Products";
                SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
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

        // Method to insert a new product
        public bool InsertProduct(string name, decimal price, int quantity, string description, byte[] image)
        {
            try
            {
                _conn.Open();
                string sql = "INSERT INTO Products (ProductName, SellingPrice, InventoryQuantity, Description, ProductImage) VALUES (@Name, @Price, @Quantity, @Description, @Image)";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@Description", description);

                // Handle potentially null image
                SqlParameter imageParam = new SqlParameter("@Image", SqlDbType.VarBinary, -1);
                if (image != null)
                    imageParam.Value = image;
                else
                    imageParam.Value = DBNull.Value;
                cmd.Parameters.Add(imageParam);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                _conn.Close();
            }
        }

        // Method to update an existing product
        public bool UpdateProduct(int id, string name, decimal price, int quantity, string description, byte[] image)
        {
            try
            {
                _conn.Open();
                string sql = "UPDATE Products SET ProductName = @Name, SellingPrice = @Price, InventoryQuantity = @Quantity, " +
                    "Description = @Description, ProductImage = @Image WHERE ProductID = @ID";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@Description", description);

                SqlParameter imageParam = new SqlParameter("@Image", SqlDbType.VarBinary, -1);
                if (image != null)
                    imageParam.Value = image;
                else
                    imageParam.Value = DBNull.Value;
                cmd.Parameters.Add(imageParam);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                _conn.Close();
            }
        }

        // Method to search for products
        public DataTable SearchProducts(string keyword)
        {
            try
            {
                _conn.Open();
                // Search in ProductName and Description
                string sql = "SELECT ProductID, ProductName, SellingPrice, InventoryQuantity, Description, ProductImage FROM Products WHERE ProductName LIKE @Keyword OR Description LIKE @Keyword";
                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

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
        public bool UpdateStockQuantity(int productID, int quantityToDecrease)
        {
            try
            {
                // No need to open/close connection here, it will be managed by the transaction in InvoiceDAL
                string sql = "UPDATE Products SET InventoryQuantity = InventoryQuantity - @Quantity WHERE ProductID = @ProductID";
                SqlCommand cmd = new SqlCommand(sql, _conn); // Use the connection passed in
                cmd.Parameters.AddWithValue("@ProductID", productID);
                cmd.Parameters.AddWithValue("@Quantity", quantityToDecrease);

                // We will assign the transaction from InvoiceDAL
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
