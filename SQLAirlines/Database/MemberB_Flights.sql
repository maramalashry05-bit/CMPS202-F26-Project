-------------------------------------------------------------------
-- Member B: flight operations
-- Run this file AFTER CreateDB.sql (it uses Member A's tables and data).
--
-- Contents
--   1. Helper functions (home airport, day number)
--   2. View FlightInstanceDetails (members C and D can use it too)
--   3. Triggers that enforce the flight rules from the ER report
--   4. Procedure GenerateFlightInstances
--   5. Sample data: airlines, aircraft, schedules, dated flights,
--      gates and crew duties
-------------------------------------------------------------------

Use SQLAirlines
GO

-------------------------------------------------------------------
-- 1. Helper functions
-------------------------------------------------------------------

-- The one airport this system manages (it has the terminals, halls and gates)
create Function dbo.HomeAirport()
Returns char(3)
AS
BEGIN
    Return 'CAI';
END
GO

-- Day number used in ScheduleOperatingDay: 1 = Saturday ... 7 = Friday.
-- 6 Jan 1900 was a Saturday, so this does not depend on SET DATEFIRST.
create Function dbo.DayNumberOf(@Day date)
Returns int
AS
BEGIN
    Return (DATEDIFF(day, '19000106', @Day) % 7) + 1;
END
GO

-------------------------------------------------------------------
-- 2. View: one row per dated flight with everything a screen needs
-------------------------------------------------------------------

create View FlightInstanceDetails
AS
SELECT fi.InstanceID,
       fi.FlightNumber,
       fi.FlightDate,
       fs.AirlineCode,
       al.AirlineName,
       fs.OriginCode,
       fs.DestinationCode,
       o.City AS OriginCity,
       d.City AS DestinationCity,
       -- datetime + datetime adds the time of day to the date
       CAST(fi.FlightDate AS datetime) + CAST(fs.ScheduledDepartureTime AS datetime) AS ScheduledDeparture,
       -- an arrival time earlier than the departure time means the next day
       CAST(fi.FlightDate AS datetime) + CAST(fs.ScheduledArrivalTime AS datetime)
           + CASE WHEN fs.ScheduledArrivalTime < fs.ScheduledDepartureTime THEN 1 ELSE 0 END AS ScheduledArrival,
       fi.ActualDepartureTime,
       fi.ActualArrivalTime,
       fi.FlightStatus,
       fi.RegistrationNo,
       ac.Model,
       ac.SeatingCapacity,
       fi.GateID,
       g.GateCode,
       CASE WHEN fs.OriginCode = dbo.HomeAirport() THEN 1 ELSE 0 END AS IsDeparture
FROM FlightInstance fi
JOIN FlightSchedule fs ON fs.FlightNumber = fi.FlightNumber
JOIN Airline al ON al.AirlineCode = fs.AirlineCode
JOIN Airport o ON o.AirportCode = fs.OriginCode
JOIN Airport d ON d.AirportCode = fs.DestinationCode
JOIN Aircraft ac ON ac.RegistrationNo = fi.RegistrationNo
LEFT JOIN Gate g ON g.GateID = fi.GateID;
GO

-------------------------------------------------------------------
-- 3. Triggers (the database refuses a wrong value even if a form forgets a check)
-------------------------------------------------------------------

create Trigger TR_FlightSchedule_Rules ON FlightSchedule
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Every scheduled flight departs from or arrives at the home airport
    IF EXISTS (SELECT 1 FROM inserted
               WHERE OriginCode <> dbo.HomeAirport() AND DestinationCode <> dbo.HomeAirport())
        THROW 50101, 'Every flight must depart from or arrive at Cairo (CAI).', 1;

    IF EXISTS (SELECT 1 FROM inserted WHERE ScheduledDepartureTime = ScheduledArrivalTime)
        THROW 50102, 'The departure and arrival times cannot be the same.', 1;

    -- A new departure time must not break the 60-minute gate rule for flights that already have gates
    IF UPDATE(ScheduledDepartureTime) AND EXISTS (
        SELECT 1
        FROM FlightInstanceDetails a
        JOIN inserted i ON i.FlightNumber = a.FlightNumber
        JOIN FlightInstanceDetails b ON b.GateID = a.GateID AND b.InstanceID <> a.InstanceID
        WHERE a.FlightStatus <> 'Cancelled' AND b.FlightStatus <> 'Cancelled'
          AND ABS(DATEDIFF(minute, a.ScheduledDeparture, b.ScheduledDeparture)) < 60)
        THROW 50103, 'With the new time, a gate would serve two flights less than 60 minutes apart. Move those flights to other gates first.', 1;
END
GO

create Trigger TR_FlightInstance_Rules ON FlightInstance
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- The aircraft must belong to the airline that publishes the schedule
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN FlightSchedule fs ON fs.FlightNumber = i.FlightNumber
               JOIN Aircraft ac ON ac.RegistrationNo = i.RegistrationNo
               WHERE ac.AirlineCode <> fs.AirlineCode)
        THROW 50111, 'The aircraft must belong to the airline that publishes this flight.', 1;

    -- Only an Active aircraft can be given to a flight
    IF UPDATE(RegistrationNo) AND EXISTS (SELECT 1
               FROM inserted i
               JOIN Aircraft ac ON ac.RegistrationNo = i.RegistrationNo
               WHERE ac.AircraftStatus <> 'Active' AND i.FlightStatus <> 'Cancelled')
        THROW 50112, 'Only an Active aircraft can be assigned to a flight.', 1;

    -- A smaller aircraft cannot replace one when more tickets are already sold
    IF UPDATE(RegistrationNo) AND EXISTS (SELECT 1
               FROM inserted i
               JOIN Aircraft ac ON ac.RegistrationNo = i.RegistrationNo
               WHERE ac.SeatingCapacity < (SELECT COUNT(*) FROM Ticket t WHERE t.InstanceID = i.InstanceID))
        THROW 50113, 'This aircraft has fewer seats than the tickets already sold for the flight.', 1;

    -- Gates are only for flights departing from the home airport
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN FlightSchedule fs ON fs.FlightNumber = i.FlightNumber
               WHERE i.GateID IS NOT NULL AND fs.OriginCode <> dbo.HomeAirport())
        THROW 50114, 'A gate can only be assigned to a flight departing from Cairo.', 1;

    -- A gate under maintenance cannot be given to a flight
    IF UPDATE(GateID) AND EXISTS (SELECT 1
               FROM inserted i
               JOIN Gate g ON g.GateID = i.GateID
               WHERE g.GateStatus = 'Maintenance')
        THROW 50115, 'This gate is under maintenance.', 1;

    -- One gate cannot serve two flights departing less than 60 minutes apart
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN FlightInstanceDetails a ON a.InstanceID = i.InstanceID
               JOIN FlightInstanceDetails b ON b.GateID = a.GateID AND b.InstanceID <> a.InstanceID
               WHERE a.GateID IS NOT NULL
                 AND a.FlightStatus <> 'Cancelled' AND b.FlightStatus <> 'Cancelled'
                 AND ABS(DATEDIFF(minute, a.ScheduledDeparture, b.ScheduledDeparture)) < 60)
        THROW 50116, 'This gate already serves another flight departing less than 60 minutes before or after this one.', 1;
END
GO

create Trigger TR_CrewAssignment_NoOverlap ON CrewAssignment
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- An employee cannot have two duties whose shifts overlap
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN CrewAssignment c ON c.EmployeeID = i.EmployeeID AND c.InstanceID <> i.InstanceID
               WHERE c.ShiftStartTime < i.ShiftEndTime AND i.ShiftStartTime < c.ShiftEndTime)
        THROW 50121, 'This employee already has another duty whose shift overlaps these times.', 1;
END
GO

-------------------------------------------------------------------
-- 4. Generate dated flights from a schedule
--    Creates one FlightInstance for every operating day between the two dates.
--    Days that already have the flight are skipped. Returns the number created.
-------------------------------------------------------------------

create Procedure GenerateFlightInstances
    @FlightNumber varchar(8),
    @FromDate date,
    @ToDate date,
    @RegistrationNo varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM FlightSchedule WHERE FlightNumber = @FlightNumber)
        THROW 50131, 'This flight number does not exist.', 1;
    IF @ToDate < @FromDate
        THROW 50132, 'The last date must be on or after the first date.', 1;
    IF DATEDIFF(day, @FromDate, @ToDate) > 92
        THROW 50133, 'You can generate at most 3 months of flights at a time.', 1;

    DECLARE @Day date = @FromDate;
    DECLARE @Created int = 0;

    BEGIN TRANSACTION;
    WHILE @Day <= @ToDate
    BEGIN
        IF EXISTS (SELECT 1 FROM ScheduleOperatingDay
                   WHERE FlightNumber = @FlightNumber AND DayNumber = dbo.DayNumberOf(@Day))
           AND NOT EXISTS (SELECT 1 FROM FlightInstance
                           WHERE FlightNumber = @FlightNumber AND FlightDate = @Day)
        BEGIN
            INSERT INTO FlightInstance(FlightNumber, FlightDate, RegistrationNo)
            VALUES (@FlightNumber, @Day, @RegistrationNo);
            SET @Created = @Created + 1;
        END
        SET @Day = DATEADD(day, 1, @Day);
    END
    COMMIT;

    SELECT @Created AS Created;
END
GO

-------------------------------------------------------------------
-- 5. Sample data (Member B's tables)
-------------------------------------------------------------------

Insert INTO Airline(AirlineCode,AirlineName,Country,ExcessBaggageRatePerKg)
Values
('MS','EgyptAir','Egypt',60.00),
('SM','Air Cairo','Egypt',45.00),
('NP','Nile Air','Egypt',45.00),
('EK','Emirates','United Arab Emirates',90.00),
('EY','Etihad Airways','United Arab Emirates',85.00),
('QR','Qatar Airways','Qatar',90.00),
('SV','Saudia','Saudi Arabia',70.00),
('TK','Turkish Airlines','Turkey',75.00),
('LH','Lufthansa','Germany',110.00),
('AF','Air France','France',110.00),
('BA','British Airways','United Kingdom',120.00),
('RJ','Royal Jordanian','Jordan',65.00),
('KU','Kuwait Airways','Kuwait',70.00),
('ME','Middle East Airlines','Lebanon',65.00),
('A3','Aegean Airlines','Greece',80.00),
('AZ','ITA Airways','Italy',100.00),
('G9','Air Arabia','United Arab Emirates',55.00),
('WY','Oman Air','Oman',75.00),
('GF','Gulf Air','Bahrain',70.00),
('KL','KLM Royal Dutch Airlines','Netherlands',110.00);

Insert INTO Aircraft(RegistrationNo,Model,SeatingCapacity,AircraftStatus,AirlineCode)
Values
('SU-GDL','Boeing 777-300ER',346,'Active','MS'),
('SU-GDM','Boeing 787-9',309,'Active','MS'),
('SU-GFJ','Airbus A320neo',144,'Active','MS'),
('SU-GCK','Airbus A330-300',301,'Active','MS'),
('SU-GDA','Boeing 737-800',154,'Active','MS'),
('SU-GER','Airbus A220-300',140,'Maintenance','MS'),
('SU-BUL','Airbus A320',174,'Active','SM'),
('SU-BUM','Airbus A320neo',180,'Active','SM'),
('SU-NBA','Airbus A320',174,'Active','NP'),
('A6-EGA','Boeing 777-300ER',354,'Active','EK'),
('A6-EUA','Airbus A380-800',517,'Active','EK'),
('A6-BLA','Boeing 787-9',299,'Active','EY'),
('A7-BEA','Boeing 777-300ER',354,'Active','QR'),
('A7-ANA','Airbus A350-1000',327,'Active','QR'),
('HZ-AK11','Boeing 777-300ER',386,'Active','SV'),
('HZ-AS21','Airbus A320',144,'Active','SV'),
('TC-JJA','Boeing 777-300ER',349,'Active','TK'),
('TC-LNA','Airbus A321neo',182,'Active','TK'),
('D-AIXA','Airbus A350-900',293,'Active','LH'),
('F-HRBA','Boeing 787-9',279,'Active','AF'),
('G-ZBKA','Boeing 787-9',216,'Active','BA'),
('JY-BAA','Boeing 787-8',270,'Active','RJ'),
('JY-AYU','Airbus A320',144,'Retired','RJ'),
('9K-AOA','Boeing 777-300ER',334,'Active','KU'),
('OD-MRL','Airbus A321neo',160,'Active','ME'),
('SX-DVA','Airbus A320',174,'Active','A3'),
('EI-DTA','Airbus A320',174,'Active','AZ');

-- Times are local clock times. An arrival earlier than the departure means the next day.
Insert INTO FlightSchedule(FlightNumber,ScheduledDepartureTime,ScheduledArrivalTime,AirlineCode,OriginCode,DestinationCode)
Values
('MS777','11:00','16:30','MS','CAI','JFK'),
('MS778','18:30','11:00','MS','JFK','CAI'),
('MS911','09:30','14:00','MS','CAI','DXB'),
('MS912','15:30','17:30','MS','DXB','CAI'),
('MS053','07:00','08:00','MS','CAI','SSH'),
('MS054','09:00','10:00','MS','SSH','CAI'),
('MS795','08:15','12:00','MS','CAI','LHR'),
('SM381','06:30','07:30','SM','CAI','HRG'),
('SM382','08:30','09:30','SM','HRG','CAI'),
('NP131','13:00','15:00','NP','CAI','JED'),
('NP132','16:30','18:30','NP','JED','CAI'),
('EK924','07:45','09:55','EK','DXB','CAI'),
('EK927','12:00','16:20','EK','CAI','DXB'),
('QR1301','08:00','10:30','QR','DOH','CAI'),
('QR1302','11:45','16:00','QR','CAI','DOH'),
('SV305','10:00','12:00','SV','JED','CAI'),
('SV306','13:15','15:15','SV','CAI','JED'),
('TK690','09:40','11:40','TK','IST','CAI'),
('TK691','12:40','16:20','TK','CAI','IST'),
('LH584','10:20','15:00','LH','FRA','CAI'),
('LH585','16:00','19:40','LH','CAI','FRA'),
('AF506','11:25','16:45','AF','CDG','CAI'),
('AF507','18:00','22:05','AF','CAI','CDG'),
('BA154','13:00','19:55','BA','LHR','CAI'),
('BA155','21:30','01:45','BA','CAI','LHR'),
('RJ501','07:15','08:30','RJ','AMM','CAI'),
('RJ502','09:30','11:15','RJ','CAI','AMM'),
('KU543','06:00','08:10','KU','KWI','CAI'),
('KU544','09:20','11:30','KU','CAI','KWI');

-- Daily flights (1 = Saturday ... 7 = Friday)
Insert INTO ScheduleOperatingDay(FlightNumber,DayNumber)
SELECT f.FlightNumber, d.DayNumber
FROM (Values ('MS911'),('MS912'),('MS053'),('MS054'),('MS795'),('SM381'),('SM382'),
             ('EK924'),('EK927'),('QR1301'),('QR1302'),('TK690'),('TK691'),
             ('BA154'),('BA155'),('RJ501'),('RJ502')) f(FlightNumber)
CROSS JOIN (Values (1),(2),(3),(4),(5),(6),(7)) d(DayNumber);

-- Flights on some days only
Insert INTO ScheduleOperatingDay(FlightNumber,DayNumber)
Values
('MS777',1),('MS777',3),('MS777',5),
('MS778',1),('MS778',3),('MS778',5),
('NP131',2),('NP131',4),('NP131',6),
('NP132',2),('NP132',4),('NP132',6),
('SV305',1),('SV305',2),('SV305',4),('SV305',6),
('SV306',1),('SV306',2),('SV306',4),('SV306',6),
('LH584',1),('LH584',2),('LH584',4),('LH584',6),
('LH585',1),('LH585',2),('LH585',4),('LH585',6),
('AF506',2),('AF506',4),('AF506',7),
('AF507',2),('AF507',4),('AF507',7),
('KU543',3),('KU543',5),('KU543',7),
('KU544',3),('KU544',5),('KU544',7);
GO

-- Dated flights from 3 days ago to 10 days ahead, so the data always looks current
DECLARE @Today date = CAST(GETDATE() AS date);
DECLARE @From date = DATEADD(day, -3, @Today);
DECLARE @To date = DATEADD(day, 10, @Today);

DECLARE @Plan TABLE (FlightNumber varchar(8), RegistrationNo varchar(10));
Insert INTO @Plan Values
('MS777','SU-GDL'),('MS778','SU-GDL'),('MS911','SU-GDM'),('MS912','SU-GDM'),
('MS053','SU-GFJ'),('MS054','SU-GFJ'),('MS795','SU-GCK'),
('SM381','SU-BUL'),('SM382','SU-BUL'),('NP131','SU-NBA'),('NP132','SU-NBA'),
('EK924','A6-EGA'),('EK927','A6-EGA'),('QR1301','A7-BEA'),('QR1302','A7-BEA'),
('SV305','HZ-AK11'),('SV306','HZ-AK11'),('TK690','TC-JJA'),('TK691','TC-JJA'),
('LH584','D-AIXA'),('LH585','D-AIXA'),('AF506','F-HRBA'),('AF507','F-HRBA'),
('BA154','G-ZBKA'),('BA155','G-ZBKA'),('RJ501','JY-BAA'),('RJ502','JY-BAA'),
('KU543','9K-AOA'),('KU544','9K-AOA');

DECLARE @FN varchar(8), @Reg varchar(10);
DECLARE @Results TABLE (Created int);
DECLARE plan_cursor CURSOR LOCAL FAST_FORWARD FOR SELECT FlightNumber, RegistrationNo FROM @Plan;
OPEN plan_cursor;
FETCH NEXT FROM plan_cursor INTO @FN, @Reg;
WHILE @@FETCH_STATUS = 0
BEGIN
    Insert INTO @Results EXEC GenerateFlightInstances @FN, @From, @To, @Reg;
    FETCH NEXT FROM plan_cursor INTO @FN, @Reg;
END
CLOSE plan_cursor;
DEALLOCATE plan_cursor;

-- Statuses: every 4th flight is about 45 minutes late, the rest are on time
-- Flights that have already landed
UPDATE fi
SET FlightStatus = 'Landed',
    ActualDepartureTime = DATEADD(minute, CASE WHEN fi.InstanceID % 4 = 0 THEN 45 ELSE 3 END, d.ScheduledDeparture),
    ActualArrivalTime   = DATEADD(minute, CASE WHEN fi.InstanceID % 4 = 0 THEN 40 ELSE -5 END, d.ScheduledArrival)
FROM FlightInstance fi
JOIN FlightInstanceDetails d ON d.InstanceID = fi.InstanceID
WHERE d.ScheduledArrival < GETDATE();

-- Flights in the air right now
UPDATE fi
SET FlightStatus = 'Departed',
    ActualDepartureTime = DATEADD(minute, CASE WHEN fi.InstanceID % 4 = 0 THEN 45 ELSE 3 END, d.ScheduledDeparture)
FROM FlightInstance fi
JOIN FlightInstanceDetails d ON d.InstanceID = fi.InstanceID
WHERE d.ScheduledDeparture < GETDATE() AND d.ScheduledArrival >= GETDATE();

-- Flights still to come
UPDATE fi
SET FlightStatus = CASE WHEN fi.InstanceID % 4 = 0 THEN 'Delayed'
                        WHEN fi.FlightDate = @Today THEN 'On Time'
                        ELSE 'Scheduled' END
FROM FlightInstance fi
JOIN FlightInstanceDetails d ON d.InstanceID = fi.InstanceID
WHERE d.ScheduledDeparture >= GETDATE();

-- A few cancelled flights later in the period
UPDATE FlightInstance
SET FlightStatus = 'Cancelled'
WHERE FlightDate > DATEADD(day, 3, @Today) AND InstanceID % 23 = 0;

-- Gates: each departure from Cairo gets a free gate (60-minute rule, no maintenance gates)
DECLARE @ID int;
DECLARE gate_cursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT InstanceID FROM FlightInstanceDetails
    WHERE IsDeparture = 1 AND FlightStatus <> 'Cancelled'
    ORDER BY ScheduledDeparture;
OPEN gate_cursor;
FETCH NEXT FROM gate_cursor INTO @ID;
WHILE @@FETCH_STATUS = 0
BEGIN
    UPDATE FlightInstance
    SET GateID = (SELECT TOP 1 g.GateID
                  FROM Gate g
                  JOIN Hall h ON h.HallID = g.HallID
                  WHERE g.GateStatus <> 'Maintenance'
                    AND h.HallType IN ('Departure','Mixed')
                    AND NOT EXISTS (SELECT 1
                                    FROM FlightInstanceDetails o
                                    JOIN FlightInstanceDetails me ON me.InstanceID = @ID
                                    WHERE o.GateID = g.GateID
                                      AND o.FlightStatus <> 'Cancelled'
                                      AND ABS(DATEDIFF(minute, o.ScheduledDeparture, me.ScheduledDeparture)) < 60)
                  ORDER BY (g.GateID * 7 + @ID) % 20)
    WHERE InstanceID = @ID;
    FETCH NEXT FROM gate_cursor INTO @ID;
END
CLOSE gate_cursor;
DEALLOCATE gate_cursor;

-- Crew duties (CrewAssignment): flight crew from 90 minutes before departure
-- to 30 minutes after arrival; gate and ramp agents around the departure.
-- EmployeeIDs come from Member A's Employee data.
Insert INTO CrewAssignment(EmployeeID,InstanceID,DutyRole,ShiftStartTime,ShiftEndTime)
SELECT c.EmployeeID, d.InstanceID, c.DutyRole,
       DATEADD(minute, -90, d.ScheduledDeparture), DATEADD(minute, 30, d.ScheduledArrival)
FROM FlightInstanceDetails d
CROSS JOIN (Values (22,'Captain'),(23,'First Officer'),(24,'Cabin Crew'),(25,'Cabin Crew'),(26,'Purser')) c(EmployeeID,DutyRole)
WHERE d.FlightNumber = 'MS911'
  AND d.FlightDate BETWEEN DATEADD(day, -1, @Today) AND DATEADD(day, 2, @Today);

Insert INTO CrewAssignment(EmployeeID,InstanceID,DutyRole,ShiftStartTime,ShiftEndTime)
SELECT c.EmployeeID, d.InstanceID, c.DutyRole,
       DATEADD(minute, -60, d.ScheduledDeparture), DATEADD(minute, 15, d.ScheduledDeparture)
FROM FlightInstanceDetails d
JOIN (Values (7,'Gate Agent','EK927'),(8,'Gate Agent','TK691'),(17,'Gate Agent','SV306'),
             (16,'Ramp Agent','MS795'),(21,'Ramp Agent','RJ502')) c(EmployeeID,DutyRole,FlightNumber)
     ON c.FlightNumber = d.FlightNumber
WHERE d.FlightDate BETWEEN DATEADD(day, -1, @Today) AND DATEADD(day, 1, @Today);
GO
