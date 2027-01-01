using DependencyInjection;

Console.WriteLine("Hello, World!");


//var controller = new NotificationController();
//controller.Notify();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<INotificationService, EmailService>();
//builder.Services.AddScoped<INotificationService, SMSService>();


var app = builder.Build();

app.Run();


