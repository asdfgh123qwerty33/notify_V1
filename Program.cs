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

// ���U SignalR �A��
builder.Services.AddSignalR();
// 2. ���U�z���I����ť�A�� (�W�ٽй�ӱz�إߪ����O�W)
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
// �ҥ� wwwroot �A��
app.UseStaticFiles();
// �]�w�s�u���|
app.MapControllers();
app.MapHub<NotificationHub>("/NotificationHub");
app.Run();
