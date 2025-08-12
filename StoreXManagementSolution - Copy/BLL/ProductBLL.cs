using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreXManagementSolution.DAL;

namespace StoreXManagementSolution.BLL
{
    public class ProductBLL
    {
        ProductDAL dal = new ProductDAL();

        public DataTable LoadAllProducts()
        {
            return dal.GetAllProducts();
        }

        public string AddProduct(string name, decimal price, int quantity, string description, byte[] image)
        {
            // Business logic: Name and price are required
            if (string.IsNullOrWhiteSpace(name))
            {
                return "Product Name cannot be empty.";
            }
            if (price < 0)
            {
                return "Selling Price cannot be negative.";
            }

            if (dal.InsertProduct(name, price, quantity, description, image))
            {
                return "Product added successfully.";
            }
            else
            {
                return "Failed to add product.";
            }
        }

        public string EditProduct(int id, string name, decimal price, int quantity, string description, byte[] image)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "Product Name cannot be empty.";
            }
            if (price < 0)
            {
                return "Selling Price cannot be negative.";
            }

            if (dal.UpdateProduct(id, name, price, quantity, description, image))
            {
                return "Product updated successfully.";
            }
            else
            {
                return "Failed to update product.";
            }
        }

        public DataTable FindProducts(string keyword)
        {
            return string.IsNullOrWhiteSpace(keyword) ? dal.GetAllProducts() : dal.SearchProducts(keyword);
        }
    }
}
