USE master;
GO
IF DB_ID('Lab09_24_59783_3') IS NULL CREATE DATABASE Lab09_24_59783_3;
GO
USE Lab09_24_59783_3;
GO
CREATE TABLE Users(UserId INT IDENTITY PRIMARY KEY, FullName NVARCHAR(100) NOT NULL,
 Email NVARCHAR(100) NOT NULL UNIQUE, Username NVARCHAR(50) NOT NULL UNIQUE,
 PasswordHash VARCHAR(64) NOT NULL,
 Role VARCHAR(10) NOT NULL CHECK(Role IN('Admin','Doctor','Patient')),
 Status VARCHAR(10) NOT NULL CHECK(Status IN('Active','Pending','Suspended')));
CREATE TABLE Specialties(SpecialtyId INT IDENTITY PRIMARY KEY, Name NVARCHAR(50) NOT NULL UNIQUE);
CREATE TABLE Doctors(DoctorId INT PRIMARY KEY REFERENCES Users(UserId),
 SpecialtyId INT NOT NULL REFERENCES Specialties(SpecialtyId),
 Location NVARCHAR(50) NOT NULL, Fee DECIMAL(10,2) NOT NULL CHECK(Fee>0));
CREATE TABLE Appointments(AppointmentId INT IDENTITY PRIMARY KEY,
 PatientId INT NOT NULL REFERENCES Users(UserId), DoctorId INT NOT NULL REFERENCES Doctors(DoctorId),
 ApptDate DATE NOT NULL, Slot VARCHAR(10) NOT NULL, Fee DECIMAL(10,2) NOT NULL,
 Status VARCHAR(10) NOT NULL DEFAULT 'Booked' CHECK(Status IN('Booked','Completed','Cancelled')));
CREATE UNIQUE INDEX UX_Slot ON Appointments(DoctorId,ApptDate,Slot) WHERE Status<>'Cancelled';
INSERT Specialties VALUES('Medicine'),('Cardiology'),('Dermatology');
DECLARE @h VARCHAR(64)=LOWER(CONVERT(VARCHAR(64),HASHBYTES('SHA2_256','1234'),2));
INSERT Users(FullName,Email,Username,PasswordHash,Role,Status)
VALUES('Admin','admin@demo.com','admin',@h,'Admin','Active'),
('Dr. Rahim','rahim@demo.com','rahim',@h,'Doctor','Active'),
('Karim','karim@demo.com','karim',@h,'Patient','Active');
INSERT Doctors VALUES(2,1,'Dhaka',800);
