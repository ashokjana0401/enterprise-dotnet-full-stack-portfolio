-- Run after EF Core initializes the demo database.
SELECT ProviderId, Status, COUNT(*) AS ClaimCount, SUM(Billed) AS Billed,
       SUM(Allowed) AS Allowed, SUM(Paid) AS Paid
FROM dbo.Claims GROUP BY ProviderId, Status;
