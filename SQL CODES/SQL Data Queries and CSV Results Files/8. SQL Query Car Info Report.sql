USE Car_Information

SELECT Cars_List.Car_Make, Cars_List.Car_Model, Car_Colors.Car_Color, Car_Features.Feature_Name, Cars_List.Car_Price, Car_Origin.Country, Car_Origin.Continent, Production_Year FROM Cars_List
INNER JOIN Car_Colors ON Cars_List.Car_ID=Car_Colors.Car_ID
INNER JOIN Car_Features ON Cars_List.Car_ID=Car_Features.Car_ID
INNER JOIN Car_Origin ON Cars_List.Car_ID=Car_Origin.Car_ID


