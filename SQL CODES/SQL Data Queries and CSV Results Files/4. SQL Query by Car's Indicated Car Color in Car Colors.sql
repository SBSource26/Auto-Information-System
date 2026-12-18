-- Query 4 - SQL Query by Car's Indicated Car Color in Car Colors -- 
USE Car_Information
SELECT Cars_List.Car_Make, Cars_List.Car_Model, Car_Color FROM Car_Colors
INNER JOIN Cars_List ON Car_Colors.Car_ID=Cars_List.Car_ID
ORDER BY Car_Color DESC