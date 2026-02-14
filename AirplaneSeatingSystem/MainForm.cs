using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace AirplaneSeatingSystem
{
    public partial class MainForm : Form
    {
        private Airplane airplane;
        private const string DATA_FILE = "airplane_data.dat";

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(DATA_FILE))
                {
                    airplane = Airplane.LoadFromFile(DATA_FILE);
                    MessageBox.Show("Previous seating data loaded successfully!", "Data Loaded",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    airplane = new Airplane();
                }

                cmbClass.SelectedIndex = 0;
                cmbSortOrder.SelectedIndex = 0;

                UpdateDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during initialization: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                airplane = new Airplane();
                UpdateDisplay();
            }
        }

        // Adjust passenger limit based on selected class
        private void cmbClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbClass.SelectedItem != null)
            {
                string selectedClass = cmbClass.SelectedItem.ToString();

                if (selectedClass == "First")
                {
                    numPassengers.Maximum = 2;
                    if (numPassengers.Value > 2)
                    {
                        numPassengers.Value = 2;
                    }
                }
                else
                {
                    numPassengers.Maximum = 3;
                }
            }
        }

        // Show or hide name fields based on passenger count
        private void numPassengers_ValueChanged(object sender, EventArgs e)
        {
            int count = (int)numPassengers.Value;

            if (count >= 2)
            {
                lblPassenger2.Visible = true;
                txtPassenger2.Visible = true;
            }
            else
            {
                lblPassenger2.Visible = false;
                txtPassenger2.Visible = false;
                txtPassenger2.Clear();
            }

            if (count >= 3)
            {
                lblPassenger3.Visible = true;
                txtPassenger3.Visible = true;
            }
            else
            {
                lblPassenger3.Visible = false;
                txtPassenger3.Visible = false;
                txtPassenger3.Clear();
            }
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbClass.SelectedItem == null)
                {
                    MessageBox.Show("Please select a class.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int passengerCount = (int)numPassengers.Value;
                List<string> passengerNames = new List<string>();

                string name1 = txtPassenger1.Text.Trim();
                if (string.IsNullOrWhiteSpace(name1))
                {
                    MessageBox.Show("Please enter the name for Passenger 1.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassenger1.Focus();
                    return;
                }
                passengerNames.Add(name1);

                if (passengerCount >= 2)
                {
                    string name2 = txtPassenger2.Text.Trim();
                    if (string.IsNullOrWhiteSpace(name2))
                    {
                        MessageBox.Show("Please enter the name for Passenger 2.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPassenger2.Focus();
                        return;
                    }
                    passengerNames.Add(name2);
                }

                if (passengerCount >= 3)
                {
                    string name3 = txtPassenger3.Text.Trim();
                    if (string.IsNullOrWhiteSpace(name3))
                    {
                        MessageBox.Show("Please enter the name for Passenger 3.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPassenger3.Focus();
                        return;
                    }
                    passengerNames.Add(name3);
                }

                string selectedClass = cmbClass.SelectedItem.ToString();
                var result = airplane.AssignSeats(selectedClass, passengerCount, passengerNames);

                if (result.Item1)
                {
                    MessageBox.Show(result.Item2, "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtPassenger1.Clear();
                    txtPassenger2.Clear();
                    txtPassenger3.Clear();

                    UpdateDisplay();
                }
                else
                {
                    MessageBox.Show(result.Item2, "Assignment Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during seat assignment: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateDisplay()
        {
            try
            {
                string sortOrder = "seatnumber";
                if (cmbSortOrder.SelectedItem != null)
                {
                    string selected = cmbSortOrder.SelectedItem.ToString();
                    if (selected == "Seat Number")
                    {
                        sortOrder = "seatnumber";
                    }
                    else if (selected == "Passenger Name")
                    {
                        sortOrder = "passengername";
                    }
                    else if (selected == "Status")
                    {
                        sortOrder = "status";
                    }
                }

                var seats = airplane.GetAllSeats(sortOrder);

                var displayData = new List<object>();
                foreach (var seat in seats)
                {
                    var row = new
                    {
                        SeatNumber = seat.SeatNumber,
                        Class = seat.SeatClass,
                        Row = seat.Row,
                        Column = seat.Column,
                        Status = seat.IsAssigned ? "Assigned" : "Available",
                        PassengerName = seat.IsAssigned ? seat.PassengerName : ""
                    };
                    displayData.Add(row);
                }

                dataGridViewSeats.DataSource = displayData;
                lblStatistics.Text = airplane.GetStatistics();

                if (dataGridViewSeats.Columns.Count > 0)
                {
                    dataGridViewSeats.Columns["SeatNumber"].HeaderText = "Seat Number";
                    dataGridViewSeats.Columns["Class"].HeaderText = "Class";
                    dataGridViewSeats.Columns["Row"].HeaderText = "Row";
                    dataGridViewSeats.Columns["Column"].HeaderText = "Column";
                    dataGridViewSeats.Columns["Status"].HeaderText = "Status";
                    dataGridViewSeats.Columns["PassengerName"].HeaderText = "Passenger Name";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating display: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            UpdateDisplay();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                airplane.SaveToFile(DATA_FILE);
                MessageBox.Show("Seating data saved successfully!", "Save Successful",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving data: {ex.Message}", "Save Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(DATA_FILE))
                {
                    MessageBox.Show("No saved data file found.", "Load Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Loading will replace current data. Continue?",
                    "Confirm Load",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    airplane = Airplane.LoadFromFile(DATA_FILE);
                    UpdateDisplay();
                    MessageBox.Show("Seating data loaded successfully!", "Load Successful",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Load Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear all bookings? This action cannot be undone.",
                "Confirm Clear All",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                airplane = new Airplane();
                UpdateDisplay();
                MessageBox.Show("All bookings have been cleared.", "Bookings Cleared",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit? Make sure to save your data.",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}