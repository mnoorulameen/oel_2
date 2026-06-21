CREATE DATABASE LifeLineDB;

USE LifeLineDB;

CREATE TABLE Donors (
    DonorID        INT IDENTITY(1,1) PRIMARY KEY,
    FullName       NVARCHAR(100)   NOT NULL,
    CNIC           NVARCHAR(15)    NOT NULL,
    DateOfBirth    DATE            NOT NULL,
    Gender         NVARCHAR(10)    NOT NULL,
    Weight         INT             NOT NULL,
    Phone          NVARCHAR(15)    NOT NULL,
    Email          NVARCHAR(100)   NULL,
    City           NVARCHAR(50)    NOT NULL,
    Area           NVARCHAR(100)   NULL,
    BloodGroup     NVARCHAR(5)     NOT NULL,
    LastDonated    DATE            NULL,
    TotalDonations INT             NOT NULL DEFAULT 0,
    IsAvailable    BIT             NOT NULL DEFAULT 1,
    Notes          NVARCHAR(500)   NULL,
    RegisteredOn   DATETIME        NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Drives (
    DriveID        INT IDENTITY(1,1) PRIMARY KEY,
    Title          NVARCHAR(150)   NOT NULL,
    DriveDate      DATE            NOT NULL,
    City           NVARCHAR(50)    NOT NULL,
    Venue          NVARCHAR(150)   NOT NULL,
    Organizer      NVARCHAR(100)   NOT NULL,
    DriveTime      NVARCHAR(50)    NOT NULL,
    TargetUnits    INT             NOT NULL,
    RegisteredCount INT            NOT NULL DEFAULT 0
);

CREATE TABLE EmergencyRequests (
    RequestID      INT IDENTITY(1,1) PRIMARY KEY,
    PatientName    NVARCHAR(100)   NOT NULL,
    BloodGroup     NVARCHAR(5)     NOT NULL,
    UnitsRequired  INT             NOT NULL,
    Hospital       NVARCHAR(150)   NOT NULL,
    City           NVARCHAR(50)    NOT NULL,
    ContactNumber  NVARCHAR(15)    NOT NULL,
    Notes          NVARCHAR(500)   NULL,
    RequestedOn    DATETIME        NOT NULL DEFAULT GETDATE(),
    Status         NVARCHAR(20)    NOT NULL DEFAULT 'Open'
);

INSERT INTO Donors (FullName, CNIC, DateOfBirth, Gender, Weight, Phone, Email, City, Area, BloodGroup, LastDonated, TotalDonations, IsAvailable)
VALUES
('Muhammad Noor ul Ameen',  '42101-1234567-1', '2005-03-12', 'Male',   72, '03001234567', 'noor.ameen@example.com',  'Karachi',    'Gulshan-e-Iqbal', 'O+',  '2024-08-10', 3,  1),
('Saad Ahmed',              '35202-7654321-2', '2004-07-25', 'Male',   68, '03217654321', 'saad.ahmed@example.com',  'Karachi',    'DHA Phase 5',     'A+',  '2024-07-22', 7,  1),
('Aziz ullah Khan',         '61101-1112222-3', '2003-11-02', 'Male',   78, '03331112222', NULL,                      'Islamabad',  'Askari Phase 3',  'B+',  '2024-09-01', 5,  0),
('Sara Malik',              '17301-9998877-4', '1999-01-15', 'Female', 55, '03459998877', 'sara.malik@example.com',  'Peshawar',   'Hayatabad',       'AB+', '2024-06-15', 3,  1),
('Donald Trump',            '42201-4443333-5', '1993-05-30', 'Male',   75, '03124443333', NULL,                      'New York',   'Clifton',         'O-',  '2024-05-30', 12, 1),
('Aisha Siddiqui',          '35201-5556666-6', '1996-09-18', 'Female', 60, '03015556666', 'aisha.s@example.com',     'Lahore',     'Model Town',      'A-',  '2024-08-20', 9,  1),
('Salena Gomez',            '54400-7778888-7', '1992-02-28', 'Female', 55, '03447778888', NULL,                      'los Angeles','Beverly Hills',   'B-',  '2024-07-05', 4,  0),
('Fatima Noor',             '36302-2223334-8', '1997-12-10', 'Female', 57, '03112223334', 'fatima.noor@example.com', 'Multan',     'Cantt',           'AB-', '2024-09-10', 6,  1),
('Hamza Baig',              '33100-6665555-9', '1994-04-22', 'Male',   78, '03226665555', NULL,                      'Faisalabad', 'Madina Town',     'O+',  '2024-06-01', 8,  1),
('Nadia Qamar',             '42301-4445556-0', '2000-08-14', 'Female', 52, '03354445556', 'nadia.q@example.com',     'Karachi',    'North Nazimabad', 'A+',  '2024-08-30', 2,  1);


INSERT INTO Drives (Title, DriveDate, City, Venue, Organizer, DriveTime, TargetUnits, RegisteredCount)
VALUES
('Karachi Mega Donation Drive', '2024-11-15', 'Karachi',   'Expo Center Hall 3',     'Indus Hospital',         '9:00 AM - 5:00 PM', 500, 387),
('Lahore City Blood Camp',      '2024-11-22', 'Lahore',    'Packages Mall Parking',  'Services Hospital',      '10:00 AM - 4:00 PM',300, 210),
('Islamabad Federal Drive',     '2024-12-01', 'Islamabad', 'PIMS Hospital Grounds',  'PIMS',                   '8:00 AM - 3:00 PM', 200, 145),
('Peshawar Winter Blood Camp',  '2024-12-10', 'Peshawar',  'Hayatabad Sports Complex','KDA Hospital',          '9:00 AM - 2:00 PM', 150, 98),
('Quetta Volunteers Drive',     '2024-12-15', 'Quetta',    'Civil Hospital Grounds', 'BMC Hospital',           '10:00 AM - 3:00 PM',100, 60);

-- Testing queries
-- SELECT * FROM Donors WHERE BloodGroup = 'O+' AND IsAvailable = 1;
-- SELECT * FROM Donors WHERE City = 'Karachi' ORDER BY FullName;
-- SELECT * FROM Drives ORDER BY DriveDate;

PRINT 'LifeLineDB created successfully with sample data.';
SELECT City FROM Donors