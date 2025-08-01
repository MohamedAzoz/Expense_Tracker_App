using Expense_Tracker_App.Data;
using Expense_Tracker_App.Interface;
using Expense_Tracker_App.Models;
using Expense_Tracker_App.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Expense_Tracker_App
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //***************************************************************************************


            builder.Services.AddSession(op =>
            {
                op.IdleTimeout = TimeSpan.FromMinutes(20);
            });


            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("Connection"));
            });


            builder.Services.AddIdentity<AppUser, IdentityRole>(op =>
            {
                op.Password.RequiredLength = 8;
                op.Password.RequireNonAlphanumeric = false;
                op.Password.RequireDigit = false;
            }).AddEntityFrameworkStores<AppDbContext>();


            builder.Services.AddScoped<ICategory, CategoryRepository>();
            builder.Services.AddScoped<ITransaction, TransactionRepository>();
            builder.Services.AddScoped<IUser, UserRepository>();





            //***************************************************************************************

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=SignIn}");

            app.Run();
        }
    }
}
