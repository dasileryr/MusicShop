using System.Data;
using System.Data.SqlClient;
using MusicStore.Models;

namespace MusicStore
{
    public class DatabaseHelper
    {
        private readonly string connectionString;

        public DatabaseHelper()
        {
            // Подключение к SQL Server на DESKTOP-K3OP1CJ
            connectionString = @"Data Source=DESKTOP-K3OP1CJ;Initial Catalog=MusicShop;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=True";
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // Инициализация базы данных
        public void InitializeDatabase()
        {
            try
            {
                // Создаем таблицы, если их нет
                using (var connection = GetConnection())
                {
                    connection.Open();
                    ExecuteCommand(connection, @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
                        CREATE TABLE Users (
                            UserId INT PRIMARY KEY IDENTITY(1,1),
                            Username NVARCHAR(50) NOT NULL UNIQUE,
                            PasswordHash NVARCHAR(255) NOT NULL,
                            FullName NVARCHAR(100) NOT NULL,
                            UserType NVARCHAR(20) NOT NULL CHECK (UserType IN ('Employee', 'Customer')),
                            TotalSpent DECIMAL(18,2) DEFAULT 0,
                            DiscountPercent DECIMAL(5,2) DEFAULT 0,
                            CreatedDate DATETIME DEFAULT GETDATE()
                        )");

                    ExecuteCommand(connection, @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Genres')
                        CREATE TABLE Genres (
                            GenreId INT PRIMARY KEY IDENTITY(1,1),
                            GenreName NVARCHAR(50) NOT NULL UNIQUE
                        )");

                    ExecuteCommand(connection, @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Publishers')
                        CREATE TABLE Publishers (
                            PublisherId INT PRIMARY KEY IDENTITY(1,1),
                            PublisherName NVARCHAR(100) NOT NULL UNIQUE
                        )");

                    ExecuteCommand(connection, @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Records')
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
                        )");

                    ExecuteCommand(connection, @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Promotions')
                        CREATE TABLE Promotions (
                            PromotionId INT PRIMARY KEY IDENTITY(1,1),
                            PromotionName NVARCHAR(200) NOT NULL,
                            GenreId INT NULL,
                            DiscountPercent DECIMAL(5,2) NOT NULL,
                            StartDate DATETIME NOT NULL,
                            EndDate DATETIME NOT NULL,
                            IsActive BIT DEFAULT 1,
                            FOREIGN KEY (GenreId) REFERENCES Genres(GenreId)
                        )");

                    ExecuteCommand(connection, @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Sales')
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
                        )");

                    ExecuteCommand(connection, @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'WriteOffs')
                        CREATE TABLE WriteOffs (
                            WriteOffId INT PRIMARY KEY IDENTITY(1,1),
                            RecordId INT NOT NULL,
                            Quantity INT NOT NULL,
                            Reason NVARCHAR(500),
                            WriteOffDate DATETIME DEFAULT GETDATE(),
                            FOREIGN KEY (RecordId) REFERENCES Records(RecordId)
                        )");

                    ExecuteCommand(connection, @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Reservations')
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
                        )");

                    // Создаем индексы
                    ExecuteCommand(connection, @"
                        IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Records_RecordName')
                        CREATE INDEX IX_Records_RecordName ON Records(RecordName)");

                    ExecuteCommand(connection, @"
                        IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Records_ArtistName')
                        CREATE INDEX IX_Records_ArtistName ON Records(ArtistName)");

                    ExecuteCommand(connection, @"
                        IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Records_GenreId')
                        CREATE INDEX IX_Records_GenreId ON Records(GenreId)");

                    ExecuteCommand(connection, @"
                        IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Sales_SaleDate')
                        CREATE INDEX IX_Sales_SaleDate ON Sales(SaleDate)");

                    ExecuteCommand(connection, @"
                        IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Sales_CustomerId')
                        CREATE INDEX IX_Sales_CustomerId ON Sales(CustomerId)");

                    // Вставляем начальные данные
                    ExecuteCommand(connection, @"
                        IF NOT EXISTS (SELECT * FROM Genres)
                        INSERT INTO Genres (GenreName) VALUES 
                        ('Рок'), ('Поп'), ('Джаз'), ('Классика'), ('Электронная'), ('Хип-хоп'), ('Блюз'), ('Кантри')");

                    ExecuteCommand(connection, @"
                        IF NOT EXISTS (SELECT * FROM Publishers)
                        INSERT INTO Publishers (PublisherName) VALUES 
                        ('Universal Music'), ('Sony Music'), ('Warner Music'), ('EMI'), ('Independent')");

                    ExecuteCommand(connection, @"
                        IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'admin')
                        INSERT INTO Users (Username, PasswordHash, FullName, UserType) VALUES 
                        ('admin', 'admin', 'Администратор', 'Employee')");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации базы данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExecuteCommand(SqlConnection connection, string commandText)
        {
            try
            {
                var command = new SqlCommand(commandText, connection);
                command.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                // Игнорируем ошибки создания существующих объектов
                if (!ex.Message.Contains("already exists") && !ex.Message.Contains("There is already"))
                    throw;
            }
        }

        // Аутентификация пользователя
        public User? AuthenticateUser(string username, string password)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    "SELECT UserId, Username, PasswordHash, FullName, UserType, TotalSpent, DiscountPercent, CreatedDate FROM Users WHERE Username = @Username",
                    connection);
                command.Parameters.AddWithValue("@Username", username);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // Простая проверка пароля (в реальном приложении использовать хеширование)
                        if (reader["PasswordHash"].ToString() == password)
                        {
                            return new User
                            {
                                UserId = (int)reader["UserId"],
                                Username = reader["Username"].ToString() ?? "",
                                PasswordHash = reader["PasswordHash"].ToString() ?? "",
                                FullName = reader["FullName"].ToString() ?? "",
                                UserType = reader["UserType"].ToString() ?? "",
                                TotalSpent = (decimal)reader["TotalSpent"],
                                DiscountPercent = (decimal)reader["DiscountPercent"],
                                CreatedDate = (DateTime)reader["CreatedDate"]
                            };
                        }
                    }
                }
            }
            return null;
        }

        // Регистрация нового покупателя
        public bool RegisterCustomer(string username, string password, string fullName)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    "INSERT INTO Users (Username, PasswordHash, FullName, UserType) VALUES (@Username, @PasswordHash, @FullName, 'Customer')",
                    connection);
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@PasswordHash", password);
                command.Parameters.AddWithValue("@FullName", fullName);

                try
                {
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (SqlException)
                {
                    return false;
                }
            }
        }

        // Получение всех пластинок
        public List<Record> GetAllRecords()
        {
            var records = new List<Record>();
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    @"SELECT r.RecordId, r.RecordName, r.ArtistName, r.PublisherId, p.PublisherName, 
                      r.TrackCount, r.GenreId, g.GenreName, r.PublicationYear, r.CostPrice, 
                      r.SalePrice, r.Quantity, r.IsNewRelease, r.CreatedDate
                      FROM Records r
                      INNER JOIN Publishers p ON r.PublisherId = p.PublisherId
                      INNER JOIN Genres g ON r.GenreId = g.GenreId
                      ORDER BY r.RecordName",
                    connection);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add(new Record
                        {
                            RecordId = (int)reader["RecordId"],
                            RecordName = reader["RecordName"].ToString() ?? "",
                            ArtistName = reader["ArtistName"].ToString() ?? "",
                            PublisherId = (int)reader["PublisherId"],
                            PublisherName = reader["PublisherName"].ToString() ?? "",
                            TrackCount = (int)reader["TrackCount"],
                            GenreId = (int)reader["GenreId"],
                            GenreName = reader["GenreName"].ToString() ?? "",
                            PublicationYear = (int)reader["PublicationYear"],
                            CostPrice = (decimal)reader["CostPrice"],
                            SalePrice = (decimal)reader["SalePrice"],
                            Quantity = (int)reader["Quantity"],
                            IsNewRelease = (bool)reader["IsNewRelease"],
                            CreatedDate = (DateTime)reader["CreatedDate"]
                        });
                    }
                }
            }
            return records;
        }

        // Добавление пластинки
        public bool AddRecord(Record record)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    @"INSERT INTO Records (RecordName, ArtistName, PublisherId, TrackCount, GenreId, 
                      PublicationYear, CostPrice, SalePrice, Quantity, IsNewRelease)
                      VALUES (@RecordName, @ArtistName, @PublisherId, @TrackCount, @GenreId, 
                      @PublicationYear, @CostPrice, @SalePrice, @Quantity, @IsNewRelease)",
                    connection);

                command.Parameters.AddWithValue("@RecordName", record.RecordName);
                command.Parameters.AddWithValue("@ArtistName", record.ArtistName);
                command.Parameters.AddWithValue("@PublisherId", record.PublisherId);
                command.Parameters.AddWithValue("@TrackCount", record.TrackCount);
                command.Parameters.AddWithValue("@GenreId", record.GenreId);
                command.Parameters.AddWithValue("@PublicationYear", record.PublicationYear);
                command.Parameters.AddWithValue("@CostPrice", record.CostPrice);
                command.Parameters.AddWithValue("@SalePrice", record.SalePrice);
                command.Parameters.AddWithValue("@Quantity", record.Quantity);
                command.Parameters.AddWithValue("@IsNewRelease", record.IsNewRelease);

                try
                {
                    command.ExecuteNonQuery();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        // Обновление пластинки
        public bool UpdateRecord(Record record)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    @"UPDATE Records SET RecordName = @RecordName, ArtistName = @ArtistName, 
                      PublisherId = @PublisherId, TrackCount = @TrackCount, GenreId = @GenreId,
                      PublicationYear = @PublicationYear, CostPrice = @CostPrice, SalePrice = @SalePrice,
                      Quantity = @Quantity, IsNewRelease = @IsNewRelease
                      WHERE RecordId = @RecordId",
                    connection);

                command.Parameters.AddWithValue("@RecordId", record.RecordId);
                command.Parameters.AddWithValue("@RecordName", record.RecordName);
                command.Parameters.AddWithValue("@ArtistName", record.ArtistName);
                command.Parameters.AddWithValue("@PublisherId", record.PublisherId);
                command.Parameters.AddWithValue("@TrackCount", record.TrackCount);
                command.Parameters.AddWithValue("@GenreId", record.GenreId);
                command.Parameters.AddWithValue("@PublicationYear", record.PublicationYear);
                command.Parameters.AddWithValue("@CostPrice", record.CostPrice);
                command.Parameters.AddWithValue("@SalePrice", record.SalePrice);
                command.Parameters.AddWithValue("@Quantity", record.Quantity);
                command.Parameters.AddWithValue("@IsNewRelease", record.IsNewRelease);

                return command.ExecuteNonQuery() > 0;
            }
        }

        // Удаление пластинки
        public bool DeleteRecord(int recordId)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM Records WHERE RecordId = @RecordId", connection);
                command.Parameters.AddWithValue("@RecordId", recordId);
                return command.ExecuteNonQuery() > 0;
            }
        }

        // Поиск пластинок
        public List<Record> SearchRecords(string? recordName = null, string? artistName = null, int? genreId = null)
        {
            var records = new List<Record>();
            using (var connection = GetConnection())
            {
                connection.Open();
                var query = @"SELECT r.RecordId, r.RecordName, r.ArtistName, r.PublisherId, p.PublisherName, 
                             r.TrackCount, r.GenreId, g.GenreName, r.PublicationYear, r.CostPrice, 
                             r.SalePrice, r.Quantity, r.IsNewRelease, r.CreatedDate
                             FROM Records r
                             INNER JOIN Publishers p ON r.PublisherId = p.PublisherId
                             INNER JOIN Genres g ON r.GenreId = g.GenreId
                             WHERE 1=1";

                var command = new SqlCommand(query, connection);

                if (!string.IsNullOrEmpty(recordName))
                {
                    query += " AND r.RecordName LIKE @RecordName";
                    command.Parameters.AddWithValue("@RecordName", $"%{recordName}%");
                }

                if (!string.IsNullOrEmpty(artistName))
                {
                    query += " AND r.ArtistName LIKE @ArtistName";
                    command.Parameters.AddWithValue("@ArtistName", $"%{artistName}%");
                }

                if (genreId.HasValue)
                {
                    query += " AND r.GenreId = @GenreId";
                    command.Parameters.AddWithValue("@GenreId", genreId.Value);
                }

                query += " ORDER BY r.RecordName";
                command.CommandText = query;

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add(new Record
                        {
                            RecordId = (int)reader["RecordId"],
                            RecordName = reader["RecordName"].ToString() ?? "",
                            ArtistName = reader["ArtistName"].ToString() ?? "",
                            PublisherId = (int)reader["PublisherId"],
                            PublisherName = reader["PublisherName"].ToString() ?? "",
                            TrackCount = (int)reader["TrackCount"],
                            GenreId = (int)reader["GenreId"],
                            GenreName = reader["GenreName"].ToString() ?? "",
                            PublicationYear = (int)reader["PublicationYear"],
                            CostPrice = (decimal)reader["CostPrice"],
                            SalePrice = (decimal)reader["SalePrice"],
                            Quantity = (int)reader["Quantity"],
                            IsNewRelease = (bool)reader["IsNewRelease"],
                            CreatedDate = (DateTime)reader["CreatedDate"]
                        });
                    }
                }
            }
            return records;
        }

        // Продажа пластинки
        public bool SellRecord(int recordId, int? customerId, decimal discountPercent)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var transaction = connection.BeginTransaction();

                try
                {
                    // Получаем информацию о пластинке
                    var getRecordCmd = new SqlCommand(
                        "SELECT SalePrice, Quantity FROM Records WHERE RecordId = @RecordId",
                        connection, transaction);
                    getRecordCmd.Parameters.AddWithValue("@RecordId", recordId);

                    decimal salePrice = 0;
                    int quantity = 0;

                    using (var reader = getRecordCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            salePrice = (decimal)reader["SalePrice"];
                            quantity = (int)reader["Quantity"];
                        }
                        else
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }

                    if (quantity <= 0)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    // Применяем скидку
                    decimal finalPrice = salePrice * (1 - discountPercent / 100);

                    // Добавляем запись о продаже
                    var saleCmd = new SqlCommand(
                        @"INSERT INTO Sales (RecordId, CustomerId, SalePrice, DiscountPercent, FinalPrice)
                          VALUES (@RecordId, @CustomerId, @SalePrice, @DiscountPercent, @FinalPrice)",
                        connection, transaction);
                    saleCmd.Parameters.AddWithValue("@RecordId", recordId);
                    saleCmd.Parameters.AddWithValue("@CustomerId", customerId.HasValue ? (object)customerId.Value : DBNull.Value);
                    saleCmd.Parameters.AddWithValue("@SalePrice", salePrice);
                    saleCmd.Parameters.AddWithValue("@DiscountPercent", discountPercent);
                    saleCmd.Parameters.AddWithValue("@FinalPrice", finalPrice);
                    saleCmd.ExecuteNonQuery();

                    // Уменьшаем количество
                    var updateCmd = new SqlCommand(
                        "UPDATE Records SET Quantity = Quantity - 1 WHERE RecordId = @RecordId",
                        connection, transaction);
                    updateCmd.Parameters.AddWithValue("@RecordId", recordId);
                    updateCmd.ExecuteNonQuery();

                    // Обновляем информацию о покупателе
                    if (customerId.HasValue)
                    {
                        var updateCustomerCmd = new SqlCommand(
                            @"UPDATE Users SET TotalSpent = TotalSpent + @Amount 
                              WHERE UserId = @CustomerId",
                            connection, transaction);
                        updateCustomerCmd.Parameters.AddWithValue("@Amount", finalPrice);
                        updateCustomerCmd.Parameters.AddWithValue("@CustomerId", customerId.Value);
                        updateCustomerCmd.ExecuteNonQuery();

                        // Обновляем скидку покупателя (например, 5% при сумме > 10000)
                        var updateDiscountCmd = new SqlCommand(
                            @"UPDATE Users SET DiscountPercent = 
                              CASE 
                                  WHEN TotalSpent >= 50000 THEN 15
                                  WHEN TotalSpent >= 20000 THEN 10
                                  WHEN TotalSpent >= 10000 THEN 5
                                  ELSE 0
                              END
                              WHERE UserId = @CustomerId",
                            connection, transaction);
                        updateDiscountCmd.Parameters.AddWithValue("@CustomerId", customerId.Value);
                        updateDiscountCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }

        // Списывание пластинок
        public bool WriteOffRecord(int recordId, int quantity, string reason)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var transaction = connection.BeginTransaction();

                try
                {
                    // Проверяем количество
                    var checkCmd = new SqlCommand(
                        "SELECT Quantity FROM Records WHERE RecordId = @RecordId",
                        connection, transaction);
                    checkCmd.Parameters.AddWithValue("@RecordId", recordId);

                    int currentQuantity = 0;
                    using (var reader = checkCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            currentQuantity = (int)reader["Quantity"];
                        }
                    }

                    if (currentQuantity < quantity)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    // Добавляем запись о списании
                    var writeOffCmd = new SqlCommand(
                        "INSERT INTO WriteOffs (RecordId, Quantity, Reason) VALUES (@RecordId, @Quantity, @Reason)",
                        connection, transaction);
                    writeOffCmd.Parameters.AddWithValue("@RecordId", recordId);
                    writeOffCmd.Parameters.AddWithValue("@Quantity", quantity);
                    writeOffCmd.Parameters.AddWithValue("@Reason", reason);
                    writeOffCmd.ExecuteNonQuery();

                    // Уменьшаем количество
                    var updateCmd = new SqlCommand(
                        "UPDATE Records SET Quantity = Quantity - @Quantity WHERE RecordId = @RecordId",
                        connection, transaction);
                    updateCmd.Parameters.AddWithValue("@Quantity", quantity);
                    updateCmd.Parameters.AddWithValue("@RecordId", recordId);
                    updateCmd.ExecuteNonQuery();

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }

        // Получение всех жанров
        public List<(int Id, string Name)> GetAllGenres()
        {
            var genres = new List<(int, string)>();
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("SELECT GenreId, GenreName FROM Genres ORDER BY GenreName", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        genres.Add(((int)reader["GenreId"], reader["GenreName"].ToString() ?? ""));
                    }
                }
            }
            return genres;
        }

        // Получение всех издателей
        public List<(int Id, string Name)> GetAllPublishers()
        {
            var publishers = new List<(int, string)>();
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("SELECT PublisherId, PublisherName FROM Publishers ORDER BY PublisherName", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        publishers.Add(((int)reader["PublisherId"], reader["PublisherName"].ToString() ?? ""));
                    }
                }
            }
            return publishers;
        }

        // Получение всех покупателей
        public List<User> GetAllCustomers()
        {
            var customers = new List<User>();
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    "SELECT UserId, Username, FullName, TotalSpent, DiscountPercent FROM Users WHERE UserType = 'Customer' ORDER BY FullName",
                    connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        customers.Add(new User
                        {
                            UserId = (int)reader["UserId"],
                            Username = reader["Username"].ToString() ?? "",
                            FullName = reader["FullName"].ToString() ?? "",
                            TotalSpent = (decimal)reader["TotalSpent"],
                            DiscountPercent = (decimal)reader["DiscountPercent"]
                        });
                    }
                }
            }
            return customers;
        }

        // Добавление акции
        public bool AddPromotion(Promotion promotion)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    @"INSERT INTO Promotions (PromotionName, GenreId, DiscountPercent, StartDate, EndDate, IsActive)
                      VALUES (@PromotionName, @GenreId, @DiscountPercent, @StartDate, @EndDate, @IsActive)",
                    connection);

                command.Parameters.AddWithValue("@PromotionName", promotion.PromotionName);
                command.Parameters.AddWithValue("@GenreId", promotion.GenreId.HasValue ? (object)promotion.GenreId.Value : DBNull.Value);
                command.Parameters.AddWithValue("@DiscountPercent", promotion.DiscountPercent);
                command.Parameters.AddWithValue("@StartDate", promotion.StartDate);
                command.Parameters.AddWithValue("@EndDate", promotion.EndDate);
                command.Parameters.AddWithValue("@IsActive", promotion.IsActive);

                try
                {
                    command.ExecuteNonQuery();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        // Получение активных акций для жанра
        public List<Promotion> GetActivePromotionsForGenre(int? genreId)
        {
            var promotions = new List<Promotion>();
            using (var connection = GetConnection())
            {
                connection.Open();
                var query = @"SELECT p.PromotionId, p.PromotionName, p.GenreId, g.GenreName, 
                             p.DiscountPercent, p.StartDate, p.EndDate, p.IsActive
                             FROM Promotions p
                             LEFT JOIN Genres g ON p.GenreId = g.GenreId
                             WHERE p.IsActive = 1 AND GETDATE() BETWEEN p.StartDate AND p.EndDate";

                if (genreId.HasValue)
                {
                    query += " AND (p.GenreId = @GenreId OR p.GenreId IS NULL)";
                }

                var command = new SqlCommand(query, connection);
                if (genreId.HasValue)
                {
                    command.Parameters.AddWithValue("@GenreId", genreId.Value);
                }

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        promotions.Add(new Promotion
                        {
                            PromotionId = (int)reader["PromotionId"],
                            PromotionName = reader["PromotionName"].ToString() ?? "",
                            GenreId = reader["GenreId"] != DBNull.Value ? (int?)reader["GenreId"] : null,
                            GenreName = reader["GenreName"] != DBNull.Value ? reader["GenreName"].ToString() ?? "" : "Все жанры",
                            DiscountPercent = (decimal)reader["DiscountPercent"],
                            StartDate = (DateTime)reader["StartDate"],
                            EndDate = (DateTime)reader["EndDate"],
                            IsActive = (bool)reader["IsActive"]
                        });
                    }
                }
            }
            return promotions;
        }

        // Резервация пластинки
        public bool ReserveRecord(int recordId, int customerId, int quantity, DateTime? expiryDate)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var transaction = connection.BeginTransaction();

                try
                {
                    // Проверяем количество
                    var checkCmd = new SqlCommand(
                        "SELECT Quantity FROM Records WHERE RecordId = @RecordId",
                        connection, transaction);
                    checkCmd.Parameters.AddWithValue("@RecordId", recordId);

                    int currentQuantity = 0;
                    using (var reader = checkCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            currentQuantity = (int)reader["Quantity"];
                        }
                    }

                    if (currentQuantity < quantity)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    // Добавляем резервацию
                    var reserveCmd = new SqlCommand(
                        @"INSERT INTO Reservations (RecordId, CustomerId, Quantity, ExpiryDate)
                          VALUES (@RecordId, @CustomerId, @Quantity, @ExpiryDate)",
                        connection, transaction);
                    reserveCmd.Parameters.AddWithValue("@RecordId", recordId);
                    reserveCmd.Parameters.AddWithValue("@CustomerId", customerId);
                    reserveCmd.Parameters.AddWithValue("@Quantity", quantity);
                    reserveCmd.Parameters.AddWithValue("@ExpiryDate", expiryDate.HasValue ? (object)expiryDate.Value : DBNull.Value);
                    reserveCmd.ExecuteNonQuery();

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }

        // Получение новинок
        public List<Record> GetNewReleases(int days = 30)
        {
            var records = new List<Record>();
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    @"SELECT r.RecordId, r.RecordName, r.ArtistName, r.PublisherId, p.PublisherName, 
                      r.TrackCount, r.GenreId, g.GenreName, r.PublicationYear, r.CostPrice, 
                      r.SalePrice, r.Quantity, r.IsNewRelease, r.CreatedDate
                      FROM Records r
                      INNER JOIN Publishers p ON r.PublisherId = p.PublisherId
                      INNER JOIN Genres g ON r.GenreId = g.GenreId
                      WHERE r.CreatedDate >= DATEADD(day, -@Days, GETDATE())
                      ORDER BY r.CreatedDate DESC",
                    connection);
                command.Parameters.AddWithValue("@Days", days);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add(new Record
                        {
                            RecordId = (int)reader["RecordId"],
                            RecordName = reader["RecordName"].ToString() ?? "",
                            ArtistName = reader["ArtistName"].ToString() ?? "",
                            PublisherId = (int)reader["PublisherId"],
                            PublisherName = reader["PublisherName"].ToString() ?? "",
                            TrackCount = (int)reader["TrackCount"],
                            GenreId = (int)reader["GenreId"],
                            GenreName = reader["GenreName"].ToString() ?? "",
                            PublicationYear = (int)reader["PublicationYear"],
                            CostPrice = (decimal)reader["CostPrice"],
                            SalePrice = (decimal)reader["SalePrice"],
                            Quantity = (int)reader["Quantity"],
                            IsNewRelease = (bool)reader["IsNewRelease"],
                            CreatedDate = (DateTime)reader["CreatedDate"]
                        });
                    }
                }
            }
            return records;
        }

        // Получение самых продаваемых пластинок
        public List<(Record Record, int SalesCount)> GetBestSellingRecords(string period = "month")
        {
            var results = new List<(Record, int)>();
            using (var connection = GetConnection())
            {
                connection.Open();
                var dateFilter = period switch
                {
                    "day" => "DATEADD(day, -1, GETDATE())",
                    "week" => "DATEADD(week, -1, GETDATE())",
                    "month" => "DATEADD(month, -1, GETDATE())",
                    "year" => "DATEADD(year, -1, GETDATE())",
                    _ => "DATEADD(month, -1, GETDATE())"
                };

                var command = new SqlCommand(
                    $@"SELECT r.RecordId, r.RecordName, r.ArtistName, r.PublisherId, p.PublisherName, 
                       r.TrackCount, r.GenreId, g.GenreName, r.PublicationYear, r.CostPrice, 
                       r.SalePrice, r.Quantity, r.IsNewRelease, r.CreatedDate,
                       COUNT(s.SaleId) as SalesCount
                       FROM Records r
                       INNER JOIN Publishers p ON r.PublisherId = p.PublisherId
                       INNER JOIN Genres g ON r.GenreId = g.GenreId
                       LEFT JOIN Sales s ON r.RecordId = s.RecordId AND s.SaleDate >= {dateFilter}
                       GROUP BY r.RecordId, r.RecordName, r.ArtistName, r.PublisherId, p.PublisherName, 
                       r.TrackCount, r.GenreId, g.GenreName, r.PublicationYear, r.CostPrice, 
                       r.SalePrice, r.Quantity, r.IsNewRelease, r.CreatedDate
                       HAVING COUNT(s.SaleId) > 0
                       ORDER BY SalesCount DESC",
                    connection);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var record = new Record
                        {
                            RecordId = (int)reader["RecordId"],
                            RecordName = reader["RecordName"].ToString() ?? "",
                            ArtistName = reader["ArtistName"].ToString() ?? "",
                            PublisherId = (int)reader["PublisherId"],
                            PublisherName = reader["PublisherName"].ToString() ?? "",
                            TrackCount = (int)reader["TrackCount"],
                            GenreId = (int)reader["GenreId"],
                            GenreName = reader["GenreName"].ToString() ?? "",
                            PublicationYear = (int)reader["PublicationYear"],
                            CostPrice = (decimal)reader["CostPrice"],
                            SalePrice = (decimal)reader["SalePrice"],
                            Quantity = (int)reader["Quantity"],
                            IsNewRelease = (bool)reader["IsNewRelease"],
                            CreatedDate = (DateTime)reader["CreatedDate"]
                        };
                        results.Add((record, (int)reader["SalesCount"]));
                    }
                }
            }
            return results;
        }

        // Получение самых популярных авторов
        public List<(string ArtistName, int SalesCount)> GetMostPopularArtists(string period = "month")
        {
            var results = new List<(string, int)>();
            using (var connection = GetConnection())
            {
                connection.Open();
                var dateFilter = period switch
                {
                    "day" => "DATEADD(day, -1, GETDATE())",
                    "week" => "DATEADD(week, -1, GETDATE())",
                    "month" => "DATEADD(month, -1, GETDATE())",
                    "year" => "DATEADD(year, -1, GETDATE())",
                    _ => "DATEADD(month, -1, GETDATE())"
                };

                var command = new SqlCommand(
                    $@"SELECT r.ArtistName, COUNT(s.SaleId) as SalesCount
                       FROM Records r
                       INNER JOIN Sales s ON r.RecordId = s.RecordId
                       WHERE s.SaleDate >= {dateFilter}
                       GROUP BY r.ArtistName
                       ORDER BY SalesCount DESC",
                    connection);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add((reader["ArtistName"].ToString() ?? "", (int)reader["SalesCount"]));
                    }
                }
            }
            return results;
        }

        // Получение самых популярных жанров
        public List<(string GenreName, int SalesCount)> GetMostPopularGenres(string period = "month")
        {
            var results = new List<(string, int)>();
            using (var connection = GetConnection())
            {
                connection.Open();
                var dateFilter = period switch
                {
                    "day" => "DATEADD(day, -1, GETDATE())",
                    "week" => "DATEADD(week, -1, GETDATE())",
                    "month" => "DATEADD(month, -1, GETDATE())",
                    "year" => "DATEADD(year, -1, GETDATE())",
                    _ => "DATEADD(month, -1, GETDATE())"
                };

                var command = new SqlCommand(
                    $@"SELECT g.GenreName, COUNT(s.SaleId) as SalesCount
                       FROM Genres g
                       INNER JOIN Records r ON g.GenreId = r.GenreId
                       INNER JOIN Sales s ON r.RecordId = s.RecordId
                       WHERE s.SaleDate >= {dateFilter}
                       GROUP BY g.GenreName
                       ORDER BY SalesCount DESC",
                    connection);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add((reader["GenreName"].ToString() ?? "", (int)reader["SalesCount"]));
                    }
                }
            }
            return results;
        }
    }
}

