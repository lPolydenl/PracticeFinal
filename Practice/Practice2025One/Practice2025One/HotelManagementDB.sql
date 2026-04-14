-- =============================================
-- Скрипт создания базы данных для системы Hotel-Motel
-- Название БД: HotelManagementSystem
-- =============================================

USE master;
GO

-- Удаление БД если существует (с закрытием всех подключений)
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'HotelManagementSystem')
BEGIN
    -- Закрываем все подключения к БД
    ALTER DATABASE HotelManagementSystem SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE HotelManagementSystem;
END
GO

-- Создание БД
CREATE DATABASE HotelManagementSystem;
GO

USE HotelManagementSystem;
GO

-- =============================================
-- 1. Таблица ролей пользователей
-- =============================================
CREATE TABLE Roles (
    RoleID INT PRIMARY KEY IDENTITY(1,1),
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);
GO

-- =============================================
-- 2. Таблица пользователей (гостей и сотрудников)
-- =============================================
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Phone NVARCHAR(20) NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL,
    RoleID INT NOT NULL,
    CreatedAt NVARCHAR(50) NOT NULL,
    IsActive INT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleID) REFERENCES Roles(RoleID)
);
GO

-- =============================================
-- 3. Таблица типов номеров
-- =============================================
CREATE TABLE RoomTypes (
    RoomTypeID INT PRIMARY KEY IDENTITY(1,1),
    TypeName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    MaxOccupancy INT NOT NULL,
    BasePricePerNight INT NOT NULL,
    OldPricePerNight INT NULL,
    DiscountPercent INT NULL,
    ImagePath NVARCHAR(255) NULL
);
GO

-- =============================================
-- 4. Таблица статусов номеров
-- =============================================
CREATE TABLE RoomStatuses (
    StatusID INT PRIMARY KEY IDENTITY(1,1),
    StatusName NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(200) NULL
);
GO

-- =============================================
-- 5. Таблица номеров
-- =============================================
CREATE TABLE Rooms (
    RoomID INT PRIMARY KEY IDENTITY(1,1),
    RoomNumber NVARCHAR(20) NOT NULL UNIQUE,
    RoomTypeID INT NOT NULL,
    StatusID INT NOT NULL,
    FloorNumber INT NOT NULL,
    AreaSquareMeters DECIMAL(10,2) NULL,
    Characteristics NVARCHAR(500) NULL,
    ImagePath NVARCHAR(255) NULL,
    IsActive INT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Rooms_RoomTypes FOREIGN KEY (RoomTypeID) REFERENCES RoomTypes(RoomTypeID),
    CONSTRAINT FK_Rooms_RoomStatuses FOREIGN KEY (StatusID) REFERENCES RoomStatuses(StatusID)
);
GO

-- =============================================
-- 6. Таблица удобств (amenities)
-- =============================================
CREATE TABLE Amenities (
    AmenityID INT PRIMARY KEY IDENTITY(1,1),
    AmenityName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(300) NULL,
    IconPath NVARCHAR(255) NULL
);
GO

-- =============================================
-- 7. Таблица связи номеров и удобств (многие ко многим)
-- =============================================
CREATE TABLE RoomAmenities (
    RoomAmenityID INT PRIMARY KEY IDENTITY(1,1),
    RoomID INT NOT NULL,
    AmenityID INT NOT NULL,
    CONSTRAINT FK_RoomAmenities_Rooms FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID) ON DELETE CASCADE,
    CONSTRAINT FK_RoomAmenities_Amenities FOREIGN KEY (AmenityID) REFERENCES Amenities(AmenityID) ON DELETE CASCADE,
    CONSTRAINT UQ_RoomAmenities UNIQUE (RoomID, AmenityID)
);
GO

-- =============================================
-- 8. Таблица дополнительных услуг отеля
-- =============================================
CREATE TABLE Services (
    ServiceID INT PRIMARY KEY IDENTITY(1,1),
    ServiceName NVARCHAR(150) NOT NULL,
    Description NVARCHAR(500) NULL,
    Price INT NOT NULL,
    OldPrice INT NULL,
    DiscountPercent INT NULL,
    ImagePath NVARCHAR(255) NULL,
    IsActive INT NOT NULL DEFAULT 1
);
GO

-- =============================================
-- 9. Таблица статусов бронирований
-- =============================================
CREATE TABLE ReservationStatuses (
    StatusID INT PRIMARY KEY IDENTITY(1,1),
    StatusName NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(200) NULL
);
GO

-- =============================================
-- 10. Таблица бронирований
-- =============================================
CREATE TABLE Reservations (
    ReservationID INT PRIMARY KEY IDENTITY(1,1),
    ReservationNumber NVARCHAR(50) NOT NULL UNIQUE,
    UserID INT NOT NULL,
    RoomID INT NOT NULL,
    CheckInDate NVARCHAR(50) NOT NULL,
    CheckOutDate NVARCHAR(50) NOT NULL,
    NumberOfGuests INT NOT NULL,
    TotalPrice INT NOT NULL,
    ReservationDate NVARCHAR(50) NOT NULL,
    StatusID INT NOT NULL,
    SpecialRequests NVARCHAR(500) NULL,
    CONSTRAINT FK_Reservations_Users FOREIGN KEY (UserID) REFERENCES Users(UserID),
    CONSTRAINT FK_Reservations_Rooms FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID),
    CONSTRAINT FK_Reservations_Statuses FOREIGN KEY (StatusID) REFERENCES ReservationStatuses(StatusID)
);
GO

-- =============================================
-- 11. Таблица услуг в бронировании
-- =============================================
CREATE TABLE ReservationServices (
    ReservationServiceID INT PRIMARY KEY IDENTITY(1,1),
    ReservationID INT NOT NULL,
    ServiceID INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 1,
    PriceAtMoment INT NOT NULL,
    CONSTRAINT FK_ReservationServices_Reservations FOREIGN KEY (ReservationID) REFERENCES Reservations(ReservationID) ON DELETE CASCADE,
    CONSTRAINT FK_ReservationServices_Services FOREIGN KEY (ServiceID) REFERENCES Services(ServiceID)
);
GO

-- =============================================
-- 12. Таблица платежей
-- =============================================
CREATE TABLE Payments (
    PaymentID INT PRIMARY KEY IDENTITY(1,1),
    ReservationID INT NOT NULL,
    PaymentAmount INT NOT NULL,
    PaymentDate NVARCHAR(50) NOT NULL,
    PaymentMethod NVARCHAR(50) NOT NULL,
    PaymentStatus NVARCHAR(50) NOT NULL,
    TransactionNumber NVARCHAR(100) NULL,
    CONSTRAINT FK_Payments_Reservations FOREIGN KEY (ReservationID) REFERENCES Reservations(ReservationID)
);
GO

-- =============================================
-- 13. Таблица отзывов (дополнительная таблица для полноты)
-- =============================================
CREATE TABLE Reviews (
    ReviewID INT PRIMARY KEY IDENTITY(1,1),
    ReservationID INT NOT NULL,
    UserID INT NOT NULL,
    Rating INT NOT NULL CHECK (Rating >= 1 AND Rating <= 5),
    Comment NVARCHAR(1000) NULL,
    ReviewDate NVARCHAR(50) NOT NULL,
    CONSTRAINT FK_Reviews_Reservations FOREIGN KEY (ReservationID) REFERENCES Reservations(ReservationID),
    CONSTRAINT FK_Reviews_Users FOREIGN KEY (UserID) REFERENCES Users(UserID)
);
GO

-- =============================================
-- Заполнение справочных данных
-- =============================================

-- Роли
-- Используем IF NOT EXISTS для избежания дубликатов
IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = N'Гость')
    INSERT INTO Roles (RoleName) VALUES (N'Гость');
IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = N'Пользователь')
    INSERT INTO Roles (RoleName) VALUES (N'Пользователь');
IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = N'Менеджер')
    INSERT INTO Roles (RoleName) VALUES (N'Менеджер');
IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = N'Администратор')
    INSERT INTO Roles (RoleName) VALUES (N'Администратор');
GO

-- Статусы номеров
-- Используем IF NOT EXISTS для избежания дубликатов
IF NOT EXISTS (SELECT 1 FROM RoomStatuses WHERE StatusName = N'Доступен')
    INSERT INTO RoomStatuses (StatusName, Description) VALUES (N'Доступен', N'Номер свободен и готов к заселению');
IF NOT EXISTS (SELECT 1 FROM RoomStatuses WHERE StatusName = N'Занят')
    INSERT INTO RoomStatuses (StatusName, Description) VALUES (N'Занят', N'Номер занят гостями');
IF NOT EXISTS (SELECT 1 FROM RoomStatuses WHERE StatusName = N'На обслуживании')
    INSERT INTO RoomStatuses (StatusName, Description) VALUES (N'На обслуживании', N'Номер находится на уборке или ремонте');
IF NOT EXISTS (SELECT 1 FROM RoomStatuses WHERE StatusName = N'Забронирован')
    INSERT INTO RoomStatuses (StatusName, Description) VALUES (N'Забронирован', N'Номер забронирован на определенные даты');
GO

-- Статусы бронирований
-- Используем IF NOT EXISTS для избежания дубликатов
IF NOT EXISTS (SELECT 1 FROM ReservationStatuses WHERE StatusName = N'Ожидает подтверждения')
    INSERT INTO ReservationStatuses (StatusName, Description) VALUES (N'Ожидает подтверждения', N'Бронирование создано, ожидает подтверждения');
IF NOT EXISTS (SELECT 1 FROM ReservationStatuses WHERE StatusName = N'Подтверждено')
    INSERT INTO ReservationStatuses (StatusName, Description) VALUES (N'Подтверждено', N'Бронирование подтверждено');
IF NOT EXISTS (SELECT 1 FROM ReservationStatuses WHERE StatusName = N'Заселено')
    INSERT INTO ReservationStatuses (StatusName, Description) VALUES (N'Заселено', N'Гость заселился в номер');
IF NOT EXISTS (SELECT 1 FROM ReservationStatuses WHERE StatusName = N'Выселено')
    INSERT INTO ReservationStatuses (StatusName, Description) VALUES (N'Выселено', N'Гость выселился из номера');
IF NOT EXISTS (SELECT 1 FROM ReservationStatuses WHERE StatusName = N'Отменено')
    INSERT INTO ReservationStatuses (StatusName, Description) VALUES (N'Отменено', N'Бронирование отменено');
GO

-- Типы номеров
INSERT INTO RoomTypes (TypeName, Description, MaxOccupancy, BasePricePerNight, OldPricePerNight, DiscountPercent) VALUES 
(N'Стандартный одноместный', N'Уютный номер с одной кроватью для одного гостя', 1, 2500, NULL, NULL),
(N'Стандартный двухместный', N'Комфортный номер с двумя односпальными кроватями', 2, 3500, 4000, 12),
(N'Люкс', N'Просторный номер повышенной комфортности', 2, 5500, 6000, 8),
(N'Президентский люкс', N'Роскошный номер с панорамным видом', 4, 12000, 15000, 20),
(N'Семейный номер', N'Просторный номер для семьи с детьми', 4, 6000, NULL, NULL),
(N'Эконом', N'Бюджетный вариант размещения', 1, 1500, 1800, 16);
GO

-- Удобства
INSERT INTO Amenities (AmenityName, Description) VALUES 
(N'Wi-Fi', N'Бесплатный беспроводной интернет'),
(N'Кондиционер', N'Система кондиционирования воздуха'),
(N'Мини-бар', N'Холодильник с напитками и закусками'),
(N'Телевизор', N'Плоский телевизор с кабельными каналами'),
(N'Сейф', N'Сейф для хранения ценностей'),
(N'Ванная комната', N'Ванная комната с душем'),
(N'Балкон', N'Балкон с видом'),
(N'Джакузи', N'Гидромассажная ванна'),
(N'Рабочий стол', N'Письменный стол для работы'),
(N'Халаты', N'Банные халаты и тапочки');
GO

-- Номера
INSERT INTO Rooms (RoomNumber, RoomTypeID, StatusID, FloorNumber, AreaSquareMeters, Characteristics) 
SELECT '101', 1, 1, 1, 18.5, N'Вид на внутренний двор'
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE RoomNumber = '101');

INSERT INTO Rooms (RoomNumber, RoomTypeID, StatusID, FloorNumber, AreaSquareMeters, Characteristics) 
SELECT '102', 1, 1, 1, 18.5, N'Вид на внутренний двор'
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE RoomNumber = '102');

INSERT INTO Rooms (RoomNumber, RoomTypeID, StatusID, FloorNumber, AreaSquareMeters, Characteristics) 
SELECT '201', 2, 1, 2, 25.0, N'Вид на город'
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE RoomNumber = '201');

INSERT INTO Rooms (RoomNumber, RoomTypeID, StatusID, FloorNumber, AreaSquareMeters, Characteristics) 
SELECT '202', 2, 1, 2, 25.0, N'Вид на город'
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE RoomNumber = '202');

INSERT INTO Rooms (RoomNumber, RoomTypeID, StatusID, FloorNumber, AreaSquareMeters, Characteristics) 
SELECT '301', 3, 1, 3, 35.0, N'Панорамный вид, балкон'
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE RoomNumber = '301');

INSERT INTO Rooms (RoomNumber, RoomTypeID, StatusID, FloorNumber, AreaSquareMeters, Characteristics) 
SELECT '302', 3, 1, 3, 35.0, N'Панорамный вид, балкон'
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE RoomNumber = '302');

INSERT INTO Rooms (RoomNumber, RoomTypeID, StatusID, FloorNumber, AreaSquareMeters, Characteristics) 
SELECT '401', 4, 1, 4, 60.0, N'Президентский люкс с гостиной'
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE RoomNumber = '401');

INSERT INTO Rooms (RoomNumber, RoomTypeID, StatusID, FloorNumber, AreaSquareMeters, Characteristics) 
SELECT '501', 5, 1, 5, 40.0, N'Две спальни, гостиная'
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE RoomNumber = '501');

INSERT INTO Rooms (RoomNumber, RoomTypeID, StatusID, FloorNumber, AreaSquareMeters, Characteristics) 
SELECT '601', 6, 1, 6, 15.0, N'Компактный номер'
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE RoomNumber = '601');

INSERT INTO Rooms (RoomNumber, RoomTypeID, StatusID, FloorNumber, AreaSquareMeters, Characteristics) 
SELECT '602', 6, 1, 6, 15.0, N'Компактный номер'
WHERE NOT EXISTS (SELECT 1 FROM Rooms WHERE RoomNumber = '602');
GO

-- Связь номеров и удобств
INSERT INTO RoomAmenities (RoomID, AmenityID) VALUES 
-- Номера 101, 102 (стандартные одноместные)
(1, 1), (1, 2), (1, 4), (1, 5), (1, 6),
(2, 1), (2, 2), (2, 4), (2, 5), (2, 6),
-- Номера 201, 202 (стандартные двухместные)
(3, 1), (3, 2), (3, 3), (3, 4), (3, 5), (3, 6), (3, 7),
(4, 1), (4, 2), (4, 3), (4, 4), (4, 5), (4, 6), (4, 7),
-- Номера 301, 302 (люкс)
(5, 1), (5, 2), (5, 3), (5, 4), (5, 5), (5, 6), (5, 7), (5, 8), (5, 9), (5, 10),
(6, 1), (6, 2), (6, 3), (6, 4), (6, 5), (6, 6), (6, 7), (6, 8), (6, 9), (6, 10),
-- Номер 401 (президентский люкс)
(7, 1), (7, 2), (7, 3), (7, 4), (7, 5), (7, 6), (7, 7), (7, 8), (7, 9), (7, 10),
-- Номер 501 (семейный)
(8, 1), (8, 2), (8, 3), (8, 4), (8, 5), (8, 6), (8, 7), (8, 9),
-- Номера 601, 602 (эконом)
(9, 1), (9, 2), (9, 4), (9, 6),
(10, 1), (10, 2), (10, 4), (10, 6);
GO

-- Дополнительные услуги
INSERT INTO Services (ServiceName, Description, Price, OldPrice, DiscountPercent, IsActive) VALUES 
(N'Завтрак', N'Континентальный завтрак в номер', 500, 600, 16, 1),
(N'Обед', N'Обед в ресторане отеля', 1200, 1500, 20, 1),
(N'Ужин', N'Ужин в ресторане отеля', 1500, 1800, 16, 1),
(N'Трансфер из аэропорта', N'Трансфер на комфортабельном автомобиле', 2000, NULL, NULL, 1),
(N'Трансфер в аэропорт', N'Трансфер на комфортабельном автомобиле', 2000, NULL, NULL, 1),
(N'Прачечная', N'Стирка и глажка белья', 800, 1000, 20, 1),
(N'Химчистка', N'Химчистка одежды', 1500, NULL, NULL, 1),
(N'SPA-процедуры', N'Массаж и спа-процедуры', 3000, 3500, 14, 1),
(N'Экскурсия по городу', N'Обзорная экскурсия с гидом', 2500, 3000, 16, 1),
(N'Парковка', N'Парковочное место на сутки', 500, NULL, NULL, 1);
GO

-- Тестовые пользователи
-- Пароль для всех тестовых пользователей: "123456" (MD5: e10adc3949ba59abbe56e057f20f883e)
INSERT INTO Users (FullName, Email, Phone, PasswordHash, RoleID, CreatedAt, IsActive) 
SELECT N'Администратор Системы', 'admin@hotel.com', '+79991234567', 'e10adc3949ba59abbe56e057f20f883e', 4, '2025-01-01', 1
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'admin@hotel.com');

INSERT INTO Users (FullName, Email, Phone, PasswordHash, RoleID, CreatedAt, IsActive) 
SELECT N'Менеджер Отель', 'manager@hotel.com', '+79991234568', 'e10adc3949ba59abbe56e057f20f883e', 3, '2025-01-01', 1
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'manager@hotel.com');

INSERT INTO Users (FullName, Email, Phone, PasswordHash, RoleID, CreatedAt, IsActive) 
SELECT N'Иван Петров', 'ivan.petrov@mail.ru', '+79991234569', 'e10adc3949ba59abbe56e057f20f883e', 2, '2025-01-01', 1
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'ivan.petrov@mail.ru');

INSERT INTO Users (FullName, Email, Phone, PasswordHash, RoleID, CreatedAt, IsActive) 
SELECT N'Мария Сидорова', 'maria.sidorova@mail.ru', '+79991234570', 'e10adc3949ba59abbe56e057f20f883e', 2, '2025-01-01', 1
WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'maria.sidorova@mail.ru');
GO

-- Тестовые бронирования
-- Используем явный выбор StatusID по имени статуса
INSERT INTO Reservations (ReservationNumber, UserID, RoomID, CheckInDate, CheckOutDate, NumberOfGuests, TotalPrice, ReservationDate, StatusID, SpecialRequests) 
SELECT 'RES-2025-001', 3, 3, '2025-02-01', '2025-02-05', 2, 14000, '2025-01-15', StatusID, N'Поздний заезд после 22:00'
FROM ReservationStatuses WHERE StatusName = N'Подтверждено'
AND NOT EXISTS (SELECT 1 FROM Reservations WHERE ReservationNumber = 'RES-2025-001');

INSERT INTO Reservations (ReservationNumber, UserID, RoomID, CheckInDate, CheckOutDate, NumberOfGuests, TotalPrice, ReservationDate, StatusID, SpecialRequests) 
SELECT 'RES-2025-002', 4, 5, '2025-02-10', '2025-02-15', 2, 27500, '2025-01-20', StatusID, N'Нужна детская кроватка'
FROM ReservationStatuses WHERE StatusName = N'Подтверждено'
AND NOT EXISTS (SELECT 1 FROM Reservations WHERE ReservationNumber = 'RES-2025-002');
GO

-- Услуги в бронированиях
INSERT INTO ReservationServices (ReservationID, ServiceID, Quantity, PriceAtMoment) 
SELECT r.ReservationID, 1, 4, 500
FROM Reservations r
WHERE r.ReservationNumber = 'RES-2025-001'
AND NOT EXISTS (SELECT 1 FROM ReservationServices rs WHERE rs.ReservationID = r.ReservationID AND rs.ServiceID = 1);

INSERT INTO ReservationServices (ReservationID, ServiceID, Quantity, PriceAtMoment) 
SELECT r.ReservationID, 4, 1, 2000
FROM Reservations r
WHERE r.ReservationNumber = 'RES-2025-001'
AND NOT EXISTS (SELECT 1 FROM ReservationServices rs WHERE rs.ReservationID = r.ReservationID AND rs.ServiceID = 4);

INSERT INTO ReservationServices (ReservationID, ServiceID, Quantity, PriceAtMoment) 
SELECT r.ReservationID, 1, 5, 500
FROM Reservations r
WHERE r.ReservationNumber = 'RES-2025-002'
AND NOT EXISTS (SELECT 1 FROM ReservationServices rs WHERE rs.ReservationID = r.ReservationID AND rs.ServiceID = 1);

INSERT INTO ReservationServices (ReservationID, ServiceID, Quantity, PriceAtMoment) 
SELECT r.ReservationID, 8, 2, 3000
FROM Reservations r
WHERE r.ReservationNumber = 'RES-2025-002'
AND NOT EXISTS (SELECT 1 FROM ReservationServices rs WHERE rs.ReservationID = r.ReservationID AND rs.ServiceID = 8);
GO

-- Платежи
INSERT INTO Payments (ReservationID, PaymentAmount, PaymentDate, PaymentMethod, PaymentStatus, TransactionNumber) 
SELECT r.ReservationID, 14000, '2025-01-15', N'Банковская карта', N'Оплачено', 'TXN-001-2025'
FROM Reservations r
WHERE r.ReservationNumber = 'RES-2025-001'
AND NOT EXISTS (SELECT 1 FROM Payments p WHERE p.TransactionNumber = 'TXN-001-2025');

INSERT INTO Payments (ReservationID, PaymentAmount, PaymentDate, PaymentMethod, PaymentStatus, TransactionNumber) 
SELECT r.ReservationID, 15000, '2025-01-20', N'Банковская карта', N'Оплачено', 'TXN-002-2025'
FROM Reservations r
WHERE r.ReservationNumber = 'RES-2025-002'
AND NOT EXISTS (SELECT 1 FROM Payments p WHERE p.TransactionNumber = 'TXN-002-2025');

INSERT INTO Payments (ReservationID, PaymentAmount, PaymentDate, PaymentMethod, PaymentStatus, TransactionNumber) 
SELECT r.ReservationID, 12500, '2025-01-25', N'Наличные', N'Оплачено', 'TXN-003-2025'
FROM Reservations r
WHERE r.ReservationNumber = 'RES-2025-002'
AND NOT EXISTS (SELECT 1 FROM Payments p WHERE p.TransactionNumber = 'TXN-003-2025');
GO

-- Отзывы
INSERT INTO Reviews (ReservationID, UserID, Rating, Comment, ReviewDate) 
SELECT r.ReservationID, 3, 5, N'Отличный отель! Номер чистый, персонал вежливый. Обязательно вернемся!', '2025-02-06'
FROM Reservations r
WHERE r.ReservationNumber = 'RES-2025-001'
AND NOT EXISTS (SELECT 1 FROM Reviews rev WHERE rev.ReservationID = r.ReservationID);

INSERT INTO Reviews (ReservationID, UserID, Rating, Comment, ReviewDate) 
SELECT r.ReservationID, 4, 4, N'Хороший номер, но завтрак мог бы быть разнообразнее.', '2025-02-16'
FROM Reservations r
WHERE r.ReservationNumber = 'RES-2025-002'
AND NOT EXISTS (SELECT 1 FROM Reviews rev WHERE rev.ReservationID = r.ReservationID);
GO

PRINT 'База данных HotelManagementSystem успешно создана и заполнена тестовыми данными!';
GO

