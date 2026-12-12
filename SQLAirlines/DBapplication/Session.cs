using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace DBapplication
{
    // Who is logged in right now. Any form can read it, for example
    // Session.EmployeeID ("My duties") or Session.PassengerID ("My bookings").
    public static class Session
    {
        public static string Username;
        public static string Role;          // Admin, FlightOpsManager, GroundStaff, Passenger
        public static string FullName;
        public static int PassengerID;      // 0 if the user is not a passenger
        public static int EmployeeID;       // 0 if the user is not an employee

        public static void Start(DataRow row)
        {
            Username = row["Username"].ToString();
            Role = row["Role"].ToString();
            FullName = row["FullName"].ToString();

            if (row["PassengerID"] == DBNull.Value)
                PassengerID = 0;
            else
                PassengerID = Convert.ToInt32(row["PassengerID"]);

            if (row["EmployeeID"] == DBNull.Value)
                EmployeeID = 0;
            else
                EmployeeID = Convert.ToInt32(row["EmployeeID"]);
        }

        public static void End()
        {
            Username = null;
            Role = null;
            FullName = null;
            PassengerID = 0;
            EmployeeID = 0;
        }
    }
}
