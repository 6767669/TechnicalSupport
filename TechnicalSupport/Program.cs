using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using Serilog.Events;
using System.Text;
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
builder.Services.AddSwaggerGen(options =>
{
    // Описываем Bearer-схему, чтобы Swagger UI знал, как передавать JWT.
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Введите JWT-токен без префикса Bearer. Swagger добавит его автоматически."
    });

    // Делаем Bearer-токен обязательным для защищённых операций Swagger.
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
builder.Services.AddDbContext<TechnicalSupportDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TechnicalSupportDb")));

// Регистрируем бизнес-сервисы и отправку email через встроенный DI-контейнер.
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddPasswordHasher();

// Читаем настройки JWT из User Secrets и конфигурации приложения.
var jwtSettings = new JwtSettings();
builder.Configuration.GetSection("Jwt").Bind(jwtSettings);

if (string.IsNullOrWhiteSpace(jwtSettings.Key) || jwtSettings.Key.Length < 32)
{
    throw new InvalidOperationException("JWT key должен содержать не менее 32 символов.");
}

// Регистрируем сервис, который выпускает подписанные JWT-токены после входа.
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

// Настраиваем проверку подписи, издателя, аудитории и срока действия токена.
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

// По умолчанию каждый endpoint требует действующий Bearer-токен.
// Публичные endpoint-ы явно помечаются AllowAnonymous в AuthController.
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        // Сохраняем токен при перезагрузке страницы Swagger UI.
        options.ConfigObject.PersistAuthorization = true;
    });
}

app.UseHttpsRedirection();
app.UseSerilogRequestLogging();

// Сначала извлекаем и проверяем JWT, затем проверяем права доступа endpoint-а.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
