using System.IdentityModel.Tokens.Jwt;
using System.Text;
using backend.Dependencies;
using backend.EndPoints.ApplicationsUsers;
using backend.Interfaces;
using backend.Models;
using backend.Models.ApplicationRoles;
using backend.Services;
using backend.Validations.Accounts;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder
    .Services.AddIdentityCore<ApplicationUser>()
    .AddRoles<ApplicationRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// for the cors
var AllowedOrigins = "_allowedOrigins";

builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
builder.Services.AddProblemDetails();

// for the open documentantions
builder.Services.AddOpenApi();

// getting the connection string here
var connectionString = builder.Configuration.GetConnectionString("ContractConnection")
    ?? throw new InvalidOperationException("Connection string not found or there is a problem");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString: connectionString)
);

// the token service here
builder.Services.AddScoped<TokenService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: AllowedOrigins, policy =>
    {
        policy.WithOrigins("http://localhost:5173/");
    });
});

// for configuring the errors

// we will register the jwtsettings
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()
    ?? throw new InvalidOperationException("Failed to read the jwtsettings");

builder.Services.AddOptions<JwtSettings>().Bind(builder.Configuration.GetSection("JwtSettings"));

// we will register all the fluent validations here
builder.Services.AddValidatorsFromAssemblyContaining<CreateAccountValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<SignInValidations>();

// for the user profile DI
builder.Services.AddScoped<IUserProfile, UserProfileDependency>();

// configuring jwt authentication
builder
    .Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = true,
            ValidateIssuer = true,
            ValidateLifetime = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            ClockSkew = TimeSpan.Zero,
            NameClaimType = JwtRegisteredClaimNames.Name,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key!)),
            RoleClaimType = "role",
        };
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Contract Management");
    });
}

app.UseCors(AllowedOrigins);

app.UseAuthentication();
app.UseAuthorization();

ApplicationUserEndPoints.ApplicationUserRoutes(app);

app.Run();
