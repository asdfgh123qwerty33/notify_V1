CREATE TABLE Users ( uid NVARCHAR(10) PRIMARY KEY, name NVARCHAR(100) NOT NULL, email NVARCHAR(100) UNIQUE NOT NULL, password_hash NVARCHAR(255) NOT NULL, phone NVARCHAR(20), balance DECIMAL(15, 2) DEFAULT 0.00)

-- 3. 通知表 (設定 FK 關聯到 Users)
CREATE TABLE Notifications (
    Id INT PRIMARY KEY IDENTITY(1,1),
    uid NVARCHAR(10) NOT NULL,
    Title NVARCHAR(100),
    Content NVARCHAR(MAX),
    IsRead BIT DEFAULT 0,
    -- 定義外鍵約束，當會員帳號刪除時，相關通知也會一併刪除 (CASCADE)
    CONSTRAINT FK_Notifications_Users FOREIGN KEY (uid) 
        REFERENCES Users(uid) ON DELETE CASCADE
);

update commission set status = '待接單' where commission_id=1;