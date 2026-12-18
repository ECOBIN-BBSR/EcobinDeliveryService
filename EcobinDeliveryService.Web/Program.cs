
using EcobinDeliveryService.Repostiory.Abstractions;
using EcobinDeliveryService.Repostiory.Persistence;
using EcobinDeliveryService.Repostiory.Repositories;
using EcobinDeliveryService.Service.Abstractions;
using EcobinDeliveryService.Service.Services;
using EcobinDeliveryService.Web.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Serilog
builder.Services.AddSerilog((services, configuration) =>
{
    configuration
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext();
});

// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("Database"));
});

// Controllers
builder.Services.AddControllers();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Ecobin Delivery Service API",
        Version = "v1",
        Description = "API documentation for Ecobin Delivery Service"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT access token."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

// JWT Authentication
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:Key"]!
                )
            ),

            RoleClaimType = ClaimTypes.Role,
            NameClaimType = "sub",

            ClockSkew = TimeSpan.Zero
        };
    });

// Authorization
builder.Services.AddAuthorization();

// Global Exception Handler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Services
builder.Services.AddScoped<ICreateDeliveryService, CreateDeliveryService>();
builder.Services.AddScoped<IGetDeliveryByIdService, GetDeliveryByIdService>();
builder.Services.AddScoped<IGetMyDeliveriesService, GetMyDeliveriesService>();
builder.Services.AddScoped<IAcceptDeliveryService, AcceptDeliveryService>();
builder.Services.AddScoped<ICancelDeliveryService, CancelDeliveryService>();
builder.Services.AddScoped<IAcceptDeliveryBoyService, AcceptDeliveryBoyService>();
builder.Services.AddScoped<IGetAvailableDeliveriesService, GetAvailableDeliveriesService>();
builder.Services.AddScoped<IConfirmDeliveryPickupService, ConfirmDeliveryPickupService>();
builder.Services.AddScoped<IStartTransportationService, StartTransportationService>();
builder.Services.AddScoped<IFailDeliveryByDeliveryBoyService, FailDeliveryByDeliveryBoyService>();
builder.Services.AddScoped<IConfirmDeliveryReceiptService, ConfirmDeliveryReceiptService>();
builder.Services.AddScoped<IGetAllDeliveriesService, GetAllDeliveriesService>();
builder.Services.AddHttpClient<IUserServiceClient, UserServiceClient>(
    client =>
    {
        client.BaseAddress = new Uri(
            builder.Configuration["SellerService:BaseUrl"]!);
    });

// Repositories
builder.Services.AddScoped<IDeliveryRepository, DeliveryRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

// Automatically apply pending database migrations
await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await dbContext.Database.MigrateAsync();
}

// Global Exception Handling
app.UseExceptionHandler();

// Serilog HTTP Request Logging
app.UseSerilogRequestLogging();

// Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "Ecobin Delivery Service API v1"
        );
    });
}

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
