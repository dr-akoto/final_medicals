using System.Data.SQLite;
using System.Configuration;

namespace MedicalAppointmentSystem
{
    public static class DatabaseHelper
    {
        private static readonly string connectionString = ConfigurationManager.ConnectionStrings["MedicalDB"].ConnectionString;

        public static void InitializeDatabase()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                // Create Doctors table
                string createDoctorsTable = @"
                    CREATE TABLE IF NOT EXISTS Doctors (
                        DoctorID INTEGER PRIMARY KEY AUTOINCREMENT,
                        FullName TEXT NOT NULL,
                        Specialty TEXT NOT NULL,
                        Availability INTEGER NOT NULL DEFAULT 1
                    )";

                // Create Patients table
                string createPatientsTable = @"
                    CREATE TABLE IF NOT EXISTS Patients (
                        PatientID INTEGER PRIMARY KEY AUTOINCREMENT,
                        FullName TEXT NOT NULL,
                        Email TEXT NOT NULL
                    )";

                // Create Appointments table
                string createAppointmentsTable = @"
                    CREATE TABLE IF NOT EXISTS Appointments (
                        AppointmentID INTEGER PRIMARY KEY AUTOINCREMENT,
                        DoctorID INTEGER NOT NULL,
                        PatientID INTEGER NOT NULL,
                        AppointmentDate DATETIME NOT NULL,
                        Notes TEXT,
                        FOREIGN KEY (DoctorID) REFERENCES Doctors(DoctorID),
                        FOREIGN KEY (PatientID) REFERENCES Patients(PatientID)
                    )";

                using (var command = new SQLiteCommand(createDoctorsTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                using (var command = new SQLiteCommand(createPatientsTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                using (var command = new SQLiteCommand(createAppointmentsTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                InsertSampleData(connection);
            }
        }

        private static void InsertSampleData(SQLiteConnection connection)
        {
            // Check if data already exists
            string checkData = "SELECT COUNT(*) FROM Doctors";
            using (var command = new SQLiteCommand(checkData, connection))
            {
                int count = Convert.ToInt32(command.ExecuteScalar());
                if (count > 0) return; // Data already exists
            }

            // Insert sample doctors
            string insertDoctors = @"
                INSERT INTO Doctors (FullName, Specialty, Availability) VALUES
                ('Dr. John Smith', 'Cardiology', 1),
                ('Dr. Sarah Johnson', 'Dermatology', 1),
                ('Dr. Michael Brown', 'Orthopedics', 1),
                ('Dr. Emily Davis', 'Pediatrics', 1),
                ('Dr. Robert Wilson', 'Neurology', 1),
                ('Dr. Lisa Martinez', 'Gynecology', 1),
                ('Dr. James Taylor', 'General Medicine', 1),
                ('Dr. Maria Garcia', 'Endocrinology', 1),
                ('Dr. William Anderson', 'Psychiatry', 0),
                ('Dr. Jennifer Lee', 'Ophthalmology', 1),
                ('Dr. Christopher Moore', 'ENT', 1),
                ('Dr. Amanda White', 'Radiology', 1)";

            using (var command = new SQLiteCommand(insertDoctors, connection))
            {
                command.ExecuteNonQuery();
            }

            // Insert sample patients
            string insertPatients = @"
                INSERT INTO Patients (FullName, Email) VALUES
                ('Alice Anderson', 'alice.anderson@email.com'),
                ('Bob Baker', 'bob.baker@email.com'),
                ('Carol Clark', 'carol.clark@email.com'),
                ('David Davis', 'david.davis@email.com'),
                ('Eva Evans', 'eva.evans@email.com'),
                ('Frank Foster', 'frank.foster@email.com'),
                ('Grace Green', 'grace.green@email.com'),
                ('Henry Harris', 'henry.harris@email.com'),
                ('Iris Jackson', 'iris.jackson@email.com'),
                ('Jack Johnson', 'jack.johnson@email.com'),
                ('Karen King', 'karen.king@email.com'),
                ('Liam Lewis', 'liam.lewis@email.com'),
                ('Maya Miller', 'maya.miller@email.com'),
                ('Noah Nelson', 'noah.nelson@email.com'),
                ('Olivia Parker', 'olivia.parker@email.com')";

            using (var command = new SQLiteCommand(insertPatients, connection))
            {
                command.ExecuteNonQuery();
            }

            // Insert sample appointments
            string insertAppointments = @"
                INSERT INTO Appointments (DoctorID, PatientID, AppointmentDate, Notes) VALUES
                (1, 1, '2025-08-22 09:00:00', 'Regular checkup for heart condition'),
                (2, 2, '2025-08-22 10:30:00', 'Skin rash examination'),
                (3, 3, '2025-08-23 14:00:00', 'Knee pain consultation'),
                (4, 4, '2025-08-23 11:00:00', 'Child vaccination'),
                (5, 5, '2025-08-24 15:30:00', 'Headache and migraine treatment'),
                (1, 6, '2025-08-25 08:30:00', 'Follow-up for cardiac medication'),
                (7, 7, '2025-08-25 16:00:00', 'Annual health screening'),
                (2, 8, '2025-08-26 09:30:00', 'Acne treatment consultation'),
                (10, 9, '2025-08-26 13:00:00', 'Eye examination'),
                (11, 10, '2025-08-27 10:00:00', 'Hearing test')";

            using (var command = new SQLiteCommand(insertAppointments, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }
    }
}
