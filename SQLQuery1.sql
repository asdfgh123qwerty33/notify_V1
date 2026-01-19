-- 1. 會員表 (主表)
CREATE TABLE Users (
    UserId NVARCHAR(50) PRIMARY KEY,
    UserName NVARCHAR(100) NOT NULL
);

-- 2. 訂單表 (設定 FK 關聯到 Users)
CREATE TABLE Orders (
    OrderId INT PRIMARY KEY IDENTITY(1,1),
    UserId NVARCHAR(50) NOT NULL,
    ProductName NVARCHAR(200),
    Status NVARCHAR(50),
    -- 定義外鍵約束，確保訂單必須屬於有效會員
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserId) 
        REFERENCES Users(UserId) ON DELETE CASCADE
);

-- 3. 通知表 (設定 FK 關聯到 Users)
CREATE TABLE Notifications (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId NVARCHAR(50) NOT NULL,
    Title NVARCHAR(100),
    Content NVARCHAR(MAX),
    IsRead BIT DEFAULT 0,
    -- 定義外鍵約束，當會員帳號刪除時，相關通知也會一併刪除 (CASCADE)
    CONSTRAINT FK_Notifications_Users FOREIGN KEY (UserId) 
        REFERENCES Users(UserId) ON DELETE CASCADE
);

-- 插入一位測試會員
INSERT INTO Users (UserId, UserName) VALUES ('user_01', '豪哥');

-- 插入一筆待出貨訂單
INSERT INTO Orders (UserId, ProductName, Status) 
VALUES ('user_01', 'iPhone 17 Pro Max', '未接單');
INSERT INTO Orders (UserId, ProductName, Status) 
VALUES ('user_01', '豬豬俠', '未接單');
INSERT INTO Orders (UserId, ProductName, Status) 
VALUES ('user_01', '吉依卡哇_小巴', '未接單');

UPDATE Orders SET Status = N'未接單'
where OrderId = 2; 

select * from Users 
select * from Orders
select * from Notifications