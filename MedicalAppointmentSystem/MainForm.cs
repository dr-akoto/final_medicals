namespace MedicalAppointmentSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnViewDoctors_Click(object sender, EventArgs e)
        {
            try
            {
                var doctorListForm = new DoctorListForm();
                doctorListForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Doctor List: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBookAppointment_Click(object sender, EventArgs e)
        {
            try
            {
                var appointmentForm = new AppointmentForm();
                appointmentForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Appointment Form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnManageAppointments_Click(object sender, EventArgs e)
        {
            try
            {
                var manageAppointmentsForm = new ManageAppointmentsForm();
                manageAppointmentsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Manage Appointments: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
