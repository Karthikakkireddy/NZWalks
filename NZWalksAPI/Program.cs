
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using NZWalksAPI.Data;
using NZWalksAPI.Mappings;
using NZWalksAPI.Repositories;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi.Models;
using Serilog;
using NZWalksAPI.Middleware;
namespace NZWalksAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            var logger = new LoggerConfiguration()
                .WriteTo.Console()
                .WriteTo.File("Logs/Nzwalks_Log.txt", rollingInterval: RollingInterval.Minute)
                .MinimumLevel.Error()
                .CreateLogger();

            builder.Logging.ClearProviders();
            builder.Logging.AddSerilog(logger);

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddHttpContextAccessor();  
            builder.Services.AddSwaggerGen
                (
                    options =>
                    {
                        options.SwaggerDoc("v1", new OpenApiInfo { Title = "NZ Walks API", Version = "v1" });
                        options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
                        {
                            Name = "Authorization",
                            In = ParameterLocation.Header,
                            Type = SecuritySchemeType.ApiKey,
                            Scheme = JwtBearerDefaults.AuthenticationScheme,

                        });
                        options.AddSecurityRequirement(new OpenApiSecurityRequirement
                        {
                            { 
                                new OpenApiSecurityScheme
                                {
                                    Reference = new OpenApiReference
                                    {
                                        Type = ReferenceType.SecurityScheme,
                                        Id = JwtBearerDefaults.AuthenticationScheme
                                    },
                                    Scheme = "Outh2",
                                    Name = JwtBearerDefaults.AuthenticationScheme,
                                    In = ParameterLocation.Header
                                },
                                new List<string>()
                            }   
                        });
                    }
                );

            builder.Services.AddDbContext<NZWalksDbContext>(
                options => options.UseSqlite("Data Source=C:\\Users\\akvenkatakar\\OneDrive - ALLEGIS GROUP\\Desktop\\DOTNET\\NZWorks\\NZWalks\\NZWalksAPI\\app.db"));
            //builder.Services.AddDbContext<NZWalksDbContext>(
            //    options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddDbContext<NZWalksAuthDbContext>(
                options => options.UseSqlite(builder.Configuration.GetConnectionString("AuthenticationConnection")));
            Console.WriteLine("Using DB: " + Path.GetFullPath("app.db"));
            builder.Services.AddScoped<IRegionRepository, SQLRegionRepositoryImpl>();
            builder.Services.AddScoped<IWalkRepository, WalkRepositoryImpl>();
            builder.Services.AddScoped<ITokenRepository, TokenRepository>(); 
            builder.Services.AddScoped<IImageRepository, LocalImageRepository>();
            builder.Services.AddAutoMapper(typeof(AutoMapperProfiles));
            builder.Services.AddIdentityCore<IdentityUser>()
                .AddRoles<IdentityRole>()
                .AddTokenProvider<DataProtectorTokenProvider<IdentityUser>>("NZWalks")
                .AddEntityFrameworkStores<NZWalksAuthDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequiredLength = 6;
                options.Password.RequiredUniqueChars = 1;
            });

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.
                    UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
                });
            var app = builder.Build();

            // Configure the HTTP request pipeline -> Middleware.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<ExceptionHandler>();

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();
            //app.UseStaticFiles(new StaticFileOptions { 
            //    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "Images")),
            //    RequestPath = "/Images" 
            //});

            app.MapControllers();

            app.Run();
        }
    }
}
