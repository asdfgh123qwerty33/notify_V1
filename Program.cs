using Microsoft.EntityFrameworkCore;
using notify_V1.Hubs;
using notify_V1.Models;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<NotifyContext>(x => x.UseSqlServer(connectionString));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 註冊 SignalR 服務
builder.Services.AddSignalR();
// 2. 註冊您的背景監聽服務 (名稱請對照您建立的類別名)
builder.Services.AddHostedService<NotificationWorker>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.UseDefaultFiles();
// 啟用 wwwroot 服務
app.UseStaticFiles();
// 設定連線路徑
app.MapControllers();
app.MapHub<NotificationHub>("/NotificationHub");
app.Run();
