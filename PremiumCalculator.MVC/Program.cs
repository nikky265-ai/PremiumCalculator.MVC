using Microsoft.Extensions.Configuration;
using PremiumCalculator.MVC.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register services
builder.Services.AddSingleton<IOccupationService, OccupationService>();
builder.Services.AddSingleton<IPremiumCalculator, PremiumCalculatorService>();

//----------CORS configuration----------
const string CorsPolicyName = "PremiumCorsPolicy";

// Recommended: list the exact origins that will call your API (change these to your real front-end URLs)
var allowedOrigins = new[]
{
    "https://localhost:44323/",  
 
};

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: CorsPolicyName, policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // only enable if you need cookies / auth headers

        // If you need to allow all origins (not recommended in production), use:
        // policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        //
        // If AllowCredentials is used, you cannot use AllowAnyOrigin() due to CORS spec.
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
