using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StoreXManagementSolution.BLL;

namespace StoreXManagementSolution.GUI
{
    public partial class frmProductManagement : Form
    {
        ProductBLL productBLL = new ProductBLL();
        public frmProductManagement()
        {
            InitializeComponent();
        }

        private void frmProductManagement_Load(object sender, EventArgs e)
        {
            LoadProductsGrid();
        }
        private void LoadProductsGrid()
        {
            dgvProducts.DataSource = productBLL.LoadAllProducts();
            // Hide the image data column as it's not readable
            if (dgvProducts.Columns["ProductImage"] != null)
                dgvProducts.Columns["ProductImage"].Visible = false;
            if (dgvProducts.Columns["Description"] != null)
                dgvProducts.Columns["Description"].Visible = false;

            // Customize headers
            if (dgvProducts.Columns["ProductID"] != null) dgvProducts.Columns["ProductID"].HeaderText = "ID";
            if (dgvProducts.Columns["ProductName"] != null) dgvProducts.Columns["ProductName"].HeaderText = "Product Name";
            if (dgvProducts.Columns["SellingPrice"] != null) dgvProducts.Columns["SellingPrice"].HeaderText = "Price";
            if (dgvProducts.Columns["InventoryQuantity"] != null) dgvProducts.Columns["InventoryQuantity"].HeaderText = "Quantity";
        }
        private byte[] ImageToByteArray(Image image)
        {
            if (image == null) return null;
            using (var ms = new MemoryStream())
            {
                image.Save(ms, image.RawFormat);
                return ms.ToArray();
            }
        }
        private Image ByteArrayToImage(byte[] byteArray)
        {
            if (byteArray == null || byteArray.Length == 0) return null;
            using (var ms = new MemoryStream(byteArray))
            {
                return Image.FromStream(ms);
            }
        }
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
                txtProductID.Text = row.Cells["ProductID"].Value.ToString();
                txtProductName.Text = row.Cells["ProductName"].Value.ToString();
                numSellingPrice.Value = Convert.ToDecimal(row.Cells["SellingPrice"].Value);
                numInventoryQuantity.Value = Convert.ToInt32(row.Cells["InventoryQuantity"].Value);
                txtDescription.Text = row.Cells["Description"].Value.ToString();

                // Load image from byte array in the 'ProductImage' column
                byte[] imageBytes = row.Cells["ProductImage"].Value as byte[];
                picProductImage.Image = ByteArrayToImage(imageBytes);
            }
        }
        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp; *.png)|*.jpg; *.jpeg; *.gif; *.bmp; *.png";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                picProductImage.Image = new Bitmap(openFile.FileName);
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string result = productBLL.AddProduct(
            txtProductName.Text,
            numSellingPrice.Value,
            (int)numInventoryQuantity.Value,
            txtDescription.Text,
            ImageToByteArray(picProductImage.Image)
        );
            MessageBox.Show(result);
            LoadProductsGrid();
            ClearForm();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductID.Text))
            {
                MessageBox.Show("Please select a product to update.", "No Product Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string result = productBLL.EditProduct(
                int.Parse(txtProductID.Text),
                txtProductName.Text,
                numSellingPrice.Value,
                (int)numInventoryQuantity.Value,
                txtDescription.Text,
                ImageToByteArray(picProductImage.Image)
            );
            MessageBox.Show(result);
            LoadProductsGrid();
            ClearForm();
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
        private void ClearForm()
        {
            txtProductID.Text = "";
            txtProductName.Text = "";
            numSellingPrice.Value = 0;
            numInventoryQuantity.Value = 0;
            txtDescription.Text = "";
            picProductImage.Image = null;
        }
        private void txtSearch1_TextChanged(object sender, EventArgs e)
        {
            dgvProducts.DataSource = productBLL.FindProducts(txtSearch1.Text);
        }
    }
}
