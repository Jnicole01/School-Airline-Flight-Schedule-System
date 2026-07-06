// 
//Description: User Flight Schedules 
//Author: Janna Nicole Balhag
//Date: October 11, 2025 
//
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhilippineAirlineFlightSchedule.Forms
{
    public partial class User : Form
    {
        public User()
        {
            InitializeComponent();
            LoadFlightSchedules();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// button click event handler for booking a flight
        /// </summary>
        private void btnBook_Click(object sender, EventArgs e)
        {
            if (cbFlight.SelectedIndex >= 0)
            {
                string selectedSchedule = cbFlight.SelectedItem.ToString();
                string fname = tbFname.Text.Trim();
                string mname = tbMname.Text.Trim();
                string lname = tbLname.Text.Trim();
                string passport = tbPassport.Text.Trim();

                MessageBox.Show(
                    $"You booked:\n{selectedSchedule}\n\n" +
                    $"Passenger Info:\n" +
                    $"First Name: {fname}\n" +
                    $"Middle Name: {mname}\n" +
                    $"Last Name: {lname}\n" +
                    $"Passport: {passport}",
                    "Booking Confirmation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                MessageBox.Show("Please select a flight schedule.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cbFlight_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Add Value to the Combo Box
        /// </summary>
        private void LoadFlightSchedules()
        {
            cbFlight.Items.Clear();
            cbFlight.DataSource = null;

            var service = new PhilippineAirlineFlightSchedule.Services.FlightService();
            var flightList = service.GetAllFlights();

            foreach (var flight in flightList)
            {
                string schedule = $"{flight.Departure} to {flight.Destination} on {flight.DepartureDate.ToShortDateString()} at {DateTime.Today.Add(flight.Time).ToString("hh\\:mm tt")}";
                cbFlight.Items.Add(schedule);
            }

            if (cbFlight.Items.Count > 0)
                cbFlight.SelectedIndex = 0;
        }
    }
}
