
using Microsoft.EntityFrameworkCore;
using ServiceConnect.BL;
using ServiceConnect.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// DbContext
builder.Services.AddDbContext<ServiceConnectContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IServices , ClsServices>();
builder.Services.AddScoped<IProviders, ClsProviders>();
builder.Services.AddScoped<IServiceProviders, ClsServiceProviders>();
builder.Services.AddScoped<ICustomers, ClsCustomers>();
builder.Services.AddScoped<IRequest, ClsRequest>();

var app = builder.Build();



// ======= Middleware =======
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();




// ======= Routing =======


// ✅ Area Route أولًا
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

// ✅ Default Route بعد Area
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}",
        defaults: new { area = "Admin" }

);


app.Run();

