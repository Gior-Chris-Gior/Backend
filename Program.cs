
using Backend.Configuration;
using Backend.Interfaces;
using Backend.Middleware;


var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(5032, listenOptions =>
    {
        listenOptions.UseHttps("cert/localhost.pfx", "123456");
    });
});

// Add services to the container.
builder.Services.AddSingleton<IApplicationConfiguration, ApplicationConfiguration>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost3000",
        builder => builder.WithOrigins("http://localhost:3000", "http://localhost:3001", "http://localhost:3002")
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials());
});

var app = builder.Build();

app.UseCors("AllowLocalhost3000");

app.UseDontCrashMiddleware();
//app.UseTokenVerificationMiddleware();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
