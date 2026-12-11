SELECT Route, Status, COUNT(*) AS Tickets, SUM(FareCents) AS FareCents FROM Items GROUP BY Route, Status;
