using BookStore.Models;
using BookStore.Repositories.IRepositories;
using BookStore.Repositories;
using BookStore.Utitlies.DBInitilizer;
using BookStore.Utitlies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Stripe;
using Mapster;
using BookStore.APIV9.DataAccess;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using BookStore.Services;

namespace BookStore.APIV9
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Controllers
            builder.Services.AddControllers();

            // OpenAPI (»œÌ· Swagger ›Ì .NET 8)
            builder.Services.AddOpenApi();

            // DbContext
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            builder.Services.AddDbContext<ApplicationDbContext>(option =>
            {
                option.UseSqlServer(connectionString);
            });

            // Identity
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(option =>
            {
                option.User.RequireUniqueEmail = true;
                option.Password.RequiredLength = 8;
                option.Password.RequireNonAlphanumeric = false;
                option.SignIn.RequireConfirmedEmail = true;
            })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Identity/Account/Login";
                options.AccessDeniedPath = "/Identity/Account/AccessDenied";
            });

            // Email
            builder.Services.AddTransient<IEmailSender, EmailSender>();

            // Repositories
            builder.Services.AddScoped<IDBInitializer, DBInitializer>();
            builder.Services.AddScoped<IRepository<Category>, Repository<Category>>();
            builder.Services.AddScoped<IRepository<Author>, Repository<Author>>();
            builder.Services.AddScoped<IRepository<Models.Book>, Repository<Models.Book>>();
            builder.Services.AddScoped<IRepository<BookSubImage>, Repository<BookSubImage>>();
            builder.Services.AddScoped<IBookRepository, BookRepository>();
            builder.Services.AddScoped<IRepository<ApplicationUserOTP>, Repository<ApplicationUserOTP>>();
            builder.Services.AddScoped<IRepository<Cart>, Repository<Cart>>();
            builder.Services.AddScoped<IRepository<Promotion>, Repository<Promotion>>();

            // Stripe
            builder.Services.Configure<StripeSettings>(builder.Configuration.GetSection("Stripe"));
            StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];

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

          ValidIssuer = "https://localhost:7112",
          ValidAudiences = new[]
        {
            "https://localhost:4200",
            "https://localhost:7112"
        },

          IssuerSigningKey = new SymmetricSecurityKey(
              Encoding.UTF8.GetBytes("d46c55579dfad27001a9bdba53d912bddaa8e16637668bf9c227200b2085ed66"))
      };
  });
            builder.Services.AddTransient<ITokenService, Services.TokenService>();


            builder.Services.AddAuthorization();

            var app = builder.Build();

            // Initialize database
            using (var scope = app.Services.CreateScope())
            {
                var service = scope.ServiceProvider.GetService<IDBInitializer>();
                service!.Initialize();
            }

            app.UseStaticFiles();

            // Enable OpenAPI + Scalar ›ﬁÿ ›Ì Development
            if (app.Environment.IsDevelopment())
            {
                // OpenAPI JSON endpoint
                app.MapOpenApi();

                // Scalar UI
                app.MapScalarApiReference(options =>
                {
                    options.Title = "Book Store API";
                    options.OpenApiRoutePattern = "/openapi/v1.json"; // „Â„ Ãœ«
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
