using System.Text;
using DMS.API.AppCode.Extensions;
using DMS.API.Hubs;
using DMS.API.Middleware;
using DMS.BUSINESS;
using DMS.BUSINESS.Services.HUB;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Minio;
using NLog;
using NLog.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// NLog (nếu có section NLog trong config)
if (builder.Configuration.GetSection("NLog").Exists())
{
    LogManager.Setup()
        .LoadConfiguration(new NLogLoggingConfiguration(builder.Configuration.GetSection("NLog")));
}

// 1. Controllers
builder.Services.AddControllers();

// 2. Business Services, AutoMapper & AppDbContext
builder.Services.AddHttpContextAccessor();
builder.Services.AddDIServices(builder.Configuration);
builder.Services.AddHttpClient();

// 3. Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("V1", new OpenApiInfo
    {
        Version = "V1",
        Title = "SMO-HHK WebAPI",
        Description = "SMO Enterprise System API"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Name = "Authorization",
        Description = "Bearer Authentication with JWT Token",
        Type = SecuritySchemeType.Http
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Id = "Bearer",
                    Type = ReferenceType.SecurityScheme
                }
            },
            new List<string>()
        }
    });

    options.MapType<TimeSpan>(() => new OpenApiSchema
    {
        Type = "string",
        Example = new OpenApiString("00:00:00")
    });
});

// 4. Form upload limits
builder.Services.Configure<FormOptions>(o =>
{
    o.ValueLengthLimit = int.MaxValue;
    o.MultipartBodyLengthLimit = int.MaxValue;
    o.MemoryBufferThreshold = int.MaxValue;
});

// 5. MinIO Client
builder.Services.AddSingleton<IMinioClient>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var endpoint = configuration["Minio:Endpoint"] ?? "localhost";
    var port = int.TryParse(configuration["Minio:Port"], out var p) ? p : 9000;
    var accessKey = configuration["Minio:AccessKey"] ?? string.Empty;
    var secretKey = configuration["Minio:SecretKey"] ?? string.Empty;
    var useSsl = bool.TryParse(configuration["Minio:UseSSL"], out var ssl) && ssl;

    return new MinioClient()
        .WithEndpoint(endpoint, port)
        .WithCredentials(accessKey, secretKey)
        .WithSSL(useSsl)
        .Build();
});

// 6. JWT Authentication (đọc từ Jwt:* hoặc JwtSettings:*)
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? builder.Configuration["JwtSettings:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? builder.Configuration["JwtSettings:Audience"];
var jwtKey = builder.Configuration["Jwt:Key"] ?? builder.Configuration["JwtSettings:SecretKey"] ?? string.Empty;

builder.Services.AddAuthentication(opt =>
{
    opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.Zero
    };
});

// 7. SignalR
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true;
});

// 8. CORS
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();
builder.Services.AddCors(options => options.AddPolicy("AllowFrontend", policy =>
{
    if (allowedOrigins is { Length: > 0 })
    {
        policy.WithOrigins(allowedOrigins);
    }
    else
    {
        policy.SetIsOriginAllowed(_ => true);
    }

    policy.AllowAnyHeader()
          .AllowAnyMethod()
          .AllowCredentials()
          .WithExposedHeaders("Accept-Ranges", "Content-Range", "Content-Length", "Content-Disposition");
}));

// 9. Memory Cache
builder.Services.AddMemoryCache();

var app = builder.Build();

// Middleware pipeline (thứ tự quan trọng)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/V1/swagger.json", "SMO-HHK WebAPI V1");
    });
}

app.UseRouting();
app.UseCors("AllowFrontend");
app.EnableRequestBodyRewind();

app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<ActionLoggingMiddleware>();

app.MapControllers();
app.MapHub<NotificationHub>("/hubs/notification");
app.MapHub<RefreshServiceHub>("/hubs/refresh");
app.MapHub<MeetingVoteHub>("/hubs/meeting-vote");

TransferObjectExtension.SetHttpContextAccessor(app.Services.GetRequiredService<IHttpContextAccessor>());

app.Run();
