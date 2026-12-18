-- Query 5 - SQL Query by Cars with 6-Speed Manual Transmission in Car Specifications -- 
USE Car_Information
SELECT Cars_List.Car_Make, Cars_List.Car_Model, Transmission_Type, Number_of_Gears FROM Car_Specifications
INNER JOIN Cars_List ON Car_Specifications.Car_ID=Cars_List.Car_ID
WHERE Transmission_Type = '6-Speed Manual'
ORDER BY Car_Make ASC