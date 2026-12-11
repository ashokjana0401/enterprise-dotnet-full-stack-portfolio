SELECT Status, COUNT(*) AS Total, SUM(AmountCents) AS AmountCents FROM Items GROUP BY Status;
