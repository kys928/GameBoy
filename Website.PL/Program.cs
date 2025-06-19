using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Website.BLL.GameNFTService;
using Website.BLL.Managers;
using Website.BLL.Models;
using Website.BLL.Services.Genre;
using Website.BLL.Services.Homepage;
using Website.BLL.Services.UserPage;
using Website.BLL.SmartContractService;
using Website.DAL.AIGameRepo;
using Website.DAL.DataRepo;
using Website.DAL.GameRepo;
using Website.DAL.MyDbContexts;
using Website.DAL.PurchaseRepo;
using Website.DAL.UserHomePageRepo;



var builder = WebApplication.CreateBuilder(args);

string modelPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "models", "resnet.onnx");
string embeddingPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "embeddings", "intermediate_embeddings.npy");
string pathsFile = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "embeddings", "embedding_paths.txt");
builder.Services.AddSingleton(new InferenceGameBoy(modelPath, embeddingPath, pathsFile));

builder.Services.AddDbContext<MyDbContext>(options =>
	options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
		ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))).EnableSensitiveDataLogging().LogTo(Console.WriteLine, LogLevel.Information));

builder.Services.AddScoped<IDataRepository, DataRepository>();
builder.Services.AddScoped<IUserLoginManager, UserLoginManager>();
builder.Services.AddScoped<IHomePageService, HomePageService>();
builder.Services.AddScoped<IUserHomePageService, UserHomePageService>();
builder.Services.AddScoped<IUserHomePageRepository, UserHomePageRepository>();
builder.Services.AddScoped<IByGenreService, ByGenreService>();
builder.Services.AddScoped<IAIGameManager, AIGameManager>();
builder.Services.AddScoped<IAIGameRepository, AIGameRepository>();
builder.Services.AddScoped<IPurchaseRepository, PurchaseRepository>();
builder.Services.AddScoped<IGameManager, GameManager>();
builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddScoped<IGameNFTService, GameNFTService>();
builder.Services.AddBlockchainServices(builder.Configuration);
builder.Services.Configure<BlockchainSettings>(builder.Configuration.GetSection("Blockchain"));
builder.Services.AddScoped<IPurchaseService, PurchaseService>();






builder.Services.AddAuthentication(options =>
{
	options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;

})
.AddCookie(options =>
{
	options.LoginPath = "/HomePage/HomePage";
	options.AccessDeniedPath = "/HomePage/HomePage";
	options.Events.OnRedirectToLogin = context =>
	{
		context.HttpContext.Response.Redirect("/HomePage/HomePage?unauthorized=true");
		return Task.CompletedTask;
	};
})
.AddGoogle(googleOptions =>
 {
	 googleOptions.ClientId = "53472917498-c55k063gh9olqe3fj3drtfvgauft4vhj.apps.googleusercontent.com";
	 googleOptions.ClientSecret = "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";
	 googleOptions.CallbackPath = "/signin-google";

	 googleOptions.Events.OnRedirectToAuthorizationEndpoint = context =>
	 {
		 var redirectUri = context.RedirectUri;

		 // Append &prompt=select_account
		 if (redirectUri.Contains("?"))
			 redirectUri += "&prompt=select_account";
		 else
			 redirectUri += "?prompt=select_account";

		 context.Response.Redirect(redirectUri);
		 return Task.CompletedTask;
	 };
 });


builder.Services.AddSession(options =>
{
	options.IdleTimeout = TimeSpan.FromMinutes(20);
	options.Cookie.HttpOnly = true;
	options.Cookie.IsEssential = true;
	options.Cookie.SameSite = SameSiteMode.Lax; // or Strict
	options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});


builder.Services.AddControllers();


// Add services to the container.
builder.Services.AddRazorPages(options =>
{
	options.Conventions.AuthorizeFolder("/UserPage/UserHomePage");
	options.Conventions.AuthorizePage("/GamePage/Games");
	options.Conventions.AuthorizePage("/GenrePage/ByGenre");
	options.Conventions.AllowAnonymousToPage("/HomePage/HomePage");
	options.Conventions.AuthorizePage("/AISearchPage/Search");
});


builder.Services.AddRazorPages()
	.AddJsonOptions(options =>
	{
		options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
		options.JsonSerializerOptions.PropertyNamingPolicy = null;
	});

builder.Services.AddAntiforgery(options =>
{
	options.HeaderName = "RequestVerificationToken";
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Error");
	// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
	app.UseHsts();

	app.UseHttpsRedirection();
	app.UseStaticFiles();

}
app.Use(async (context, next) =>
{
	if (context.Request.Path == "/")
	{
		context.Response.Redirect("/HomePage/HomePage");
		return;
	}
	await next();
});
app.UseStaticFiles();
app.UseCookiePolicy();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapRazorPages();



app.Run();
