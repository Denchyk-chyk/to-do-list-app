using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UsersData;
using WebApp.Infrastructure;
using WebApp.Interfaces;
using WebApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});
builder.Services.AddHttpContextAccessor();

builder.Services.AddHttpClient(ApiConstants.ApiClientName, client =>
{
    var baseUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5080/";
    client.BaseAddress = new Uri(baseUrl);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

builder.Services.AddUserIdentityLayer(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=Users.db");

builder.Services.AddIdentity<UserIdentityEntity, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<UsersDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Auth/Login";
    options.LogoutPath = "/Auth/Logout";
});

builder.Services.AddAutoMapper(typeof(AutomapperProfile));
builder.Services.AddScoped<ITodoListApiService, TodoListApiService>();
builder.Services.AddScoped<ITasksApiService, TasksApiService>();
builder.Services.AddScoped<ITagsApiService, TagsApiService>();
builder.Services.AddScoped<ICommentsApiService, CommentsApiService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    _ = app.UseExceptionHandler("/Home/Error");
    _ = app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Lists}/{action=All}/{id?}");

app.Run();

public partial class Program
{
    protected Program()
    {
    }
}
