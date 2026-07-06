/*
 * Project: Philippine Airlines Flight Schedule
 * File: FlightService.cs
 * Author: Janna Nicole Balhag  
 * Date: October 3, 2025
 */
using PhilippineAirlineFlightSchedule.Forms;
using PhilippineAirlineFlightSchedule.Models;
using PhilippineAirlineFlightSchedule.Services;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PhilippineAirlineFlightSchedule.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadDestinationItems();
            LoadDepartureItems();
            LoadFlightList();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFlightList();
        }

        private void btn_book_Click(object sender, EventArgs e)
        {
            AddFlight();
        }

        private void lvwFlight_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }
        /// <summary>
        /// Display combo box for Departure
        /// </summary>
        private void LoadDepartureItems()
        {
            cbDeparture.Items.Clear();
            cbDeparture.DataSource = null;

            var departureDict = FlightService.GetDepartureItems();
            cbDeparture.Items.AddRange(new List<string>(departureDict.Values).ToArray());
            cbDeparture.SelectedIndex = 0;
        }
        /// <summary>
        /// Display combo box for Destination
        /// </summary>
        private void LoadDestinationItems()
        {
            cbDestination.Items.Clear();
            cbDestination.DataSource = null;

            var destinationDict = FlightService.GetDestinationItems();

            foreach (var item in destinationDict.Values)
            {
                cbDestination.Items.Add(item);
            }

            cbDestination.SelectedIndex = 0;
        }
        /// <summary>
        /// the table that will display the flight details
        /// </summary>
        private void LoadFlightList()
        {
            lvwFlight.Items.Clear();

            var service = new FlightService();
            var list = service.GetAllFlights();
            foreach (var flight in list)
            {
                ListViewItem item = new ListViewItem(flight.Departure);
                item.SubItems.Add(flight.Destination);
                item.SubItems.Add(flight.DepartureDate.ToShortDateString());
                item.SubItems.Add(DateTime.Today.Add(flight.Time).ToString("hh\\:mm tt"));

                lvwFlight.Items.Add(item);
            }
        }
        /// <summary>
        /// adding flight details to the list   
        /// </summary>
        private void AddFlight()
        {
            FlightModel model = new FlightModel
            {
                Departure = cbDeparture.Text,
                Destination = cbDestination.Text,
                DepartureDate = dtpDeparture.Value,
                DestinationDate = dtpDestination.Value, 
                Time = dtpTime.Value.TimeOfDay
            };

            var service = new FlightService();
            service.AddFlight(model);
            LoadFlightList();
            ClearInputFields(); 
        }

        /// <summary>
        /// Add Input Fields
        /// </summary>
        private void ClearInputFields()
        {
            cbDeparture.Text = "";
            cbDestination.Text = "";
            dtpDeparture.Value = DateTime.Now;
            dtpDestination.Value = DateTime.Now;
            dtpTime.Value = DateTime.Now;
        }

        /// <summary>
        /// button click event handler for clearing input fields    
        /// </summary>
        private void btn_clear_Click(object sender, EventArgs e)
        {
            cbDeparture.Text = "";
            cbDestination.Text = "";
            dtpDeparture.Value = DateTime.Now;
            dtpDestination.Value = DateTime.Now;
            dtpTime.Value = DateTime.Now;
            dtpTo.Value = DateTime.Now;
        }
        /// <summary>
        /// view flight details
        /// </summary>
        private ListView GetLvwFlight()
        {
            return lvwFlight;
        }

        private void GetFlightInfo(ListView lvwFlight)
        {
            if (lvwFlight.SelectedIndices.Count == 0)
            {
                MessageBox.Show("Error: No flight selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var service = new FlightService();
            var flightList = service.GetAllFlights();
            var flight = flightList[lvwFlight.SelectedIndices[0]];

            string timeString = DateTime.Today.Add(flight.Time).ToString("hh\\:mm tt");

            string toTimeString = "";
            if (flight.GetType().GetProperty("ToTime") != null)
            {
                var toTime = (TimeSpan)flight.GetType().GetProperty("ToTime").GetValue(flight);
                toTimeString = " - " + DateTime.Today.Add(toTime).ToString("hh\\:mm tt");
            }

            MessageBox.Show($"Departure: {flight.Departure}\n" +
                $"Destination: {flight.Destination}\n" +
                $"Departure Date: {flight.DepartureDate.ToShortDateString()}\n" +
                $"Destination Date: {flight.DestinationDate.ToShortDateString()}\n" +
                $"Time: {timeString}{toTimeString}");
        }
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            GetFlightInfo(GetLvwFlight());
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// button click event handler for editing flight details
        /// </summary>
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lvwFlight.SelectedIndices.Count == 0)
            {
                MessageBox.Show("Error: No flight selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int idx = lvwFlight.SelectedIndices[0];
            var service = new FlightService();
            var flightList = service.GetAllFlights();
            var flight = flightList[idx];

            cbDeparture.Text = flight.Departure;
            cbDestination.Text = flight.Destination;
            dtpDeparture.Value = flight.DepartureDate;
            dtpDestination.Value = flight.DestinationDate;
            dtpTime.Value = dtpTime.Value.Date + flight.Time;
            dtpTo.Value = dtpTo.Value.Date + flight.ToTime;

            flightList.RemoveAt(idx);
            LoadFlightList();
        }
        /// <summary>
        /// button click event handler for deleting flight details
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lvwFlight.SelectedIndices.Count == 0)
            {
                MessageBox.Show("Error: No flight selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int idx = lvwFlight.SelectedIndices[0];
            var service = new FlightService();
            var flightList = service.GetAllFlights();
            var flight = flightList[idx];

            service.DeleteFlight(flight.Id);

            LoadFlightList();
            MessageBox.Show("Flight deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void a(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// button click to form 2 user form
        /// </summary>
        private void btnNext_Click(object sender, EventArgs e)
        {
            User secondForm = new User();
            secondForm.Show();
            this.Hide();
        }
        /// <summary>
        /// button click to log out and return to login form
        /// </summary>
        private void btnLogOut_Click(object sender, EventArgs e)
        {
            LogIn loginForm = new LogIn();
            loginForm.Show();
            this.Hide();
        }
    }
}
