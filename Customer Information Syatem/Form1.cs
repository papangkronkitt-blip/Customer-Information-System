using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Customer_Information_Syatem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dataGridViewCustomers.SelectionChanged += DataGridViewCustomers_SelectionChanged;
            Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                DatabaseHelper.InitializeDatabase();
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshGrid()
        {
            try
            {
                var customers = DatabaseHelper.GetAllCustomers();
                dataGridViewCustomers.DataSource = customers;
                // Ensure ID column is visible but readonly
                if (dataGridViewCustomers.Columns["CustomerID"] != null)
                {
                    dataGridViewCustomers.Columns["CustomerID"].ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridViewCustomers_SelectionChanged(object? sender, EventArgs e)
        {
            if (dataGridViewCustomers.SelectedRows.Count == 0) return;
            var row = dataGridViewCustomers.SelectedRows[0].DataBoundItem as Customer;
            if (row == null) return;

            CustomerID.Text = row.CustomerID.ToString();
            CustomerName.Text = row.CustomerName;
            Email.Text = row.Email;
            Phone.Text = row.Phone;
            Address.Text = row.Address;
            CustomerType.Text = row.CustomerType;
            Status.Text = row.Status;
        }

        private bool ValidateInput(out string validationMessage)
        {
            validationMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(CustomerName.Text))
            {
                validationMessage = "Customer name is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(Email.Text))
            {
                validationMessage = "Email is required.";
                return false;
            }

            // Simple email regex
            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!emailRegex.IsMatch(Email.Text))
            {
                validationMessage = "Email format is invalid.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(Phone.Text))
            {
                validationMessage = "Phone is required.";
                return false;
            }

            // Phone: digits only, min 7, max 15
            var digitsOnly = new Regex(@"^\d{7,15}$");
            if (!digitsOnly.IsMatch(Phone.Text))
            {
                validationMessage = "Phone must contain 7-15 digits only.";
                return false;
            }

            // All good
            return true;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput(out var msg))
                {
                    MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var c = new Customer
                {
                    CustomerName = CustomerName.Text.Trim(),
                    Email = Email.Text.Trim(),
                    Phone = Phone.Text.Trim(),
                    Address = Address.Text.Trim(),
                    CustomerType = CustomerType.Text.Trim(),
                    Status = Status.Text.Trim()
                };

                var id = DatabaseHelper.SaveCustomer(c);
                MessageBox.Show($"Saved successfully. New ID: {id}", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(CustomerID.Text, out var id))
                {
                    MessageBox.Show("Select a valid customer to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!ValidateInput(out var msg))
                {
                    MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var c = new Customer
                {
                    CustomerID = id,
                    CustomerName = CustomerName.Text.Trim(),
                    Email = Email.Text.Trim(),
                    Phone = Phone.Text.Trim(),
                    Address = Address.Text.Trim(),
                    CustomerType = CustomerType.Text.Trim(),
                    Status = Status.Text.Trim()
                };

                DatabaseHelper.UpdateCustomer(c);
                MessageBox.Show("Updated successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(CustomerID.Text, out var id))
                {
                    MessageBox.Show("Select a valid customer to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dr = MessageBox.Show("Are you sure you want to delete selected customer?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr != DialogResult.Yes) return;

                DatabaseHelper.DeleteCustomer(id);
                MessageBox.Show("Deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            CustomerID.Text = string.Empty;
            CustomerName.Text = string.Empty;
            Email.Text = string.Empty;
            Phone.Text = string.Empty;
            Address.Text = string.Empty;
            CustomerType.Text = string.Empty;
            Status.Text = string.Empty;
        }
    }
}