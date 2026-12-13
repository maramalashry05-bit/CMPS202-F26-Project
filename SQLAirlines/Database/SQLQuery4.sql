USE SQLAirlines;
GO

;WITH TicketList AS (
    SELECT TicketID, ROW_NUMBER() OVER (ORDER BY TicketID) AS rn
    FROM dbo.Ticket
),
TicketCount AS (
    SELECT COUNT(*) AS cnt FROM TicketList
),
CarouselList AS (
    SELECT CarouselID, ROW_NUMBER() OVER (ORDER BY CarouselID) AS rn
    FROM dbo.BaggageCarousel
),
CarouselCount AS (
    SELECT COUNT(*) AS cnt FROM CarouselList
),
SeedBags AS (
    SELECT * FROM (VALUES
        (1,  'BAG-1001', CAST(18.50 AS DECIMAL(5,2)), CAST(NULL AS VARCHAR(100)), 0),
        (2,  'BAG-1002', CAST(26.00 AS DECIMAL(5,2)), 'Fragile',                  0),
        (3,  'BAG-1003', CAST(22.00 AS DECIMAL(5,2)), NULL,                       1),
        (4,  'BAG-1004', CAST(31.50 AS DECIMAL(5,2)), 'Heavy',                    1),
        (5,  'BAG-1005', CAST(15.00 AS DECIMAL(5,2)), NULL,                       0),
        (6,  'BAG-1006', CAST(28.40 AS DECIMAL(5,2)), 'Fragile',                  1),
        (7,  'BAG-1007', CAST(23.00 AS DECIMAL(5,2)), NULL,                       1),
        (8,  'BAG-1008', CAST(35.00 AS DECIMAL(5,2)), 'Oversized',                0),
        (9,  'BAG-1009', CAST(19.20 AS DECIMAL(5,2)), NULL,                       1),
        (10, 'BAG-1010', CAST(24.80 AS DECIMAL(5,2)), NULL,                       0),
        (11, 'BAG-1011', CAST(20.00 AS DECIMAL(5,2)), 'Live Animal',              1),
        (12, 'BAG-1012', CAST(29.00 AS DECIMAL(5,2)), 'Heavy',                    1),
        (13, 'BAG-1013', CAST(12.50 AS DECIMAL(5,2)), NULL,                       0),
        (14, 'BAG-1014', CAST(27.30 AS DECIMAL(5,2)), 'Fragile',                  1),
        (15, 'BAG-1015', CAST(21.80 AS DECIMAL(5,2)), NULL,                       1),
        (16, 'BAG-1016', CAST(33.50 AS DECIMAL(5,2)), 'Heavy',                    1),
        (17, 'BAG-1017', CAST(17.60 AS DECIMAL(5,2)), NULL,                       0),
        (18, 'BAG-1018', CAST(25.10 AS DECIMAL(5,2)), NULL,                       1),
        (19, 'BAG-1019', CAST(22.90 AS DECIMAL(5,2)), 'Medical',                  1),
        (20, 'BAG-1020', CAST(30.00 AS DECIMAL(5,2)), 'Fragile',                  1),
        (21, 'BAG-1021', CAST(16.40 AS DECIMAL(5,2)), NULL,                       0),
        (22, 'BAG-1022', CAST(26.70 AS DECIMAL(5,2)), 'Heavy',                    0)
    ) AS v(Seq, BaggageTag, Weight, SpecialHandling, AssignCarousel)
)
INSERT INTO dbo.Baggage (BaggageTag, TicketID, Weight, SpecialHandling, CarouselID)
SELECT
    s.BaggageTag,
    tl.TicketID,
    s.Weight,
    s.SpecialHandling,
    CASE WHEN s.AssignCarousel = 1 THEN cl.CarouselID ELSE NULL END
FROM SeedBags s
CROSS JOIN TicketCount tc
JOIN TicketList tl
  ON tl.rn = ((s.Seq - 1) % NULLIF(tc.cnt, 0)) + 1
CROSS JOIN CarouselCount cc
LEFT JOIN CarouselList cl
  ON s.AssignCarousel = 1
 AND cc.cnt > 0
 AND cl.rn = ((s.Seq - 1) % NULLIF(cc.cnt, 0)) + 1
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Baggage b WHERE b.BaggageTag = s.BaggageTag
);
GO