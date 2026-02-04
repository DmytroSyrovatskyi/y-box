using Microsoft.EntityFrameworkCore;
using y_box.Application;
using y_box.Application.Interfaces;
using y_box.Application.Users.Commands.LoginRegistrUser;
using y_box.Infrastructure.Persistence;
using y_box.Infrastructure.Repositories;
using y_box.Infrastructure.Security;
using Microsoft.Extensions.FileProviders;
using y_box.Application.Common.Behaviors;

var builder = WebApplication.CreateBuilder(args);

// --- НАЛАШТУВАННЯ ШЛЯХІВ ---
// Вказуємо, що WebRootPath — це папка Infrastructure, щоб IWebHostEnvironment знав, куди писати файли
builder.Environment.WebRootPath = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "y_box.Infrastructure"));

// --- CORS ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

// --- MediatR ---
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(LoginUserCommand).Assembly);
    cfg.AddOpenBehavior(typeof(AdminAuthorizationBehavior<,>));
});

// --- DbContext ---
var dbPath = Path.Combine("..", "y_box.Infrastructure", "database.db");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// --- Dependency Injection ---
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProcessorRepository, ProcessorRepository>();
builder.Services.AddScoped<IPersonalComputerRepository, PersonalComputerRepository>();
builder.Services.AddScoped<IVideoCardRepository, VideoCardRepository>();
builder.Services.AddScoped<IRAMRepository, RAMRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IJwtValidator, JwtValidator>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IDiskRepository, DiskRepository>();
builder.Services.AddScoped<ICaseRepository, CaseRepository>();
builder.Services.AddScoped<IChargerRepository, ChargerRepository>();
builder.Services.AddScoped<IMotherboardRepository, MotherboardRepository>();
builder.Services.AddScoped<ICoolingRepository, CoolingRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplicationServices();

var app = builder.Build();

// --- Middleware ---
app.UseCors("AllowAll");
app.UseAuthorization();

// --- ПУБЛІКАЦІЯ ФОТО ---
// Дозволяємо доступ до фото через URL: http://localhost:5023/images/img1.jpg
var imagesPath = Path.Combine(app.Environment.WebRootPath, "images");
if (!Directory.Exists(imagesPath)) Directory.CreateDirectory(imagesPath);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(imagesPath),
    RequestPath = "/images"
});

app.MapControllers();
app.Run();