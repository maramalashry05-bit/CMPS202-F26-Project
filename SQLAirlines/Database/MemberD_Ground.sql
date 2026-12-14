-------------------------------------------------------------------
-- Member D: ground staff, baggage, parking and reports
-- Run this file AFTER CreateDB.sql, MemberB_Flights.sql and MemberC_Passengers.sql,
-- on the same day (the sample bags use C's tickets on B's flights).
--
-- Contents
--   1. View vw_BaggageExtraFee (derived attribute Baggage.ExtraFee)
--   2. Trigger TR_Baggage_Rules
--   3. Report views: delays, gate usage, revenue, parking
--   4. Sample data: 22 bags, 24 parking tickets
-------------------------------------------------------------------

Use SQLAirlines
GO

-------------------------------------------------------------------
-- 1. Extra fee of every bag (ER report):
--    max(0, Weight - allowance) x the airline's ExcessBaggageRatePerKg,
--    allowance 23 kg in Economy and 32 kg in Business and First.
--    The formula is dbo.BaggageExtraFee from MemberC_Passengers.sql, so the
--    check-in screen and the passenger's "My bookings" always show the same fee.
-------------------------------------------------------------------

create View vw_BaggageExtraFee
AS
SELECT b.BaggageTag,
       b.TicketID,
       t.BookingID,
       t.InstanceID,
       t.CabinClass,
       a.AirlineCode,
       a.AirlineName,
       b.Weight,
       b.SpecialHandling,
       b.CarouselID,
       CAST(CASE WHEN t.CabinClass = 'Economy' THEN 23 ELSE 32 END AS decimal(5,2)) AS WeightAllowanceKg,
       a.ExcessBaggageRatePerKg,
       dbo.BaggageExtraFee(b.Weight, t.CabinClass, a.ExcessBaggageRatePerKg) AS ExtraFee
FROM Baggage b
JOIN Ticket t ON t.TicketID = b.TicketID
JOIN FlightInstance fi ON fi.InstanceID = t.InstanceID
JOIN FlightSchedule fs ON fs.FlightNumber = fi.FlightNumber
JOIN Airline a ON a.AirlineCode = fs.AirlineCode;
GO

-------------------------------------------------------------------
-- 2. Baggage rules (the database refuses a wrong bag even if a form misses a check)
-------------------------------------------------------------------

create Trigger TR_Baggage_Rules ON Baggage
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- No bags for a cancelled flight
    IF UPDATE(TicketID) AND EXISTS (SELECT 1
               FROM inserted i
               JOIN Ticket t ON t.TicketID = i.TicketID
               JOIN FlightInstance fi ON fi.InstanceID = t.InstanceID
               WHERE fi.FlightStatus = 'Cancelled')
        THROW 50401, 'This flight is cancelled, so bags cannot be checked in for it.', 1;

    -- Only arriving bags go to a reclaim carousel (ER report: departing bags have none)
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN Ticket t ON t.TicketID = i.TicketID
               JOIN FlightInstanceDetails d ON d.InstanceID = t.InstanceID
               WHERE i.CarouselID IS NOT NULL AND d.IsDeparture = 1)
        THROW 50402, 'Only bags of flights arriving in Cairo can be sent to a carousel.', 1;

    -- A carousel under maintenance cannot receive bags
    IF UPDATE(CarouselID) AND EXISTS (SELECT 1
               FROM inserted i
               JOIN BaggageCarousel c ON c.CarouselID = i.CarouselID
               WHERE c.CarouselStatus = 'Maintenance')
        THROW 50403, 'This carousel is under maintenance.', 1;
END
GO

-------------------------------------------------------------------
-- 3. Management reports
-------------------------------------------------------------------

-- Delays per flight number (flights with an actual departure time).
-- A departure more than 15 minutes after the scheduled time counts as delayed.
create View vw_Report_FlightDelays
AS
SELECT AirlineName,
       FlightNumber,
       COUNT(*) AS TotalFlights,
       SUM(CASE WHEN DATEDIFF(minute, ScheduledDeparture, ActualDepartureTime) > 15 THEN 1 ELSE 0 END) AS DelayedFlightsCount,
       CAST(AVG(CAST(DATEDIFF(minute, ScheduledDeparture, ActualDepartureTime) AS decimal(10,1))) AS decimal(10,1)) AS AvgDepartureDelayMinutes,
       MAX(DATEDIFF(minute, ScheduledDeparture, ActualDepartureTime)) AS MaxDepartureDelayMinutes
FROM FlightInstanceDetails
WHERE ActualDepartureTime IS NOT NULL
GROUP BY AirlineName, FlightNumber;
GO

-- How much each gate is used (cancelled flights are not counted)
create View vw_Report_GateUsage
AS
SELECT tm.TerminalName,
       h.HallName,
       g.GateCode,
       g.GateStatus,
       COUNT(fi.InstanceID) AS TotalAssignedDepartures,
       SUM(CASE WHEN fi.FlightStatus IN ('Departed','Landed') THEN 1 ELSE 0 END) AS CompletedDepartures,
       SUM(CASE WHEN fi.FlightStatus IN ('Scheduled','On Time','Delayed','Boarding') THEN 1 ELSE 0 END) AS UpcomingDepartures
FROM Gate g
JOIN Hall h ON h.HallID = g.HallID
JOIN Terminal tm ON tm.TerminalID = h.TerminalID
LEFT JOIN FlightInstance fi ON fi.GateID = g.GateID AND fi.FlightStatus <> 'Cancelled'
GROUP BY tm.TerminalName, h.HallName, g.GateCode, g.GateStatus;
GO

-- Revenue from tickets, baggage fees and parking, with a total line
create View vw_Report_Revenue
AS
SELECT 'Flight tickets' AS RevenueSource,
       COUNT(*) AS TransactionCount,
       CAST(ISNULL(SUM(Price), 0) AS decimal(12,2)) AS TotalRevenue,
       1 AS SortOrder
FROM Ticket
UNION ALL
SELECT 'Excess baggage fees',
       COUNT(*),
       CAST(ISNULL(SUM(ExtraFee), 0) AS decimal(12,2)),
       2
FROM vw_BaggageExtraFee
WHERE ExtraFee > 0
UNION ALL
SELECT 'Parking',
       COUNT(*),
       CAST(ISNULL(SUM(Fee), 0) AS decimal(12,2)),
       3
FROM ParkingTicket
WHERE ExitTime IS NOT NULL
UNION ALL
SELECT 'TOTAL',
       (SELECT COUNT(*) FROM Ticket)
     + (SELECT COUNT(*) FROM vw_BaggageExtraFee WHERE ExtraFee > 0)
     + (SELECT COUNT(*) FROM ParkingTicket WHERE ExitTime IS NOT NULL),
       CAST(ISNULL((SELECT SUM(Price) FROM Ticket), 0)
          + ISNULL((SELECT SUM(ExtraFee) FROM vw_BaggageExtraFee), 0)
          + ISNULL((SELECT SUM(Fee) FROM ParkingTicket WHERE ExitTime IS NOT NULL), 0) AS decimal(12,2)),
       4;
GO

-- Member D detailed report: parking per terminal
create View vw_Report_ParkingSummary
AS
SELECT tm.TerminalName,
       tm.ParkingHourlyRate AS CurrentHourlyRate,
       COUNT(pt.ParkingTicketID) AS TotalTicketsIssued,
       SUM(CASE WHEN pt.ParkingTicketID IS NOT NULL AND pt.ExitTime IS NULL THEN 1 ELSE 0 END) AS CurrentlyParkedVehicles,
       SUM(CASE WHEN pt.ExitTime IS NOT NULL THEN 1 ELSE 0 END) AS ClosedTickets,
       CAST(ISNULL(SUM(pt.Fee), 0) AS decimal(10,2)) AS CollectedParkingRevenue
FROM Terminal tm
LEFT JOIN ParkingTicket pt ON pt.TerminalID = tm.TerminalID
GROUP BY tm.TerminalName, tm.ParkingHourlyRate;
GO

-------------------------------------------------------------------
-- 4. Sample data (Member D's tables)
-------------------------------------------------------------------

-- Bags on C's tickets for flights that have already flown.
-- Departures from Cairo have no carousel; arrivals in Cairo are on an available carousel.
-- Sophie's second bag is still waiting for a carousel (to try "Send bags to a carousel").
DECLARE @Today date = CAST(GETDATE() AS date);

Insert INTO Baggage(BaggageTag, Weight, SpecialHandling, TicketID, CarouselID)
SELECT v.Tag, v.Weight, v.Handling, t.TicketID, c.CarouselID
FROM (Values
    -- departures from Cairo
    ('MS100001', 21.5, NULL,               'A10234567', 'MS911', -2, NULL),
    ('MS100002', 26.0, NULL,               'A10234567', 'MS911', -2, NULL),
    ('MS100003', 24.0, NULL,               'A10678901', 'MS911', -2, NULL),
    ('MS100004',  9.5, 'Fragile',          'A10678901', 'MS911', -2, NULL),
    ('MS100005', 12.0, 'Child stroller',   'A10789012', 'MS911', -2, NULL),
    ('EK100001', 34.5, 'Fragile',          'A10456789', 'EK927', -1, NULL),
    ('EK100002', 18.0, NULL,               'A10456789', 'EK927', -1, NULL),
    ('SM100001', 19.5, NULL,               'IT5550123', 'SM381', -1, NULL),
    ('SM100002', 27.0, 'Sports equipment', 'GR3332211', 'SM381', -1, NULL),
    -- arrivals in Cairo
    ('BA100001', 30.0, NULL,               'GB5123987', 'BA154', -3, 1),
    ('BA100002', 33.5, 'Heavy',            'GB5123987', 'BA154', -3, 1),
    ('BA100003', 22.0, NULL,               'GB5124001', 'BA154', -3, 1),
    ('BA100004', 27.5, NULL,               'GB5124001', 'BA154', -3, 1),
    ('TK100001', 25.5, NULL,               'TR7765432', 'TK690', -2, 4),
    ('TK100002', 18.0, NULL,               'TR7765432', 'TK690', -2, 4),
    ('TK100003', 23.0, NULL,               'TR7765433', 'TK690', -2, 4),
    ('TK100004', 16.0, 'Fragile',          'TR7765433', 'TK690', -2, 4),
    ('QR100001', 31.0, 'Medical',          'A11123456', 'QR1301', -3, 8),
    ('RJ100001', 20.5, NULL,               'A11012345', 'RJ501', -2, 9),
    ('RJ100002', 24.5, NULL,               'A11012345', 'RJ501', -2, 9),
    ('EK100003', 28.0, NULL,               'FR2208877', 'EK924', -1, 7),
    ('EK100004', 14.5, NULL,               'FR2208877', 'EK924', -1, NULL)
) v(Tag, Weight, Handling, Passport, FlightNumber, DayOffset, CarouselNo)
JOIN Passenger p ON p.PassportNumber = v.Passport
JOIN FlightInstance fi ON fi.FlightNumber = v.FlightNumber AND fi.FlightDate = DATEADD(day, v.DayOffset, @Today)
JOIN Ticket t ON t.TravellerID = p.PassengerID AND t.InstanceID = fi.InstanceID
LEFT JOIN BaggageCarousel c ON c.CarouselNumber = v.CarouselNo;
GO

-- Parking: 18 closed tickets (fee = hours rounded up x the terminal's rate) and 6 cars still parked
DECLARE @Now datetime = GETDATE();

Insert INTO ParkingTicket(PlateNumber, EntryTime, ExitTime, Fee, TerminalID)
SELECT v.Plate,
       DATEADD(minute, -v.EntryMinutesAgo, @Now),
       CASE WHEN v.ParkedMinutes IS NULL THEN NULL
            ELSE DATEADD(minute, v.ParkedMinutes - v.EntryMinutesAgo, @Now) END,
       CASE WHEN v.ParkedMinutes IS NULL THEN NULL
            ELSE CEILING(v.ParkedMinutes / 60.0) * tm.ParkingHourlyRate END,
       v.TerminalID
FROM (Values
    ('ABC 1234', 1, 4320,  95), ('KLM 5521', 2, 4200, 260), ('RTS 8890', 3, 4010,  45),
    ('MNO 1102', 1, 3700, 610), ('HGF 3346', 2, 3500, 130), ('SDE 7781', 3, 3300, 1500),
    ('QWE 4410', 1, 2900,  75), ('ZXC 9902', 2, 2800, 185), ('PLM 6623', 3, 2600, 320),
    ('UYT 5560', 1, 2300,  50), ('BVC 2271', 2, 2100, 410), ('NHY 8834', 3, 1900, 140),
    ('JUI 3309', 1, 1600, 220), ('KOL 7745', 2, 1400,  60), ('WSX 1123', 3, 1200, 905),
    ('EDC 6654', 1,  900, 115), ('RFV 4487', 2,  700, 170), ('TGB 9012', 3,  500,  35),
    ('YHN 3021', 1,  300, NULL), ('UJM 5634', 2,  240, NULL), ('IKL 8812', 3,  180, NULL),
    ('OPL 2290', 1,  120, NULL), ('AZS 6671', 2,   75, NULL), ('XDC 4402', 3,   20, NULL)
) v(Plate, TerminalID, EntryMinutesAgo, ParkedMinutes)
JOIN Terminal tm ON tm.TerminalID = v.TerminalID;
GO
