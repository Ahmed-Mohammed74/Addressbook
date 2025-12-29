using AddressBook.BLL.Services;
using AddressBook.DAL.Data;
using AddressBook.DAL.Repositories;
using AddressBook.Models.Entities;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger configuration with JWT
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Address Book API",
        Version = "v1",
        Description = "Address Book Management System API"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below. Example: 'Bearer 12345abcdef'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header
            },
            new List<string>()
        }
    });
});

// Database context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings["Key"] ?? throw new InvalidOperationException("JWT Key is not configured");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy
            .WithOrigins("http://addressbookfrontend.runasp.net")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials());
});

// Repository Pattern - Generic Repository
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

// Repository Pattern - Specific Repositories
builder.Services.AddScoped<IContactRepository, ContactRepository>();

// Business Logic Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IContactService, ContactService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IJobTitleService, JobTitleService>();
var app = builder.Build();

// Seed initial admin user and 6 Contacts
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!context.Users.Any(u => u.Email == "admin@test.com"))
    {
        var admin = new User
        {
            Username = "admin",
            FullName = "System Admin",
            Email = "admin@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123")
        };
        context.Users.Add(admin);
        context.SaveChanges();
    }
    if (!context.Contacts.Any())
    {
        var contacts = new List<Contact>
        {
            new Contact
            {
                FullName = "Ahmed Hassan",
                JobTitleId = 1,
                DepartmentId = 1,
                MobileNumber = "01012345678",
                DateOfBirth = new DateTime(1995, 5, 12),
                Address = "Nasr City, Cairo",
                Email = "ahmed.hassan@test.com",
                PhotoPath = "",
                CreatedDate = DateTime.UtcNow
            },
            new Contact
            {
                FullName = "Mohamed Ali",
                JobTitleId = 2,
                DepartmentId = 1,
                MobileNumber = "01123456789",
                DateOfBirth = new DateTime(1993, 3, 20),
                Address = "Maadi, Cairo",
                Email = "mohamed.ali@test.com",
                PhotoPath = "",
                CreatedDate = DateTime.UtcNow
            },
            new Contact
            {
                FullName = "Sara Mahmoud",
                JobTitleId = 3,
                DepartmentId = 2,
                MobileNumber = "01234567890",
                DateOfBirth = new DateTime(1997, 8, 10),
                Address = "Heliopolis, Cairo",
                Email = "sara.mahmoud@test.com",
                PhotoPath = "",
                CreatedDate = DateTime.UtcNow
            },
            new Contact
            {
                FullName = "Omar Youssef",
                JobTitleId = 2,
                DepartmentId = 1,
                MobileNumber = "01512345678",
                DateOfBirth = new DateTime(1992, 11, 5),
                Address = "Dokki, Giza",
                Email = "omar.youssef@test.com",
                PhotoPath = "",
                CreatedDate = DateTime.UtcNow
            },
            new Contact
            {
                FullName = "Mona Adel",
                JobTitleId = 1,
                DepartmentId = 2,
                MobileNumber = "01098765432",
                DateOfBirth = new DateTime(1996, 1, 18),
                Address = "New Cairo",
                Email = "mona.adel@test.com",
                PhotoPath = "",
                CreatedDate = DateTime.UtcNow
            },
            new Contact
            {
                FullName = "Khaled Samir",
                JobTitleId = 1,
                DepartmentId = 1,
                MobileNumber = "01187654321",
                DateOfBirth = new DateTime(1994, 6, 25),
                Address = "Shobra, Cairo",
                Email = "khaled.samir@test.com",
                PhotoPath = "",
                CreatedDate = DateTime.UtcNow
            },
            new Contact
            {
                FullName = "Nour ElDin",
                JobTitleId = 4,
                DepartmentId = 1,
                MobileNumber = "01299887766",
                DateOfBirth = new DateTime(1998, 9, 14),
                Address = "October City",
                Email = "nour.eldin@test.com",
                PhotoPath = "",
                CreatedDate = DateTime.UtcNow
            },
            new Contact
            {
                FullName = "Hany Fathy",
                JobTitleId = 1,
                DepartmentId = 4,
                MobileNumber = "01055667788",
                DateOfBirth = new DateTime(1989, 2, 2),
                Address = "Zamalek, Cairo",
                Email = "hany.fathy@test.com",
                PhotoPath = "",
                CreatedDate = DateTime.UtcNow
            },
            new Contact
            {
                FullName = "Dina Mostafa",
                JobTitleId = 2,
                DepartmentId = 4,
                MobileNumber = "01166778899",
                DateOfBirth = new DateTime(1999, 12, 30),
                Address = "Ain Shams, Cairo",
                Email = "dina.mostafa@test.com",
                PhotoPath = "",
                CreatedDate = DateTime.UtcNow
            },
            new Contact
            {
                FullName = "Mahmoud Reda",
                JobTitleId = 3,
                DepartmentId = 3,
                MobileNumber = "01599887766",
                DateOfBirth = new DateTime(1990, 7, 7),
                Address = "New Administrative Capital",
                Email = "mahmoud.reda@test.com",
                PhotoPath = "",
                CreatedDate = DateTime.UtcNow
            }

        };

        context.Contacts.AddRange(contacts);
        context.SaveChanges();
    }
}


// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Address Book API V1");
        c.RoutePrefix = "swagger"; // Set Swagger UI at the app's root
    });
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Serve static files (for uploaded photos)
app.UseStaticFiles();

// Enable CORS
app.UseCors("AllowAngular");

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();