
CREATE DATABASE yh_dina_Hotellsystem;
USE yh_dina_Hotellsystem;


CREATE table RoomType (
    Id int primary key auto_increment,
    Name VARCHAR(128) NOT NULL,
    Capacity int not null,
    Description varchar(128)
);

CREATE TABLE Room (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    RoomNumber INT NOT NULL UNIQUE,
    Status BOOL NOT NULL DEFAULT FALSE,
    RoomPrice DECIMAL(10,2) NOT NULL,
    RoomTypeId INT NOT NULL,
    FOREIGN KEY (RoomTypeId) REFERENCES RoomType(Id)
);


create table Customer (
    Id int primary key auto_increment,
    Name varchar(128) not null
);
ALTER TABLE Customer
ADD COLUMN PhoneNumber VARCHAR(20),
ADD COLUMN Email VARCHAR(128);

UPDATE Customer
SET PhoneNumber = '0700000001',
    Email = 'ahmed.mahmoud@example.com'
WHERE Id = 1;

UPDATE Customer
SET PhoneNumber = '0700000002',
    Email = 'ibrahim.ahmed@example.com'
WHERE Id = 2;

UPDATE Customer
SET PhoneNumber = '0700000003',
    Email = 'hassan.milhem@example.com'
WHERE Id = 3;

UPDATE Customer
SET PhoneNumber = '0700000004',
    Email = 'selma.ahmed@example.com'
WHERE Id = 4;

UPDATE Customer
SET PhoneNumber = '0700000005',
    Email = 'sara.mohammed@example.com'
WHERE Id = 5;

UPDATE Customer
SET PhoneNumber = '0700000006',
    Email = 'marie.mouhammed@example.com'
WHERE Id = 6;

UPDATE Customer
SET PhoneNumber = '0700000007',
    Email = 'yousef.altai@example.com'
WHERE Id = 7;

UPDATE Customer
SET PhoneNumber = '0700000008',
    Email = 'dina.milhem@example.com'
WHERE Id = 8;

UPDATE Customer
SET PhoneNumber = '0700000009',
    Email = 'anna.andersson@example.com'
WHERE Id = 9;

UPDATE Customer
SET PhoneNumber = '0700000010',
    Email = 'erik.johansson@example.com'
WHERE Id = 10;

SELECT * FROM Customer
ORDER BY Id;


CREATE TABLE Staff (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Name VARCHAR(128) NOT NULL
);

CREATE TABLE Booking (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    BookingCode VARCHAR(128) NOT NULL UNIQUE,
    TotalPrice DECIMAL(10,2) NOT NULL,
    Paid BOOL NOT NULL DEFAULT FALSE,
    Cancelled BOOL NOT NULL DEFAULT FALSE,
    CustomerId INT NOT NULL,
    StaffId INT NOT NULL,
    FOREIGN KEY (CustomerId) REFERENCES Customer(Id),
    FOREIGN KEY (StaffId) REFERENCES Staff(Id)
);

CREATE TABLE RoomToBooking (
    PlannedCheckInDate DATETIME NOT NULL,
    PlannedCheckOutDate DATETIME NOT NULL,
    ActualCheckInDate DATETIME NULL,
    ActualCheckOutDate DATETIME NULL,
    RoomId INT NOT NULL,
    BookingId INT NOT NULL,
    PRIMARY KEY (RoomId, BookingId),
    FOREIGN KEY (RoomId) REFERENCES Room(Id),
    FOREIGN KEY (BookingId) REFERENCES Booking(Id)
);


CREATE TABLE Review (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Comments VARCHAR(128),
    Grade INT NOT NULL,
    BookingId INT NOT NULL,
    FOREIGN KEY (BookingId) REFERENCES Booking(Id)
);

SHOW tables;

INSERT INTO RoomType (Name, Capacity, Description)
VALUES
('Enkelrum', 1, 'Rum för en person'),
('Dubbelrum', 2, 'Rum för två personer'),
('Familjerum', 4, 'Rum för en familj');

SELECT * FROM RoomType;

INSERT INTO Room (RoomNumber, Status, RoomPrice, RoomTypeId)
VALUES
(101, FALSE, 500, 1),
(102, FALSE, 500, 1),
(103, FALSE, 500, 1),
(104, FALSE, 500, 1),

(201, FALSE, 800, 2),
(202, FALSE, 800, 2),
(203, FALSE, 800, 2),
(204, FALSE, 800, 2),

(301, FALSE, 1200, 3),
(302, TRUE, 1200, 3),
(303, TRUE, 1200, 3),
(304, FALSE, 1200, 3);

SELECT * FROM Room;

SELECT RoomNumber, Status
FROM Room
WHERE RoomNumber IN (302, 303);

INSERT INTO Customer (Name)
VALUES
('Ahmed Mahmoud'),
('Ibrahim Ahmed'),
('Hassan Milhem'),
('Selma Ahmed'),
('Sara Mohammed'),
('Marie Mouhammed'),
('Yousef Altai'),
('Dina Milhem'),
('Anna Andersson'),
('Erik Johansson');

SELECT * FROM Customer;

INSERT INTO Staff (Name)
VALUES
('Nabba Mouhammed'),
('Zeina Milhem'),
('Moustafa Ali'),
('Ali Moustafa'),
('Mouhammed Lotfi');

SELECT * FROM Staff;

INSERT INTO Booking
(BookingCode, TotalPrice, Paid, Cancelled, CustomerId, StaffId)
VALUES
('B001', 1000, TRUE, FALSE, 1, 1),
('B002', 1600, TRUE, FALSE, 2, 2),
('B003', 2400, FALSE, FALSE, 3, 3),
('B004', 500, TRUE, FALSE, 4, 4),
('B005', 800, FALSE, TRUE, 5, 5),
('B006', 3600, TRUE, FALSE, 6, 1),
('B007', 1500, FALSE, FALSE, 7, 2),
('B008', 2400, TRUE, FALSE, 8, 3),
('B009', 1600, FALSE, FALSE, 9, 4),
('B010', 1200, FALSE, TRUE, 10, 5);

SELECT * FROM Booking;

INSERT INTO RoomToBooking
(PlannedCheckInDate, PlannedCheckOutDate,
 ActualCheckInDate, ActualCheckOutDate,
 RoomId, BookingId)
VALUES
('2026-11-20 14:00:00', '2026-11-22 11:00:00',
 '2026-11-20 14:00:00', '2026-11-22 10:00:00', 1, 1),

('2026-11-21 14:00:00', '2026-11-23 11:00:00',
 '2026-11-21 15:00:00', '2026-11-23 10:00:00', 5, 2),

('2026-11-28 14:00:00', '2026-11-30 11:00:00',
 NULL, NULL, 9, 3),

('2026-11-25 14:00:00', '2026-11-26 11:00:00',
 '2026-11-25 14:00:00', '2026-11-26 10:00:00', 2, 4),

('2026-11-27 14:00:00', '2026-11-28 11:00:00',
 NULL, NULL, 6, 5),

('2026-11-25 14:00:00', '2026-11-28 11:00:00',
 '2026-11-25 15:00:00', NULL, 10, 6),

('2026-12-01 14:00:00', '2026-12-04 11:00:00',
 NULL, NULL, 3, 7),

('2026-11-25 14:00:00', '2026-11-27 11:00:00',
 '2026-11-25 14:00:00', NULL, 11, 8),

('2026-12-02 14:00:00', '2026-12-04 11:00:00',
 NULL, NULL, 7, 9),

('2026-12-05 14:00:00', '2026-12-06 11:00:00',
 NULL, NULL, 12, 10);

SELECT * FROM RoomToBooking;

SELECT * FROM Customer;

INSERT INTO Review (Comments, Grade, BookingId)
VALUES
('Mycket trevlig personal och ett fint rum.', 5, 1),
('Bra service och bekväma sängar.', 4, 2),
('Rent rum men lite för kallt.', 3, 4);

SELECT * FROM Review;

SELECT RoomNumber, Status FROM Room
WHERE RoomNumber IN (302, 303);

CREATE TABLE Service (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Name VARCHAR(128) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    DurationMinutes INT NOT NULL,
    Description VARCHAR(128)
);


CREATE TABLE ServiceBooking (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    BookingId INT NOT NULL,
    ServiceId INT NOT NULL,
    StartTime DATETIME NOT NULL,
    EndTime DATETIME NOT NULL,
    Cancelled BOOL NOT NULL DEFAULT FALSE,
    FOREIGN KEY (BookingId) REFERENCES Booking(Id),
    FOREIGN KEY (ServiceId) REFERENCES Service(Id)
);

INSERT INTO Service (Name, Price, DurationMinutes, Description)
VALUES
('Massage', 450, 60, 'Avkopplande helkroppsmassage'),
('Bastu', 150, 45, 'Tillgång till bastu'),
('Spa', 350, 90, 'Avkoppling och spabehandling'),
('Pool', 100, 60, 'Tillgång till pool'),
('Gym', 80, 60, 'Tillgång till gym');

SELECT * FROM Service;

INSERT INTO ServiceBooking
(BookingId, ServiceId, StartTime, EndTime, Cancelled)
VALUES
(1, 1, '2026-11-21 15:00:00', '2026-11-21 16:00:00', FALSE),
(2, 2, '2026-11-22 17:00:00', '2026-11-22 17:45:00', FALSE),
(4, 3, '2026-11-25 16:00:00', '2026-11-25 17:30:00', FALSE),
(6, 4, '2026-11-26 10:00:00', '2026-11-26 11:00:00', FALSE),
(7, 5, '2026-12-02 09:00:00', '2026-12-02 10:00:00', FALSE),
(7, 1, '2026-12-02 15:00:00', '2026-12-02 16:00:00', FALSE),
(8, 2, '2026-11-26 18:00:00', '2026-11-26 18:45:00', TRUE);

SELECT * FROM ServiceBooking;

-- 1. Visa alla rum sorterade efter rumsnummer.
SELECT * FROM Room
ORDER BY RoomNumber;

-- 2. Visa alla lediga rum.
SELECT * FROM Room
WHERE Status = FALSE
ORDER BY RoomNumber;

-- 3. Visa alla upptagna rum.
SELECT * FROM Room
WHERE Status = TRUE
ORDER BY RoomNumber;

-- 4. Visa alla rum med rumstyp, pris och status.
SELECT Room.RoomNumber,
       RoomType.Name AS RoomType,
       Room.RoomPrice,
       Room.Status
FROM Room
JOIN RoomType ON Room.RoomTypeId = RoomType.Id
ORDER BY Room.RoomNumber;

-- 5. Visa alla bokningar med kundnamn, totalpris och
 -- betalningsstatus samt om bokningen är avbokad.
SELECT Booking.BookingCode,
       Customer.Name AS CustomerName,
       Booking.TotalPrice,
       Booking.Paid,
       Booking.Cancelled
FROM Booking
JOIN Customer ON Booking.CustomerId = Customer.Id
ORDER BY Booking.BookingCode;


-- 6. Visa alla bokningar med rumsnummer, planerat
-- incheckningsdatum och utcheckningsdatum.
SELECT Booking.BookingCode,
       Room.RoomNumber,
       RoomToBooking.PlannedCheckInDate,
       RoomToBooking.PlannedCheckOutDate
FROM Booking
JOIN RoomToBooking ON Booking.Id = RoomToBooking.BookingId
JOIN Room ON RoomToBooking.RoomId = Room.Id
ORDER BY Booking.BookingCode;

-- 7. Visa alla obetalada bokningar som inte är avbokade.
SELECT BookingCode, Booking.TotalPrice, Booking.Paid
FROM Booking
Where Paid = FALSE
  and Cancelled= FALSE
ORDER BY BookingCode;

-- 8. Visa alla avbokade bokningar med kundnamn
-- och totalpris.
SELECT Booking.BookingCode,
       Customer.Name AS CustomerName,
       Booking.TotalPrice
FROM Booking
JOIN Customer ON Booking.CustomerId = Customer.Id
WHERE Booking.Cancelled = TRUE
ORDER BY Booking.BookingCode;

-- 9. Visa alla Kundrecensioner med kundnamn, kommentar
 -- och betyg, sorterade efter högsta betyg.
SELECT Customer.Name AS CustomerName,
       Review.Comments,
       Review.Grade
FROM Review
JOIN Booking ON Review.BookingId = Booking.Id
JOIN Customer ON Booking.CustomerId = Customer.Id
ORDER BY Review.Grade DESC;

-- 10. Visa alla gäster som incheckade, med kundnamn,
 -- rumsnummer, bokningskod och faktiskt inchekningsdatum.
SELECT Customer.Name AS CustomerName,
       Room.RoomNumber,
       Booking.BookingCode,
       RoomToBooking.ActualCheckInDate
FROM RoomToBooking
JOIN Room ON RoomToBooking.RoomId = Room.Id
JOIN Booking ON RoomToBooking.BookingId = Booking.Id
JOIN Customer ON Booking.CustomerId = Customer.Id
WHERE RoomToBooking.ActualCheckInDate IS NOT NULL
AND RoomToBooking.ActualCheckOutDate IS NULL
AND Booking.Cancelled = FALSE
ORDER BY Room.RoomNumber;

-- 11. Visa alla bokade tjänster med kundnamn,
-- tjänstens namn, pris, tid och bokningsstatus.

SELECT Customer.Name AS CustomerName,
       Booking.BookingCode,
       Service.Name AS ServiceName,
       Service.Price,
       ServiceBooking.StartTime,
       ServiceBooking.EndTime,
       ServiceBooking.Cancelled
FROM ServiceBooking
JOIN Service ON ServiceBooking.ServiceId = Service.Id
JOIN Booking ON ServiceBooking.BookingId = Booking.Id
JOIN Customer ON Booking.CustomerId = Customer.Id
ORDER BY ServiceBooking.StartTime;

SELECT * FROM Room
ORDER BY RoomNumber;

SELECT * FROM Room
WHERE Id NOT IN (
    SELECT RoomToBooking.RoomId
    FROM RoomToBooking
    JOIN Booking ON RoomToBooking.BookingId = Booking.Id
    WHERE Booking.Cancelled = FALSE
    AND RoomToBooking.PlannedCheckInDate < '2026-12-04 11:00:00'
    AND RoomToBooking.PlannedCheckOutDate > '2026-12-02 14:00:00'
)
ORDER BY RoomNumber;


