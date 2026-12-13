
using CSBank.Infrastructure.DI;
using CSBank.Api.Middleware;
using CSBank.Application;
using CSBank.Api.Authentication;
using CSBank.Application.Models.Auth;
using Microsoft.AspNetCore.RateLimiting;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("limiter", limiter =>
    {
        limiter.PermitLimit = 5;
        limiter.QueueLimit = 0;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.AutoReplenishment = true;
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddExceptionHandler<ExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("Jwt")
);
builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddSwaggerGen();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);


var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
