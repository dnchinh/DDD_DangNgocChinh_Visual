using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StoreXManagementSolution.BLL;

namespace StoreXManagementSolution.GUI
{
    public partial class frmCustomerManagement : Form
    {
        CustomerBLL customerBLL = new CustomerBLL();
        public frmCustomerManagement()
        {
            InitializeComponent();
        }

        private void frmCustomerManagement_Load(object sender, EventArgs e)
        {
            LoadCustomersGrid();
        }
        private void LoadCustomersGrid()
        {
            dgvCustomers.DataSource = customerBLL.LoadAllCustomers();
        }
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtCustomerID.Text = row.Cells["CustomerID"].Value.ToString();
                txtCustomerName.Text = row.Cells["CustomerName"].Value.ToString();
                txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value.ToString();
                txtAddress.Text = row.Cells["Address"].Value.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string result = customerBLL.AddCustomer(txtCustomerName.Text, txtPhoneNumber.Text, txtAddress.Text);
            MessageBox.Show(result);
            LoadCustomersGrid();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text))
            {
                MessageBox.Show("Please select a customer to update.");
                return;
            }
            string result = customerBLL.EditCustomer(int.Parse(txtCustomerID.Text), txtCustomerName.Text, txtPhoneNumber.Text, txtAddress.Text);
            MessageBox.Show(result);
            LoadCustomersGrid();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvCustomers.DataSource = customerBLL.FindCustomers(txtSearch.Text);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCustomerID.Text = "";
            txtCustomerName.Text = "";
            txtPhoneNumber.Text = "";
            txtAddress.Text = "";
        }
    }
}
