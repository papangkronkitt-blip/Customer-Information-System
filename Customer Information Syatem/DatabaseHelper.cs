using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;

namespace Customer_Information_Syatem
{
    public static class DatabaseHelper
    {
        private static readonly string DbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Customer.db");
        private static readonly string ConnectionString = $"Data Source={DbPath}";

        public static void InitializeDatabase()
        {
            try
            {
                if (!File.Exists(DbPath))
                {
                    using (FileStream fs = File.Create(DbPath)) { }
                }

                using var conn = new SqliteConnection(ConnectionString);
                conn.Open();

                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Customers (
                    CustomerID INTEGER PRIMARY KEY AUTOINCREMENT,
                    CustomerName TEXT NOT NULL,
                    Email TEXT,
                    Phone TEXT,
                    Address TEXT,
                    CustomerType TEXT,
                    Status TEXT
                );";
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Database initialization failed: " + ex.Message, ex);
            }
        }

        public static int SaveCustomer(Customer c)
        {
            try
            {
                using var conn = new SqliteConnection(ConnectionString);
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO Customers (CustomerName, Email, Phone, Address, CustomerType, Status)
                    VALUES ($name, $email, $phone, $address, $type, $status);
                    SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("$name", c.CustomerName);
                cmd.Parameters.AddWithValue("$email", c.Email);
                cmd.Parameters.AddWithValue("$phone", c.Phone);
                cmd.Parameters.AddWithValue("$address", c.Address);
                cmd.Parameters.AddWithValue("$type", c.CustomerType);
                cmd.Parameters.AddWithValue("$status", c.Status);

                var id = (long)cmd.ExecuteScalar();
                return (int)id;
            }
            catch (Exception ex)
            {
                throw new Exception("Save failed: " + ex.Message, ex);
            }
        }

        public static void UpdateCustomer(Customer c)
        {
            try
            {
                using var conn = new SqliteConnection(ConnectionString);
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    UPDATE Customers
                    SET CustomerName = $name,
                        Email = $email,
                        Phone = $phone,
                        Address = $address,
                        CustomerType = $type,
                        Status = $status
                    WHERE CustomerID = $id;";
                cmd.Parameters.AddWithValue("$name", c.CustomerName);
                cmd.Parameters.AddWithValue("$email", c.Email);
                cmd.Parameters.AddWithValue("$phone", c.Phone);
                cmd.Parameters.AddWithValue("$address", c.Address);
                cmd.Parameters.AddWithValue("$type", c.CustomerType);
                cmd.Parameters.AddWithValue("$status", c.Status);
                cmd.Parameters.AddWithValue("$id", c.CustomerID);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Update failed: " + ex.Message, ex);
            }
        }

        public static void DeleteCustomer(int customerId)
        {
            try
            {
                using var conn = new SqliteConnection(ConnectionString);
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM Customers WHERE CustomerID = $id;";
                cmd.Parameters.AddWithValue("$id", customerId);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Delete failed: " + ex.Message, ex);
            }
        }

        public static List<Customer> GetAllCustomers()
        {
            try
            {
                var result = new List<Customer>();
                using var conn = new SqliteConnection(ConnectionString);
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT CustomerID, CustomerName, Email, Phone, Address, CustomerType, Status FROM Customers;";

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var c = new Customer
                    {
                        CustomerID = reader.GetInt32(0),
                        CustomerName = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                        Email = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                        Phone = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                        Address = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                        CustomerType = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                        Status = reader.IsDBNull(6) ? string.Empty : reader.GetString(6)
                    };
                    result.Add(c);
                }

                // Use LINQ to order by name for display
                return result.OrderBy(r => r.CustomerName).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Load failed: " + ex.Message, ex);
            }
        }
    }
}