using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.EntityFrameworkCore;
using Website.BLL;
using Website.DAL;
using Website.DAL.Models;


var builder = WebApplication.CreateBuilder(args);

string modelPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "models", "resnet.onnx");
string csvPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "game_labels.csv");
builder.Services.AddSingleton(new InferenceGameBoy(modelPath, csvPath));

builder.Services.AddDbContext<MyDbContext>(options =>
	options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
		ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))).EnableSensitiveDataLogging().LogTo(Console.WriteLine, LogLevel.Information));

builder.Services.AddScoped<IDataRepository, DataRepository>();
builder.Services.AddScoped<UserLoginManager>();
builder.Services.AddScoped<Registration>();


builder.Services.AddAuthentication(options =>
{
	options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
	options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie()
.AddGoogle(googleOptions =>
 {
	 googleOptions.ClientId = "53472917498-c55k063gh9olqe3fj3drtfvgauft4vhj.apps.googleusercontent.com";
	 googleOptions.ClientSecret = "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";
	 googleOptions.CallbackPath = "/signin-google";
 });
builder.Services.AddControllers();

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Error");
	// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
	app.UseHsts();

	//app.UseHttpsRedirection();
	app.UseStaticFiles();

}
app.Use(async (context, next) =>
{
	if (context.Request.Path == "/")
	{
		context.Response.Redirect("/HomePage");
		return;
	}
	await next();
});


app.UseRouting();
app.UseAuthentication();
app.UseStaticFiles();


app.UseAuthorization();
app.MapControllers();
app.MapRazorPages();



app.Run();
