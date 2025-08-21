using System.Data.SQLite;

namespace MedicalAppointmentSystem
{
    public partial class EditAppointmentForm : Form
    {
        private int appointmentId;

        public EditAppointmentForm(int appointmentId)
        {
            InitializeComponent();
            this.appointmentId = appointmentId;
        }

        private void EditAppointmentForm_Load(object sender, EventArgs e)
        {
            LoadAppointmentDetails();
        }

        private void LoadAppointmentDetails()
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT 
                            a.AppointmentDate,
                            a.Notes,
                            d.FullName AS DoctorName,
                            p.FullName AS PatientName
                        FROM Appointments a
                        INNER JOIN Doctors d ON a.DoctorID = d.DoctorID
                        INNER JOIN Patients p ON a.PatientID = p.PatientID
                        WHERE a.AppointmentID = @AppointmentID";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.Add(new SQLiteParameter("@AppointmentID", appointmentId));

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblDoctorName.Text = reader["DoctorName"].ToString();
                                lblPatientName.Text = reader["PatientName"].ToString();
                                dtpAppointmentDate.Value = Convert.ToDateTime(reader["AppointmentDate"]);
                                txtNotes.Text = reader["Notes"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("Appointment not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading appointment details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtpAppointmentDate.Value <= DateTime.Now)
                {
                    MessageBox.Show("Please select a future date and time for the appointment.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string updateQuery = @"
                        UPDATE Appointments 
                        SET AppointmentDate = @AppointmentDate, Notes = @Notes
                        WHERE AppointmentID = @AppointmentID";

                    using (var command = new SQLiteCommand(updateQuery, connection))
                    {
                        command.Parameters.Add(new SQLiteParameter("@AppointmentDate", dtpAppointmentDate.Value.ToString("yyyy-MM-dd HH:mm:ss")));
                        command.Parameters.Add(new SQLiteParameter("@Notes", txtNotes.Text));
                        command.Parameters.Add(new SQLiteParameter("@AppointmentID", appointmentId));

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Appointment updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Failed to update appointment. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating appointment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
