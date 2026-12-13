using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace DBapplication
{
    // Member D: ground staff duties, baggage check-in and carousels, parking, and reports.
    // The rules are also checked in the database by TR_Baggage_Rules and the CHECK
    // constraints (Database/MemberD_Ground.sql), so a wrong value is refused even if a form misses it.
    public partial class Controller
    {
        // =============================================================
        // 1. My duties (ground staff and crew)
        // =============================================================

        // The employee's duties, newest first. Raw times are kept in hidden columns for the form.
        public DataTable GetMyDuties(int employeeID)
        {
            string query = "SELECT d.InstanceID, d.FlightNumber AS [Flight], CONVERT(varchar(10), d.FlightDate, 120) AS [Date], "
                         + "d.OriginCity + ' - ' + d.DestinationCity AS [Route], "
                         + "CONVERT(varchar(5), d.ScheduledDeparture, 108) AS [Departs], "
                         + "CONVERT(varchar(5), d.ScheduledArrival, 108) AS [Arrives], "
                         + "ISNULL(d.GateCode, '-') AS [Gate], ca.DutyRole AS [Duty], "
                         + "CONVERT(varchar(5), ca.ShiftStartTime, 108) + ' - ' + CONVERT(varchar(5), ca.ShiftEndTime, 108) AS [Shift], "
                         + "d.FlightStatus AS [Status], "
                         + "ISNULL(CONVERT(varchar(16), d.ActualDepartureTime, 120), '-') AS [Actual departure], "
                         + "ISNULL(CONVERT(varchar(16), d.ActualArrivalTime, 120), '-') AS [Actual arrival], "
                         + "d.ScheduledDeparture, d.ScheduledArrival, d.ActualDepartureTime, d.ActualArrivalTime "
                         + "FROM CrewAssignment ca "
                         + "JOIN FlightInstanceDetails d ON d.InstanceID = ca.InstanceID "
                         + "WHERE ca.EmployeeID = @Emp "
                         + "ORDER BY d.ScheduledDeparture DESC;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Emp", employeeID);
            return dbMan.ExecuteReader(query, Parameters);
        }

        // Checks shared by both "actual time" updates
        private const string OwnDutySql =
              "IF NOT EXISTS (SELECT 1 FROM CrewAssignment WHERE EmployeeID = @Emp AND InstanceID = @ID) "
            + "    THROW 50411, 'You can only record times for flights you are assigned to.', 1; "
            + "IF EXISTS (SELECT 1 FROM FlightInstance WHERE InstanceID = @ID AND FlightStatus = 'Cancelled') "
            + "    THROW 50412, 'This flight is cancelled.', 1; "
            + "IF @Time > DATEADD(minute, 5, GETDATE()) "
            + "    THROW 50413, 'An actual time cannot be in the future.', 1; ";

        // Marks the flight Departed (unless it has already landed) and frees its gate
        public int RecordActualDeparture(int employeeID, int instanceID, DateTime actualDeparture)
        {
            string query = "SET XACT_ABORT ON; "
                         + OwnDutySql
                         + "IF EXISTS (SELECT 1 FROM FlightInstance WHERE InstanceID = @ID "
                         + "    AND ActualArrivalTime IS NOT NULL AND ActualArrivalTime <= @Time) "
                         + "    THROW 50414, 'The departure must be before the actual arrival time already recorded.', 1; "
                         + "BEGIN TRANSACTION; "
                         + "UPDATE Gate SET GateStatus = 'Available' "
                         + "WHERE GateStatus = 'Occupied' AND GateID = (SELECT GateID FROM FlightInstance WHERE InstanceID = @ID); "
                         + "UPDATE FlightInstance SET ActualDepartureTime = @Time, "
                         + "FlightStatus = CASE WHEN FlightStatus = 'Landed' THEN 'Landed' ELSE 'Departed' END "
                         + "WHERE InstanceID = @ID; "
                         + "COMMIT;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Emp", employeeID);
            Parameters.Add("@ID", instanceID);
            Parameters.Add("@Time", actualDeparture);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // Marks the flight Landed. The departure must be recorded first.
        public int RecordActualArrival(int employeeID, int instanceID, DateTime actualArrival)
        {
            string query = OwnDutySql
                         + "DECLARE @Dep datetime = (SELECT ActualDepartureTime FROM FlightInstance WHERE InstanceID = @ID); "
                         + "IF @Dep IS NULL "
                         + "    THROW 50415, 'Record the actual departure time first.', 1; "
                         + "IF @Time <= @Dep "
                         + "    THROW 50416, 'The arrival must be after the actual departure time.', 1; "
                         + "UPDATE FlightInstance SET ActualArrivalTime = @Time, FlightStatus = 'Landed' "
                         + "WHERE InstanceID = @ID;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Emp", employeeID);
            Parameters.Add("@ID", instanceID);
            Parameters.Add("@Time", actualArrival);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // =============================================================
        // 2. Baggage check-in (fees from the view vw_BaggageExtraFee)
        // =============================================================

        // Departures from Cairo on one date that still take bags (not cancelled, departed or landed)
        public DataTable GetCheckInFlights(DateTime date)
        {
            string query = "SELECT d.InstanceID, d.AirlineCode, al.ExcessBaggageRatePerKg, "
                         + "d.FlightNumber + '   ' + CONVERT(varchar(5), d.ScheduledDeparture, 108) + '   to ' + d.DestinationCity "
                         + "    + '   (' + d.FlightStatus + ')' AS FlightDisplay "
                         + "FROM FlightInstanceDetails d "
                         + "JOIN Airline al ON al.AirlineCode = d.AirlineCode "
                         + "WHERE d.IsDeparture = 1 AND d.FlightDate = @Date "
                         + "AND d.FlightStatus NOT IN ('Cancelled','Departed','Landed') "
                         + "ORDER BY d.ScheduledDeparture;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Date", date.Date);
            return dbMan.ExecuteReader(query, Parameters);
        }

        public DataTable GetFlightTicketsForCheckIn(int instanceID)
        {
            string query = "SELECT t.TicketID, p.FirstName + ' ' + p.LastName AS [Passenger], p.PassportNumber AS [Passport], "
                         + "t.SeatNumber AS [Seat], t.CabinClass AS [Class], "
                         + "CASE WHEN t.CabinClass = 'Economy' THEN 23 ELSE 32 END AS [Free kg per bag], "
                         + "(SELECT COUNT(*) FROM Baggage b WHERE b.TicketID = t.TicketID) AS [Bags] "
                         + "FROM Ticket t JOIN Passenger p ON p.PassengerID = t.TravellerID "
                         + "WHERE t.InstanceID = @ID "
                         + "ORDER BY p.LastName, p.FirstName;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@ID", instanceID);
            return dbMan.ExecuteReader(query, Parameters);
        }

        public DataTable GetFlightBaggage(int instanceID)
        {
            string query = "SELECT v.BaggageTag AS [Bag tag], p.FirstName + ' ' + p.LastName AS [Passenger], "
                         + "v.CabinClass AS [Class], v.Weight AS [Weight (kg)], v.WeightAllowanceKg AS [Free (kg)], "
                         + "v.ExtraFee AS [Extra fee (EGP)], ISNULL(v.SpecialHandling, '') AS [Special handling] "
                         + "FROM vw_BaggageExtraFee v "
                         + "JOIN Ticket t ON t.TicketID = v.TicketID "
                         + "JOIN Passenger p ON p.PassengerID = t.TravellerID "
                         + "WHERE v.InstanceID = @ID "
                         + "ORDER BY v.BaggageTag;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@ID", instanceID);
            return dbMan.ExecuteReader(query, Parameters);
        }

        // Next free tag for an airline, e.g. "MS100006" (airline code + 6 digits)
        public string SuggestBaggageTag(string airlineCode)
        {
            string query = "SELECT @Code + RIGHT('000000' + CAST(ISNULL(MAX(TRY_CAST(SUBSTRING(BaggageTag, 3, 6) AS int)), 100000) + 1 AS varchar(7)), 6) "
                         + "FROM Baggage WHERE BaggageTag LIKE @Code + '[0-9][0-9][0-9][0-9][0-9][0-9]' AND LEN(BaggageTag) = 8;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Code", airlineCode);
            object result = dbMan.ExecuteScalar(query, Parameters);
            return result == null || result == DBNull.Value ? "" : result.ToString();
        }

        public int CheckInBaggage(string baggageTag, int ticketID, decimal weight, string specialHandling)
        {
            string query = "IF EXISTS (SELECT 1 FROM Baggage WHERE BaggageTag = @Tag) "
                         + "    THROW 50421, 'A bag with this tag already exists. Press New tag for a free one.', 1; "
                         + "IF EXISTS (SELECT 1 FROM Ticket t JOIN FlightInstance fi ON fi.InstanceID = t.InstanceID "
                         + "    WHERE t.TicketID = @Ticket AND fi.FlightStatus IN ('Departed','Landed','Cancelled')) "
                         + "    THROW 50422, 'This flight has already departed or been cancelled.', 1; "
                         + "INSERT INTO Baggage(BaggageTag, Weight, SpecialHandling, TicketID, CarouselID) "
                         + "VALUES (@Tag, @Weight, @Handling, @Ticket, NULL);";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Tag", baggageTag.ToUpper());
            Parameters.Add("@Ticket", ticketID);
            Parameters.Add("@Weight", weight);
            Parameters.Add("@Handling", specialHandling == "" ? null : specialHandling);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // One row: WeightAllowanceKg, ExcessBaggageRatePerKg, ExtraFee
        public DataTable GetBaggageExtraFee(string baggageTag)
        {
            string query = "SELECT WeightAllowanceKg, ExcessBaggageRatePerKg, ExtraFee "
                         + "FROM vw_BaggageExtraFee WHERE BaggageTag = @Tag;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Tag", baggageTag.ToUpper());
            return dbMan.ExecuteReader(query, Parameters);
        }

        // =============================================================
        // 3. Send bags to a carousel, carousel status
        // =============================================================

        // Arrivals in Cairo on one date (not cancelled), with how many bags still wait for a carousel
        public DataTable GetArrivingFlights(DateTime date)
        {
            string query = "SELECT d.InstanceID, "
                         + "d.FlightNumber + '   ' + CONVERT(varchar(5), d.ScheduledArrival, 108) + '   from ' + d.OriginCity "
                         + "    + '   (' + d.FlightStatus + ')   ' "
                         + "    + CAST((SELECT COUNT(*) FROM Baggage b JOIN Ticket t ON t.TicketID = b.TicketID "
                         + "            WHERE t.InstanceID = d.InstanceID AND b.CarouselID IS NULL) AS varchar(5)) + ' bag(s) waiting' AS FlightDisplay "
                         + "FROM FlightInstanceDetails d "
                         + "WHERE d.IsDeparture = 0 AND d.FlightDate = @Date AND d.FlightStatus <> 'Cancelled' "
                         + "ORDER BY d.ScheduledArrival;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Date", date.Date);
            return dbMan.ExecuteReader(query, Parameters);
        }

        public DataTable GetFlightBagsForCarousel(int instanceID)
        {
            string query = "SELECT b.BaggageTag AS [Bag tag], p.FirstName + ' ' + p.LastName AS [Passenger], "
                         + "b.Weight AS [Weight (kg)], ISNULL(b.SpecialHandling, '') AS [Special handling], "
                         + "ISNULL('Carousel ' + CAST(c.CarouselNumber AS varchar(5)) + ' (' + h.HallName + ', ' + tm.TerminalName + ')', "
                         + "       'waiting') AS [Carousel], b.CarouselID "
                         + "FROM Baggage b "
                         + "JOIN Ticket t ON t.TicketID = b.TicketID "
                         + "JOIN Passenger p ON p.PassengerID = t.TravellerID "
                         + "LEFT JOIN BaggageCarousel c ON c.CarouselID = b.CarouselID "
                         + "LEFT JOIN Hall h ON h.HallID = c.HallID "
                         + "LEFT JOIN Terminal tm ON tm.TerminalID = h.TerminalID "
                         + "WHERE t.InstanceID = @ID "
                         + "ORDER BY CASE WHEN b.CarouselID IS NULL THEN 0 ELSE 1 END, b.BaggageTag;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@ID", instanceID);
            return dbMan.ExecuteReader(query, Parameters);
        }

        // Available carousels in Arrival or Mixed halls, for a ComboBox
        public DataTable GetAvailableArrivalCarousels()
        {
            string query = "SELECT c.CarouselID, "
                         + "'Carousel ' + CAST(c.CarouselNumber AS varchar(5)) + '  (' + tm.TerminalName + ', ' + h.HallName + ')' AS CarouselDisplay "
                         + "FROM BaggageCarousel c "
                         + "JOIN Hall h ON h.HallID = c.HallID "
                         + "JOIN Terminal tm ON tm.TerminalID = h.TerminalID "
                         + "WHERE c.CarouselStatus = 'Available' AND h.HallType IN ('Arrival','Mixed') "
                         + "ORDER BY c.CarouselNumber;";
            return dbMan.ExecuteReader(query);
        }

        private const string CarouselReadySql =
              "IF NOT EXISTS (SELECT 1 FROM BaggageCarousel c JOIN Hall h ON h.HallID = c.HallID "
            + "    WHERE c.CarouselID = @Carousel AND c.CarouselStatus = 'Available' AND h.HallType IN ('Arrival','Mixed')) "
            + "    THROW 50431, 'Choose an available carousel in an Arrival or Mixed hall.', 1; ";

        public int AssignBagToCarousel(string baggageTag, int carouselID)
        {
            string query = CarouselReadySql
                         + "UPDATE Baggage SET CarouselID = @Carousel WHERE BaggageTag = @Tag;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Carousel", carouselID);
            Parameters.Add("@Tag", baggageTag);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // Every bag of the flight that is still waiting. Returns the number of bags sent.
        public int AssignFlightBagsToCarousel(int instanceID, int carouselID)
        {
            string query = CarouselReadySql
                         + "UPDATE b SET CarouselID = @Carousel "
                         + "FROM Baggage b JOIN Ticket t ON t.TicketID = b.TicketID "
                         + "WHERE t.InstanceID = @ID AND b.CarouselID IS NULL;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Carousel", carouselID);
            Parameters.Add("@ID", instanceID);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        public DataTable GetCarouselsForStatus()
        {
            string query = "SELECT c.CarouselID, c.CarouselNumber AS [Carousel], tm.TerminalName AS [Terminal], "
                         + "h.HallName AS [Hall], c.CarouselStatus AS [Status], "
                         + "(SELECT COUNT(*) FROM Baggage b JOIN Ticket t ON t.TicketID = b.TicketID "
                         + " JOIN FlightInstance fi ON fi.InstanceID = t.InstanceID "
                         + " WHERE b.CarouselID = c.CarouselID AND fi.FlightDate >= DATEADD(day, -1, CAST(GETDATE() AS date))) AS [Bags (today and yesterday)] "
                         + "FROM BaggageCarousel c "
                         + "JOIN Hall h ON h.HallID = c.HallID "
                         + "JOIN Terminal tm ON tm.TerminalID = h.TerminalID "
                         + "ORDER BY c.CarouselNumber;";
            return dbMan.ExecuteReader(query);
        }

        // status: Available or Maintenance
        public int SetCarouselStatus(int carouselID, string status)
        {
            string query = "UPDATE BaggageCarousel SET CarouselStatus = @Status WHERE CarouselID = @Carousel;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Status", status);
            Parameters.Add("@Carousel", carouselID);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // =============================================================
        // 4. Parking tickets
        // =============================================================

        public DataTable GetTerminalsForParking()
        {
            string query = "SELECT TerminalID, "
                         + "TerminalName + '  (' + CAST(ParkingHourlyRate AS varchar(20)) + ' EGP per hour)' AS TerminalDisplay "
                         + "FROM Terminal ORDER BY TerminalName;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetParkingTickets(bool openOnly)
        {
            string query = "SELECT pt.ParkingTicketID, pt.ParkingTicketID AS [Ticket no.], pt.PlateNumber AS [Plate], "
                         + "tm.TerminalName AS [Terminal], "
                         + "CONVERT(varchar(16), pt.EntryTime, 120) AS [Entry], "
                         + "ISNULL(CONVERT(varchar(16), pt.ExitTime, 120), '-') AS [Exit], "
                         + "pt.Fee AS [Fee (EGP)], "
                         + "CASE WHEN pt.ExitTime IS NULL THEN 'Open' ELSE 'Closed' END AS [Status] "
                         + "FROM ParkingTicket pt "
                         + "JOIN Terminal tm ON tm.TerminalID = pt.TerminalID "
                         + "WHERE (@OpenOnly = 0 OR pt.ExitTime IS NULL) "
                         + "ORDER BY pt.EntryTime DESC;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@OpenOnly", openOnly ? 1 : 0);
            return dbMan.ExecuteReader(query, Parameters);
        }

        public int IssueParkingTicket(int terminalID, string plateNumber)
        {
            string query = "IF EXISTS (SELECT 1 FROM ParkingTicket WHERE PlateNumber = @Plate AND ExitTime IS NULL) "
                         + "    THROW 50441, 'This vehicle already has an open parking ticket.', 1; "
                         + "INSERT INTO ParkingTicket(PlateNumber, EntryTime, TerminalID) "
                         + "VALUES (@Plate, GETDATE(), @Terminal);";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Terminal", terminalID);
            Parameters.Add("@Plate", plateNumber.ToUpper());
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        // ER report: Fee = hours parked (rounded up, at least 1) x the terminal's rate at closing time,
        // stored so later rate changes do not alter old tickets.
        public int CloseParkingTicket(int parkingTicketID)
        {
            string query = "IF NOT EXISTS (SELECT 1 FROM ParkingTicket WHERE ParkingTicketID = @Ticket AND ExitTime IS NULL) "
                         + "    THROW 50442, 'This parking ticket is already closed.', 1; "
                         + "DECLARE @Now datetime = GETDATE(); "
                         + "UPDATE pt SET ExitTime = CASE WHEN @Now > pt.EntryTime THEN @Now ELSE DATEADD(second, 1, pt.EntryTime) END, "
                         + "Fee = CASE WHEN DATEDIFF(minute, pt.EntryTime, @Now) <= 0 THEN 1 "
                         + "           ELSE CEILING(DATEDIFF(minute, pt.EntryTime, @Now) / 60.0) END * tm.ParkingHourlyRate "
                         + "FROM ParkingTicket pt JOIN Terminal tm ON tm.TerminalID = pt.TerminalID "
                         + "WHERE pt.ParkingTicketID = @Ticket AND pt.ExitTime IS NULL;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Ticket", parkingTicketID);
            return dbMan.ExecuteNonQuery(query, Parameters);
        }

        public decimal GetParkingTicketFee(int parkingTicketID)
        {
            string query = "SELECT Fee FROM ParkingTicket WHERE ParkingTicketID = @Ticket;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Ticket", parkingTicketID);
            object result = dbMan.ExecuteScalar(query, Parameters);
            if (result == null || result == DBNull.Value)
                return 0m;
            return Convert.ToDecimal(result);
        }

        // =============================================================
        // 5. Management reports and Member D's detailed report (views in MemberD_Ground.sql)
        // =============================================================

        public DataTable ReportFlightDelays()
        {
            string query = "SELECT AirlineName AS [Airline], FlightNumber AS [Flight], "
                         + "TotalFlights AS [Flights flown], DelayedFlightsCount AS [Delayed over 15 min], "
                         + "AvgDepartureDelayMinutes AS [Average delay (min)], MaxDepartureDelayMinutes AS [Longest delay (min)] "
                         + "FROM vw_Report_FlightDelays "
                         + "ORDER BY DelayedFlightsCount DESC, AvgDepartureDelayMinutes DESC;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable ReportGateUsage()
        {
            string query = "SELECT TerminalName AS [Terminal], HallName AS [Hall], GateCode AS [Gate], "
                         + "GateStatus AS [Status], TotalAssignedDepartures AS [Departures], "
                         + "CompletedDepartures AS [Departed], UpcomingDepartures AS [Upcoming] "
                         + "FROM vw_Report_GateUsage "
                         + "ORDER BY TotalAssignedDepartures DESC, TerminalName, GateCode;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable ReportAirportRevenue()
        {
            string query = "SELECT RevenueSource AS [Source], TransactionCount AS [Transactions], "
                         + "TotalRevenue AS [Revenue (EGP)] "
                         + "FROM vw_Report_Revenue "
                         + "ORDER BY SortOrder;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable ReportParkingSummary()
        {
            string query = "SELECT TerminalName AS [Terminal], CurrentHourlyRate AS [Rate per hour (EGP)], "
                         + "TotalTicketsIssued AS [Tickets], CurrentlyParkedVehicles AS [Parked now], "
                         + "ClosedTickets AS [Closed], CollectedParkingRevenue AS [Revenue (EGP)] "
                         + "FROM vw_Report_ParkingSummary "
                         + "ORDER BY CollectedParkingRevenue DESC;";
            return dbMan.ExecuteReader(query);
        }
    }
}
