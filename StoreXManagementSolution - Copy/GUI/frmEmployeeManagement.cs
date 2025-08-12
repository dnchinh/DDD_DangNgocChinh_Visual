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
    public partial class frmEmployeeManagement : Form
    {
        private EmployeeBLL employeeBLL = new EmployeeBLL();
        public frmEmployeeManagement()
        {
            InitializeComponent();
        }

        private void frmEmployeeManagement_Load(object sender, EventArgs e)
        {
            LoadEmployeesGrid();
        }
        private void LoadEmployeesGrid()
        {
            DataTable dt = employeeBLL.LoadAllEmployees();
            dgvEmployees.DataSource = dt;

            // Optional: Customize column headers for better readability
            if (dgvEmployees.Columns["EmployeeID"] != null)
                dgvEmployees.Columns["EmployeeID"].HeaderText = "ID";
            if (dgvEmployees.Columns["EmployeeName"] != null)
                dgvEmployees.Columns["EmployeeName"].HeaderText = "Full Name";
            if (dgvEmployees.Columns["IsActive"] != null)
                dgvEmployees.Columns["IsActive"].HeaderText = "Active";
        }

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];

                // Populate the textboxes and controls with data from the selected row
                txtEmployeeID.Text = row.Cells["EmployeeID"].Value.ToString();
                txtFullName.Text = row.Cells["EmployeeName"].Value.ToString();
                txtPosition.Text = row.Cells["Position"].Value.ToString();
                txtUsername.Text = row.Cells["Username"].Value.ToString();
                cboRole.SelectedItem = row.Cells["Role"].Value.ToString();
                chkIsActive.Checked = (bool)row.Cells["IsActive"].Value;

                // Password should be cleared for security
                txtPassword.Text = "";

                // When a user is selected, disable the username textbox as it shouldn't be changed
                txtUsername.ReadOnly = true;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string result = employeeBLL.AddEmployee(
            txtFullName.Text,
            txtPosition.Text,
            txtUsername.Text,
            txtPassword.Text,
            cboRole.SelectedItem?.ToString()
        );

            MessageBox.Show(result);
            LoadEmployeesGrid(); // Refresh the grid
            ClearForm();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Check if an employee is selected
            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text))
            {
                MessageBox.Show("Please select an employee from the list to update.", "No Employee Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string result = employeeBLL.EditEmployee(
                int.Parse(txtEmployeeID.Text),
                txtFullName.Text,
                txtPosition.Text,
                cboRole.SelectedItem.ToString(),
                chkIsActive.Checked,
                txtPassword.Text // Pass the new password, BLL will handle if it's empty
            );

            MessageBox.Show(result);
            LoadEmployeesGrid();
            ClearForm();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
        private void ClearForm()
        {
            txtEmployeeID.Text = "";
            txtFullName.Text = "";
            txtPosition.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            cboRole.SelectedIndex = -1; // Deselect any item in the combobox
            chkIsActive.Checked = true; // Default to active
            txtUsername.ReadOnly = false; // Allow editing username for new entries
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text;
            DataTable dt = employeeBLL.FindEmployees(keyword);
            dgvEmployees.DataSource = dt;
        }
    }
}
