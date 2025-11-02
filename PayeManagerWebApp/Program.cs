using Microsoft.EntityFrameworkCore;
using PayeManagerWebApp.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerConn"))
    );
// builder.Services.AddSqlServer<AppDbContext>(builder.Configuration.GetConnectionString("SqlServerConn"));
var app = builder.Build();

app.UseRouting();
app.UseStaticFiles();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
