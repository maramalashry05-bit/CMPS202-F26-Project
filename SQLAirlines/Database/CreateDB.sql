Create Database SQLAirlines
GO

Use SQLAirlines
GO

-------------------------------------------------------------------
-- 1. Airport infrastructure
-------------------------------------------------------------------

create Table Airport
(
AirportCode char(3) Primary Key,
AirportName varchar(100) NOT NULL,
City varchar(60) NOT NULL,
Country varchar(60) NOT NULL
);

create Table Terminal
(
TerminalID int Identity(1,1) Primary Key,
TerminalName varchar(50) NOT NULL Unique,
Capacity int NOT NULL Check (Capacity>0),
ParkingHourlyRate decimal(8,2) NOT NULL Check (ParkingHourlyRate>=0)
);

create Table Hall
(
HallID int Identity(1,1) Primary Key,
HallName varchar(50) NOT NULL,
HallType varchar(10) NOT NULL Check (HallType IN ('Departure','Arrival','Mixed')),
TerminalID int NOT NULL,

        FOREIGN KEY (TerminalID)
        REFERENCES Terminal(TerminalID)
);

create Table Gate
(
GateID int Identity(1,1) Primary Key,
GateCode varchar(10) NOT NULL Unique,
GateStatus varchar(12) NOT NULL Default 'Available' Check (GateStatus IN ('Available','Occupied','Maintenance')),
HallID int NOT NULL,

        FOREIGN KEY (HallID)
        REFERENCES Hall(HallID)
);

create Table BaggageCarousel
(
CarouselID int Identity(1,1) Primary Key,
CarouselNumber int NOT NULL Unique,
CarouselStatus varchar(12) NOT NULL Default 'Available' Check (CarouselStatus IN ('Available','Maintenance')),
HallID int NOT NULL,

        FOREIGN KEY (HallID)
        REFERENCES Hall(HallID)
);

create Table ParkingTicket
(
ParkingTicketID int Identity(1,1) Primary Key,
PlateNumber varchar(15) NOT NULL,
EntryTime datetime NOT NULL Default GETDATE(),
ExitTime datetime NULL,
Fee decimal(10,2) NULL Check (Fee>=0),
TerminalID int NOT NULL,

        Check (ExitTime IS NULL OR ExitTime>EntryTime),

        FOREIGN KEY (TerminalID)
        REFERENCES Terminal(TerminalID)
);

-------------------------------------------------------------------
-- 2. Airlines and flights
-------------------------------------------------------------------

create Table Airline
(
AirlineCode char(2) Primary Key,
AirlineName varchar(100) NOT NULL Unique,
Country varchar(60) NOT NULL,
ExcessBaggageRatePerKg decimal(8,2) NOT NULL Check (ExcessBaggageRatePerKg>=0)
);

create Table Aircraft
(
RegistrationNo varchar(10) Primary Key,
Model varchar(50) NOT NULL,
SeatingCapacity int NOT NULL Check (SeatingCapacity>0),
AircraftStatus varchar(12) NOT NULL Default 'Active' Check (AircraftStatus IN ('Active','Maintenance','Retired')),
AirlineCode char(2) NOT NULL,

        FOREIGN KEY (AirlineCode)
        REFERENCES Airline(AirlineCode)
);

create Table FlightSchedule
(
FlightNumber varchar(8) Primary Key,
ScheduledDepartureTime time NOT NULL,
ScheduledArrivalTime time NOT NULL,
AirlineCode char(2) NOT NULL,
OriginCode char(3) NOT NULL,
DestinationCode char(3) NOT NULL,

        Check (OriginCode<>DestinationCode),

        FOREIGN KEY (AirlineCode)
        REFERENCES Airline(AirlineCode),

        FOREIGN KEY (OriginCode)
        REFERENCES Airport(AirportCode),

        FOREIGN KEY (DestinationCode)
        REFERENCES Airport(AirportCode)
);

-- Multivalued attribute OperatingDays (1 = Saturday ... 7 = Friday)
create Table ScheduleOperatingDay
(
FlightNumber varchar(8) NOT NULL,
DayNumber int NOT NULL Check (DayNumber BETWEEN 1 AND 7),

        Primary Key (FlightNumber, DayNumber),

        FOREIGN KEY (FlightNumber)
        REFERENCES FlightSchedule(FlightNumber)
        ON DELETE Cascade
        ON UPDATE Cascade
);

create Table FlightInstance
(
InstanceID int Identity(1,1) Primary Key,
FlightNumber varchar(8) NOT NULL,
FlightDate date NOT NULL,
ActualDepartureTime datetime NULL,
ActualArrivalTime datetime NULL,
FlightStatus varchar(12) NOT NULL Default 'Scheduled'
        Check (FlightStatus IN ('Scheduled','On Time','Delayed','Boarding','Departed','Landed','Cancelled')),
RegistrationNo varchar(10) NOT NULL,
GateID int NULL,

        Unique (FlightNumber, FlightDate),
        Check (ActualArrivalTime IS NULL OR ActualDepartureTime IS NULL OR ActualArrivalTime>ActualDepartureTime),

        FOREIGN KEY (FlightNumber)
        REFERENCES FlightSchedule(FlightNumber),

        FOREIGN KEY (RegistrationNo)
        REFERENCES Aircraft(RegistrationNo),

        FOREIGN KEY (GateID)
        REFERENCES Gate(GateID)
);

-------------------------------------------------------------------
-- 3. Passengers, bookings, tickets, baggage
-------------------------------------------------------------------

create Table Passenger
(
PassengerID int Identity(1,1) Primary Key,
FirstName varchar(50) NOT NULL,
LastName varchar(50) NOT NULL,
PassportNumber varchar(20) NOT NULL Unique,
Nationality varchar(50) NOT NULL,
DateOfBirth date NOT NULL,
Email varchar(100) NULL,
Phone varchar(20) NULL
);

create Table Booking
(
BookingID int Identity(1,1) Primary Key,
BookingDate datetime NOT NULL Default GETDATE(),
BookerID int NOT NULL,

        FOREIGN KEY (BookerID)
        REFERENCES Passenger(PassengerID)
);

create Table Ticket
(
TicketID int Identity(1,1) Primary Key,
SeatNumber varchar(4) NOT NULL,
CabinClass varchar(10) NOT NULL Check (CabinClass IN ('Economy','Business','First')),
Price decimal(10,2) NOT NULL Check (Price>=0),
SpecialRequest varchar(200) NULL,
BookingID int NOT NULL,
TravellerID int NOT NULL,
InstanceID int NOT NULL,

        Unique (InstanceID, SeatNumber),
        Unique (InstanceID, TravellerID),

        FOREIGN KEY (BookingID)
        REFERENCES Booking(BookingID),

        FOREIGN KEY (TravellerID)
        REFERENCES Passenger(PassengerID),

        FOREIGN KEY (InstanceID)
        REFERENCES FlightInstance(InstanceID)
);

create Table Baggage
(
BaggageTag varchar(12) Primary Key,
Weight decimal(5,2) NOT NULL Check (Weight>0 AND Weight<=50),
SpecialHandling varchar(100) NULL,
TicketID int NOT NULL,
CarouselID int NULL,

        FOREIGN KEY (TicketID)
        REFERENCES Ticket(TicketID),

        FOREIGN KEY (CarouselID)
        REFERENCES BaggageCarousel(CarouselID)
);

-------------------------------------------------------------------
-- 4. Staff, crew duties, accounts
-------------------------------------------------------------------

create Table Employee
(
EmployeeID int Identity(1,1) Primary Key,
FirstName varchar(50) NOT NULL,
LastName varchar(50) NOT NULL,
JobTitle varchar(50) NOT NULL,
Department varchar(50) NOT NULL,
Salary decimal(10,2) NOT NULL Check (Salary>=0),
HireDate date NOT NULL
);

-- ASSIGNED_TO (M:N between Employee and FlightInstance)
create Table CrewAssignment
(
EmployeeID int NOT NULL,
InstanceID int NOT NULL,
DutyRole varchar(50) NOT NULL,
ShiftStartTime datetime NOT NULL,
ShiftEndTime datetime NOT NULL,

        Primary Key (EmployeeID, InstanceID),
        Check (ShiftEndTime>ShiftStartTime),

        FOREIGN KEY (EmployeeID)
        REFERENCES Employee(EmployeeID)
        ON DELETE Cascade
        ON UPDATE Cascade,

        FOREIGN KEY (InstanceID)
        REFERENCES FlightInstance(InstanceID)
        ON DELETE Cascade
        ON UPDATE Cascade
);

-- PasswordHash = SHA-256 of the password, as 64 hex characters (never the password itself)
-- Every account belongs to exactly one passenger OR one employee
create Table UserAccount
(
Username varchar(50) Primary Key,
PasswordHash varchar(64) NOT NULL,
Role varchar(20) NOT NULL Check (Role IN ('Admin','FlightOpsManager','GroundStaff','Passenger')),
AccountStatus varchar(12) NOT NULL Default 'Active' Check (AccountStatus IN ('Active','Deactivated')),
CreatedAt datetime NOT NULL Default GETDATE(),
PassengerID int NULL,
EmployeeID int NULL,

        Check ( (PassengerID IS NOT NULL AND EmployeeID IS NULL AND Role='Passenger')
             OR (EmployeeID IS NOT NULL AND PassengerID IS NULL AND Role IN ('Admin','FlightOpsManager','GroundStaff')) ),

        FOREIGN KEY (PassengerID)
        REFERENCES Passenger(PassengerID),

        FOREIGN KEY (EmployeeID)
        REFERENCES Employee(EmployeeID)
);

-- One account per passenger and one per employee (1:1)
create Unique Index UX_Account_Passenger ON UserAccount(PassengerID) WHERE PassengerID IS NOT NULL;
create Unique Index UX_Account_Employee ON UserAccount(EmployeeID) WHERE EmployeeID IS NOT NULL;
GO

-------------------------------------------------------------------
-- Hall type rule (ER report): gates only in Departure or Mixed halls,
-- carousels only in Arrival or Mixed halls. Checked here so it holds
-- even for rows inserted outside the application.
-------------------------------------------------------------------

create Trigger TR_Gate_HallType ON Gate
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN Hall h ON h.HallID = i.HallID WHERE h.HallType = 'Arrival')
        THROW 50010, 'A gate can only be placed in a Departure or Mixed hall.', 1;
END
GO

create Trigger TR_Carousel_HallType ON BaggageCarousel
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN Hall h ON h.HallID = i.HallID WHERE h.HallType = 'Departure')
        THROW 50011, 'A carousel can only be placed in an Arrival or Mixed hall.', 1;
END
GO

-- A hall cannot change to a type that no longer fits the gates or carousels it already has
create Trigger TR_Hall_TypeFitsContents ON Hall
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN Gate g ON g.HallID = i.HallID WHERE i.HallType = 'Arrival')
        THROW 50012, 'This hall has gates, so it cannot become an Arrival hall.', 1;
    IF EXISTS (SELECT 1 FROM inserted i JOIN BaggageCarousel c ON c.HallID = i.HallID WHERE i.HallType = 'Departure')
        THROW 50013, 'This hall has baggage carousels, so it cannot become a Departure hall.', 1;
END
GO

-------------------------------------------------------------------
-- 5. Sample data (Member A's tables)
-------------------------------------------------------------------

Insert INTO Airport(AirportCode,AirportName,City,Country)
Values
('CAI','Cairo International Airport','Cairo','Egypt'),
('HBE','Borg El Arab International Airport','Alexandria','Egypt'),
('SSH','Sharm El Sheikh International Airport','Sharm El Sheikh','Egypt'),
('HRG','Hurghada International Airport','Hurghada','Egypt'),
('LXR','Luxor International Airport','Luxor','Egypt'),
('ASW','Aswan International Airport','Aswan','Egypt'),
('JED','King Abdulaziz International Airport','Jeddah','Saudi Arabia'),
('RUH','King Khalid International Airport','Riyadh','Saudi Arabia'),
('DXB','Dubai International Airport','Dubai','United Arab Emirates'),
('AUH','Abu Dhabi International Airport','Abu Dhabi','United Arab Emirates'),
('DOH','Hamad International Airport','Doha','Qatar'),
('KWI','Kuwait International Airport','Kuwait City','Kuwait'),
('AMM','Queen Alia International Airport','Amman','Jordan'),
('BEY','Beirut Rafic Hariri International Airport','Beirut','Lebanon'),
('IST','Istanbul Airport','Istanbul','Turkey'),
('ATH','Athens International Airport','Athens','Greece'),
('FCO','Leonardo da Vinci Fiumicino Airport','Rome','Italy'),
('CDG','Paris Charles de Gaulle Airport','Paris','France'),
('FRA','Frankfurt Airport','Frankfurt','Germany'),
('LHR','Heathrow Airport','London','United Kingdom'),
('JFK','John F. Kennedy International Airport','New York','United States');

Insert INTO Terminal(TerminalName,Capacity,ParkingHourlyRate)
Values
('Terminal 1',15000,20.00),
('Terminal 2',20000,25.00),
('Terminal 3',30000,30.00);

-- HallID 1..20 (gates only in Departure/Mixed halls, carousels only in Arrival/Mixed halls)
Insert INTO Hall(HallName,HallType,TerminalID)
Values
('Hall A','Departure',1),
('Hall B','Arrival',1),
('Hall C','Departure',2),
('Hall D','Arrival',2),
('Hall E','Mixed',2),
('Hall F','Departure',3),
('Hall G','Arrival',3),
('Hall H','Mixed',3),
('Hall I','Departure',1),
('Hall J','Arrival',1),
('Hall K','Mixed',1),
('Hall L','Departure',2),
('Hall M','Arrival',2),
('Hall N','Mixed',2),
('Hall O','Departure',3),
('Hall P','Arrival',3),
('Hall Q','Mixed',3),
('Hall R','Departure',1),
('Hall S','Arrival',2),
('Hall T','Arrival',3);

Insert INTO Gate(GateCode,GateStatus,HallID)
Values
('A1','Available',1),
('A2','Available',1),
('A3','Available',1),
('A4','Maintenance',1),
('C1','Available',3),
('C2','Available',3),
('C3','Available',3),
('C4','Available',3),
('E1','Available',5),
('E2','Available',5),
('E3','Maintenance',5),
('F1','Available',6),
('F2','Available',6),
('F3','Available',6),
('F4','Available',6),
('F5','Available',6),
('H1','Available',8),
('H2','Available',8),
('H3','Available',8),
('H4','Available',8);

Insert INTO BaggageCarousel(CarouselNumber,CarouselStatus,HallID)
Values
(1,'Available',2),
(2,'Available',2),
(3,'Maintenance',2),
(4,'Available',4),
(5,'Available',4),
(6,'Available',4),
(7,'Available',5),
(8,'Available',7),
(9,'Available',7),
(10,'Available',7),
(11,'Available',8),
(12,'Maintenance',8),
(13,'Available',10),
(14,'Available',11),
(15,'Available',13),
(16,'Available',14),
(17,'Available',16),
(18,'Maintenance',17),
(19,'Available',19),
(20,'Available',20);

-- EmployeeID 1 = first admin, 3..6 = flight ops managers, 7..21 = ground staff,
-- 22..26 = flight crew (no accounts). EmployeeID 2 is IT support (no account).
-- Only the first admin (Marawan) is made here; he creates the other admins from the app.
Insert INTO Employee(FirstName,LastName,JobTitle,Department,Salary,HireDate)
Values
('Marawan','Elsayed','System Administrator','IT',30000,'2024-01-01'),
('Nour','Hassan','IT Support','IT',15000,'2023-03-15'),
('Karim','Mostafa','Flight Operations Manager','Flight Operations',32000,'2019-06-01'),
('Salma','Abdelaziz','Flight Operations Manager','Flight Operations',31000,'2020-02-10'),
('Omar','Fathy','Flight Operations Manager','Flight Operations',30000,'2021-09-01'),
('Heba','Samir','Flight Operations Manager','Flight Operations',30000,'2022-01-20'),
('Ahmed','Ali','Gate Agent','Ground Services',12000,'2021-04-01'),
('Mona','Ibrahim','Gate Agent','Ground Services',12000,'2022-07-12'),
('Youssef','Kamal','Check-in Agent','Ground Services',11000,'2023-01-05'),
('Dina','Farouk','Check-in Agent','Ground Services',11000,'2023-05-18'),
('Mahmoud','Saad','Baggage Handler','Baggage Services',9500,'2020-11-03'),
('Hany','Adel','Baggage Handler','Baggage Services',9500,'2021-08-22'),
('Rania','Tawfik','Baggage Supervisor','Baggage Services',14000,'2018-10-14'),
('Tarek','Mansour','Parking Attendant','Parking',8500,'2022-03-30'),
('Amira','Lotfy','Parking Attendant','Parking',8500,'2023-09-09'),
('Sherif','Nabil','Ramp Agent','Ground Services',10500,'2019-12-01'),
('Yasmin','Gamal','Gate Agent','Ground Services',12000,'2024-02-14'),
('Bassem','Wagdy','Check-in Agent','Ground Services',11000,'2024-06-01'),
('Laila','Morsy','Customer Service Agent','Ground Services',11500,'2021-05-25'),
('Mostafa','Hamdy','Baggage Handler','Baggage Services',9500,'2024-04-11'),
('Nada','Sayed','Ramp Agent','Ground Services',10500,'2023-11-19'),
('Hossam','Eldin','Captain','Flight Crew',65000,'2012-08-01'),
('Waleed','Shaker','First Officer','Flight Crew',45000,'2017-03-12'),
('Mariam','Ezzat','Cabin Crew','Flight Crew',18000,'2020-06-20'),
('Mina','Girgis','Cabin Crew','Flight Crew',18000,'2021-10-02'),
('Reem','Khalil','Purser','Flight Crew',24000,'2016-01-15');

-- First admin: marawan.elsayed / Admin@123  (change the password from the app)
-- All other staff accounts: password Pass@123
Insert INTO UserAccount(Username,PasswordHash,Role,EmployeeID)
Values
('marawan.elsayed',CONVERT(varchar(64), HASHBYTES('SHA2_256','Admin@123'), 2),'Admin',1),
('karim.mostafa',  CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'FlightOpsManager',3),
('salma.abdelaziz',CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'FlightOpsManager',4),
('omar.fathy',     CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'FlightOpsManager',5),
('heba.samir',     CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'FlightOpsManager',6),
('ahmed.ali',      CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'GroundStaff',7),
('mona.ibrahim',   CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'GroundStaff',8),
('youssef.kamal',  CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'GroundStaff',9),
('dina.farouk',    CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'GroundStaff',10),
('mahmoud.saad',   CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'GroundStaff',11),
('hany.adel',      CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'GroundStaff',12),
('rania.tawfik',   CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'GroundStaff',13),
('tarek.mansour',  CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'GroundStaff',14),
('amira.lotfy',    CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'GroundStaff',15),
('sherif.nabil',   CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'GroundStaff',16),
('yasmin.gamal',   CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'GroundStaff',17),
('bassem.wagdy',   CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'GroundStaff',18),
('laila.morsy',    CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'GroundStaff',19),
('mostafa.hamdy',  CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'GroundStaff',20),
('nada.sayed',     CONVERT(varchar(64), HASHBYTES('SHA2_256','Pass@123'), 2),'GroundStaff',21);
