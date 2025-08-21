using System.Data.SQLite;

namespace MedicalAppointmentSystem
{
    public partial class AppointmentForm : Form
    {
        public AppointmentForm()
        {
            InitializeComponent();
        }

        private void AppointmentForm_Load(object sender, EventArgs e)
        {
            LoadDoctors();
            LoadPatients();
            dtpAppointmentDate.Value = DateTime.Now.AddDays(1);
        }

        private void LoadDoctors()
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT DoctorID, FullName FROM Doctors WHERE Availability = 1 ORDER BY FullName";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            var doctors = new List<KeyValuePair<int, string>>();
                            while (reader.Read())
                            {
                                doctors.Add(new KeyValuePair<int, string>(
                                    Convert.ToInt32(reader["DoctorID"]),
                                    reader["FullName"].ToString()!));
                            }

                            cmbDoctor.DataSource = doctors;
                            cmbDoctor.DisplayMember = "Value";
                            cmbDoctor.ValueMember = "Key";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading doctors: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPatients()
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT PatientID, FullName FROM Patients ORDER BY FullName";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            var patients = new List<KeyValuePair<int, string>>();
                            while (reader.Read())
                            {
                                patients.Add(new KeyValuePair<int, string>(
                                    Convert.ToInt32(reader["PatientID"]),
                                    reader["FullName"].ToString()!));
                            }

                            cmbPatient.DataSource = patients;
                            cmbPatient.DisplayMember = "Value";
                            cmbPatient.ValueMember = "Key";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading patients: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbDoctor.SelectedValue == null || cmbPatient.SelectedValue == null)
                {
                    MessageBox.Show("Please select both doctor and patient.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dtpAppointmentDate.Value <= DateTime.Now)
                {
                    MessageBox.Show("Please select a future date and time for the appointment.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    // Check for conflicting appointments
                    string checkQuery = @"
                        SELECT COUNT(*) FROM Appointments 
                        WHERE DoctorID = @DoctorID 
                        AND datetime(AppointmentDate) = datetime(@AppointmentDate)";

                    using (var checkCommand = new SQLiteCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.Add(new SQLiteParameter("@DoctorID", cmbDoctor.SelectedValue));
                        checkCommand.Parameters.Add(new SQLiteParameter("@AppointmentDate", dtpAppointmentDate.Value.ToString("yyyy-MM-dd HH:mm:ss")));

                        int conflictCount = Convert.ToInt32(checkCommand.ExecuteScalar());
                        if (conflictCount > 0)
                        {
                            MessageBox.Show("The selected doctor already has an appointment at this time. Please choose a different time.", "Booking Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Insert new appointment
                    string insertQuery = @"
                        INSERT INTO Appointments (DoctorID, PatientID, AppointmentDate, Notes)
                        VALUES (@DoctorID, @PatientID, @AppointmentDate, @Notes)";

                    using (var command = new SQLiteCommand(insertQuery, connection))
                    {
                        command.Parameters.Add(new SQLiteParameter("@DoctorID", cmbDoctor.SelectedValue) { Direction = System.Data.ParameterDirection.Input });
                        command.Parameters.Add(new SQLiteParameter("@PatientID", cmbPatient.SelectedValue) { Direction = System.Data.ParameterDirection.Input });
                        command.Parameters.Add(new SQLiteParameter("@AppointmentDate", dtpAppointmentDate.Value.ToString("yyyy-MM-dd HH:mm:ss")) { Direction = System.Data.ParameterDirection.Input });
                        command.Parameters.Add(new SQLiteParameter("@Notes", txtNotes.Text) { Direction = System.Data.ParameterDirection.Input });

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Appointment booked successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Failed to book appointment. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error booking appointment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
