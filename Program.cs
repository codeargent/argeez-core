using Argeez.Infrastructure;
using Argeez.Infrastructure.Configuration;
using Argeez.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;

var builder = WebApplication.CreateBuilder(args);
builder.Host.ConfigureAppSettingFiles();

// Add services to the container.
builder.Services.AddControllers();

// ------------------------------------------------------------
// Authentication
// ------------------------------------------------------------
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration, "Identity", "Bearer", true);

// ------------------------------------------------------------
// Swagger
// ------------------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ------------------------------------------------------------
// Application infrastructure
// ------------------------------------------------------------
builder
    .SetupInfrastructure()
    .AddFeatures();

// ------------------------------------------------------------
// Custom model validation response
// ------------------------------------------------------------
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var problem = new ValidationProblemDetails(context.ModelState)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Request validation failed",
            Detail = "One or more fields have invalid values.",
            Instance = context.HttpContext.Request.Path
        };

        // Remove the generic "request" entry if present
        problem.Errors = problem.Errors
            .Where(kv => !string.Equals(kv.Key, "request", StringComparison.OrdinalIgnoreCase))
            .ToDictionary(kv => kv.Key, kv => kv.Value);

        return new BadRequestObjectResult(problem);
    };
});

var app = builder.Build();

try
{
    // --------------------------------------------------------
    // Middleware pipeline
    // --------------------------------------------------------
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.DisplayRequestDuration();
        });
    }

    //app.EnsureMigrationOfContext<CoreDomainDbContext>();

    app.UseHttpsRedirection();

    app.UseCors(opt =>
    {
        opt.AllowAnyOrigin()
           .AllowAnyMethod()
           .AllowAnyHeader();
    });

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine($"Fatal error during application startup: {ex.Message}");
}
