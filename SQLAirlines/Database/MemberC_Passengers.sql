-------------------------------------------------------------------
-- Member C: passengers, bookings and tickets
-- Run this file AFTER CreateDB.sql and MemberB_Flights.sql, on the same day
-- as MemberB_Flights.sql (the sample tickets use B's flights from 3 days ago
-- to 3 days ahead).
--
-- Contents
--   1. Helper functions: seat map, ticket price, baggage extra fee
--   2. Trigger TR_Ticket_Rules (cancelled flight, capacity, seat and cabin)
--   3. View BookingTotals (derived attribute Booking.TotalPrice)
--   4. Sample data: 24 passengers, 4 passenger accounts, 21 bookings, 36 tickets
-------------------------------------------------------------------

Use SQLAirlines
GO

-------------------------------------------------------------------
-- 1. Helper functions
-------------------------------------------------------------------

-- Seat map used by every aircraft: 6 seats per row (A to F), numbered from the front.
--   rows 1-2  = First, rows 3-5 = Business, row 6 and after = Economy
-- An aircraft with SeatingCapacity N has the first N seats (1A, 1B, ... ).
-- Returns the cabin of the seat, or NULL if the seat does not exist on that aircraft.
create Function dbo.CabinOfSeat(@Seat varchar(4), @Capacity int)
Returns varchar(10)
AS
BEGIN
    IF @Seat IS NULL OR LEN(@Seat) < 2
        Return NULL;

    DECLARE @RowText varchar(3) = LEFT(@Seat, LEN(@Seat) - 1);
    DECLARE @Letter int = CHARINDEX(RIGHT(@Seat, 1), 'ABCDEF');

    IF @RowText LIKE '%[^0-9]%' OR @RowText LIKE '0%' OR @Letter = 0
        Return NULL;

    DECLARE @Row int = CAST(@RowText AS int);
    IF (@Row - 1) * 6 + @Letter > @Capacity
        Return NULL;

    Return CASE WHEN @Row <= 2 THEN 'First'
                WHEN @Row <= 5 THEN 'Business'
                ELSE 'Economy' END;
END
GO

-- Ticket price in EGP: 1500 + 15 per scheduled minute of flight, times the cabin factor
-- (Economy x1, Business x2.5, First x4), rounded to 10 EGP.
create Function dbo.TicketPrice(@InstanceID int, @CabinClass varchar(10))
Returns decimal(10,2)
AS
BEGIN
    DECLARE @Minutes int = (SELECT DATEDIFF(minute, ScheduledDeparture, ScheduledArrival)
                            FROM FlightInstanceDetails WHERE InstanceID = @InstanceID);
    DECLARE @Factor decimal(4,2) = CASE @CabinClass WHEN 'First' THEN 4.0
                                                    WHEN 'Business' THEN 2.5
                                                    ELSE 1.0 END;
    Return ROUND((1500 + 15 * @Minutes) * @Factor, -1);
END
GO

-- Derived attribute Baggage.ExtraFee (ER report):
--   max(0, Weight - allowance) x the airline's ExcessBaggageRatePerKg
--   allowance per bag: 23 kg in Economy, 32 kg in Business and First.
-- Member D can use this in the baggage check-in screen too.
create Function dbo.BaggageExtraFee(@Weight decimal(5,2), @CabinClass varchar(10), @RatePerKg decimal(8,2))
Returns decimal(10,2)
AS
BEGIN
    DECLARE @Allowance decimal(5,2) = CASE WHEN @CabinClass = 'Economy' THEN 23 ELSE 32 END;
    IF @Weight <= @Allowance
        Return 0;
    Return (@Weight - @Allowance) * @RatePerKg;
END
GO

-------------------------------------------------------------------
-- 2. Ticket rules (the database refuses a wrong ticket even if a form misses a check)
--    The UNIQUE constraints in CreateDB.sql already make each seat used once per
--    flight and each traveller appear once per flight.
-------------------------------------------------------------------

create Trigger TR_Ticket_Rules ON Ticket
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- A ticket for a cancelled flight cannot be issued
    IF UPDATE(InstanceID) AND EXISTS (SELECT 1
               FROM inserted i
               JOIN FlightInstance fi ON fi.InstanceID = i.InstanceID
               WHERE fi.FlightStatus = 'Cancelled')
        THROW 50301, 'This flight is cancelled, so tickets cannot be issued for it.', 1;

    -- A flight cannot sell more tickets than its aircraft's SeatingCapacity
    IF EXISTS (SELECT 1
               FROM (SELECT DISTINCT InstanceID FROM inserted) i
               JOIN FlightInstanceDetails d ON d.InstanceID = i.InstanceID
               WHERE (SELECT COUNT(*) FROM Ticket t WHERE t.InstanceID = i.InstanceID) > d.SeatingCapacity)
        THROW 50302, 'This flight is full: it has no seats left.', 1;

    -- The seat must exist on the aircraft
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN FlightInstanceDetails d ON d.InstanceID = i.InstanceID
               WHERE dbo.CabinOfSeat(i.SeatNumber, d.SeatingCapacity) IS NULL)
        THROW 50303, 'This seat number does not exist on the aircraft of this flight.', 1;

    -- The seat must be in the cabin class of the ticket
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN FlightInstanceDetails d ON d.InstanceID = i.InstanceID
               WHERE dbo.CabinOfSeat(i.SeatNumber, d.SeatingCapacity) <> i.CabinClass)
        THROW 50304, 'The seat is not in the chosen cabin class (rows 1-2 First, 3-5 Business, 6 and after Economy).', 1;
END
GO

-------------------------------------------------------------------
-- 3. View: Booking.TotalPrice (derived, never stored)
--    TotalPrice = sum of its tickets' Price + sum of ExtraFee for their bags
-------------------------------------------------------------------

create View BookingTotals
AS
SELECT b.BookingID,
       b.BookingDate,
       b.BookerID,
       (SELECT COUNT(*) FROM Ticket t WHERE t.BookingID = b.BookingID) AS TicketCount,
       ISNULL((SELECT SUM(t.Price) FROM Ticket t WHERE t.BookingID = b.BookingID), 0) AS TicketsTotal,
       ISNULL((SELECT SUM(dbo.BaggageExtraFee(bg.Weight, t.CabinClass, al.ExcessBaggageRatePerKg))
               FROM Baggage bg
               JOIN Ticket t ON t.TicketID = bg.TicketID
               JOIN FlightInstance fi ON fi.InstanceID = t.InstanceID
               JOIN FlightSchedule fs ON fs.FlightNumber = fi.FlightNumber
               JOIN Airline al ON al.AirlineCode = fs.AirlineCode
               WHERE t.BookingID = b.BookingID), 0) AS BaggageFees,
       ISNULL((SELECT SUM(t.Price) FROM Ticket t WHERE t.BookingID = b.BookingID), 0)
     + ISNULL((SELECT SUM(dbo.BaggageExtraFee(bg.Weight, t.CabinClass, al.ExcessBaggageRatePerKg))
               FROM Baggage bg
               JOIN Ticket t ON t.TicketID = bg.TicketID
               JOIN FlightInstance fi ON fi.InstanceID = t.InstanceID
               JOIN FlightSchedule fs ON fs.FlightNumber = fi.FlightNumber
               JOIN Airline al ON al.AirlineCode = fs.AirlineCode
               WHERE t.BookingID = b.BookingID), 0) AS TotalPrice
FROM Booking b;
GO

-------------------------------------------------------------------
-- 4. Sample data (Member C's tables)
-------------------------------------------------------------------

Insert INTO Passenger(FirstName,LastName,PassportNumber,Nationality,DateOfBirth,Email,Phone)
Values
('Sara','Hassan','A10234567','Egyptian','1990-04-12','sara.hassan@mail.com','01001234567'),
('Omar','Khaled','A10345678','Egyptian','1985-09-03','omar.khaled@mail.com','01112345678'),
('Nadia','Fouad','A10456789','Egyptian','1978-01-25','nadia.fouad@mail.com','01223456789'),
('Ali','Youssef','A10567890','Egyptian','1999-11-30','ali.youssef@mail.com','01534567890'),
('Hana','Hassan','A10678901','Egyptian','1988-06-17',NULL,NULL),
('Adam','Hassan','A10789012','Egyptian','2016-02-08',NULL,NULL),
('Mohamed','Khaled','A10890123','Egyptian','1983-07-21',NULL,'01098765432'),
('Laila','Khaled','A10901234','Egyptian','1952-03-14',NULL,NULL),
('John','Smith','GB5123987','British','1975-05-02','john.smith@mail.co.uk','+447700900123'),
('Emma','Smith','GB5124001','British','1977-08-19','emma.smith@mail.co.uk',NULL),
('Fatima','Al-Harbi','SA3301122','Saudi','1992-12-01','fatima.harbi@mail.sa',NULL),
('Khalid','Al-Harbi','SA3301133','Saudi','1989-10-10',NULL,'+966500112233'),
('Mehmet','Yilmaz','TR7765432','Turkish','1980-02-29','mehmet.yilmaz@mail.com.tr',NULL),
('Ayse','Yilmaz','TR7765433','Turkish','1982-04-04',NULL,NULL),
('Lukas','Becker','DE4410098','German','1994-07-15','lukas.becker@mail.de',NULL),
('Sophie','Martin','FR2208877','French','1997-09-23','sophie.martin@mail.fr','+33612345678'),
('Rashid','Al-Mansoori','AE9001234','Emirati','1986-01-05','rashid.mansoori@mail.ae',NULL),
('Maryam','Al-Kuwari','QA6005678','Qatari','1991-03-30',NULL,NULL),
('Yara','Haddad','LB1203456','Lebanese','1995-08-08','yara.haddad@mail.lb',NULL),
('Zaid','Nasser','JO8807654','Jordanian','1993-06-26',NULL,'+962791234567'),
('Giulia','Rossi','IT5550123','Italian','1998-12-12','giulia.rossi@mail.it',NULL),
('Nikos','Papadopoulos','GR3332211','Greek','1987-10-31',NULL,NULL),
('Ahmed','Mahmoud','A11012345','Egyptian','2000-01-20','ahmed.mahmoud@mail.com','01087654321'),
('Mariam','Adel','A11123456','Egyptian','1984-05-09','mariam.adel@mail.com',NULL);

-- Passenger accounts (password Pass@123). The other passengers were booked by someone else and have no account.
Insert INTO UserAccount(Username,PasswordHash,Role,PassengerID)
SELECT a.Username, CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2), 'Passenger', p.PassengerID
FROM (Values ('sara.hassan','A10234567'),('omar.khaled','A10345678'),
             ('nadia.fouad','A10456789'),('ali.youssef','A10567890')) a(Username,Passport)
JOIN Passenger p ON p.PassportNumber = a.Passport;
GO

-- Bookings and tickets. Each line is one ticket; lines with the same BookingNo form one booking.
-- DayOffset is the flight date relative to today (negative = already flown).
-- Only daily flights within 3 days of today are used, so none of them is cancelled by MemberB_Flights.sql.
DECLARE @Today date = CAST(GETDATE() AS date);

DECLARE @Plan TABLE (BookingNo int, BookerPassport varchar(20), TravellerPassport varchar(20),
                     FlightNumber varchar(8), DayOffset int, SeatNumber varchar(4),
                     CabinClass varchar(10), SpecialRequest varchar(200));
Insert INTO @Plan Values
-- Sara books her family to Dubai, and her own return
(1,'A10234567','A10234567','MS911',-2,'14A','Economy',NULL),
(1,'A10234567','A10678901','MS911',-2,'14B','Economy',NULL),
(1,'A10234567','A10789012','MS911',-2,'14C','Economy','Child meal'),
(2,'A10234567','A10234567','MS912', 2,'20A','Economy',NULL),
-- Omar takes his brother and mother to Sharm El Sheikh, then flies back alone
(3,'A10345678','A10345678','MS053', 1,'3A','Business',NULL),
(3,'A10345678','A10890123','MS053', 1,'3B','Business',NULL),
(3,'A10345678','A10901234','MS053', 1,'3C','Business','Wheelchair'),
(17,'A10345678','A10345678','MS054', 3,'16D','Economy',NULL),
-- Nadia flies First to Dubai and back
(4,'A10456789','A10456789','EK927',-1,'1A','First','Vegetarian meal'),
(18,'A10456789','A10456789','EK924', 3,'1B','First','Vegetarian meal'),
-- Ali and Ahmed to Istanbul
(5,'A10567890','A10567890','TK691', 3,'10D','Economy',NULL),
(5,'A10567890','A11012345','TK691', 3,'10E','Economy',NULL),
-- The Smiths arrive from London and fly back
(6,'GB5123987','GB5123987','BA154',-3,'4A','Business',NULL),
(6,'GB5123987','GB5124001','BA154',-3,'4B','Business',NULL),
(7,'GB5123987','GB5123987','BA155', 2,'4A','Business',NULL),
(7,'GB5123987','GB5124001','BA155', 2,'4B','Business','Extra legroom'),
-- Others
(8,'SA3301122','SA3301122','QR1302', 1,'15A','Economy',NULL),
(8,'SA3301122','SA3301133','QR1302', 1,'15B','Economy',NULL),
(9,'TR7765432','TR7765432','TK690',-2,'22A','Economy',NULL),
(9,'TR7765432','TR7765433','TK690',-2,'22B','Economy',NULL),
(10,'DE4410098','DE4410098','MS795', 1,'30F','Economy',NULL),
(11,'FR2208877','FR2208877','EK924',-1,'12C','Economy','Extra legroom'),
(12,'AE9001234','AE9001234','EK927', 2,'5A','Business',NULL),
(12,'AE9001234','QA6005678','EK927', 2,'5B','Business',NULL),
(13,'LB1203456','LB1203456','RJ502', 1,'8A','Economy',NULL),
(13,'LB1203456','JO8807654','RJ502', 1,'8B','Economy',NULL),
(14,'IT5550123','IT5550123','SM381',-1,'7A','Economy',NULL),
(14,'IT5550123','GR3332211','SM381',-1,'7B','Economy',NULL),
(15,'A11123456','A11123456','QR1301',-3,'2A','First','Wheelchair'),
(16,'A11012345','A11012345','RJ501',-2,'9C','Economy',NULL),
-- Ali flies back from Hurghada with Mohamed
(19,'A10567890','A10567890','SM382',-1,'11A','Economy',NULL),
(19,'A10567890','A10890123','SM382',-1,'11B','Economy',NULL),
-- Zaid and Yara fly in from Amman
(20,'JO8807654','JO8807654','RJ501', 2,'12A','Economy',NULL),
(20,'JO8807654','LB1203456','RJ501', 2,'12B','Economy','Vegetarian meal'),
-- Mariam and Ahmed fly back from Sharm El Sheikh
(21,'A11123456','A11123456','MS054', 2,'16A','Economy','Wheelchair'),
(21,'A11123456','A11012345','MS054', 2,'16B','Economy',NULL);

DECLARE @No int, @BookerID int, @FlightDate date, @BookingID int;
DECLARE booking_cursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT BookingNo, MIN(p.PassengerID), MIN(DATEADD(day, pl.DayOffset, @Today))
    FROM @Plan pl JOIN Passenger p ON p.PassportNumber = pl.BookerPassport
    GROUP BY BookingNo ORDER BY BookingNo;
OPEN booking_cursor;
FETCH NEXT FROM booking_cursor INTO @No, @BookerID, @FlightDate;
WHILE @@FETCH_STATUS = 0
BEGIN
    -- booked 10 to 16 days before the flight
    Insert INTO Booking(BookingDate, BookerID)
    Values (DATEADD(hour, 9 + @No % 10, CAST(DATEADD(day, -(10 + @No % 7), @FlightDate) AS datetime)), @BookerID);
    SET @BookingID = SCOPE_IDENTITY();

    Insert INTO Ticket(SeatNumber, CabinClass, Price, SpecialRequest, BookingID, TravellerID, InstanceID)
    SELECT pl.SeatNumber, pl.CabinClass, dbo.TicketPrice(fi.InstanceID, pl.CabinClass),
           pl.SpecialRequest, @BookingID, p.PassengerID, fi.InstanceID
    FROM @Plan pl
    JOIN Passenger p ON p.PassportNumber = pl.TravellerPassport
    JOIN FlightInstance fi ON fi.FlightNumber = pl.FlightNumber
                          AND fi.FlightDate = DATEADD(day, pl.DayOffset, @Today)
    WHERE pl.BookingNo = @No;

    FETCH NEXT FROM booking_cursor INTO @No, @BookerID, @FlightDate;
END
CLOSE booking_cursor;
DEALLOCATE booking_cursor;
GO
