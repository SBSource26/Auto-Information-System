-- Query 3 - SQL Query by Car's Indicated Car Class in Car Category -- 
USE Car_Information
SELECT Cars_List.Car_Make, Cars_List.Car_Model, Car_Class FROM Car_Category
INNER JOIN Cars_List ON Car_Category.Car_ID=Cars_List.Car_ID
ORDER BY Car_Class ASC 