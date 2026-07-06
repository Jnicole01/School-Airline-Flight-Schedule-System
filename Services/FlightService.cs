/*
 * Project: Philippine Airlines Flight Schedule
 * File: FlightService.cs
 * Author: Janna Nicole Balhag  
 * Date: October 3, 2025
 * Description: Provides services for managing flight data, including CRUD operations
 * and search functionality, using a MySQL database.
 */
using MySql.Data.MySqlClient;
using PhilippineAirlineFlightSchedule.Models;
using System;
using System.Collections.Generic;

namespace PhilippineAirlineFlightSchedule.Services
{
    internal class FlightService
    {
        /// <summary>
        /// Connection to the Mysql Database    
        /// </summary>
        private string connectionString = "server=localhost;database=flight_schedule_db;uid=root;pwd=Jnbb020105;port=3306;";

        /// <summary>
        /// Adding data to the database
        /// </summary>
        public void AddFlight(FlightModel flight)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Connection error: " + ex.Message);
                    return;
                }

                string query = @"INSERT INTO flights 
                            (departure, destination, departure_date, destination_date, time, to_time)
                            VALUES (@departure, @destination, @depdate, @destdate, @time, @totime)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@departure", flight.Departure);
                    cmd.Parameters.AddWithValue("@destination", flight.Destination);
                    cmd.Parameters.AddWithValue("@depdate", flight.DepartureDate);
                    cmd.Parameters.AddWithValue("@destdate", flight.DestinationDate);
                    cmd.Parameters.AddWithValue("@time", flight.Time);
                    cmd.Parameters.AddWithValue("@totime", flight.ToTime);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Updating the Flight Data
        /// </summary>
        public void UpdateFlight(FlightModel flight)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Connection error: " + ex.Message);
                    return;
                }

                string query = @"UPDATE flights SET
                    departure=@departure,
                    destination=@destination,
                    departure_date=@depdate,
                    destination_date=@destdate,
                    time=@time,
                    to_time=@totime
                    WHERE id=@id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@departure", flight.Departure);
                    cmd.Parameters.AddWithValue("@destination", flight.Destination);
                    cmd.Parameters.AddWithValue("@depdate", flight.DepartureDate);
                    cmd.Parameters.AddWithValue("@destdate", flight.DestinationDate);
                    cmd.Parameters.AddWithValue("@time", flight.Time);
                    cmd.Parameters.AddWithValue("@totime", flight.ToTime);
                    cmd.Parameters.AddWithValue("@id", flight.Id);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Delete the Flight Data
        /// </summary>
        public void DeleteFlight(int id)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Connection error: " + ex.Message);
                    return;
                }

                string query = "DELETE FROM flights WHERE id=@id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Get all flights
        public List<FlightModel> GetAllFlights()
        {
            var flights = new List<FlightModel>();

            using (var conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Connection error: " + ex.Message);
                    return flights;
                }

                string query = "SELECT * FROM flights";
                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        flights.Add(new FlightModel
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Departure = reader["departure"].ToString(),
                            Destination = reader["destination"].ToString(),
                            DepartureDate = Convert.ToDateTime(reader["departure_date"]),
                            DestinationDate = Convert.ToDateTime(reader["destination_date"]),
                            Time = (TimeSpan)reader["time"],
                            ToTime = (TimeSpan)reader["to_time"]
                        });
                    }
                }
            }

            return flights;
        }

        // Search flights by keyword
        public List<FlightModel> SearchFlights(string keyword)
        {
            var flights = new List<FlightModel>();

            using (var conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Connection error: " + ex.Message);
                    return flights;
                }

                string query = @"SELECT * FROM flights
                 WHERE departure LIKE @kw
                    OR destination LIKE @kw";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            flights.Add(new FlightModel
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Departure = reader["departure"].ToString(),
                                Destination = reader["destination"].ToString(),
                                DepartureDate = Convert.ToDateTime(reader["departure_date"]),
                                DestinationDate = Convert.ToDateTime(reader["destination_date"]),
                                Time = (TimeSpan)reader["time"],
                                ToTime = (TimeSpan)reader["to_time"]
                            });
                        }
                    }
                }
            }

            return flights;
        }
        //summary
        // Add this static method to provide destination items
        //summary
        public static Dictionary<string, string> GetDestinationItems()
        {
            Dictionary<string, string> destinationItems = new Dictionary<string, string>();
            destinationItems.Add("select destination", "--SELECT DESTINATION--");
            destinationItems.Add("CEB", "Cebu");
            destinationItems.Add("DVO", "Davao");
            destinationItems.Add("ILO", "Iloilo");
            destinationItems.Add("PPS", "Puerto Princesa");
            destinationItems.Add("TAG", "Tagbilaran");
            return destinationItems;
        }
        //summary
        // Add this static method to provide departure items
        //summary
        public static Dictionary<string, string> GetDepartureItems()
        {
            Dictionary<string, string> departureItems = new Dictionary<string, string>();
            departureItems.Add("select departure", "--SELECT DEPARTURE--");
            departureItems.Add("MNL", "Manila");
            departureItems.Add("CEB", "Cebu");
            departureItems.Add("DVO", "Davao");
            departureItems.Add("ILO", "Iloilo");
            departureItems.Add("PPS", "Puerto Princesa");
            departureItems.Add("TAG", "Tagbilaran");
            return departureItems;
        }
    }
}
