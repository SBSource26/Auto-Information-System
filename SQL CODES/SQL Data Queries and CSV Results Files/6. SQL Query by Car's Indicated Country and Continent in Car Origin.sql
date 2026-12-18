-- Query 6 - SQL Query by Car's Indicated Country and Continent in Car Origin -- 
USE Car_Information
SELECT Cars_List.Car_Make, Cars_List.Car_Model, Car_Colors.Car_Color, Country, Continent FROM Car_Origin
INNER JOIN Cars_List ON Car_Origin.Car_ID=Cars_List.Car_ID
INNER JOIN Car_Colors ON Car_Origin.Car_ID=Car_Colors.Car_ID
ORDER BY Country DESC