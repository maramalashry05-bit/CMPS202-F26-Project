using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace DBapplication
{
    // Member B: flight operations (Flight Operations Manager).
    // The rules are also checked in the database by the triggers in
    // Database/MemberB_Flights.sql, so a wrong value is refused even if a form misses it.
    public partial class Controller
    {
        // Columns shown in grids look like "Departs", "Gate"... ; ID columns are hidden by the forms.

        // =============================================================
        // Airlines
        // =============================================================

        // AirlineDisplay is what a ComboBox shows, e.g. "EgyptAir (MS)"
        public DataTable GetAirlines()
        {
            string query = "SELECT AirlineCode AS [Code], AirlineName AS [Airline], Country, "
                         + "ExcessBaggageRatePerKg AS [Excess baggage / kg], "
                         + "AirlineName + ' (' + AirlineCode + ')' AS AirlineDisplay "
                         + "FROM Airline ORDER BY AirlineName;";
            return dbMan.ExecuteReader(query);
        }

        public int AddAirline(string code, string name, string country, decimal excessRatePerKg)
        {
            string query = "IF EXISTS (SELECT 1 FROM Airline WHERE AirlineCode = @Code) "
                         + "    THROW 50201, 'An airline with this code already exists.', 1; "
                         + "IF EXISTS (SELECT 1 FROM Airline WHERE AirlineName = @Name) "
                         + "    THROW 50202, 'An airline with this name already exists.', 1; "
                         + "INSERT INTO Airline(AirlineCode, AirlineName, Country, ExcessBaggageRatePerKg) "
                         + "VALUES (@Code, @Name, @Country, @Rate);";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Code", code.ToUpper());
            Parameters.Add("@Name", name);
            Parameters.Add("@Country", country);
            Parameters.Add("@Rate", excessRatePerKg);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        public int UpdateExcessBaggageRate(string airlineCode, decimal excessRatePerKg)
        {
            string query = "UPDATE Airline SET ExcessBaggageRatePerKg = @Rate WHERE AirlineCode = @Code;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Rate", excessRatePerKg);
            Parameters.Add("@Code", airlineCode);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // =============================================================
        // Aircraft
        // =============================================================

        // airlineCode = null shows every airline's aircraft
        public DataTable GetAircraft(string airlineCode)
        {
            string query = "SELECT ac.RegistrationNo AS [Registration], ac.Model, ac.SeatingCapacity AS [Seats], "
                         + "ac.AircraftStatus AS [Status], al.AirlineName AS [Airline], "
                         + "(SELECT COUNT(*) FROM FlightInstance fi WHERE fi.RegistrationNo = ac.RegistrationNo "
                         + " AND fi.FlightDate >= CAST(GETDATE() AS date) AND fi.FlightStatus NOT IN ('Cancelled','Landed')) AS [Upcoming flights] "
                         + "FROM Aircraft ac JOIN Airline al ON al.AirlineCode = ac.AirlineCode "
                         + "WHERE (@Airline IS NULL OR ac.AirlineCode = @Airline) "
                         + "ORDER BY al.AirlineName, ac.RegistrationNo;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Airline", airlineCode);
            return dbMan.ExecuteReader(query, Parameters);
        }

        // Active aircraft of one airline, for "generate flights" and "assign aircraft"
        public DataTable GetActiveAircraftOfAirline(string airlineCode)
        {
            string query = "SELECT RegistrationNo, "
                         + "RegistrationNo + ' - ' + Model + ' (' + CAST(SeatingCapacity AS varchar(5)) + ' seats)' AS AircraftDisplay "
                         + "FROM Aircraft WHERE AirlineCode = @Airline AND AircraftStatus = 'Active' "
                         + "ORDER BY Model, RegistrationNo;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Airline", airlineCode);
            return dbMan.ExecuteReader(query, Parameters);
        }

        public int AddAircraft(string registrationNo, string model, int seats, string airlineCode)
        {
            string query = "IF EXISTS (SELECT 1 FROM Aircraft WHERE RegistrationNo = @Reg) "
                         + "    THROW 50211, 'An aircraft with this registration already exists.', 1; "
                         + "INSERT INTO Aircraft(RegistrationNo, Model, SeatingCapacity, AirlineCode) "
                         + "VALUES (@Reg, @Model, @Seats, @Airline);";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Reg", registrationNo.ToUpper());
            Parameters.Add("@Model", model);
            Parameters.Add("@Seats", seats);
            Parameters.Add("@Airline", airlineCode);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // status: Active, Maintenance or Retired.
        // An aircraft that still has upcoming flights cannot leave service.
        public int SetAircraftStatus(string registrationNo, string status)
        {
            string query = "IF @Status <> 'Active' AND EXISTS (SELECT 1 FROM FlightInstance "
                         + "    WHERE RegistrationNo = @Reg AND FlightDate >= CAST(GETDATE() AS date) "
                         + "    AND FlightStatus NOT IN ('Cancelled','Landed','Departed')) "
                         + "    THROW 50212, 'This aircraft still has upcoming flights. Give those flights another aircraft first.', 1; "
                         + "UPDATE Aircraft SET AircraftStatus = @Status WHERE RegistrationNo = @Reg;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Status", status);
            Parameters.Add("@Reg", registrationNo);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // =============================================================
        // Flight schedules (recurring flights)
        // =============================================================

        // Days are stored as 1 = Saturday ... 7 = Friday
        public static readonly string[] DayNames = { "Sat", "Sun", "Mon", "Tue", "Wed", "Thu", "Fri" };

        private string DaysListSql(string flightNumberColumn)
        {
            return "ISNULL(STUFF((SELECT ', ' + CASE sod.DayNumber WHEN 1 THEN 'Sat' WHEN 2 THEN 'Sun' WHEN 3 THEN 'Mon' "
                 + "WHEN 4 THEN 'Tue' WHEN 5 THEN 'Wed' WHEN 6 THEN 'Thu' ELSE 'Fri' END "
                 + "FROM ScheduleOperatingDay sod WHERE sod.FlightNumber = " + flightNumberColumn + " "
                 + "ORDER BY sod.DayNumber FOR XML PATH('')), 1, 2, ''), '')";
        }

        public DataTable GetSchedules()
        {
            string query = "SELECT fs.FlightNumber AS [Flight], al.AirlineName AS [Airline], "
                         + "o.City + ' (' + fs.OriginCode + ')' AS [From], d.City + ' (' + fs.DestinationCode + ')' AS [To], "
                         + "CONVERT(varchar(5), fs.ScheduledDepartureTime, 108) AS [Departs], "
                         + "CONVERT(varchar(5), fs.ScheduledArrivalTime, 108) AS [Arrives], "
                         + DaysListSql("fs.FlightNumber") + " AS [Days], "
                         + "fs.AirlineCode, fs.OriginCode, fs.DestinationCode, "
                         + "fs.ScheduledDepartureTime, fs.ScheduledArrivalTime "
                         + "FROM FlightSchedule fs "
                         + "JOIN Airline al ON al.AirlineCode = fs.AirlineCode "
                         + "JOIN Airport o ON o.AirportCode = fs.OriginCode "
                         + "JOIN Airport d ON d.AirportCode = fs.DestinationCode "
                         + "ORDER BY fs.FlightNumber;";
            return dbMan.ExecuteReader(query);
        }

        // For ComboBoxes: "MS911  Cairo to Dubai"
        public DataTable GetScheduleList()
        {
            string query = "SELECT fs.FlightNumber, fs.AirlineCode, "
                         + "fs.FlightNumber + '   ' + o.City + ' to ' + d.City AS FlightDisplay, "
                         + DaysListSql("fs.FlightNumber") + " AS DaysText "
                         + "FROM FlightSchedule fs "
                         + "JOIN Airport o ON o.AirportCode = fs.OriginCode "
                         + "JOIN Airport d ON d.AirportCode = fs.DestinationCode "
                         + "ORDER BY fs.FlightNumber;";
            return dbMan.ExecuteReader(query);
        }

        public List<int> GetScheduleDays(string flightNumber)
        {
            string query = "SELECT DayNumber FROM ScheduleOperatingDay WHERE FlightNumber = @FN ORDER BY DayNumber;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@FN", flightNumber);
            DataTable dt = dbMan.ExecuteReader(query, Parameters);

            List<int> days = new List<int>();
            if (dt != null)
                foreach (DataRow row in dt.Rows)
                    days.Add(Convert.ToInt32(row["DayNumber"]));
            return days;
        }

        // SQL that replaces a flight's operating days. Day numbers come from the form's
        // check boxes (1..7), never from typed text, so they are safe to put in the query.
        private string SaveDaysSql(List<int> days)
        {
            string sql = "DELETE FROM ScheduleOperatingDay WHERE FlightNumber = @FN; ";
            List<string> rows = new List<string>();
            foreach (int day in days)
                if (day >= 1 && day <= 7)
                    rows.Add("(@FN, " + day + ")");
            if (rows.Count > 0)
                sql += "INSERT INTO ScheduleOperatingDay(FlightNumber, DayNumber) VALUES " + string.Join(", ", rows) + "; ";
            return sql;
        }

        public int AddSchedule(string flightNumber, string airlineCode, string originCode, string destinationCode,
                               TimeSpan departure, TimeSpan arrival, List<int> days)
        {
            string query = "SET XACT_ABORT ON; "
                         + "BEGIN TRANSACTION; "
                         + "IF EXISTS (SELECT 1 FROM FlightSchedule WHERE FlightNumber = @FN) "
                         + "    THROW 50221, 'A flight with this number already exists.', 1; "
                         + "INSERT INTO FlightSchedule(FlightNumber, ScheduledDepartureTime, ScheduledArrivalTime, "
                         + "AirlineCode, OriginCode, DestinationCode) "
                         + "VALUES (@FN, @Dep, @Arr, @Airline, @Origin, @Dest); "
                         + SaveDaysSql(days)
                         + "COMMIT;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@FN", flightNumber.ToUpper());
            Parameters.Add("@Dep", departure);
            Parameters.Add("@Arr", arrival);
            Parameters.Add("@Airline", airlineCode);
            Parameters.Add("@Origin", originCode);
            Parameters.Add("@Dest", destinationCode);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // Only the times and operating days can change; the number, airline and route are the flight's identity.
        // Flights already generated keep their dates.
        public int UpdateSchedule(string flightNumber, TimeSpan departure, TimeSpan arrival, List<int> days)
        {
            string query = "SET XACT_ABORT ON; "
                         + "BEGIN TRANSACTION; "
                         + "UPDATE FlightSchedule SET ScheduledDepartureTime = @Dep, ScheduledArrivalTime = @Arr "
                         + "WHERE FlightNumber = @FN; "
                         + SaveDaysSql(days)
                         + "COMMIT;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@FN", flightNumber);
            Parameters.Add("@Dep", departure);
            Parameters.Add("@Arr", arrival);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        public int DeleteSchedule(string flightNumber)
        {
            string query = "IF EXISTS (SELECT 1 FROM FlightInstance WHERE FlightNumber = @FN) "
                         + "    THROW 50222, 'This flight already has dated flights, so it cannot be deleted.', 1; "
                         + "DELETE FROM FlightSchedule WHERE FlightNumber = @FN;";   // its days are deleted by ON DELETE CASCADE

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@FN", flightNumber);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // =============================================================
        // Dated flights (flight instances)
        // =============================================================

        // Returns how many flights were created, or -1 on error (read LastError).
        public int GenerateFlights(string flightNumber, DateTime fromDate, DateTime toDate, string registrationNo)
        {
            string query = "EXEC GenerateFlightInstances @FN, @From, @To, @Reg;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@FN", flightNumber);
            Parameters.Add("@From", fromDate.Date);
            Parameters.Add("@To", toDate.Date);
            Parameters.Add("@Reg", registrationNo);
            object result = dbMan.ExecuteScalar(query, Parameters);
            if (result == null || result == DBNull.Value)
                return -1;
            return Convert.ToInt32(result);
        }

        // direction: "All", "Departures" (from Cairo) or "Arrivals" (to Cairo).
        // flightNumber = null means every flight.
        public DataTable GetFlightInstances(DateTime fromDate, DateTime toDate, string direction, string flightNumber)
        {
            string query = "SELECT InstanceID, FlightNumber AS [Flight], "
                         + "CONVERT(varchar(10), FlightDate, 120) AS [Date], AirlineName AS [Airline], "
                         + "OriginCity + ' - ' + DestinationCity AS [Route], "
                         + "CONVERT(varchar(5), ScheduledDeparture, 108) AS [Departs], "
                         + "CONVERT(varchar(5), ScheduledArrival, 108) AS [Arrives], "
                         + "RegistrationNo + ' (' + Model + ')' AS [Aircraft], "
                         + "ISNULL(GateCode, CASE WHEN IsDeparture = 1 THEN 'none yet' ELSE '-' END) AS [Gate], "
                         + "FlightStatus AS [Status], IsDeparture, AirlineCode "
                         + "FROM FlightInstanceDetails "
                         + "WHERE FlightDate BETWEEN @From AND @To "
                         + "AND (@FN IS NULL OR FlightNumber = @FN) "
                         + "AND (@Dir = 'All' OR (@Dir = 'Departures' AND IsDeparture = 1) OR (@Dir = 'Arrivals' AND IsDeparture = 0)) "
                         + "ORDER BY ScheduledDeparture;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@From", fromDate.Date);
            Parameters.Add("@To", toDate.Date);
            Parameters.Add("@Dir", direction);
            Parameters.Add("@FN", flightNumber);
            return dbMan.ExecuteReader(query, Parameters);
        }

        // One row: ScheduledDeparture, ScheduledArrival, FlightStatus, IsDeparture, AirlineCode...
        public DataTable GetFlightDetails(int instanceID)
        {
            string query = "SELECT * FROM FlightInstanceDetails WHERE InstanceID = @ID;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@ID", instanceID);
            return dbMan.ExecuteReader(query, Parameters);
        }

        // Gates that can take this flight: in a Departure or Mixed hall, not under maintenance,
        // and not used by another flight departing within 60 minutes. The flight's own gate is included.
        public DataTable GetFreeGatesForFlight(int instanceID)
        {
            string query = "SELECT g.GateID, g.GateCode + '  (' + t.TerminalName + ', ' + h.HallName + ')' AS GateDisplay "
                         + "FROM Gate g "
                         + "JOIN Hall h ON h.HallID = g.HallID "
                         + "JOIN Terminal t ON t.TerminalID = h.TerminalID "
                         + "JOIN FlightInstanceDetails me ON me.InstanceID = @ID "
                         + "WHERE g.GateStatus <> 'Maintenance' AND h.HallType IN ('Departure','Mixed') "
                         + "AND NOT EXISTS (SELECT 1 FROM FlightInstanceDetails o "
                         + "    WHERE o.GateID = g.GateID AND o.InstanceID <> @ID AND o.FlightStatus <> 'Cancelled' "
                         + "    AND ABS(DATEDIFF(minute, o.ScheduledDeparture, me.ScheduledDeparture)) < 60) "
                         + "ORDER BY g.GateCode;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@ID", instanceID);
            return dbMan.ExecuteReader(query, Parameters);
        }

        private const string NotChangeableSql =
              "IF EXISTS (SELECT 1 FROM FlightInstance WHERE InstanceID = @ID "
            + "    AND FlightStatus IN ('Departed','Landed','Cancelled')) "
            + "    THROW 50231, 'This flight has already departed, landed or been cancelled, so it cannot be changed.', 1; ";

        public int AssignAircraft(int instanceID, string registrationNo)
        {
            string query = NotChangeableSql
                         + "UPDATE FlightInstance SET RegistrationNo = @Reg WHERE InstanceID = @ID;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@ID", instanceID);
            Parameters.Add("@Reg", registrationNo);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // gateID = null takes the gate away from the flight
        public int AssignGate(int instanceID, int? gateID)
        {
            string query = NotChangeableSql
                         + "UPDATE FlightInstance SET GateID = @Gate WHERE InstanceID = @ID;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@ID", instanceID);
            Parameters.Add("@Gate", gateID);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        public static readonly string[] FlightStatuses =
            { "Scheduled", "On Time", "Delayed", "Boarding", "Departed", "Landed", "Cancelled" };

        // Also moves the gate with the flight: Boarding makes the gate Occupied,
        // Departed or Cancelled frees it. Cancelling also removes the gate and the crew duties.
        public int UpdateFlightStatus(int instanceID, string status)
        {
            string query = "SET XACT_ABORT ON; "
                         + "BEGIN TRANSACTION; "
                         + "DECLARE @Old varchar(12), @Gate int, @IsDeparture int; "
                         + "SELECT @Old = FlightStatus, @Gate = GateID, @IsDeparture = IsDeparture "
                         + "FROM FlightInstanceDetails WHERE InstanceID = @ID; "
                         + "IF @Old IN ('Landed','Cancelled') "
                         + "    THROW 50241, 'A flight that has landed or been cancelled cannot change status.', 1; "
                         + "IF @Status = 'Boarding' AND @IsDeparture = 1 AND @Gate IS NULL "
                         + "    THROW 50242, 'Give this flight a gate before boarding.', 1; "
                         + "IF @Status = 'Landed' AND @Old NOT IN ('Departed') "
                         + "    THROW 50243, 'Only a flight that has departed can be marked as landed.', 1; "
                         + "IF @Status = 'Boarding' "
                         + "    UPDATE Gate SET GateStatus = 'Occupied' WHERE GateID = @Gate AND GateStatus = 'Available'; "
                         + "IF @Status IN ('Departed','Cancelled') "
                         + "    UPDATE Gate SET GateStatus = 'Available' WHERE GateID = @Gate AND GateStatus = 'Occupied'; "
                         + "IF @Status = 'Cancelled' "
                         + "    DELETE FROM CrewAssignment WHERE InstanceID = @ID; "
                         + "UPDATE FlightInstance SET FlightStatus = @Status, "
                         + "GateID = CASE WHEN @Status = 'Cancelled' THEN NULL ELSE GateID END "
                         + "WHERE InstanceID = @ID; "
                         + "COMMIT;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@ID", instanceID);
            Parameters.Add("@Status", status);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // =============================================================
        // Gate status
        // =============================================================

        public DataTable GetGatesWithNextFlight()
        {
            string query = "SELECT g.GateID, g.GateCode AS [Gate], t.TerminalName AS [Terminal], h.HallName AS [Hall], "
                         + "g.GateStatus AS [Status], "
                         + "(SELECT TOP 1 d.FlightNumber + ' at ' + CONVERT(varchar(16), d.ScheduledDeparture, 120) "
                         + " FROM FlightInstanceDetails d WHERE d.GateID = g.GateID "
                         + " AND d.FlightStatus NOT IN ('Departed','Landed','Cancelled') "
                         + " ORDER BY d.ScheduledDeparture) AS [Next flight] "
                         + "FROM Gate g JOIN Hall h ON h.HallID = g.HallID "
                         + "JOIN Terminal t ON t.TerminalID = h.TerminalID "
                         + "ORDER BY g.GateCode;";
            return dbMan.ExecuteReader(query);
        }

        // status: Available, Occupied or Maintenance
        public int SetGateStatus(int gateID, string status)
        {
            string query = "IF @Status = 'Maintenance' AND EXISTS (SELECT 1 FROM FlightInstanceDetails "
                         + "    WHERE GateID = @Gate AND FlightStatus NOT IN ('Departed','Landed','Cancelled')) "
                         + "    THROW 50251, 'This gate still has flights waiting to depart. Move them to another gate first.', 1; "
                         + "UPDATE Gate SET GateStatus = @Status WHERE GateID = @Gate;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Status", status);
            Parameters.Add("@Gate", gateID);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // =============================================================
        // Crew and ground staff duties (CrewAssignment)
        // =============================================================

        public DataTable GetStaffForDuties()
        {
            string query = "SELECT EmployeeID, FirstName + ' ' + LastName + ' - ' + JobTitle AS EmployeeDisplay "
                         + "FROM Employee "
                         + "WHERE Department IN ('Flight Crew', 'Ground Services', 'Baggage Services') "
                         + "ORDER BY Department, FirstName, LastName;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetCrewOfFlight(int instanceID)
        {
            string query = "SELECT ca.EmployeeID, e.FirstName + ' ' + e.LastName AS [Name], e.JobTitle AS [Job], "
                         + "ca.DutyRole AS [Duty], "
                         + "CONVERT(varchar(16), ca.ShiftStartTime, 120) AS [Shift starts], "
                         + "CONVERT(varchar(16), ca.ShiftEndTime, 120) AS [Shift ends] "
                         + "FROM CrewAssignment ca JOIN Employee e ON e.EmployeeID = ca.EmployeeID "
                         + "WHERE ca.InstanceID = @ID "
                         + "ORDER BY ca.ShiftStartTime, e.FirstName;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@ID", instanceID);
            return dbMan.ExecuteReader(query, Parameters);
        }

        public int AssignDuty(int employeeID, int instanceID, string dutyRole, DateTime shiftStart, DateTime shiftEnd)
        {
            string query = "IF EXISTS (SELECT 1 FROM FlightInstance WHERE InstanceID = @ID AND FlightStatus IN ('Landed','Cancelled')) "
                         + "    THROW 50261, 'This flight has landed or been cancelled.', 1; "
                         + "IF EXISTS (SELECT 1 FROM CrewAssignment WHERE EmployeeID = @Emp AND InstanceID = @ID) "
                         + "    THROW 50262, 'This employee is already assigned to this flight.', 1; "
                         + "INSERT INTO CrewAssignment(EmployeeID, InstanceID, DutyRole, ShiftStartTime, ShiftEndTime) "
                         + "VALUES (@Emp, @ID, @Role, @Start, @End);";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Emp", employeeID);
            Parameters.Add("@ID", instanceID);
            Parameters.Add("@Role", dutyRole);
            Parameters.Add("@Start", shiftStart);
            Parameters.Add("@End", shiftEnd);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        public int RemoveDuty(int employeeID, int instanceID)
        {
            string query = "DELETE FROM CrewAssignment WHERE EmployeeID = @Emp AND InstanceID = @ID;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Emp", employeeID);
            Parameters.Add("@ID", instanceID);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // =============================================================
        // Member B detailed report (goes on Member D's reports screen)
        // =============================================================

        // Punctuality per airline: a departure more than 15 minutes late counts as delayed.
        public DataTable ReportAirlinePunctuality(DateTime fromDate, DateTime toDate)
        {
            string query = "SELECT AirlineName AS [Airline], COUNT(*) AS [Flights], "
                         + "SUM(CASE WHEN FlightStatus = 'Cancelled' THEN 1 ELSE 0 END) AS [Cancelled], "
                         + "SUM(CASE WHEN ActualDepartureTime IS NOT NULL "
                         + "    AND DATEDIFF(minute, ScheduledDeparture, ActualDepartureTime) > 15 THEN 1 ELSE 0 END) AS [Delayed over 15 min], "
                         + "CAST(AVG(CASE WHEN ActualDepartureTime IS NOT NULL "
                         + "    THEN CAST(DATEDIFF(minute, ScheduledDeparture, ActualDepartureTime) AS decimal(8,1)) END) AS decimal(8,1)) AS [Average delay (min)], "
                         + "CAST(100.0 * SUM(CASE WHEN ActualDepartureTime IS NOT NULL "
                         + "    AND DATEDIFF(minute, ScheduledDeparture, ActualDepartureTime) <= 15 THEN 1 ELSE 0 END) "
                         + "    / NULLIF(SUM(CASE WHEN ActualDepartureTime IS NOT NULL THEN 1 ELSE 0 END), 0) AS decimal(5,1)) AS [On time %] "
                         + "FROM FlightInstanceDetails "
                         + "WHERE FlightDate BETWEEN @From AND @To "
                         + "GROUP BY AirlineName "
                         + "ORDER BY [On time %] DESC, AirlineName;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@From", fromDate.Date);
            Parameters.Add("@To", toDate.Date);
            return dbMan.ExecuteReader(query, Parameters);
        }
    }
}
