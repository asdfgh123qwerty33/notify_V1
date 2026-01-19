-- 1. 確保沒有人在連線，並強制開啟 Service Broker
USE master;
GO
ALTER DATABASE notify SET ENABLE_BROKER WITH ROLLBACK IMMEDIATE;
GO

-- 2. 切換回原本的資料庫檢查狀態
USE notify;
GO
SELECT is_broker_enabled FROM sys.databases WHERE name = 'notify';
GO