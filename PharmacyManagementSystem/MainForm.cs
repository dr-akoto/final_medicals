using System.Data;
using System.Data.SQLite;

namespace PharmacyManagementSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadAllMedicines();
        }

        private void btnAddMedicine_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtCategory.Text) ||
                    string.IsNullOrWhiteSpace(txtPrice.Text) ||
                    string.IsNullOrWhiteSpace(txtQuantity.Text))
                {
                    MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
                {
                    MessageBox.Show("Please enter a valid price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
                {
                    MessageBox.Show("Please enter a valid quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DatabaseHelper.AddMedicine(txtName.Text.Trim(), txtCategory.Text.Trim(), price, quantity);

                MessageBox.Show("Medicine added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadAllMedicines();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding medicine: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    LoadAllMedicines();
                    return;
                }

                using (var reader = DatabaseHelper.SearchMedicine(txtSearch.Text.Trim()))
                {
                    var dataTable = new DataTable();
                    dataTable.Load(reader);
                    dgvMedicines.DataSource = dataTable;
                    reader.Close();
                }

                CustomizeDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching medicines: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMedicines.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a medicine to update stock.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtStockQuantity.Text))
                {
                    MessageBox.Show("Please enter the stock quantity to add.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtStockQuantity.Text, out int quantity))
                {
                    MessageBox.Show("Please enter a valid quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int medicineId = Convert.ToInt32(dgvMedicines.SelectedRows[0].Cells["MedicineID"].Value);

                DatabaseHelper.UpdateStock(medicineId, quantity);

                MessageBox.Show("Stock updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtStockQuantity.Text = "";
                LoadAllMedicines();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating stock: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRecordSale_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMedicines.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a medicine to record sale.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtSaleQuantity.Text))
                {
                    MessageBox.Show("Please enter the quantity sold.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtSaleQuantity.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Please enter a valid quantity greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int medicineId = Convert.ToInt32(dgvMedicines.SelectedRows[0].Cells["MedicineID"].Value);
                int availableStock = Convert.ToInt32(dgvMedicines.SelectedRows[0].Cells["Quantity"].Value);

                if (quantity > availableStock)
                {
                    MessageBox.Show($"Insufficient stock. Available: {availableStock}", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DatabaseHelper.RecordSale(medicineId, quantity);

                MessageBox.Show("Sale recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtSaleQuantity.Text = "";
                LoadAllMedicines();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error recording sale: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadAllMedicines();
        }

        private void LoadAllMedicines()
        {
            try
            {
                using (var reader = DatabaseHelper.GetAllMedicines())
                {
                    var dataTable = new DataTable();
                    dataTable.Load(reader);
                    dgvMedicines.DataSource = dataTable;
                    reader.Close();
                }

                CustomizeDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading medicines: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CustomizeDataGridView()
        {
            if (dgvMedicines.Columns.Count > 0)
            {
                dgvMedicines.Columns["MedicineID"].HeaderText = "ID";
                dgvMedicines.Columns["Name"].HeaderText = "Medicine Name";
                dgvMedicines.Columns["Category"].HeaderText = "Category";
                dgvMedicines.Columns["Price"].HeaderText = "Price";
                dgvMedicines.Columns["Quantity"].HeaderText = "Stock";

                dgvMedicines.Columns["MedicineID"].Width = 60;
                dgvMedicines.Columns["Price"].DefaultCellStyle.Format = "C2";
            }
        }

        private void ClearFields()
        {
            txtName.Text = "";
            txtCategory.Text = "";
            txtPrice.Text = "";
            txtQuantity.Text = "";
        }
    }
}
