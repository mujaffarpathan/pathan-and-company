using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using QuestPDF.Infrastructure;
using UksFinanceReact.Server;
using UksFinanceReact.Server.Data;
using UksFinanceReact.Server;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

//builder.WebHost.ConfigureKestrel(options =>{options.ConfigureHttpsDefaults(httpsOptions =>{httpsOptions.ServerCertificate = new X509Certificate2("C:\\localhost.pfx", "YourPassword");});});

//var mailSettings = builder.Configuration.GetSection("Mail");
//var defaultSender = mailSettings["DefaultSender"] ?? "";
// Set the default mail sender
//builder.Services.Configure<MailSettings>(options =>{options.DefaultSender = defaultSender;});

builder.Services.AddExceptionHandler<ExceptionHandler>();

builder.Services.AddTransient<IEmailSender, EmailSender>();
builder.Services.Configure<EmailSender>(builder.Configuration);

//builder.Services.AddDefaultIdentity<financeContext>(options => options.UseSqlServer(cs));

//var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json", optional: true).Build();
//string cs = configuration.GetConnectionString("financeOnline") ?? "";

string cs = builder.Configuration.GetConnectionString("financeOffline") ?? "";
builder.Services.AddDbContext<FinanceContext>(options => options.UseSqlServer(cs));

builder.Services.AddAuthorization();

builder.Services.AddIdentityApiEndpoints<IdentityUser>(options =>
{
	options.Password.RequireDigit = false;
	options.Password.RequireLowercase = false;
	options.Password.RequireUppercase = false;
	options.Password.RequireNonAlphanumeric = false;
	options.Password.RequiredLength = 1;
	//options.SignIn.RequireConfirmedPhoneNumber = false;
})
	.AddRoles<IdentityRole>()
	.AddEntityFrameworkStores<FinanceContext>()
	.AddDefaultTokenProviders();

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(option =>
{
	option.SwaggerDoc("v1", new OpenApiInfo
	{
		Title = "SangliSoftware UKS",
		Version = "v1",
		Description = "SangliSoftware finance API",
		License = new OpenApiLicense() { Name = "SangliSoftware License", Url = new Uri("https://sanglisoftware.com"), },
		TermsOfService = new Uri("https://sanglisoftware.com"),
		Contact = new OpenApiContact
		{
			Name = "Amol Patil",
			Email = "sanglisoftware@gmail.com",
			Url = new Uri("https://sanglisoftware.com"),
		},
	});
	option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
	{
		In = ParameterLocation.Header,
		Description = "Please enter a valid token",
		Name = "Authorization",
		Type = SecuritySchemeType.Http,
		BearerFormat = "JWT",
		Scheme = "Bearer"
	});
	option.AddSecurityRequirement(new OpenApiSecurityRequirement
	{
		{
			new OpenApiSecurityScheme { Reference = new OpenApiReference { Type=ReferenceType.SecurityScheme, Id="Bearer" } },
			Array.Empty<string>()
		}
	});
});

var app = builder.Build();

app.UseExceptionHandler(_ => { });
app.UseDefaultFiles();
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}
app.MapIdentityApi<IdentityUser>();
//.MapGroup("api2").WithDisplayName(o => o.DisplayName = "Abc");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();