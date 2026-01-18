var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<RedisAdmin.Web.Services.RedisService>();
builder.Services.AddScoped<RedisAdmin.Web.Services.CategoryRepository>();
builder.Services.AddScoped<RedisAdmin.Web.Services.UserRepository>();
builder.Services.AddScoped<RedisAdmin.Web.Services.ProductRepository>();
builder.Services.AddScoped<RedisAdmin.Web.Services.OrderRepository>();
builder.Services.AddScoped<RedisAdmin.Web.Data.DataSeeder>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
