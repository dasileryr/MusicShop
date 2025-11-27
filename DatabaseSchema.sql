-- Схема базы данных для музыкального магазина

-- Таблица пользователей (сотрудники и покупатели)
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    UserType NVARCHAR(20) NOT NULL CHECK (UserType IN ('Employee', 'Customer')),
    TotalSpent DECIMAL(18,2) DEFAULT 0,
    DiscountPercent DECIMAL(5,2) DEFAULT 0,
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Таблица жанров
CREATE TABLE Genres (
    GenreId INT PRIMARY KEY IDENTITY(1,1),
    GenreName NVARCHAR(50) NOT NULL UNIQUE
);

-- Таблица издателей
CREATE TABLE Publishers (
    PublisherId INT PRIMARY KEY IDENTITY(1,1),
    PublisherName NVARCHAR(100) NOT NULL UNIQUE
);

-- Таблица пластинок
CREATE TABLE Records (
    RecordId INT PRIMARY KEY IDENTITY(1,1),
    RecordName NVARCHAR(200) NOT NULL,
    ArtistName NVARCHAR(200) NOT NULL,
    PublisherId INT NOT NULL,
    TrackCount INT NOT NULL,
    GenreId INT NOT NULL,
    PublicationYear INT NOT NULL,
    CostPrice DECIMAL(18,2) NOT NULL,
    SalePrice DECIMAL(18,2) NOT NULL,
    Quantity INT NOT NULL DEFAULT 0,
    IsNewRelease BIT DEFAULT 0,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (PublisherId) REFERENCES Publishers(PublisherId),
    FOREIGN KEY (GenreId) REFERENCES Genres(GenreId)
);

-- Таблица акций
CREATE TABLE Promotions (
    PromotionId INT PRIMARY KEY IDENTITY(1,1),
    PromotionName NVARCHAR(200) NOT NULL,
    GenreId INT NULL,
    DiscountPercent DECIMAL(5,2) NOT NULL,
    StartDate DATETIME NOT NULL,
    EndDate DATETIME NOT NULL,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (GenreId) REFERENCES Genres(GenreId)
);

-- Таблица продаж
CREATE TABLE Sales (
    SaleId INT PRIMARY KEY IDENTITY(1,1),
    RecordId INT NOT NULL,
    CustomerId INT NULL,
    SalePrice DECIMAL(18,2) NOT NULL,
    DiscountPercent DECIMAL(5,2) DEFAULT 0,
    FinalPrice DECIMAL(18,2) NOT NULL,
    SaleDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (RecordId) REFERENCES Records(RecordId),
    FOREIGN KEY (CustomerId) REFERENCES Users(UserId)
);

-- Таблица списаний
CREATE TABLE WriteOffs (
    WriteOffId INT PRIMARY KEY IDENTITY(1,1),
    RecordId INT NOT NULL,
    Quantity INT NOT NULL,
    Reason NVARCHAR(500),
    WriteOffDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (RecordId) REFERENCES Records(RecordId)
);

-- Таблица резерваций
CREATE TABLE Reservations (
    ReservationId INT PRIMARY KEY IDENTITY(1,1),
    RecordId INT NOT NULL,
    CustomerId INT NOT NULL,
    Quantity INT NOT NULL,
    ReservationDate DATETIME DEFAULT GETDATE(),
    ExpiryDate DATETIME,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (RecordId) REFERENCES Records(RecordId),
    FOREIGN KEY (CustomerId) REFERENCES Users(UserId)
);

-- Вставка начальных данных
INSERT INTO Genres (GenreName) VALUES 
('Рок'), ('Поп'), ('Джаз'), ('Классика'), ('Электронная'), ('Хип-хоп'), ('Блюз'), ('Кантри');

INSERT INTO Publishers (PublisherName) VALUES 
('Universal Music'), ('Sony Music'), ('Warner Music'), ('EMI'), ('Independent');

-- Создание пользователя-администратора (пароль: admin)
INSERT INTO Users (Username, PasswordHash, FullName, UserType) VALUES 
('admin', 'admin', 'Администратор', 'Employee');

-- Индексы для оптимизации поиска
CREATE INDEX IX_Records_RecordName ON Records(RecordName);
CREATE INDEX IX_Records_ArtistName ON Records(ArtistName);
CREATE INDEX IX_Records_GenreId ON Records(GenreId);
CREATE INDEX IX_Sales_SaleDate ON Sales(SaleDate);
CREATE INDEX IX_Sales_CustomerId ON Sales(CustomerId);

