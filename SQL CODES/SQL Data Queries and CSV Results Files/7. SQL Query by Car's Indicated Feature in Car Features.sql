-- Query 7 - SQL Query by Car's Indicated Feature in Car Features -- 
USE Car_Information
SELECT Cars_List.Car_Make, Cars_List.Car_Model, Feature_Name FROM Car_Features
INNER JOIN Cars_List ON Car_Features.Car_ID=Cars_List.Car_ID
ORDER BY Feature_Name ASC