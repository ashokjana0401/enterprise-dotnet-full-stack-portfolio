SELECT Plan, COUNT(*) AS Accounts, SUM(MonthlyCents) AS MonthlyCents FROM Items WHERE Status='Active' GROUP BY Plan;
