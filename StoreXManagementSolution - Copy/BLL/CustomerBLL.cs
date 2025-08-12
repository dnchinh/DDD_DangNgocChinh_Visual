using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreXManagementSolution.DAL;

namespace StoreXManagementSolution.BLL
{
    public class CustomerBLL
    {
        CustomerDAL dal = new CustomerDAL();
        public DataTable FindCustomer(string phone)
        {
            return dal.FindCustomerByPhone(phone);
        }
        public DataTable LoadAllCustomers()
        {
            return dal.GetAllCustomers();
        }

        public string AddCustomer(string name, string phone, string address)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone))
            {
                return "Customer Name and Phone Number are required.";
            }
            if (dal.InsertCustomer(name, phone, address))
            {
                return "Customer added successfully.";
            }
            return "Failed to add customer. The phone number might already exist.";
        }

        public string EditCustomer(int id, string name, string phone, string address)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone))
            {
                return "Customer Name and Phone Number are required.";
            }
            if (dal.UpdateCustomer(id, name, phone, address))
            {
                return "Customer updated successfully.";
            }
            return "Failed to update customer.";
        }

        public DataTable FindCustomers(string keyword)
        {
            return dal.SearchCustomers(keyword);
        }
    }
}
