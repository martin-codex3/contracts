using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// getting the connection string here
var connectionString = builder.Configuration.GetConnectionString("ContractConnection")
 ?? throw new InvalidOperationException("Connection string not found or there is a problem");


builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(connectionString: connectionString);
});

app.Run();
