SELECT Status, COUNT(*) AS Transactions, SUM(AmountCents) AS AmountCents FROM Items GROUP BY Status;
