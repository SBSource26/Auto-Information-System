-- Query 2 - SQL Query by Cars That Costs Greater Than or Equal to 30000 --  
USE Car_Information
SELECT Car_Make, Car_Model, Car_Price, Production_Year FROM Cars_List
WHERE Car_Price >= 30000
ORDER BY Car_Price DESC