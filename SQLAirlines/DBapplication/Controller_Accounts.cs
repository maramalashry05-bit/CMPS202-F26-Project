using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace DBapplication
{
    // Member A: accounts (user support) and airport setup for the administrator.
    public partial class Controller
    {
        // SQL that turns a password parameter into the stored SHA-256 hash.
        // CAST to varchar so the result matches the hashes made in CreateDB.sql.
        private string Hash(string paramName)
        {
            return "CONVERT(varchar(64), HASHBYTES('SHA2_256', CAST(" + paramName + " AS varchar(128))), 2)";
        }

        // =============================================================
        // Accounts
        // =============================================================

        // Returns one row (Username, Role, PassengerID, EmployeeID, FullName),
        // or null if the username/password is wrong or the account is deactivated.
        public DataTable Login(string username, string password)
        {
            string query = "SELECT u.Username, u.Role, u.PassengerID, u.EmployeeID, "
                         + "COALESCE(p.FirstName + ' ' + p.LastName, e.FirstName + ' ' + e.LastName) AS FullName "
                         + "FROM UserAccount u "
                         + "LEFT JOIN Passenger p ON p.PassengerID = u.PassengerID "
                         + "LEFT JOIN Employee e ON e.EmployeeID = u.EmployeeID "
                         + "WHERE u.Username = @Username AND u.AccountStatus = 'Active' "
                         + "AND u.PasswordHash = " + Hash("@Password") + ";";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Username", username);
            Parameters.Add("@Password", password);
            return dbMan.ExecuteReader(query, Parameters);
        }

        // A passenger creates their own profile and account (one transaction).
        // If the passport is already in the system (booked earlier by someone else),
        // the account is attached to that passenger.
        // Returns > 0 on success, 0 on failure (read LastError).
        public int SignUpPassenger(string username, string password, string firstName, string lastName,
                                   string passport, string nationality, DateTime dateOfBirth,
                                   string email, string phone)
        {
            string query = "SET XACT_ABORT ON; "
                         + "BEGIN TRANSACTION; "
                         + "IF EXISTS (SELECT 1 FROM UserAccount WHERE Username = @Username) "
                         + "    THROW 50001, 'This username is already taken.', 1; "
                         + "DECLARE @PID int = (SELECT PassengerID FROM Passenger WHERE PassportNumber = @Passport); "
                         + "IF @PID IS NOT NULL AND EXISTS (SELECT 1 FROM UserAccount WHERE PassengerID = @PID) "
                         + "    THROW 50002, 'An account already exists for this passport number.', 1; "
                         + "IF @PID IS NULL "
                         + "BEGIN "
                         + "    INSERT INTO Passenger(FirstName, LastName, PassportNumber, Nationality, DateOfBirth, Email, Phone) "
                         + "    VALUES (@FirstName, @LastName, @Passport, @Nationality, @DateOfBirth, @Email, @Phone); "
                         + "    SET @PID = SCOPE_IDENTITY(); "
                         + "END "
                         + "INSERT INTO UserAccount(Username, PasswordHash, Role, PassengerID) "
                         + "VALUES (@Username, " + Hash("@Password") + ", 'Passenger', @PID); "
                         + "COMMIT;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Username", username);
            Parameters.Add("@Password", password);
            Parameters.Add("@FirstName", firstName);
            Parameters.Add("@LastName", lastName);
            Parameters.Add("@Passport", passport);
            Parameters.Add("@Nationality", nationality);
            Parameters.Add("@DateOfBirth", dateOfBirth);
            Parameters.Add("@Email", email == "" ? null : email);
            Parameters.Add("@Phone", phone == "" ? null : phone);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // Returns 1 if the password was changed, 0 if the current password is wrong.
        public int ChangePassword(string username, string oldPassword, string newPassword)
        {
            string query = "UPDATE UserAccount SET PasswordHash = " + Hash("@NewPassword") + " "
                         + "WHERE Username = @Username AND PasswordHash = " + Hash("@OldPassword") + ";";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Username", username);
            Parameters.Add("@OldPassword", oldPassword);
            Parameters.Add("@NewPassword", newPassword);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // The administrator creates a new employee and their account together.
        // role: Admin, FlightOpsManager or GroundStaff (this is how admins create other admins).
        public int CreateStaffAccount(string firstName, string lastName, string jobTitle, string department,
                                      decimal salary, DateTime hireDate,
                                      string username, string password, string role)
        {
            string query = "SET XACT_ABORT ON; "
                         + "BEGIN TRANSACTION; "
                         + "IF EXISTS (SELECT 1 FROM UserAccount WHERE Username = @Username) "
                         + "    THROW 50001, 'This username is already taken.', 1; "
                         + "INSERT INTO Employee(FirstName, LastName, JobTitle, Department, Salary, HireDate) "
                         + "VALUES (@FirstName, @LastName, @JobTitle, @Department, @Salary, @HireDate); "
                         + "DECLARE @EID int = SCOPE_IDENTITY(); "
                         + "INSERT INTO UserAccount(Username, PasswordHash, Role, EmployeeID) "
                         + "VALUES (@Username, " + Hash("@Password") + ", @Role, @EID); "
                         + "COMMIT;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@FirstName", firstName);
            Parameters.Add("@LastName", lastName);
            Parameters.Add("@JobTitle", jobTitle);
            Parameters.Add("@Department", department);
            Parameters.Add("@Salary", salary);
            Parameters.Add("@HireDate", hireDate);
            Parameters.Add("@Username", username);
            Parameters.Add("@Password", password);
            Parameters.Add("@Role", role);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // All accounts with the owner's name, for the administrator.
        public DataTable GetAllAccounts()
        {
            string query = "SELECT u.Username, "
                         + "COALESCE(p.FirstName + ' ' + p.LastName, e.FirstName + ' ' + e.LastName) AS [Full Name], "
                         + "u.Role, u.AccountStatus AS [Status], u.CreatedAt AS [Created] "
                         + "FROM UserAccount u "
                         + "LEFT JOIN Passenger p ON p.PassengerID = u.PassengerID "
                         + "LEFT JOIN Employee e ON e.EmployeeID = u.EmployeeID "
                         + "ORDER BY u.Role, u.Username;";
            return dbMan.ExecuteReader(query);
        }

        // status: 'Active' or 'Deactivated'. The form stops admins from deactivating themselves.
        public int SetAccountStatus(string username, string status)
        {
            string query = "UPDATE UserAccount SET AccountStatus = @Status WHERE Username = @Username;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Status", status);
            Parameters.Add("@Username", username);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // =============================================================
        // Airport setup (administrator)
        // =============================================================

        public DataTable GetTerminals()
        {
            string query = "SELECT TerminalID, TerminalName, Capacity, ParkingHourlyRate FROM Terminal ORDER BY TerminalName;";
            return dbMan.ExecuteReader(query);
        }

        public int AddTerminal(string name, int capacity, decimal parkingHourlyRate)
        {
            string query = "INSERT INTO Terminal(TerminalName, Capacity, ParkingHourlyRate) "
                         + "VALUES (@Name, @Capacity, @Rate);";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Name", name);
            Parameters.Add("@Capacity", capacity);
            Parameters.Add("@Rate", parkingHourlyRate);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        public int UpdateParkingRate(int terminalID, decimal parkingHourlyRate)
        {
            string query = "UPDATE Terminal SET ParkingHourlyRate = @Rate WHERE TerminalID = @TerminalID;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Rate", parkingHourlyRate);
            Parameters.Add("@TerminalID", terminalID);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // HallDisplay is what a ComboBox shows, e.g. "Terminal 2 - Hall E (Mixed)"
        public DataTable GetHalls()
        {
            string query = "SELECT h.HallID, h.HallName, h.HallType, t.TerminalName, "
                         + "t.TerminalName + ' - ' + h.HallName + ' (' + h.HallType + ')' AS HallDisplay "
                         + "FROM Hall h JOIN Terminal t ON t.TerminalID = h.TerminalID "
                         + "ORDER BY t.TerminalName, h.HallName;";
            return dbMan.ExecuteReader(query);
        }

        public int AddHall(string name, string hallType, int terminalID)
        {
            string query = "INSERT INTO Hall(HallName, HallType, TerminalID) VALUES (@Name, @Type, @TerminalID);";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Name", name);
            Parameters.Add("@Type", hallType);
            Parameters.Add("@TerminalID", terminalID);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // Member A check (hall type): gates only in Departure or Mixed halls
        public DataTable GetHallsForGates()
        {
            string query = "SELECT h.HallID, t.TerminalName + ' - ' + h.HallName + ' (' + h.HallType + ')' AS HallDisplay "
                         + "FROM Hall h JOIN Terminal t ON t.TerminalID = h.TerminalID "
                         + "WHERE h.HallType IN ('Departure', 'Mixed') "
                         + "ORDER BY t.TerminalName, h.HallName;";
            return dbMan.ExecuteReader(query);
        }

        // Member A check (hall type): carousels only in Arrival or Mixed halls
        public DataTable GetHallsForCarousels()
        {
            string query = "SELECT h.HallID, t.TerminalName + ' - ' + h.HallName + ' (' + h.HallType + ')' AS HallDisplay "
                         + "FROM Hall h JOIN Terminal t ON t.TerminalID = h.TerminalID "
                         + "WHERE h.HallType IN ('Arrival', 'Mixed') "
                         + "ORDER BY t.TerminalName, h.HallName;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetGates()
        {
            string query = "SELECT g.GateID, g.GateCode AS [Gate], t.TerminalName AS [Terminal], "
                         + "h.HallName AS [Hall], g.GateStatus AS [Status] "
                         + "FROM Gate g JOIN Hall h ON h.HallID = g.HallID "
                         + "JOIN Terminal t ON t.TerminalID = h.TerminalID "
                         + "ORDER BY g.GateCode;";
            return dbMan.ExecuteReader(query);
        }

        // The hall type is checked again here, in case a wrong hall is sent.
        public int AddGate(string gateCode, int hallID)
        {
            string query = "IF EXISTS (SELECT 1 FROM Hall WHERE HallID = @HallID AND HallType = 'Arrival') "
                         + "    THROW 50010, 'A gate can only be placed in a Departure or Mixed hall.', 1; "
                         + "INSERT INTO Gate(GateCode, HallID) VALUES (@GateCode, @HallID);";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@GateCode", gateCode);
            Parameters.Add("@HallID", hallID);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        public DataTable GetCarousels()
        {
            string query = "SELECT c.CarouselID, c.CarouselNumber AS [Carousel], t.TerminalName AS [Terminal], "
                         + "h.HallName AS [Hall], c.CarouselStatus AS [Status] "
                         + "FROM BaggageCarousel c JOIN Hall h ON h.HallID = c.HallID "
                         + "JOIN Terminal t ON t.TerminalID = h.TerminalID "
                         + "ORDER BY c.CarouselNumber;";
            return dbMan.ExecuteReader(query);
        }

        public int AddCarousel(int carouselNumber, int hallID)
        {
            string query = "IF EXISTS (SELECT 1 FROM Hall WHERE HallID = @HallID AND HallType = 'Departure') "
                         + "    THROW 50011, 'A carousel can only be placed in an Arrival or Mixed hall.', 1; "
                         + "INSERT INTO BaggageCarousel(CarouselNumber, HallID) VALUES (@Number, @HallID);";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Number", carouselNumber);
            Parameters.Add("@HallID", hallID);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // AirportDisplay is what a ComboBox shows, e.g. "Dubai (DXB)". Members B and C use it too.
        public DataTable GetAirports()
        {
            string query = "SELECT AirportCode, AirportName, City, Country, "
                         + "City + ' (' + AirportCode + ')' AS AirportDisplay "
                         + "FROM Airport ORDER BY City;";
            return dbMan.ExecuteReader(query);
        }

        public int AddAirport(string code, string name, string city, string country)
        {
            string query = "INSERT INTO Airport(AirportCode, AirportName, City, Country) "
                         + "VALUES (@Code, @Name, @City, @Country);";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Code", code.ToUpper());
            Parameters.Add("@Name", name);
            Parameters.Add("@City", city);
            Parameters.Add("@Country", country);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // =============================================================
        // Edit a staff account (ER report: the admin can create, edit and deactivate staff accounts)
        // =============================================================

        // One row: Username, Role, EmployeeID, FirstName, LastName, JobTitle, Department, Salary, HireDate.
        // null for a passenger account (those are edited by the passenger, not here).
        public DataTable GetStaffAccount(string username)
        {
            string query = "SELECT u.Username, u.Role, e.EmployeeID, e.FirstName, e.LastName, "
                         + "e.JobTitle, e.Department, e.Salary, e.HireDate "
                         + "FROM UserAccount u JOIN Employee e ON e.EmployeeID = u.EmployeeID "
                         + "WHERE u.Username = @Username;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Username", username);
            return dbMan.ExecuteReader(query, Parameters);
        }

        // Updates the employee's details and the account's role in one transaction.
        // The last active admin cannot lose the Admin role, so the system always keeps one admin.
        public int UpdateStaffAccount(string username, string firstName, string lastName, string jobTitle,
                                      string department, decimal salary, string role)
        {
            string query = "SET XACT_ABORT ON; "
                         + "BEGIN TRANSACTION; "
                         + "IF @Role <> 'Admin' AND EXISTS (SELECT 1 FROM UserAccount WHERE Username = @Username AND Role = 'Admin') "
                         + "   AND NOT EXISTS (SELECT 1 FROM UserAccount WHERE Role = 'Admin' AND AccountStatus = 'Active' AND Username <> @Username) "
                         + "    THROW 50020, 'This is the only active admin, so the role cannot change.', 1; "
                         + "UPDATE e SET FirstName = @FirstName, LastName = @LastName, JobTitle = @JobTitle, "
                         + "Department = @Department, Salary = @Salary "
                         + "FROM Employee e JOIN UserAccount u ON u.EmployeeID = e.EmployeeID "
                         + "WHERE u.Username = @Username; "
                         + "UPDATE UserAccount SET Role = @Role WHERE Username = @Username AND EmployeeID IS NOT NULL; "
                         + "COMMIT;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Username", username);
            Parameters.Add("@FirstName", firstName);
            Parameters.Add("@LastName", lastName);
            Parameters.Add("@JobTitle", jobTitle);
            Parameters.Add("@Department", department);
            Parameters.Add("@Salary", salary);
            Parameters.Add("@Role", role);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // =============================================================
        // Member A detailed report (goes on Member D's reports screen)
        // =============================================================

        public DataTable ReportAccountsByRole()
        {
            string query = "SELECT Role, "
                         + "SUM(CASE WHEN AccountStatus = 'Active' THEN 1 ELSE 0 END) AS [Active], "
                         + "SUM(CASE WHEN AccountStatus = 'Deactivated' THEN 1 ELSE 0 END) AS [Deactivated], "
                         + "COUNT(*) AS [Total] "
                         + "FROM UserAccount GROUP BY Role ORDER BY Role;";
            return dbMan.ExecuteReader(query);
        }
    }
}
