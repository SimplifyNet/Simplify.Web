using System.Text.Json;
using Simplify.Web;
using Simplify.Web.Bootstrapper;
using Simplify.Web.Responses;

Json.DefaultOptions = new JsonSerializerOptions
{
	PropertyNamingPolicy = JsonNamingPolicy.CamelCase
};

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
	builder.Services.AddCors(options =>
	{
		options.AddDefaultPolicy(policy =>
		{
			policy
				.WithOrigins(
					"https://localhost:10900",
					"http://localhost:10900",
					"https://127.0.0.1:10900",
					"http://127.0.0.1:10900")
				.AllowAnyHeader()
				.AllowAnyMethod();
		});
	});
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
	app.UseCors();
else
	app.UseHttpsRedirection();

app.UseDefaultFiles();
app.MapStaticAssets();

app.UseSimplifyWeb(true);

BootstrapperFactory.ContainerProvider.Verify();

await app.RunAsync();