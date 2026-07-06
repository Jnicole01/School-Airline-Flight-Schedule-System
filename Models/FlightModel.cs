/*
 * Project: Philippine Airlines Flight Schedule
 * File: FlightModels.cs
 * Author: Janna Nicole Balhag  
 * Date: October 3, 2025
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhilippineAirlineFlightSchedule.Models
{
    internal class FlightModel
    {
        public int Id { get; set; }
        public string Departure { get; set; }
        public string Destination { get; set; }
        public DateTime DepartureDate { get; set; }
        public DateTime DestinationDate { get; set; }
        public TimeSpan Time { get; set; }
        public TimeSpan ToTime { get; set; }
    }
}
