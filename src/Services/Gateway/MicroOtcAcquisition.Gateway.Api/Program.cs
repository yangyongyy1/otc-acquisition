using MicroOtcAcquisition.Contracts;
using MicroOtcAcquisition.Security;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddOpenApi();
builder.Services.AddMicroOtcJwtAuthentication(builder.Configuration);
builder.Services.AddMicroOtcAuthorization();
builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddServiceDiscoveryDestinationResolver();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AdminPortal", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            policy.AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
            return;
        }

        var origins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [];

        policy.WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AdminPortal");
app.UseAuthentication();
app.UseAuthorization();
app.MapDefaultEndpoints();

var serviceName = builder.Configuration["ServiceName"] ?? builder.Environment.ApplicationName;

app.MapGet("/", () => Results.Redirect("/service-info"));
app.MapGet("/service-info", () => ServiceInfo.Create(serviceName, "External API gateway"));
app.MapReverseProxy();

app.Run();
