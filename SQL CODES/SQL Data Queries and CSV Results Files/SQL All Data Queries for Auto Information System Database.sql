-- Query 1 - SQL Query by Car Make --
USE Car_Information
SELECT Car_Make, Car_Model, Car_Price, Production_Year FROM Cars_List
ORDER BY Car_Make ASC

-- Query 2 - SQL Query by Cars That Costs Greater Than or Equal to 30000 --  
USE Car_Information
SELECT Car_Make, Car_Model, Car_Price, Production_Year FROM Cars_List
WHERE Car_Price >= 30000
ORDER BY Car_Price DESC

-- Query 3 - SQL Query by Car's Indicated Car Class in Car Category -- 
USE Car_Information
SELECT Cars_List.Car_Make, Cars_List.Car_Model, Car_Class FROM Car_Category
INNER JOIN Cars_List ON Car_Category.Car_ID=Cars_List.Car_ID
ORDER BY Car_Class ASC 

-- Query 4 - SQL Query by Car's Indicated Car Color in Car Colors -- 
USE Car_Information
SELECT Cars_List.Car_Make, Cars_List.Car_Model, Car_Color FROM Car_Colors
INNER JOIN Cars_List ON Car_Colors.Car_ID=Cars_List.Car_ID
ORDER BY Car_Color DESC

-- Query 5 - SQL Query by Cars with 6-Speed Manual Transmission in Car Specifications -- 
USE Car_Information
SELECT Cars_List.Car_Make, Cars_List.Car_Model, Transmission_Type, Number_of_Gears FROM Car_Specifications
INNER JOIN Cars_List ON Car_Specifications.Car_ID=Cars_List.Car_ID
WHERE Transmission_Type = '6-Speed Manual'
ORDER BY Car_Make ASC

-- Query 6 - SQL Query by Car's Indicated Country and Continent in Car Origin -- 
USE Car_Information
SELECT Cars_List.Car_Make, Cars_List.Car_Model, Car_Colors.Car_Color, Country, Continent FROM Car_Origin
INNER JOIN Cars_List ON Car_Origin.Car_ID=Cars_List.Car_ID
INNER JOIN Car_Colors ON Car_Origin.Car_ID=Car_Colors.Car_ID
ORDER BY Country DESC

-- Query 7 - SQL Query by Car's Indicated Feature in Car Features -- 
USE Car_Information
SELECT Cars_List.Car_Make, Cars_List.Car_Model, Feature_Name FROM Car_Features
INNER JOIN Cars_List ON Car_Features.Car_ID=Cars_List.Car_ID
ORDER BY Feature_Name ASC
