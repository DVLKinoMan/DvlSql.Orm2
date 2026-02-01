using DvlSql.Orm;
using DvlSql.Orm.SqlServer.Api;
using DvlSql.Orm.SqlServer.Api.TestApi;

var builder = WebApplication.CreateBuilder(args);

// string ConnectionString = false
//     ? "Server=localhost;User ID=sa;Password=xxxxxxxxxxx;Database=TestDatabase;TrustServerCertificate=True;MultipleActiveResultSets=true"
//     : "Server=xxxxxxxxxxxxxxx\\LOCALHOST;Database=TestDatabase;TrustServerCertificate=True;MultipleActiveResultSets=true;Integrated Security=True;";

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();