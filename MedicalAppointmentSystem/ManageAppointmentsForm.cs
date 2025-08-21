using System.Data;
using System.Data.SQLite;

namespace MedicalAppointmentSystem
{
    public partial class ManageAppointmentsForm : Form
    {
        private DataTable appointmentsDataTable = new DataTable();

        public ManageAppointmentsForm()
        {
            InitializeComponent();
        }

        private void ManageAppointmentsForm_Load(object sender, EventArgs e)
        {
            LoadAppointments();
        }

        private void LoadAppointments(string searchTerm = "")
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT 
                            a.AppointmentID,
                            d.FullName AS DoctorName,
                            p.FullName AS PatientName,
                            a.AppointmentDate,
                            a.Notes
                        FROM Appointments a
                        INNER JOIN Doctors d ON a.DoctorID = d.DoctorID
                        INNER JOIN Patients p ON a.PatientID = p.PatientID";

                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        query += " WHERE d.FullName LIKE @SearchTerm OR p.FullName LIKE @SearchTerm";
                    }

                    query += " ORDER BY a.AppointmentDate DESC";

                    using (var adapter = new SQLiteDataAdapter(query, connection))
                    {
                        if (!string.IsNullOrEmpty(searchTerm))
                        {
                            adapter.SelectCommand.Parameters.Add(new SQLiteParameter("@SearchTerm", $"%{searchTerm}%"));
                        }

                        appointmentsDataTable.Clear();
                        adapter.Fill(appointmentsDataTable);
                        dgvAppointments.DataSource = appointmentsDataTable;
                    }
                }

                // Customize column headers
                if (dgvAppointments.Columns.Count > 0)
                {
                    dgvAppointments.Columns["AppointmentID"].HeaderText = "ID";
                    dgvAppointments.Columns["DoctorName"].HeaderText = "Doctor";
                    dgvAppointments.Columns["PatientName"].HeaderText = "Patient";
                    dgvAppointments.Columns["AppointmentDate"].HeaderText = "Date & Time";
                    dgvAppointments.Columns["Notes"].HeaderText = "Notes";

                    dgvAppointments.Columns["AppointmentID"].Width = 60;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading appointments: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadAppointments();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadAppointments(txtSearch.Text.Trim());
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearch.Text))
            {
                LoadAppointments();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an appointment to edit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int appointmentId = Convert.ToInt32(dgvAppointments.SelectedRows[0].Cells["AppointmentID"].Value);
                var editForm = new EditAppointmentForm(appointmentId);

                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadAppointments(txtSearch.Text.Trim());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening edit form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an appointment to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this appointment?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int appointmentId = Convert.ToInt32(dgvAppointments.SelectedRows[0].Cells["AppointmentID"].Value);

                    using (var connection = DatabaseHelper.GetConnection())
                    {
                        connection.Open();
                        string deleteQuery = "DELETE FROM Appointments WHERE AppointmentID = @AppointmentID";

                        using (var command = new SQLiteCommand(deleteQuery, connection))
                        {
                            command.Parameters.Add(new SQLiteParameter("@AppointmentID", appointmentId));
                            int rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Appointment deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadAppointments(txtSearch.Text.Trim());
                            }
                            else
                            {
                                MessageBox.Show("Failed to delete appointment.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting appointment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
