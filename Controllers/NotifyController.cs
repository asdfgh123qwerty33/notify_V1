//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using notify_V1.Models;
//using notify_V1.Hubs;
//using Microsoft.AspNetCore.SignalR;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.IdentityModel.Tokens;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//// 安裝指令：Install-Package SqlTableDependency
//// Install-Package Microsoft.Data.SqlClient(看版本決定是否需要，上方安裝後仍有報錯，再執行此行)
//// 讓你的 API 即時偵測到資料庫新紀錄，並透過 SignalR 推送到前端
//// 使用 SqlTableDependency 套件來監聽資料庫變更


//namespace notify_V1.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class NotifyController : ControllerBase
//    {
//        private NotifyContext _context;

//        // 注入 Hub
//        private IHubContext<NotificationHub> _hubContext; 

//        public NotifyController(NotifyContext context, IHubContext<NotificationHub> hubContext)
//        {
//            _context = context;
//            _hubContext = hubContext;
//        }


//        [HttpPost("update-status/{orderId}")]
//        public async Task<IActionResult> UpdateOrderStatus(int orderId, string targetStatus)
//        {
//            // 呼叫邏輯程式，傳入目標狀態
//            var result = await ProcessStatusChangeAsync(orderId, targetStatus);

//            if (result == "訂單不存在") return NotFound(result);
//            return Ok(new { message = result });
//        }

//        //更新訂單狀態並「產生」一筆通知紀錄存入資料庫
//        private async Task<string> ProcessStatusChangeAsync(int orderId, string targetStatus)
//        {
//            var order = await _context.Orders.FindAsync(orderId);
//            if (order == null) return "訂單不存在";

//            string title = "訂單狀態更新通知";
//            string content = "";

//            // 根據目標狀態決定通知內容
//            switch (targetStatus)
//            {
//                case "審核中":
//                    content = $"您的訂單 {order.ProductName} 正在審核中。";
//                    break;
//                case "審核失敗":
//                    content = $"您的訂單 {order.ProductName} 審核失敗，請修改後重新提交。";
//                    break;
//                case "待接單":
//                    content = $"您的訂單 {order.ProductName} 等待接取中。";
//                    break;
//                case "已接單":
//                    content = $"您的訂單 {order.ProductName} 已經被接取。";
//                    break;
//                case "出貨中":
//                    content = $"您的訂單 {order.ProductName} 正在準備出貨。";
//                    break;
//                case "已寄出":
//                    content = $"您的訂單 {order.ProductName} 已寄出，請注意查收。";
//                    break;
//                case "已完成":
//                    content = $"您的訂單 {order.ProductName} 已完成，感謝您的支持。";
//                    break;
//                default:
//                    content = $"您的訂單 {order.ProductName} 狀態錯誤，請重新下單或聯繫客服人員。";
//                    break;
//            }            

//            // 1. 更新訂單狀態
//            order.Status = targetStatus;
//            _context.Notifications.Add(new Notification
//            {
//                UserId = order.UserId,
//                Title = title,
//                Content = content,
//            });
//            await _context.SaveChangesAsync();

//            await _hubContext.Clients.All.SendAsync("ReceiveNotification", new
//            {
//                title = title,
//                content = content,
//                time = DateTime.Now.ToString("HH:mm")
//            });

//            return $"訂單狀態已更新為{targetStatus}並存入通知";
//        }
//    }
//}
