USE SQLAirlines;
GO

-- ============================================================
-- 1. CHECK ALL TABLE ROW COUNTS (Confirm Baggage & ParkingTicket >= 20)
-- ============================================================
SELECT t.name AS TableName, SUM(p.rows) AS TotalRows
FROM sys.tables t
JOIN sys.partitions p ON t.object_id = p.object_id
WHERE p.index_id IN (0, 1)
GROUP BY t.name
ORDER BY t.name;

-- ============================================================
-- 2. CHECK ALL 5 MEMBER D VIEWS EXIST
-- ============================================================
SELECT name AS MemberDViews
FROM sys.views
WHERE name IN (
    'vw_BaggageExtraFee',
    'vw_Report_FlightDelays',
    'vw_Report_GateUsage',
    'vw_Report_Revenue',
    'vw_Report_ParkingSummary'
)
ORDER BY name;

-- ============================================================
-- 3. TEST EXTRA-FEE VIEW & ALL 4 MANAGEMENT/DETAIL REPORTS
-- ============================================================
SELECT TOP 10 * FROM dbo.vw_BaggageExtraFee ORDER BY ExtraFee DESC;
SELECT * FROM dbo.vw_Report_FlightDelays;
SELECT * FROM dbo.vw_Report_GateUsage;
SELECT * FROM dbo.vw_Report_Revenue ORDER BY SortOrder;
SELECT * FROM dbo.vw_Report_ParkingSummary;

-- ============================================================
-- 4. TEST "MY DUTIES" + ENTERING ACTUAL DEPARTURE/ARRIVAL TIMES
-- ============================================================
BEGIN TRAN;
    DECLARE @EmpID INT = (SELECT TOP 1 EmployeeID FROM dbo.CrewAssignment ORDER BY EmployeeID);
    DECLARE @InstID INT = (SELECT TOP 1 InstanceID FROM dbo.CrewAssignment WHERE EmployeeID = @EmpID);

    -- Simulate recording actual times on an assigned flight
    UPDATE fi
    SET
        fi.ActualDepartureTime = DATEADD(MINUTE, 25, DATEADD(SECOND, DATEDIFF(SECOND, 0, fs.ScheduledDepartureTime), CAST(fi.FlightDate AS DATETIME))),
        fi.ActualArrivalTime   = DATEADD(MINUTE, 20, DATEADD(SECOND, DATEDIFF(SECOND, 0, fs.ScheduledArrivalTime), CAST(fi.FlightDate AS DATETIME))),
        fi.FlightStatus = 'Landed'
    FROM dbo.FlightInstance fi
    JOIN dbo.FlightSchedule fs ON fi.FlightNumber = fs.FlightNumber
    WHERE fi.InstanceID = @InstID;

    -- Verify "My Duties" output for that employee
    SELECT
        'MY DUTIES TEST' AS TestName,
        CONCAT(e.FirstName, ' ', e.LastName) AS EmployeeName,
        ca.DutyRole,
        fi.FlightNumber,
        fi.FlightDate,
        fi.FlightStatus,
        fi.ActualDepartureTime,
        fi.ActualArrivalTime
    FROM dbo.CrewAssignment ca
    JOIN dbo.Employee e ON ca.EmployeeID = e.EmployeeID
    JOIN dbo.FlightInstance fi ON ca.InstanceID = fi.InstanceID
    WHERE ca.EmployeeID = @EmpID;
ROLLBACK TRAN;

-- ============================================================
-- 5. TEST BAGGAGE CHECK-IN, EXTRA FEE, CAROUSEL ROUTING & STATUS
-- ============================================================
BEGIN TRAN;
    DECLARE @SampleTicketID INT = (SELECT TOP 1 TicketID FROM dbo.Ticket ORDER BY TicketID);
    DECLARE @SampleCarouselID INT = (SELECT TOP 1 CarouselID FROM dbo.BaggageCarousel ORDER BY CarouselID);

    -- Check in a 35 kg bag (overweight in every cabin class)
    INSERT INTO dbo.Baggage (BaggageTag, TicketID, Weight, SpecialHandling, CarouselID)
    VALUES ('BAG-9999', @SampleTicketID, 35.00, 'Fragile', NULL);

    -- Route it to a carousel
    UPDATE dbo.Baggage
    SET CarouselID = @SampleCarouselID
    WHERE BaggageTag = 'BAG-9999';

    -- Toggle carousel status
    UPDATE dbo.BaggageCarousel
    SET CarouselStatus = 'Maintenance'
    WHERE CarouselID = @SampleCarouselID;

    -- Verify ExtraFee calculation + carousel routing + status
    SELECT
        'BAGGAGE & CAROUSEL TEST' AS TestName,
        v.BaggageTag,
        v.CabinClass,
        v.Weight,
        v.WeightAllowanceKg,
        v.ExcessBaggageRatePerKg,
        v.ExtraFee,
        bc.CarouselNumber,
        bc.CarouselStatus
    FROM dbo.vw_BaggageExtraFee v
    JOIN dbo.Baggage b ON v.BaggageTag = b.BaggageTag
    JOIN dbo.BaggageCarousel bc ON b.CarouselID = bc.CarouselID
    WHERE v.BaggageTag = 'BAG-9999';
ROLLBACK TRAN;

-- ============================================================
-- 6. TEST PARKING TICKET ISSUE & CLOSE (2 hrs 15 mins -> 3 hrs fee)
-- ============================================================
BEGIN TRAN;
    DECLARE @TermID INT = (SELECT TOP 1 TerminalID FROM dbo.Terminal ORDER BY TerminalID);
    DECLARE @Now DATETIME = GETDATE();

    INSERT INTO dbo.ParkingTicket (TerminalID, PlateNumber, EntryTime, ExitTime, Fee)
    VALUES (@TermID, 'TEST-999', DATEADD(MINUTE, -135, @Now), NULL, NULL);

    DECLARE @PTID INT = SCOPE_IDENTITY();

    UPDATE pt
    SET
        pt.ExitTime = @Now,
        pt.Fee = CASE
                    WHEN DATEDIFF(MINUTE, pt.EntryTime, @Now) <= 0 THEN 1
                    ELSE CEILING(DATEDIFF(MINUTE, pt.EntryTime, @Now) / 60.0)
                 END * t.ParkingHourlyRate
    FROM dbo.ParkingTicket pt
    JOIN dbo.Terminal t ON pt.TerminalID = t.TerminalID
    WHERE pt.ParkingTicketID = @PTID;

    SELECT
        'PARKING CLOSE TEST' AS TestName,
        pt.PlateNumber,
        t.TerminalName,
        t.ParkingHourlyRate,
        pt.Fee AS CalculatedFee,
        (3 * t.ParkingHourlyRate) AS ExpectedFee
    FROM dbo.ParkingTicket pt
    JOIN dbo.Terminal t ON pt.TerminalID = t.TerminalID
    WHERE pt.ParkingTicketID = @PTID;
ROLLBACK TRAN;