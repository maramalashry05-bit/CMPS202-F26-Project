using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace DBapplication
{
    // One ticket the passenger is about to book (kept in memory until "Confirm booking").
    public class NewTicket
    {
        public int PassengerID;         // > 0 for the logged-in passenger, 0 for anyone else
        public string FirstName;
        public string LastName;
        public string PassportNumber;
        public string Nationality;
        public DateTime DateOfBirth;
        public string CabinClass;       // Economy, Business or First
        public string SeatNumber;       // e.g. "14A"
        public decimal Price;           // shown on screen; the database sets the stored price
        public string SpecialRequest;   // "" if none
    }

    // Member C: passenger search, booking and "My bookings".
    // The rules are also checked in the database by TR_Ticket_Rules and the UNIQUE
    // constraints (Database/MemberC_Passengers.sql), so a wrong ticket is refused
    // even if a form misses a check.
    public partial class Controller
    {
        // =============================================================
        // Seat map (same rule as dbo.CabinOfSeat in MemberC_Passengers.sql)
        //   6 seats per row, A to F. Rows 1-2 First, 3-5 Business, 6 and after Economy.
        //   An aircraft with N seats has the first N seats of the map.
        // =============================================================

        public static readonly string[] CabinClasses = { "Economy", "Business", "First" };
        private const string SeatLetters = "ABCDEF";

        public static string CabinOfRow(int row)
        {
            if (row <= 2)
                return "First";
            if (row <= 5)
                return "Business";
            return "Economy";
        }

        // Every seat of one cabin on an aircraft with this many seats, front to back
        public static List<string> SeatsOfCabin(int capacity, string cabinClass)
        {
            List<string> seats = new List<string>();
            for (int i = 0; i < capacity; i++)
            {
                int row = i / 6 + 1;
                if (CabinOfRow(row) == cabinClass)
                    seats.Add(row.ToString() + SeatLetters[i % 6]);
            }
            return seats;
        }

        // =============================================================
        // Search flights
        // =============================================================

        // SQL for the columns shared by the search list and the booking screen
        private const string FlightOfferColumns =
              "d.InstanceID, d.FlightNumber AS [Flight], d.AirlineName AS [Airline], "
            + "d.OriginCity + ' (' + d.OriginCode + ')' AS [From], "
            + "d.DestinationCity + ' (' + d.DestinationCode + ')' AS [To], "
            + "CONVERT(varchar(10), d.FlightDate, 120) AS [Date], "
            + "CONVERT(varchar(5), d.ScheduledDeparture, 108) AS [Departs], "
            + "CONVERT(varchar(5), d.ScheduledArrival, 108) "
            + "    + CASE WHEN CAST(d.ScheduledArrival AS date) > d.FlightDate THEN ' (+1)' ELSE '' END AS [Arrives], "
            + "d.FlightStatus AS [Status], "
            + "d.SeatingCapacity - (SELECT COUNT(*) FROM Ticket t WHERE t.InstanceID = d.InstanceID) AS [Seats left], "
            + "dbo.TicketPrice(d.InstanceID, 'Economy') AS [Economy (EGP)], "
            + "dbo.TicketPrice(d.InstanceID, 'Business') AS [Business (EGP)], "
            + "dbo.TicketPrice(d.InstanceID, 'First') AS [First (EGP)], "
            + "d.SeatingCapacity, "
            // Bookable: not cancelled, not boarding/departed/landed, still in the future, not full
            + "CASE WHEN d.FlightStatus IN ('Scheduled','On Time','Delayed') AND d.ScheduledDeparture > GETDATE() "
            + "     AND (SELECT COUNT(*) FROM Ticket t WHERE t.InstanceID = d.InstanceID) < d.SeatingCapacity "
            + "     THEN 1 ELSE 0 END AS Bookable ";

        // Flights from one airport to another on one date. Cancelled and full flights are
        // listed too (so the passenger sees why), but Bookable = 0 for them.
        public DataTable SearchFlights(string originCode, string destinationCode, DateTime date)
        {
            string query = "SELECT " + FlightOfferColumns
                         + "FROM FlightInstanceDetails d "
                         + "WHERE d.OriginCode = @From AND d.DestinationCode = @To AND d.FlightDate = @Date "
                         + "ORDER BY d.ScheduledDeparture;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@From", originCode);
            Parameters.Add("@To", destinationCode);
            Parameters.Add("@Date", date.Date);
            return dbMan.ExecuteReader(query, Parameters);
        }

        // One row with the same columns as SearchFlights, for the booking screen
        public DataTable GetFlightOffer(int instanceID)
        {
            string query = "SELECT " + FlightOfferColumns
                         + "FROM FlightInstanceDetails d WHERE d.InstanceID = @ID;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@ID", instanceID);
            return dbMan.ExecuteReader(query, Parameters);
        }

        // Seats already sold on a flight. Returns null if the query failed (read LastError).
        public List<string> GetTakenSeats(int instanceID)
        {
            string query = "SELECT SeatNumber FROM Ticket WHERE InstanceID = @ID;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@ID", instanceID);
            DataTable dt = dbMan.ExecuteReader(query, Parameters);

            List<string> seats = new List<string>();
            if (dt == null)
                return LastError == "" ? seats : null;
            foreach (DataRow row in dt.Rows)
                seats.Add(row["SeatNumber"].ToString());
            return seats;
        }

        // The logged-in passenger's own details, to fill "Myself" on the booking screen
        public DataTable GetPassengerProfile(int passengerID)
        {
            string query = "SELECT PassengerID, FirstName, LastName, PassportNumber, Nationality, DateOfBirth "
                         + "FROM Passenger WHERE PassengerID = @ID;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@ID", passengerID);
            return dbMan.ExecuteReader(query, Parameters);
        }

        // =============================================================
        // Book: one booking with several tickets, all saved or none (one transaction)
        // =============================================================

        // Returns the new BookingID, or 0 if the booking failed (read LastError).
        // A traveller whose passport is already in the system is reused (it must be the same
        // name); a new traveller gets a new Passenger row with no account.
        public int CreateBooking(int bookerID, int instanceID, List<NewTicket> tickets)
        {
            StringBuilder query = new StringBuilder();
            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Booker", bookerID);
            Parameters.Add("@ID", instanceID);

            query.Append("SET XACT_ABORT ON; ");
            query.Append("BEGIN TRANSACTION; ");
            query.Append("DECLARE @Msg nvarchar(300); ");
            // Check the flight again: it may have been cancelled or departed since the search
            query.Append("IF NOT EXISTS (SELECT 1 FROM FlightInstanceDetails WHERE InstanceID = @ID "
                       + "    AND FlightStatus IN ('Scheduled','On Time','Delayed') AND ScheduledDeparture > GETDATE()) "
                       + "    THROW 50311, 'This flight can no longer be booked (it is cancelled, boarding, departed or in the past).', 1; ");
            query.Append("INSERT INTO Booking(BookerID) VALUES (@Booker); ");
            query.Append("DECLARE @BID int = SCOPE_IDENTITY(); ");

            for (int i = 0; i < tickets.Count; i++)
            {
                NewTicket t = tickets[i];
                string n = i.ToString();
                string pid = "@P" + n;

                if (t.PassengerID > 0)
                {
                    query.Append("DECLARE " + pid + " int = @PID" + n + "; ");
                    Parameters.Add("@PID" + n, t.PassengerID);
                }
                else
                {
                    query.Append("DECLARE " + pid + " int = (SELECT PassengerID FROM Passenger WHERE PassportNumber = @Passport" + n + "); ");
                    query.Append("IF " + pid + " IS NOT NULL AND NOT EXISTS (SELECT 1 FROM Passenger WHERE PassengerID = " + pid + " "
                               + "    AND FirstName = @First" + n + " AND LastName = @Last" + n + ") "
                               + "BEGIN SET @Msg = 'Passport ' + @Passport" + n + " + ' is already registered under another name.'; "
                               + "    THROW 50312, @Msg, 1; END ");
                    query.Append("IF " + pid + " IS NULL "
                               + "BEGIN "
                               + "    INSERT INTO Passenger(FirstName, LastName, PassportNumber, Nationality, DateOfBirth) "
                               + "    VALUES (@First" + n + ", @Last" + n + ", @Passport" + n + ", @Nationality" + n + ", @Birth" + n + "); "
                               + "    SET " + pid + " = SCOPE_IDENTITY(); "
                               + "END ");
                    Parameters.Add("@Passport" + n, t.PassportNumber);
                    Parameters.Add("@First" + n, t.FirstName);
                    Parameters.Add("@Last" + n, t.LastName);
                    Parameters.Add("@Nationality" + n, t.Nationality);
                    Parameters.Add("@Birth" + n, t.DateOfBirth.Date);
                }

                // Friendly messages for the two UNIQUE rules (seat once per flight, traveller once per flight)
                query.Append("IF EXISTS (SELECT 1 FROM Ticket WHERE InstanceID = @ID AND TravellerID = " + pid + ") "
                           + "BEGIN SET @Msg = @Name" + n + " + ' already has a ticket on this flight.'; THROW 50313, @Msg, 1; END ");
                query.Append("IF EXISTS (SELECT 1 FROM Ticket WHERE InstanceID = @ID AND SeatNumber = @Seat" + n + ") "
                           + "BEGIN SET @Msg = 'Seat ' + @Seat" + n + " + ' has just been taken by someone else. Choose another seat.'; THROW 50314, @Msg, 1; END ");

                query.Append("INSERT INTO Ticket(SeatNumber, CabinClass, Price, SpecialRequest, BookingID, TravellerID, InstanceID) "
                           + "VALUES (@Seat" + n + ", @Class" + n + ", dbo.TicketPrice(@ID, @Class" + n + "), @Request" + n + ", @BID, " + pid + ", @ID); ");

                Parameters.Add("@Name" + n, t.FirstName + " " + t.LastName);
                Parameters.Add("@Seat" + n, t.SeatNumber);
                Parameters.Add("@Class" + n, t.CabinClass);
                Parameters.Add("@Request" + n, t.SpecialRequest == "" ? null : t.SpecialRequest);
            }

            query.Append("COMMIT; ");
            query.Append("SELECT @BID;");

            object result = dbMan.ExecuteScalar(query.ToString(), Parameters);
            if (result == null || result == DBNull.Value)
                return 0;
            return Convert.ToInt32(result);
        }

        // =============================================================
        // My bookings (TotalPrice comes from the view BookingTotals)
        // =============================================================

        public DataTable GetMyBookings(int bookerID)
        {
            string query = "SELECT bt.BookingID AS [Booking no.], "
                         + "CONVERT(varchar(16), bt.BookingDate, 120) AS [Booked on], "
                         + "f.FlightNumber AS [Flight], CONVERT(varchar(10), f.FlightDate, 120) AS [Date], "
                         + "f.OriginCity + ' - ' + f.DestinationCity AS [Route], f.FlightStatus AS [Flight status], "
                         + "bt.TicketCount AS [Tickets], bt.TicketsTotal AS [Tickets (EGP)], "
                         + "bt.BaggageFees AS [Baggage fees (EGP)], bt.TotalPrice AS [Total price (EGP)] "
                         + "FROM BookingTotals bt "
                         + "OUTER APPLY (SELECT TOP 1 d.FlightNumber, d.FlightDate, d.OriginCity, d.DestinationCity, d.FlightStatus "
                         + "             FROM Ticket t JOIN FlightInstanceDetails d ON d.InstanceID = t.InstanceID "
                         + "             WHERE t.BookingID = bt.BookingID ORDER BY d.ScheduledDeparture) f "
                         + "WHERE bt.BookerID = @Me "
                         + "ORDER BY f.FlightDate DESC, bt.BookingID DESC;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Me", bookerID);
            return dbMan.ExecuteReader(query, Parameters);
        }

        // Tickets of one booking (only if the booking belongs to this booker)
        public DataTable GetBookingTickets(int bookingID, int bookerID)
        {
            string query = "SELECT t.TicketID, p.FirstName + ' ' + p.LastName AS [Traveller], p.PassportNumber AS [Passport], "
                         + "d.FlightNumber AS [Flight], CONVERT(varchar(10), d.FlightDate, 120) AS [Date], "
                         + "CONVERT(varchar(5), d.ScheduledDeparture, 108) AS [Departs], "
                         + "t.CabinClass AS [Class], t.SeatNumber AS [Seat], t.Price AS [Price (EGP)], "
                         + "ISNULL(t.SpecialRequest, '') AS [Special request], "
                         + "ISNULL(d.GateCode, '-') AS [Gate], d.FlightStatus AS [Flight status] "
                         + "FROM Ticket t "
                         + "JOIN Booking b ON b.BookingID = t.BookingID "
                         + "JOIN Passenger p ON p.PassengerID = t.TravellerID "
                         + "JOIN FlightInstanceDetails d ON d.InstanceID = t.InstanceID "
                         + "WHERE t.BookingID = @Booking AND b.BookerID = @Me "
                         + "ORDER BY t.SeatNumber;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Booking", bookingID);
            Parameters.Add("@Me", bookerID);
            return dbMan.ExecuteReader(query, Parameters);
        }

        // Checked bags of one ticket with the extra fee and the reclaim carousel
        public DataTable GetTicketBaggage(int ticketID, int bookerID)
        {
            string query = "SELECT bg.BaggageTag AS [Bag tag], bg.Weight AS [Weight (kg)], "
                         + "CASE WHEN t.CabinClass = 'Economy' THEN 23 ELSE 32 END AS [Free allowance (kg)], "
                         + "dbo.BaggageExtraFee(bg.Weight, t.CabinClass, al.ExcessBaggageRatePerKg) AS [Extra fee (EGP)], "
                         + "ISNULL(bg.SpecialHandling, '') AS [Special handling], "
                         + "ISNULL('Carousel ' + CAST(c.CarouselNumber AS varchar(5)) + ' (' + h.HallName + ', ' + te.TerminalName + ')', "
                         + "       'not assigned yet') AS [Reclaim carousel] "
                         + "FROM Baggage bg "
                         + "JOIN Ticket t ON t.TicketID = bg.TicketID "
                         + "JOIN Booking b ON b.BookingID = t.BookingID "
                         + "JOIN FlightInstance fi ON fi.InstanceID = t.InstanceID "
                         + "JOIN FlightSchedule fs ON fs.FlightNumber = fi.FlightNumber "
                         + "JOIN Airline al ON al.AirlineCode = fs.AirlineCode "
                         + "LEFT JOIN BaggageCarousel c ON c.CarouselID = bg.CarouselID "
                         + "LEFT JOIN Hall h ON h.HallID = c.HallID "
                         + "LEFT JOIN Terminal te ON te.TerminalID = h.TerminalID "
                         + "WHERE bg.TicketID = @Ticket AND b.BookerID = @Me "
                         + "ORDER BY bg.BaggageTag;";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@Ticket", ticketID);
            Parameters.Add("@Me", bookerID);
            return dbMan.ExecuteReader(query, Parameters);
        }

        // =============================================================
        // Member C detailed report (for Member D's reports screen)
        // =============================================================

        // Ticket sales per route: flights, tickets by class, how full the flights were, revenue.
        public DataTable ReportRouteSales(DateTime fromDate, DateTime toDate)
        {
            // Inner query: one row per flight; outer query: one row per route
            string query = "SELECT x.Route AS [Route], COUNT(*) AS [Flights], SUM(x.Sold) AS [Tickets], "
                         + "SUM(x.Economy) AS [Economy], SUM(x.Business) AS [Business], SUM(x.First) AS [First], "
                         + "CAST(100.0 * SUM(x.Sold) / SUM(x.SeatingCapacity) AS decimal(5,1)) AS [Seats filled %], "
                         + "SUM(x.Revenue) AS [Ticket revenue (EGP)] "
                         + "FROM (SELECT d.OriginCity + ' - ' + d.DestinationCity AS Route, d.SeatingCapacity, "
                         + "      COUNT(t.TicketID) AS Sold, "
                         + "      SUM(CASE WHEN t.CabinClass = 'Economy' THEN 1 ELSE 0 END) AS Economy, "
                         + "      SUM(CASE WHEN t.CabinClass = 'Business' THEN 1 ELSE 0 END) AS Business, "
                         + "      SUM(CASE WHEN t.CabinClass = 'First' THEN 1 ELSE 0 END) AS First, "
                         + "      ISNULL(SUM(t.Price), 0) AS Revenue "
                         + "      FROM FlightInstanceDetails d "
                         + "      LEFT JOIN Ticket t ON t.InstanceID = d.InstanceID "
                         + "      WHERE d.FlightDate BETWEEN @From AND @To AND d.FlightStatus <> 'Cancelled' "
                         + "      GROUP BY d.InstanceID, d.OriginCity, d.DestinationCity, d.SeatingCapacity) x "
                         + "GROUP BY x.Route "
                         + "ORDER BY [Ticket revenue (EGP)] DESC, [Route];";

            Dictionary<string, object> Parameters = new Dictionary<string, object>();
            Parameters.Add("@From", fromDate.Date);
            Parameters.Add("@To", toDate.Date);
            return dbMan.ExecuteReader(query, Parameters);
        }
    }
}
