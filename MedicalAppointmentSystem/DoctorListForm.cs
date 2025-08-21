using System.Data;
using System.Data.SQLite;

namespace MedicalAppointmentSystem
{
    public partial class DoctorListForm : Form
    {
        public DoctorListForm()
        {
            InitializeComponent();
        }

        private void DoctorListForm_Load(object sender, EventArgs e)
        {
            LoadDoctors();
        }

        private void LoadDoctors()
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT DoctorID, FullName, Specialty, CASE WHEN Availability = 1 THEN 'Available' ELSE 'Unavailable' END AS Availability FROM Doctors ORDER BY FullName";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            var dataTable = new DataTable();
                            dataTable.Load(reader);
                            dgvDoctors.DataSource = dataTable;
                        }
                    }
                }

                // Customize column headers
                if (dgvDoctors.Columns.Count > 0)
                {
                    dgvDoctors.Columns["DoctorID"].HeaderText = "Doctor ID";
                    dgvDoctors.Columns["FullName"].HeaderText = "Full Name";
                    dgvDoctors.Columns["Specialty"].HeaderText = "Specialty";
                    dgvDoctors.Columns["Availability"].HeaderText = "Availability";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading doctors: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDoctors();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
