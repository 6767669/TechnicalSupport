using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;
using TechnicalSupport.Data;
using TechnicalSupport.Service;

var builder = WebApplication.CreateBuilder(args);

// Настраиваем консольное и ежедневное файловое логирование.
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    // SQL-команды EF Core не записываем, но ошибки и предупреждения сохраняем.
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", LogEventLevel.Warning)
    .WriteTo.Console()
    .WriteTo.File(
        "logs/technical-support-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        shared: true,
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {SourceContext} {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<TechnicalSupportDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TechnicalSupportDb")));

// Регистрируем бизнес-сервисы и отправку email через встроенный DI-контейнер.
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddPasswordHasher();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseSerilogRequestLogging();

app.UseAuthorization();

app.MapControllers();

app.Run();
