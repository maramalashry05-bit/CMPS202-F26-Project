USE SQLAirlines;
GO

CREATE OR ALTER VIEW dbo.vw_BaggageExtraFee AS
SELECT
    b.BaggageTag,
    b.TicketID,
    t.BookingID,
    t.InstanceID,
    t.CabinClass,
    a.AirlineCode,
    a.AirlineName,
    b.Weight,
    CASE
        WHEN t.CabinClass = 'Economy' THEN 23.00
        ELSE 32.00
    END AS WeightAllowanceKg,
    a.ExcessBaggageRatePerKg,
    CAST(
        CASE
            WHEN b.Weight > (CASE WHEN t.CabinClass = 'Economy' THEN 23.00 ELSE 32.00 END)
            THEN (b.Weight - (CASE WHEN t.CabinClass = 'Economy' THEN 23.00 ELSE 32.00 END)) * a.ExcessBaggageRatePerKg
            ELSE 0.00
        END
    AS DECIMAL(10, 2)) AS ExtraFee
FROM dbo.Baggage b
JOIN dbo.Ticket t ON b.TicketID = t.TicketID
JOIN dbo.FlightInstance fi ON t.InstanceID = fi.InstanceID
JOIN dbo.FlightSchedule fs ON fi.FlightNumber = fs.FlightNumber
JOIN dbo.Airline a ON fs.AirlineCode = a.AirlineCode;
GO