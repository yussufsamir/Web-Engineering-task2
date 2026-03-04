using Microsoft.EntityFrameworkCore;
using task2.Data;
using task2.Interfaces;
using task2.Services;
var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IWorkoutService, WorkoutService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapDefaultControllerRoute();

app.Run();