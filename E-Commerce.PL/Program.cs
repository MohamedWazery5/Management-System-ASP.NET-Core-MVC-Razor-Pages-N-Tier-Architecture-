

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("defaultConnection");

builder.Services.AddDbContext<E_CommerceDbContext>(options =>
options.UseSqlServer(connectionString));

//Dependancy Injection Configuration
//builder.Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
//builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddBusinessDAL();
builder.Services.AddBusinessBLL();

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
