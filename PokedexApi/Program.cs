using Microsoft.EntityFrameworkCore;
using PokedexApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var cs = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(cs))
	throw new Exception("Connection string 'Default' bulunamadı! appsettings.json kontrol et.");

builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseSqlServer(cs));

builder.Services.AddCors(options =>
{
	options.AddPolicy("react", policy =>
	{
		policy.WithOrigins("http://localhost:5173")
			  .AllowAnyHeader()
			  .AllowAnyMethod();
	});
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("react");

app.UseAuthorization();

app.MapControllers();

app.Run();
