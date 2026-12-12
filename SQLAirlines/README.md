# SQL Airlines - Airport Management System (CMPS202, CHS Team 1)

Windows Forms app (C#, .NET Framework 4.8) on SQL Server.

## Set up the database

Run these in SQL Server Management Studio, in this order:

1. `Database/CreateDB.sql` - all tables and Member A's sample data
2. `Database/MemberB_Flights.sql` - Member B's rules (triggers, view, procedure) and flight data

`MemberB_Flights.sql` creates flights from 3 days ago to 10 days ahead of the day you run it,
so run it again on a fresh database before the demo to keep the dates current.

If your SQL Server is not the default instance, change `Data Source` in `DBapplication/DBManager.cs`
(for example `.\SQLEXPRESS`).

## Log in

| Role | Username | Password |
|---|---|---|
| Admin (first admin) | marawan.elsayed | Admin@123 |
| Flight operations manager | karim.mostafa | Pass@123 |
| Ground staff | ahmed.ali | Pass@123 |

Only the first admin is in the script. Marawan logs in and creates the other admins
(Maram, Felopateer, Fatma) from **Accounts > Create staff account**, role Admin.

## Who did what

| Member | Part | Files |
|---|---|---|
| A | Accounts, login, admin airport setup | `Controller_Accounts.cs`, `LoginForm`, `SignUpForm`, `ChangePasswordForm`, `MainForm`, `CreateDB.sql` |
| B | Flight operations | `Controller_Flights.cs`, `FlightUi.cs`, `AirlinesAircraftForm`, `SchedulesForm`, `GenerateFlightsForm`, `AssignAircraftGateForm`, `FlightStatusForm`, `AssignCrewForm`, `MemberB_Flights.sql` |
| C | Passenger search and booking | `Controller_Passenger.cs` |
| D | Ground staff, baggage, parking, reports | `Controller_Ground.cs` |

## Member B: flight operations (menu "Flights", role FlightOpsManager)

- **Airlines and aircraft** - add airlines and aircraft, change the excess baggage rate and aircraft status
- **Flight schedules** - recurring flights: number, airline, route, times, operating days
- **Generate dated flights** - creates one dated flight per operating day in a date range
- **Assign aircraft and gate** - choose the aircraft and, for departures from Cairo, a free gate
- **Flight and gate status** - Scheduled / On Time / Delayed / Boarding / Departed / Landed / Cancelled; gate status
- **Assign crew** - crew and ground staff duties with shift times (shown on Member D's "My duties")

Rules enforced by triggers in `MemberB_Flights.sql` (so they hold even outside the forms):

- every flight departs from or arrives at Cairo (CAI)
- the aircraft belongs to the airline that publishes the flight, is Active, and has enough seats for the tickets sold
- gates only for departures from Cairo, never a gate under maintenance
- one gate cannot serve two departures less than 60 minutes apart
- an employee cannot have two duties whose shifts overlap

For other members:

- the view `FlightInstanceDetails` gives one row per dated flight with route, scheduled times, aircraft, gate and status
- `ReportAirlinePunctuality(from, to)` in `Controller_Flights.cs` is Member B's detailed report for the reports screen
