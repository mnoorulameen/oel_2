using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Configuration;

namespace LifeLine.Models
{

    public class LifeLineDataContext
    {
        private readonly string _connectionString;

        public LifeLineDataContext()
        {
            _connectionString = ConfigurationManager
                .ConnectionStrings["LifeLineDBContext"].ConnectionString;
        }

        public List<Donor> Donors
        {
            get { return GetAllDonors(); }
        }

        private List<Donor> GetAllDonors()
        {
            var list = new List<Donor>();
            using (var con = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("SELECT * FROM Donors", con);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapDonor(reader));
                    }
                }
            }
            return list;
        }

        public Donor GetDonorById(int id)
        {
            using (var con = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("SELECT * FROM Donors WHERE DonorID = @id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read()) return MapDonor(reader);
                }
            }
            return null;
        }

        public void InsertDonor(Donor d)
        {
            using (var con = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand(@"
                    INSERT INTO Donors
                        (FullName, CNIC, DateOfBirth, Gender, Weight, Phone, Email,
                         City, Area, BloodGroup, LastDonated, TotalDonations, IsAvailable, Notes, RegisteredOn)
                    VALUES
                        (@FullName, @CNIC, @DateOfBirth, @Gender, @Weight, @Phone, @Email,
                         @City, @Area, @BloodGroup, @LastDonated, @TotalDonations, @IsAvailable, @Notes, @RegisteredOn)", con);

                cmd.Parameters.AddWithValue("@FullName", d.FullName);
                cmd.Parameters.AddWithValue("@CNIC", d.CNIC);
                cmd.Parameters.AddWithValue("@DateOfBirth", d.DateOfBirth);
                cmd.Parameters.AddWithValue("@Gender", d.Gender);
                cmd.Parameters.AddWithValue("@Weight", d.Weight);
                cmd.Parameters.AddWithValue("@Phone", d.Phone);
                cmd.Parameters.AddWithValue("@Email", (object)d.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@City", d.City);
                cmd.Parameters.AddWithValue("@Area", (object)d.Area ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BloodGroup", d.BloodGroup);
                cmd.Parameters.AddWithValue("@LastDonated", (object)d.LastDonated ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TotalDonations", d.TotalDonations);
                cmd.Parameters.AddWithValue("@IsAvailable", d.IsAvailable);
                cmd.Parameters.AddWithValue("@Notes", (object)d.Notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RegisteredOn", DateTime.Now);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateDonorAvailability(int donorId, bool isAvailable)
        {
            using (var con = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand(
                    "UPDATE Donors SET IsAvailable = @avail WHERE DonorID = @id", con);
                cmd.Parameters.AddWithValue("@avail", isAvailable);
                cmd.Parameters.AddWithValue("@id", donorId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Donor> SearchDonors(string bloodGroup, string city, bool availableOnly)
        {
            var list = new List<Donor>();
            using (var con = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM Donors WHERE 1=1";
                if (!string.IsNullOrEmpty(bloodGroup)) sql += " AND BloodGroup = @bg";
                if (!string.IsNullOrEmpty(city))       sql += " AND City = @city";
                if (availableOnly)                     sql += " AND IsAvailable = 1";
                sql += " ORDER BY FullName";

                var cmd = new SqlCommand(sql, con);
                if (!string.IsNullOrEmpty(bloodGroup)) cmd.Parameters.AddWithValue("@bg", bloodGroup);
                if (!string.IsNullOrEmpty(city))       cmd.Parameters.AddWithValue("@city", city);

                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) list.Add(MapDonor(reader));
                }
            }
            return list;
        }

        private Donor MapDonor(SqlDataReader reader)
        {
            return new Donor
            {
                DonorID        = (int)reader["DonorID"],
                FullName       = reader["FullName"].ToString(),
                CNIC           = reader["CNIC"].ToString(),
                DateOfBirth    = (DateTime)reader["DateOfBirth"],
                Gender         = reader["Gender"].ToString(),
                Weight         = (int)reader["Weight"],
                Phone          = reader["Phone"].ToString(),
                Email          = reader["Email"] as string,
                City           = reader["City"].ToString(),
                Area           = reader["Area"] as string,
                BloodGroup     = reader["BloodGroup"].ToString(),
                LastDonated    = reader["LastDonated"] as DateTime?,
                TotalDonations = (int)reader["TotalDonations"],
                IsAvailable    = (bool)reader["IsAvailable"],
                Notes          = reader["Notes"] as string,
                RegisteredOn   = (DateTime)reader["RegisteredOn"]
            };
        }


        public List<Drive> Drives
        {
            get { return GetAllDrives(); }
        }

        private List<Drive> GetAllDrives()
        {
            var list = new List<Drive>();
            using (var con = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("SELECT * FROM Drives ORDER BY DriveDate", con);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Drive
                        {
                            DriveID         = (int)reader["DriveID"],
                            Title           = reader["Title"].ToString(),
                            DriveDate       = (DateTime)reader["DriveDate"],
                            City            = reader["City"].ToString(),
                            Venue           = reader["Venue"].ToString(),
                            Organizer       = reader["Organizer"].ToString(),
                            DriveTime       = reader["DriveTime"].ToString(),
                            TargetUnits     = (int)reader["TargetUnits"],
                            RegisteredCount = (int)reader["RegisteredCount"]
                        });
                    }
                }
            }
            return list;
        }

        public void IncrementDriveRegistration(int driveId)
        {
            using (var con = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand(
                    "UPDATE Drives SET RegisteredCount = RegisteredCount + 1 WHERE DriveID = @id", con);
                cmd.Parameters.AddWithValue("@id", driveId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public void InsertEmergencyRequest(EmergencyRequest r)
        {
            using (var con = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand(@"
                    INSERT INTO EmergencyRequests
                        (PatientName, BloodGroup, UnitsRequired, Hospital, City, ContactNumber, Notes, RequestedOn, Status)
                    VALUES
                        (@PatientName, @BloodGroup, @UnitsRequired, @Hospital, @City, @ContactNumber, @Notes, @RequestedOn, @Status)", con);

                cmd.Parameters.AddWithValue("@PatientName", r.PatientName);
                cmd.Parameters.AddWithValue("@BloodGroup", r.BloodGroup);
                cmd.Parameters.AddWithValue("@UnitsRequired", r.UnitsRequired);
                cmd.Parameters.AddWithValue("@Hospital", r.Hospital);
                cmd.Parameters.AddWithValue("@City", r.City);
                cmd.Parameters.AddWithValue("@ContactNumber", r.ContactNumber);
                cmd.Parameters.AddWithValue("@Notes", (object)r.Notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RequestedOn", DateTime.Now);
                cmd.Parameters.AddWithValue("@Status", "Open");

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
