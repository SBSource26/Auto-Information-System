CREATE DATABASE Car_Information


USE Car_Information


-- Create Admins Table --
CREATE TABLE Admins (
		Admin_ID INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
		Username VARCHAR(25) NOT NULL,
		Admin_Password VARCHAR(25) NOT NULL,
		Last_Name VARCHAR(25) NOT NULL,
		First_Name VARCHAR(25) NOT NULL,
		Middle_Initial VARCHAR(3) NOT NULL,
);


-- Create Cars_List Table --
CREATE TABLE Cars_List (
		Car_ID INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
		Car_Make VARCHAR(50) NOT NULL,
		Car_Model VARCHAR(50) NOT NULL,
		Car_Picture VARBINARY (MAX) NOT NULL,
		Car_Price MONEY NOT NULL,
		Production_Year INT NOT NULL
);


-- Create Car_Specifications Table --
CREATE TABLE Car_Specifications (
		Spec_ID INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
		Car_ID INT FOREIGN KEY REFERENCES Cars_List(Car_ID),
		Engine VARCHAR(50) NOT NULL,
		Engine_Layout VARCHAR(20) NOT NULL,
		Fuel_Type VARCHAR(20) NOT NULL,
		Transmission_Type VARCHAR(50) NOT NULL,
		Number_of_Gears INT NOT NULL,
		Drivetrain_Type VARCHAR(25) NOT NULL
);


-- Create Car_Category Table --
CREATE TABLE Car_Category (
		Category_ID INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
		Car_ID INT FOREIGN KEY REFERENCES Cars_List(Car_ID),
		Body_Type VARCHAR(55) NOT NULL,
		Number_of_Seats INT NOT NULL,
		Car_Class VARCHAR(25) NOT NULL
);


-- Create Car_Reviews Table --
CREATE TABLE Car_Reviews (
		Review_ID INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
		Car_ID INT FOREIGN KEY REFERENCES Cars_List(Car_ID),
		Reviewer_Name VARCHAR(50) NOT NULL,
		Rating INT NOT NULL,
		Comment VARCHAR(500) NOT NULL,
		Review_Date DATE NOT NULL
);


-- Create Car_Origin Table --
CREATE TABLE Car_Origin (
		Origin_ID INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
		Car_ID INT FOREIGN KEY REFERENCES Cars_List(Car_ID),
		Country VARCHAR(35) NOT NULL,
		Continent VARCHAR(50) NOT NULL
);


-- Create Car_Features Table --
CREATE TABLE Car_Features (
		Feature_ID INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
		Car_ID INT FOREIGN KEY REFERENCES Cars_List(Car_ID),
		Feature_Name VARCHAR(50) NOT NULL
);


-- Create Car_Colors Table --
CREATE TABLE Car_Colors (
		Color_ID INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
		Car_ID INT FOREIGN KEY REFERENCES Cars_List(Car_ID),
		Car_Color VARCHAR(25) NOT NULL
);


-- Create Users Table --
CREATE TABLE Users (
		Users_ID INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
		Username VARCHAR(25) NOT NULL, 
		User_Password VARCHAR(25) NOT NULL,
		Last_Name VARCHAR(25) NOT NULL,
		First_Name VARCHAR(25) NOT NULL,
		Middle_Initial VARCHAR(3) NOT NULL
);




-- Insert Data into Admins Table --
INSERT INTO Admins (Username, Admin_Password, Last_Name, First_Name, Middle_Initial)
VALUES
('Sean', 'SecretPassword1', 'Manalo', 'Sean Benedict', 'B.'),
('Brian', 'SecretPassword2', 'Cruz', 'Brian Rain', 'Q.'),
('Ray', 'SecretPassword3', 'Skywalker', 'Ray Stone', 'P.')


-- Insert Data into Cars_List Table --
INSERT INTO Cars_List (Car_Make, Car_Model, Car_Picture, Car_Price, Production_Year)
VALUES
('Nissan', 'GTR', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Nissan_GTR.png', SINGLE_BLOB) as img1) , $100000, 2017),
('Ford', 'F-150 Raptor', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Ford_Raptor.png', SINGLE_BLOB) as img2) , $80000, 2024),
('Volkswagen', 'Golf GTI', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Golf_GTI.png', SINGLE_BLOB) as img3) , $45000, 2022),
('Toyota', 'Supra RZ', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Toyota_Supra.png', SINGLE_BLOB) as img4) , $35000, 1998),
('Nissan', 'Altima', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Nissan_Altima.png', SINGLE_BLOB) as img5) , $25000, 2019),
('Honda', 'Civic Type R', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Honda_Civic_Type_R.png', SINGLE_BLOB) as img6) , $45000, 2025),
('Honda', 'City', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Honda_City.png', SINGLE_BLOB) as img7) , $20000, 2015),
('Mini', 'Cooper S', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Mini_Cooper_S.png', SINGLE_BLOB) as img8) , $30000, 2020),
('BMW', 'M3 E92', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\BMW_M3_E92.png', SINGLE_BLOB) as img9) , $50000, 2010),
('Audi', 'A4', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Audi_A4.png', SINGLE_BLOB) as img10) , $40000, 2021),
('Mazda', 'MX-5 Miata', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Mazda_MX-5_Miata.png', SINGLE_BLOB) as img11) , $55000, 2023),
('Tesla', 'Model S', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Tesla_Model_S.png', SINGLE_BLOB) as img12) , $85000, 2018),
('Vauxhall', 'Monaro VXR', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Vauxhall_Monaro.png', SINGLE_BLOB) as img13) , $40000, 2005),
('Subaru', 'Impreza WRX STI', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Subaru_Impreza_WRX_STI.png', SINGLE_BLOB) as img14) , $35000, 2004),
('Mitsubishi', 'Lancer Evolution IX MR', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Evolution_IX.png', SINGLE_BLOB) as img15) , $37000, 2007),
('Nissan', '350Z', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Nissan_350Z.png', SINGLE_BLOB) as img16) , $20000, 2009),
('Toyota', 'Innova', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Toyota_Innova.png', SINGLE_BLOB) as img17) , $40000, 2013),
('Ford', 'Transit', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Ford_Transit.png', SINGLE_BLOB) as img18) , $65000, 2014),
('Ford', 'Mustang GT Premium', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Ford_Mustang.png', SINGLE_BLOB) as img19) , $38000, 2023),
('Honda', 'Odyssey', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Honda_Odyssey.png', SINGLE_BLOB) as img20) , $75000, 2025),
('BMW', 'M3 F80', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\BMW_M3_F80.png', SINGLE_BLOB) as img21) , $67000, 2019),
('Toyota', 'Tacoma', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Toyota_Tacoma.png', SINGLE_BLOB) as img22) , $53000, 2002),
('Chevrolet', 'Corvette C8', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Chevrolet_Corvette.png', SINGLE_BLOB) as img23) , $70000, 2020),
('Porsche', '911 GT3', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Porsche_911_GT3.png', SINGLE_BLOB) as img24) , $350000, 2025),
('Mclaren', '720S', (SELECT * FROM OPENROWSET(BULK 'C:\Users\Sean Benedict Manalo\Desktop\Auto Information System\Car Pictures\Mclaren_720S.png', SINGLE_BLOB) as img25) , $550000, 2022)


-- Insert Data into Car_Specifications Table --
INSERT INTO Car_Specifications (Car_ID, Engine, Engine_Layout, Fuel_Type, Transmission_Type, Number_of_Gears, Drivetrain_Type)
VALUES
(1, '3.8L VR38DETT Twin-Turbo V6', 'V6', 'Gasoline', '6-Speed Dual-Clutch', 6, 'All-Wheel Drive'),
(2, '3.5L EcoBoost Twin-Turbo V6', 'V6', 'Gasoline', '10-Speed Automatic', 10, 'Four-Wheel Drive'),
(3, '2.0L EA888 Turbocharged I4', 'Inline-4', 'Gasoline', '7-Speed DSG Automatic', 7, 'Front-Wheel Drive'),
(4, '3.0L 2JZ-GTE Twin-Turbo I6', 'Inline-6', 'Gasoline', '6-Speed Manual', 6, 'Rear-Wheel Drive'),
(5, '2.5L PR25DD Naturally Aspirated I4', 'Inline-4', 'Gasoline', 'CVT', 5, 'Front-Wheel Drive'),
(6, '2.0L K20C1 Turbocharged I4', 'Inline-4', 'Gasoline', '6-Speed Manual', 6, 'Front-Wheel Drive'),
(7, '1.5L L15Z1 Naturally Aspirated I4', 'Inline-4', 'Gasoline', 'CVT', 5, 'Front-Wheel Drive'),
(8, '2.0L B48 Turbocharged I4', 'Inline-4', 'Gasoline', '7-Speed Dual-Clutch', 7, 'Front-Wheel Drive'),
(9, '4.0L S65 Naturally Aspirated V8', 'V8', 'Gasoline', '6-Speed Manual', 6, 'Rear-Wheel Drive'),
(10, '2.0L EA888 Turbocharged I4', 'Inline-4', 'Gasoline', '7-Speed S-Tronic Automatic', 7, 'All-Wheel Drive'),
(11, '2.0L SkyActiv-G Naturally Aspirated I4', 'Inline-4', 'Gasoline', '6-Speed Manual', 6, 'Rear-Wheel Drive'),
(12, 'Dual Electric Motors', 'N/A', 'Electric', '1-Speed Direct Drive', 1, 'All-Wheel Drive'),
(13, '6.0L LS2 Naturally Aspirated V8', 'V8', 'Gasoline', '6-Speed Manual', 6, 'Rear-Wheel Drive'),
(14, '2.5L EJ257 Turbocharged Flat-4', 'Flat-4', 'Gasoline', '6-Speed Manual', 6, 'All-Wheel Drive'),
(15, '2.0L 4G63T Turbocharged I4', 'Inline-4', 'Gasoline', '6-Speed Manual', 6, 'All-Wheel Drive'),
(16, '3.5L VQ35HR Naturally Aspirated V6', 'V6', 'Gasoline', '6-Speed Manual', 6, 'Rear-Wheel Drive'),
(17, '2.5L 2KD-FTV Turbocharged Diesel I4', 'Inline-4', 'Diesel', '5-Speed Manual', 5, 'Rear-Wheel Drive'),
(18, '3.2L Duratorq Turbocharged I5 Diesel', 'Inline-5', 'Diesel', '6-Speed Automatic', 6, 'Rear-Wheel Drive'),
(19, '5.0L Coyote Naturally Aspirated V8', 'V8', 'Gasoline', '10-Speed Automatic', 10, 'Rear-Wheel Drive'),
(20, '3.5L J35Y6 Naturally Aspirated V6', 'V6', 'Gasoline', '10-Speed Automatic', 10, 'Front-Wheel Drive'),
(21, '3.0L S55 Twin-Turbocharged I6', 'Inline-6', 'Gasoline', '7-Speed Dual-Clutch', 7, 'Rear-Wheel Drive'),
(22, '3.4L 5VZ-FE Naturally Aspirated V6', 'V6', 'Gasoline', '5-Speed Manual', 5, 'Four-Wheel Drive'),
(23, '6.2L LT2 Naturally Aspirated V8', 'V8', 'Gasoline', '8-Speed Dual-Clutch', 8, 'Rear-Wheel Drive'),
(24, '4.0L MA1.76 Naturally Aspirated Flat-6', 'Flat-6', 'Gasoline', '7-Speed PDK', 7, 'Rear-Wheel Drive'),
(25, '4.0L M840T Twin-Turbocharged V8', 'V8', 'Gasoline', '7-Speed Dual-Clutch', 7, 'Rear-Wheel Drive') 


-- Insert Data into Car_Category Table --
INSERT INTO Car_Category (Car_ID, Body_Type, Number_of_Seats, Car_Class)  
VALUES
(1, '2-Door Coupe', 4, 'Sports Car'),  
(2, '4-Door Crew Cab Pickup Truck', 5, 'Off-Road Truck'),  
(3, '5-Door Hatchback', 5, 'Hot Hatch'),  
(4, '2-Door Coupe', 4, 'Sports Car'),  
(5, '4-Door Sedan', 5, 'Midsize Sedan'),  
(6, '5-Door Hatchback', 4, 'Hot Hatch'),  
(7, '4-Door Sedan', 5, 'Subcompact Sedan'),  
(8, '3-Door Hatchback', 4, 'Subcompact Car'),  
(9, '2-Door Coupe', 4, 'Performance Coupe'),  
(10, '4-Door Sedan', 5, 'Compact Luxury Sedan'),  
(11, '2-Door Convertible Roadster', 2, 'Roadster'),  
(12, '4-Door Sedan', 5, 'Electric Luxury Sedan'),  
(13, '2-Door Coupe', 4, 'Muscle Car'),  
(14, '4-Door Sedan', 5, 'Performance Sedan'),  
(15, '4-Door Sedan', 5, 'Performance Sedan'),  
(16, '2-Door Coupe', 2, 'Sports Car'),  
(17, '5-Door MPV', 7, 'Multi-Purpose Vehicle'),  
(18, '3-Door Cargo Van', 15, 'Commercial Van'),  
(19, '2-Door Coupe', 4, 'Muscle Car'),  
(20, '5-Door Minivan', 8, 'Family Minivan'),  
(21, '4-Door Sedan', 5, 'Performance Sedan'),  
(22, '2-Door Extended Cab Pickup Truck', 5, 'Midsize Truck'),  
(23, '2-Door Coupe', 2, 'Supercar'),  
(24, '2-Door Coupe', 2, 'Supercar'),  
(25, '2-Door Coupe', 2, 'Supercar')


-- Insert Data into Car_Reviews Table --
INSERT INTO Car_Reviews (Car_ID, Reviewer_Name, Rating, Comment, Review_Date)  
VALUES 
(1, 'James Peterson', 5, 'Great car with incredible performance and handling.', '2023-01-15'),  
(2, 'Michael Carter', 4, 'Good off-road capabilities but a bit bumpy on highways.', '2021-02-10'),  
(3, 'Sarah Lopez', 5, 'Great hot hatch with a perfect balance of power and practicality.', '2022-12-20'),  
(4, 'David Kim', 5, 'Great classic sports car, an icon of the JDM world.', '2020-01-05'),  
(5, 'Jessica Brown', 3, 'Average sedan, comfortable but nothing exciting.', '2024-11-30'),  
(6, 'Andrew Mitchell', 5, 'Great handling, one of the best front-wheel-drive cars ever.', '2025-01-25'),  
(7, 'Emily Johnson', 3, 'Average city car, efficient but lacks power.', '2022-10-18'),  
(8, 'Daniel White', 4, 'Good fun little car, stylish and quick for its size.', '2023-02-05'),  
(9, 'Sophia Lee', 5, 'Great driver’s car, last of the naturally aspirated M3s.', '2019-12-10'),  
(10, 'Robert Garcia', 4, 'Good luxury sedan with solid performance.', '2023-01-12'),  
(11, 'Matthew Scott', 5, 'Great lightweight roadster, perfect for winding roads.', '2022-01-30'),  
(12, 'Olivia Turner', 4, 'Good electric car with great speed and tech.', '2019-11-05'),  
(13, 'Nathan Hall', 2, 'Bad muscle car, engine is powerful but the interior feels cheap.', '2017-12-22'),  
(14, 'Isabella Martinez', 5, 'Great AWD sports sedan with rally heritage.', '2022-02-01'),  
(15, 'William Adams', 5, 'Great Evo, handles like a dream.', '2023-11-17'),  
(16, 'Lucas Ramirez', 3, 'Okay sports car, decent but outdated.', '2016-10-25'),  
(17, 'Ethan Clark', 3, 'Average family car, spacious but nothing special.', '2015-01-08'),  
(18, 'Ava Lewis', 2, 'Really bad for daily use, slow and terrible fuel economy.', '2022-12-15'),  
(19, 'Benjamin Harris', 5, 'Great muscle car, V8 sounds amazing.', '2024-01-22'),  
(20, 'Mia Robinson', 4, 'Good family van with lots of space.', '2025-11-10'),  
(21, 'Samuel Walker', 5, 'Great performance sedan with excellent handling.', '2023-02-03'),  
(22, 'Jack Nelson', 3, 'Okay pickup truck, reliable but aging.', '2024-12-07'),  
(23, 'Emma Carter', 5, 'Great supercar, mid-engine makes it handle like a dream.', '2022-01-18'),  
(24, 'Logan Foster', 2, 'Really bad ride comfort, extremely stiff for daily use.', '2025-02-07'),  
(25, 'Liam Green', 1, 'Terrible reliability, constant electrical issues.', '2023-11-28') 


-- Insert Data into Car_Origin Table --
INSERT INTO Car_Origin (Car_ID, Country, Continent)
VALUES
(1, 'Japan', 'Asia'),
(2, 'United States', 'North America'),
(3, 'Germany', 'Europe'),
(4, 'Japan', 'Asia'),
(5, 'Japan', 'Asia/North America'),
(6, 'Japan', 'Asia/Europe'),
(7, 'Japan', 'Asia'),
(8, 'United Kingdom', 'Europe'),
(9, 'Germany', 'Europe'),
(10, 'Germany', 'Europe'),
(11, 'Japan', 'Asia'),
(12, 'United States', 'North America'),
(13, 'Australia', 'Australia'),
(14, 'Japan', 'Asia'),
(15, 'Japan', 'Asia'),
(16, 'Japan', 'Asia'),
(17, 'Japan', 'Asia'),
(18, 'United States', 'North America/Europe'),
(19, 'United States', 'North America'),
(20, 'Japan', 'Asia/North America'),
(21, 'Germany', 'Europe'),
(22, 'Japan', 'Asia/North America'),
(23, 'United States', 'North America'),
(24, 'Germany', 'Europe'),
(25, 'United Kingdom', 'Europe')


-- Insert Data into Car_Features Table --
INSERT INTO Car_Features (Car_ID, Feature_Name)  
VALUES 
(1, 'ATTESA E-TS All-Wheel Drive System'),  
(2, 'FOX Live Valve Racing Shocks'),  
(3, 'Dynamic Chassis Control (DCC)'),  
(4, 'Sequential Twin-Turbo System'),  
(5, 'ProPILOT Assist Semi-Autonomous Driving'),  
(6, 'Triple-Outlet Exhaust System'),  
(7, 'ECON Mode for Fuel Efficiency'),  
(8, 'Go-Kart Handling Driving Experience'),  
(9, 'High-Revving Naturally Aspirated V8 Engine'),  
(10, 'Audi Virtual Cockpit Digital Display'),  
(11, 'Kinematic Posture Control (KPC)'),  
(12, 'Ludicrous Mode Acceleration'),  
(13, 'High Responsive Engine'),  
(14, 'Symmetrical All-Wheel Drive'),  
(15, 'Active Yaw Control (AYC)'),  
(16, 'SynchroRev Match Manual Transmission'),  
(17, 'Multi-Mode Air Conditioning System'),  
(18, 'High Roof Cargo Space Option'),  
(19, 'Line Lock Burnout Feature'),  
(20, 'Magic Slide Second-Row Seats'),  
(21, 'Adaptive M Suspension'),  
(22, 'TRD Off-Road Package'),  
(23, 'Mid-Engine Layout'),  
(24, 'Rear-Wheel Steering for Enhanced Handling'),  
(25, 'Proactive Chassis Control II')


-- Insert Data into Car_Colors Table --
INSERT INTO Car_Colors (Car_ID, Car_Color)
VALUES 
(1, 'Bayside Blue'),
(2, 'Code Orange'),
(3, 'Kings Red Metallic'),
(4, 'Renaissance Red'),
(5, 'Scarlet Ember Tintcoat'),
(6, 'Championship White'),
(7, 'Modern Steel Metallic'),
(8, 'British Racing Green'),
(9, 'Interlagos Blue'),
(10, 'Mythos Black Metallic'),
(11, 'Soul Red Crystal Metallic'),
(12, 'Midnight Silver Metallic'),
(13, 'Phantom Black'),
(14, 'World Rally Blue'),
(15, 'Graphite Gray Pearl'),
(16, 'Le Mans Sunset'),
(17, 'Silver Metallic'),
(18, 'Frozen White'),
(19, 'Grabber Blue'),
(20, 'Lunar Silver Metallic'),
(21, 'Yas Marina Blue'),
(22, 'Imperial Jade Mica'),
(23, 'Rapid Blue'),
(24, 'Python Green'),
(25, 'Volcano Orange')


-- Insert Data into Users Table --
INSERT INTO Users (Username, User_Password, Last_Name, First_Name, Middle_Initial)
VALUES
('Mike', 'UserAccess1', 'Corsa', 'Mike Roy', 'S.'),
('Hannah', 'UserAccess2', 'Parker', 'Hannah Day', 'K.'),
('Kai', 'UserAccess3', 'Suzuki', 'Kai Sotto', 'M.')