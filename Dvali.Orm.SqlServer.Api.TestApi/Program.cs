using Dvali.Orm;
using Dvali.Orm.SqlServer.Api;
using Dvali.Orm.SqlServer.Api.TestApi.Persistence;

var builder = WebApplication.CreateBuilder(args);

// string ConnectionString = false
//     ? "Server=localhost;User ID=sa;Password=xxxxxxxxxxx;Database=TestDatabase;TrustServerCertificate=True;MultipleActiveResultSets=true"
//     : "Server=xxxxxxxxxxxxxxx\\LOCALHOST;Database=TestDatabase;TrustServerCertificate=True;MultipleActiveResultSets=true;Integrated Security=True;";

// Add services to the container.
// Learn more abou

// 1. Add CORS service
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5162")  // Your frontend origin
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddDvlApiExtensions<DbContext>(builder.Configuration)
//typeof(PersonCommandDto).Assembly);
    .AddEndpointsApiExplorer()
    .AddSwaggerGen()
    .AddLogging(b =>
    {
        b.AddConsole();
        b.AddDebug();
        b.SetMinimumLevel(LogLevel.Debug);
    });

var app = builder.Build();

app.UseCors("AllowFrontend");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();