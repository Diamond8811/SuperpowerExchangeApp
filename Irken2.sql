-- =====================================================
-- Скрипт создания базы данных "SuperpowerExchange"
-- для приложения WPF (Биржа обмена сверхспособностями)
-- СУБД: MS SQL Server
-- Исправлена ошибка преобразования дат (использован формат YYYYMMDD)
-- =====================================================

-- Удаляем базу данных, если она существует (для чистой установки)
USE master;
GO

IF DB_ID('SuperpowerExchange') IS NOT NULL
BEGIN
    ALTER DATABASE SuperpowerExchange SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SuperpowerExchange;
END
GO

-- Создаем базу данных
CREATE DATABASE SuperpowerExchange;
GO

USE SuperpowerExchange;
GO

-- =====================================================
-- Создание таблиц (3НФ)
-- =====================================================

-- Таблица ролей пользователей
CREATE TABLE Roles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE,   -- 'Admin', 'User', 'Broker'
    Description NVARCHAR(255) NULL
);

-- Таблица пользователей (объединяет доноров, арендаторов, администраторов, брокеров)
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,   -- в тестовых данных используется простой текст (для демонстрации)
    Email NVARCHAR(100) NOT NULL UNIQUE,
    FullName NVARCHAR(100) NOT NULL,
    ContactPhone NVARCHAR(20) NULL,
    RegistrationDate DATETIME NOT NULL DEFAULT GETDATE(),
    RoleId INT NOT NULL FOREIGN KEY REFERENCES Roles(Id),
    IsDonor BIT NOT NULL DEFAULT 0,        -- может ли пользователь быть донором способностей
    IsRenter BIT NOT NULL DEFAULT 1        -- может ли пользователь арендовать способности
);

-- Таблица способностей (предоставляются донорами)
CREATE TABLE Abilities (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    SideEffects NVARCHAR(MAX) NULL,        -- побочные эффекты
    DurationDays INT NOT NULL DEFAULT 1,    -- срок действия в днях (стандартный)
    PricePerDay DECIMAL(10,2) NOT NULL,     -- цена за день аренды
    DonorUserId INT NOT NULL FOREIGN KEY REFERENCES Users(Id),
    IsActive BIT NOT NULL DEFAULT 1,        -- доступна ли для аренды
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

-- Таблица контрактов (аренда способностей)
CREATE TABLE Contracts (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AbilityId INT NOT NULL FOREIGN KEY REFERENCES Abilities(Id),
    RenterUserId INT NOT NULL FOREIGN KEY REFERENCES Users(Id),
    BrokerUserId INT NULL FOREIGN KEY REFERENCES Users(Id), -- брокер, оформивший/подтвердивший
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    TotalPrice DECIMAL(10,2) NOT NULL,      -- рассчитанная сумма (PricePerDay * количество дней)
    Status NVARCHAR(20) NOT NULL DEFAULT 'pending', -- pending, active, completed, cancelled
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CHK_ContractDates CHECK (EndDate >= StartDate),
    CONSTRAINT CHK_Status CHECK (Status IN ('pending', 'active', 'completed', 'cancelled'))
);

-- Индексы для ускорения запросов
CREATE INDEX IX_Users_RoleId ON Users(RoleId);
CREATE INDEX IX_Users_IsDonor ON Users(IsDonor);
CREATE INDEX IX_Abilities_DonorUserId ON Abilities(DonorUserId);
CREATE INDEX IX_Abilities_IsActive ON Abilities(IsActive);
CREATE INDEX IX_Contracts_AbilityId ON Contracts(AbilityId);
CREATE INDEX IX_Contracts_RenterUserId ON Contracts(RenterUserId);
CREATE INDEX IX_Contracts_Status ON Contracts(Status);
CREATE INDEX IX_Contracts_BrokerUserId ON Contracts(BrokerUserId);

-- =====================================================
-- Вставка тестовых данных (минимум 25 записей в основных таблицах)
-- =====================================================

-- 1. Роли
INSERT INTO Roles (Name, Description) VALUES
('Admin', N'Полный доступ к системе, управление пользователями и справочниками'),
('User', N'Обычный пользователь: регистрация, просмотр каталога, аренда способностей'),
('Broker', N'Брокер суперсил: управление контрактами, контроль качества');

-- 2. Пользователи (12 записей)
-- Пароли для теста: для Admin - 'admin123', для Broker - 'broker123', для User - 'user123' (в реальном приложении хэшируются)
INSERT INTO Users (Username, PasswordHash, Email, FullName, ContactPhone, RoleId, IsDonor, IsRenter) VALUES
('admin', 'admin123', 'admin@superpower.com', N'Главный администратор', '+7(999)111-2233', 1, 0, 0),
('broker_omega', 'broker123', 'omega@superpower.com', N'Омега Брокер', '+7(999)222-3344', 3, 0, 0),
('mind_reader', 'user123', 'alex@example.com', N'Алексей Телепатов', '+7(999)333-4455', 2, 1, 1),
('levitation_master', 'user123', 'elena@example.com', N'Елена Левитанова', '+7(999)444-5566', 2, 1, 1),
('invisible_man', 'user123', 'dmitry@example.com', N'Дмитрий Невидимкин', '+7(999)555-6677', 2, 1, 1),
('telekinesis_guru', 'user123', 'svetlana@example.com', N'Светлана Телекинезова', '+7(999)666-7788', 2, 1, 1),
('healer_anna', 'user123', 'anna@example.com', N'Анна Исцеляева', '+7(999)777-8899', 2, 1, 1),
('super_strength', 'user123', 'ivan@example.com', N'Иван Силач', '+7(999)888-9900', 2, 1, 1),
('fire_walker', 'user123', 'olga@example.com', N'Ольга Огненная', '+7(999)999-0011', 2, 1, 1),
('time_stopper', 'user123', 'pavel@example.com', N'Павел Стоп-время', '+7(999)000-1122', 2, 1, 1),
('renter_cool', 'user123', 'renter@example.com', N'Клиент Арендатор', '+7(999)111-2233', 2, 0, 1),
('renter_neo', 'user123', 'neo@example.com', N'Нео Арендатор', '+7(999)222-3344', 2, 0, 1);

-- 3. Способности (15 записей, предоставленные донорами)
INSERT INTO Abilities (Name, Description, SideEffects, DurationDays, PricePerDay, DonorUserId, IsActive) VALUES
(N'Телепатия', N'Чтение мыслей на расстоянии до 10 метров. Возможность передачи простых образов.', N'Головная боль, временная потеря концентрации', 3, 500.00, 3, 1),
(N'Левитация', N'Способность парить в воздухе на высоте до 5 метров. Скорость перемещения до 20 км/ч.', N'Головокружение, тошнота при длительном использовании', 1, 1200.00, 4, 1),
(N'Невидимость', N'Полное исчезновение из видимого спектра на 30 минут за раз. Перезарядка 1 час.', N'Депрессия, чувство оторванности от реальности', 2, 800.00, 5, 1),
(N'Телекинез', N'Перемещение предметов массой до 50 кг без физического контакта.', N'Носовое кровотечение, усталость', 3, 700.00, 6, 1),
(N'Исцеление', N'Ускоренная регенерация тканей, заживление ран и переломов за 10 минут.', N'Обратный эффект: при передозировке - старение клеток', 5, 1500.00, 7, 1),
(N'Суперсила', N'Увеличение физической силы в 10 раз. Длительность 1 час.', N'Разрыв мышц при превышении лимита', 1, 600.00, 8, 1),
(N'Пирокинез', N'Создание и управление огнём. Температура пламени до 800°C.', N'Ожоги на коже, риск возгорания одежды', 1, 900.00, 9, 1),
(N'Остановка времени', N'Замедление времени в радиусе 5 метров на 10 секунд реального времени.', N'Дезориентация, потеря памяти о событиях', 1, 2000.00, 10, 1),
(N'Эмпатия', N'Чувствование эмоций окружающих, возможность их слегка модулировать.', N'Эмоциональное выгорание, апатия', 3, 400.00, 3, 1),
(N'Астральная проекция', N'Выход из тела, возможность путешествовать в астрале до 1 км.', N'Слабость, потеря связи с телом при превышении времени', 2, 1100.00, 4, 1),
(N'Электромагнетизм', N'Управление электрическими устройствами на расстоянии, создание молний.', N'Нарушение сердечного ритма, онемение конечностей', 1, 750.00, 5, 1),
(N'Трансфигурация', N'Временное изменение внешности (до 2 часов).', N'Галлюцинации, потеря собственного "я"', 1, 950.00, 6, 1),
(N'Ясновидение', N'Видение будущего на 5 минут вперёд с вероятностью 70%.', N'Мигрень, временная слепота', 1, 1300.00, 7, 1),
(N'Гидрокинез', N'Управление водой, создание водяных щитов и потоков.', N'Обезвоживание организма', 2, 680.00, 8, 1),
(N'Зоофония', N'Понимание языка животных и возможность отдавать им простые команды.', N'Животные могут стать агрессивными', 3, 350.00, 9, 1);

-- 4. Контракты (15 записей, чтобы общее количество основных записей > 25)
-- Используем безопасный формат даты YYYYMMDD (без разделителей) и преобразование через CONVERT
INSERT INTO Contracts (AbilityId, RenterUserId, BrokerUserId, StartDate, EndDate, TotalPrice, Status, CreatedAt) VALUES
-- Активные контракты (подтверждены брокером)
(1, 11, 2, CONVERT(DATE, '20250401'), CONVERT(DATE, '20250403'), 1500.00, 'active', CONVERT(DATETIME, '20250328 10:00:00')),
(2, 12, 2, CONVERT(DATE, '20250405'), CONVERT(DATE, '20250405'), 1200.00, 'active', CONVERT(DATETIME, '20250402 14:30:00')),
(3, 11, 2, CONVERT(DATE, '20250410'), CONVERT(DATE, '20250411'), 1600.00, 'active', CONVERT(DATETIME, '20250405 09:15:00')),
(4, 12, 2, CONVERT(DATE, '20250412'), CONVERT(DATE, '20250414'), 2100.00, 'active', CONVERT(DATETIME, '20250408 16:45:00')),

-- Завершенные контракты
(5, 11, 2, CONVERT(DATE, '20250301'), CONVERT(DATE, '20250305'), 6000.00, 'completed', CONVERT(DATETIME, '20250225 12:00:00')),
(6, 12, 2, CONVERT(DATE, '20250310'), CONVERT(DATE, '20250310'), 600.00, 'completed', CONVERT(DATETIME, '20250305 11:20:00')),
(7, 11, 2, CONVERT(DATE, '20250315'), CONVERT(DATE, '20250315'), 900.00, 'completed', CONVERT(DATETIME, '20250310 09:00:00')),

-- Отмененные контракты
(8, 12, 2, CONVERT(DATE, '20250420'), CONVERT(DATE, '20250420'), 2000.00, 'cancelled', CONVERT(DATETIME, '20250415 17:00:00')),
(9, 11, NULL, CONVERT(DATE, '20250425'), CONVERT(DATE, '20250427'), 1200.00, 'cancelled', CONVERT(DATETIME, '20250418 08:30:00')),

-- Ожидающие подтверждения (pending, брокер ещё не назначен)
(10, 12, NULL, CONVERT(DATE, '20250501'), CONVERT(DATE, '20250502'), 2200.00, 'pending', CONVERT(DATETIME, '20250420 13:45:00')),
(11, 11, NULL, CONVERT(DATE, '20250505'), CONVERT(DATE, '20250505'), 750.00, 'pending', CONVERT(DATETIME, '20250421 10:10:00')),
(12, 12, NULL, CONVERT(DATE, '20250510'), CONVERT(DATE, '20250512'), 2850.00, 'pending', CONVERT(DATETIME, '20250422 15:30:00')),

-- Дополнительные контракты
(13, 11, 2, CONVERT(DATE, '20250418'), CONVERT(DATE, '20250420'), 3900.00, 'completed', CONVERT(DATETIME, '20250414 12:00:00')),
(14, 12, 2, CONVERT(DATE, '20250422'), CONVERT(DATE, '20250423'), 1360.00, 'active', CONVERT(DATETIME, '20250419 09:45:00')),
(15, 11, NULL, CONVERT(DATE, '20250515'), CONVERT(DATE, '20250517'), 1050.00, 'pending', CONVERT(DATETIME, '20250423 11:00:00'));

-- =====================================================
-- Проверка количества записей (для отладки)
-- =====================================================
SELECT 'Users count = ' + CAST(COUNT(*) AS VARCHAR) FROM Users;
SELECT 'Abilities count = ' + CAST(COUNT(*) AS VARCHAR) FROM Abilities;
SELECT 'Contracts count = ' + CAST(COUNT(*) AS VARCHAR) FROM Contracts;
GO

-- =====================================================
-- Представление для каталога способностей (для удобства приложения)
-- =====================================================
CREATE VIEW vw_AbilityCatalog AS
SELECT 
    a.Id,
    a.Name,
    a.Description,
    a.SideEffects,
    a.DurationDays,
    a.PricePerDay,
    a.IsActive,
    u.FullName AS DonorName,
    u.ContactPhone AS DonorPhone
FROM Abilities a
INNER JOIN Users u ON a.DonorUserId = u.Id
WHERE a.IsActive = 1;
GO

-- =====================================================
-- Представление для контрактов с деталями
-- =====================================================
CREATE VIEW vw_ContractsDetails AS
SELECT 
    c.Id,
    a.Name AS AbilityName,
    ren.FullName AS RenterName,
    bro.FullName AS BrokerName,
    c.StartDate,
    c.EndDate,
    c.TotalPrice,
    c.Status,
    c.CreatedAt
FROM Contracts c
INNER JOIN Abilities a ON c.AbilityId = a.Id
INNER JOIN Users ren ON c.RenterUserId = ren.Id
LEFT JOIN Users bro ON c.BrokerUserId = bro.Id;
GO

PRINT 'База данных SuperpowerExchange успешно создана и заполнена тестовыми данными.';