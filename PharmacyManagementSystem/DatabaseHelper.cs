using System.Data.SQLite;
using System.Configuration;

namespace PharmacyManagementSystem
{
    public static class DatabaseHelper
    {
        private static readonly string connectionString = ConfigurationManager.ConnectionStrings["PharmacyDB"].ConnectionString;

        public static void InitializeDatabase()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                // Create Medicines table
                string createMedicinesTable = @"
                    CREATE TABLE IF NOT EXISTS Medicines (
                        MedicineID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Category TEXT NOT NULL,
                        Price DECIMAL(10,2) NOT NULL,
                        Quantity INTEGER NOT NULL
                    )";

                // Create Sales table
                string createSalesTable = @"
                    CREATE TABLE IF NOT EXISTS Sales (
                        SaleID INTEGER PRIMARY KEY AUTOINCREMENT,
                        MedicineID INTEGER NOT NULL,
                        QuantitySold INTEGER NOT NULL,
                        SaleDate DATETIME NOT NULL,
                        FOREIGN KEY (MedicineID) REFERENCES Medicines(MedicineID)
                    )";

                using (var command = new SQLiteCommand(createMedicinesTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                using (var command = new SQLiteCommand(createSalesTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                CreateStoredProcedures(connection);
                InsertSampleData(connection);
            }
        }

        private static void CreateStoredProcedures(SQLiteConnection connection)
        {
            // SQLite doesn't support stored procedures, so we'll create these as methods
            // The UI will call these methods directly
        }

        public static void AddMedicine(string name, string category, decimal price, int quantity)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Medicines (Name, Category, Price, Quantity) VALUES (@Name, @Category, @Price, @Quantity)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.Add(new SQLiteParameter("@Name", name));
                    command.Parameters.Add(new SQLiteParameter("@Category", category));
                    command.Parameters.Add(new SQLiteParameter("@Price", price));
                    command.Parameters.Add(new SQLiteParameter("@Quantity", quantity));
                    command.ExecuteNonQuery();
                }
            }
        }

        public static SQLiteDataReader SearchMedicine(string searchTerm)
        {
            var connection = new SQLiteConnection(connectionString);
            connection.Open();

            string query = "SELECT * FROM Medicines WHERE Name LIKE @SearchTerm OR Category LIKE @SearchTerm";
            var command = new SQLiteCommand(query, connection);
            command.Parameters.Add(new SQLiteParameter("@SearchTerm", $"%{searchTerm}%"));

            return command.ExecuteReader();
        }

        public static void UpdateStock(int medicineId, int quantity)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "UPDATE Medicines SET Quantity = Quantity + @Quantity WHERE MedicineID = @MedicineID";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.Add(new SQLiteParameter("@MedicineID", medicineId));
                    command.Parameters.Add(new SQLiteParameter("@Quantity", quantity));
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void RecordSale(int medicineId, int quantitySold)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Check if enough stock is available
                        string checkQuery = "SELECT Quantity FROM Medicines WHERE MedicineID = @MedicineID";
                        using (var checkCommand = new SQLiteCommand(checkQuery, connection, transaction))
                        {
                            checkCommand.Parameters.Add(new SQLiteParameter("@MedicineID", medicineId));
                            int availableQuantity = Convert.ToInt32(checkCommand.ExecuteScalar());

                            if (availableQuantity < quantitySold)
                            {
                                throw new InvalidOperationException("Insufficient stock available.");
                            }
                        }

                        // Update stock
                        string updateQuery = "UPDATE Medicines SET Quantity = Quantity - @QuantitySold WHERE MedicineID = @MedicineID";
                        using (var updateCommand = new SQLiteCommand(updateQuery, connection, transaction))
                        {
                            updateCommand.Parameters.Add(new SQLiteParameter("@MedicineID", medicineId));
                            updateCommand.Parameters.Add(new SQLiteParameter("@QuantitySold", quantitySold));
                            updateCommand.ExecuteNonQuery();
                        }

                        // Record sale
                        string saleQuery = "INSERT INTO Sales (MedicineID, QuantitySold, SaleDate) VALUES (@MedicineID, @QuantitySold, @SaleDate)";
                        using (var saleCommand = new SQLiteCommand(saleQuery, connection, transaction))
                        {
                            saleCommand.Parameters.Add(new SQLiteParameter("@MedicineID", medicineId));
                            saleCommand.Parameters.Add(new SQLiteParameter("@QuantitySold", quantitySold));
                            saleCommand.Parameters.Add(new SQLiteParameter("@SaleDate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
                            saleCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public static SQLiteDataReader GetAllMedicines()
        {
            var connection = new SQLiteConnection(connectionString);
            connection.Open();

            string query = "SELECT * FROM Medicines ORDER BY Name";
            var command = new SQLiteCommand(query, connection);

            return command.ExecuteReader();
        }

        private static void InsertSampleData(SQLiteConnection connection)
        {
            // Check if data already exists
            string checkData = "SELECT COUNT(*) FROM Medicines";
            using (var command = new SQLiteCommand(checkData, connection))
            {
                int count = Convert.ToInt32(command.ExecuteScalar());
                if (count > 0) return; // Data already exists
            }

            // Insert sample medicines
            string insertMedicines = @"
                INSERT INTO Medicines (Name, Category, Price, Quantity) VALUES
                ('Paracetamol 500mg', 'Analgesic', 5.50, 100),
                ('Ibuprofen 400mg', 'Anti-inflammatory', 8.25, 75),
                ('Amoxicillin 250mg', 'Antibiotic', 12.00, 50),
                ('Omeprazole 20mg', 'Antacid', 15.75, 30),
                ('Cetirizine 10mg', 'Antihistamine', 6.50, 80),
                ('Vitamin C 1000mg', 'Supplement', 9.99, 120),
                ('Aspirin 325mg', 'Analgesic', 4.25, 90),
                ('Metformin 500mg', 'Antidiabetic', 18.50, 40),
                ('Losartan 50mg', 'Antihypertensive', 22.75, 35),
                ('Simvastatin 20mg', 'Cholesterol', 16.80, 45),
                ('Cough Syrup', 'Respiratory', 7.90, 60),
                ('Multivitamin', 'Supplement', 13.25, 85),
                ('Calcium Tablets', 'Supplement', 11.50, 70),
                ('Eye Drops', 'Ophthalmology', 8.75, 25),
                ('Antacid Tablets', 'Digestive', 5.25, 95),
                ('Throat Lozenges', 'Respiratory', 3.99, 110),
                ('Bandages', 'First Aid', 2.50, 200),
                ('Antiseptic Cream', 'First Aid', 6.75, 55),
                ('Thermometer', 'Medical Device', 15.99, 20),
                ('Blood Pressure Monitor', 'Medical Device', 45.00, 10)";

            using (var command = new SQLiteCommand(insertMedicines, connection))
            {
                command.ExecuteNonQuery();
            }

            // Insert sample sales records
            string insertSales = @"
                INSERT INTO Sales (MedicineID, QuantitySold, SaleDate) VALUES
                (1, 5, '2025-08-20 10:30:00'),
                (2, 3, '2025-08-20 11:45:00'),
                (3, 2, '2025-08-20 14:20:00'),
                (5, 4, '2025-08-21 09:15:00'),
                (7, 6, '2025-08-21 16:30:00'),
                (12, 2, '2025-08-21 12:00:00'),
                (15, 8, '2025-08-21 15:45:00')";

            using (var command = new SQLiteCommand(insertSales, connection))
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
