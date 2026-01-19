CREATE TRIGGER TR_Orders_UpdateNotification
ON Orders
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON; -- 不要回傳受影響的列數

    -- 檢查 Status 欄位是否有被變動
    IF UPDATE(Status)
    BEGIN
        INSERT INTO Notifications (UserId, Title, Content, SentAt)
        SELECT 
            i.UserId, 
            N'訂單狀態更新通知',
            CASE i.Status
                WHEN N'審核中' THEN N'您的訂單 ' + i.ProductName + N' 正在審核中。'
                WHEN N'審核失敗' THEN N'您的訂單 ' + i.ProductName + N' 審核失敗，請修改後重新提交。'
                WHEN N'待接單' THEN N'您的訂單 ' + i.ProductName + N' 等待接取中。'
                WHEN N'已接單' THEN N'您的訂單 ' + i.ProductName + N' 已經被接取。'
                WHEN N'出貨中' THEN N'您的訂單 ' + i.ProductName + N' 正在準備出貨。'
                WHEN N'已寄出' THEN N'您的訂單 ' + i.ProductName + N' 已寄出，請注意查收。'
                WHEN N'已完成' THEN N'您的訂單 ' + i.ProductName + N' 已完成，感謝您的支持。'
                ELSE N'您的訂單 ' + i.ProductName + N' 狀態已更新為 ' + i.Status
            END,
            GETDATE()
        -- inserted (新資料)：存放資料更新後的樣子
        FROM inserted i
        -- deleted (舊資料)：存放資料更新前的樣子
        INNER JOIN deleted d ON i.OrderId = d.OrderId
        WHERE i.Status != d.Status; -- 只有在狀態真的有改變時才插入
    END
END