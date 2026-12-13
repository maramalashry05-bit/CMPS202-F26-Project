USE SQLAirlines;
GO

-- Report 1: Flight Delays
CREATE OR ALTER VIEW dbo.vw_Report_FlightDelays AS
SELECT
    al.AirlineName,
    fs.FlightNumber,
    COUNT(fi.InstanceID) AS TotalFlights,
    SUM(CASE
        WHEN fi.FlightStatus = 'Delayed'
          OR DATEDIFF(MINUTE, DATEADD(SECOND, DATEDIFF(SECOND, 0, fs.ScheduledDepartureTime), CAST(fi.FlightDate AS DATETIME)), fi.ActualDepartureTime) > 15
        THEN 1 ELSE 0
    END) AS DelayedFlightsCount,
    AVG(CAST(DATEDIFF(MINUTE, DATEADD(SECOND, DATEDIFF(SECOND, 0, fs.ScheduledDepartureTime), CAST(fi.FlightDate AS DATETIME)), fi.ActualDepartureTime) AS DECIMAL(10, 1))) AS AvgDepartureDelayMinutes,
    MAX(DATEDIFF(MINUTE, DATEADD(SECOND, DATEDIFF(SECOND, 0, fs.ScheduledDepartureTime), CAST(fi.FlightDate AS DATETIME)), fi.ActualDepartureTime)) AS MaxDepartureDelayMinutes
FROM dbo.FlightInstance fi
JOIN dbo.FlightSchedule fs ON fi.FlightNumber = fs.FlightNumber
JOIN dbo.Airline al ON fs.AirlineCode = al.AirlineCode
WHERE fi.ActualDepartureTime IS NOT NULL
GROUP BY al.AirlineName, fs.FlightNumber;
GO

-- Report 2: Gate Usage
CREATE OR ALTER VIEW dbo.vw_Report_GateUsage AS
SELECT
    tm.TerminalName,
    h.HallName,
    g.GateCode,
    g.GateStatus,
    COUNT(fi.InstanceID) AS TotalAssignedDepartures,
    SUM(CASE WHEN fi.FlightStatus = 'Departed' THEN 1 ELSE 0 END) AS CompletedDepartures,
    SUM(CASE WHEN fi.FlightStatus IN ('Scheduled', 'On Time', 'Delayed', 'Boarding') THEN 1 ELSE 0 END) AS UpcomingDepartures
FROM dbo.Gate g
JOIN dbo.Hall h ON g.HallID = h.HallID
JOIN dbo.Terminal tm ON h.TerminalID = tm.TerminalID
LEFT JOIN dbo.FlightInstance fi ON g.GateID = fi.GateID
GROUP BY tm.TerminalName, h.HallName, g.GateCode, g.GateStatus;
GO

-- Report 3: Total Airport Revenue Breakdown
CREATE OR ALTER VIEW dbo.vw_Report_Revenue AS
SELECT
    'Flight Tickets' AS RevenueSource,
    COUNT(*) AS TransactionCount,
    CAST(ISNULL(SUM(Price), 0) AS DECIMAL(12, 2)) AS TotalRevenue,
    1 AS SortOrder
FROM dbo.Ticket
UNION ALL
SELECT
    'Baggage Excess Fees' AS RevenueSource,
    COUNT(*) AS TransactionCount,
    CAST(ISNULL(SUM(ExtraFee), 0) AS DECIMAL(12, 2)) AS TotalRevenue,
    2 AS SortOrder
FROM dbo.vw_BaggageExtraFee
WHERE ExtraFee > 0
UNION ALL
SELECT
    'Terminal Parking' AS RevenueSource,
    COUNT(*) AS TransactionCount,
    CAST(ISNULL(SUM(Fee), 0) AS DECIMAL(12, 2)) AS TotalRevenue,
    3 AS SortOrder
FROM dbo.ParkingTicket
WHERE ExitTime IS NOT NULL
UNION ALL
SELECT
    'TOTAL AIRPORT REVENUE' AS RevenueSource,
    (SELECT COUNT(*) FROM dbo.Ticket)
    + (SELECT COUNT(*) FROM dbo.vw_BaggageExtraFee WHERE ExtraFee > 0)
    + (SELECT COUNT(*) FROM dbo.ParkingTicket WHERE ExitTime IS NOT NULL),
    CAST(
        ISNULL((SELECT SUM(Price) FROM dbo.Ticket), 0) +
        ISNULL((SELECT SUM(ExtraFee) FROM dbo.vw_BaggageExtraFee), 0) +
        ISNULL((SELECT SUM(Fee) FROM dbo.ParkingTicket WHERE ExitTime IS NOT NULL), 0)
    AS DECIMAL(12, 2)),
    4 AS SortOrder;
GO

-- Report 4: Terminal Parking Summary (Member D Detailed Report)
CREATE OR ALTER VIEW dbo.vw_Report_ParkingSummary AS
SELECT
    tm.TerminalName,
    tm.ParkingHourlyRate AS CurrentHourlyRate,
    COUNT(pt.ParkingTicketID) AS TotalTicketsIssued,
    SUM(CASE WHEN pt.ExitTime IS NULL THEN 1 ELSE 0 END) AS CurrentlyParkedVehicles,
    SUM(CASE WHEN pt.ExitTime IS NOT NULL THEN 1 ELSE 0 END) AS ClosedTickets,
    CAST(ISNULL(SUM(pt.Fee), 0) AS DECIMAL(10, 2)) AS CollectedParkingRevenue
FROM dbo.Terminal tm
LEFT JOIN dbo.ParkingTicket pt ON tm.TerminalID = pt.TerminalID
GROUP BY tm.TerminalName, tm.ParkingHourlyRate;
GO

