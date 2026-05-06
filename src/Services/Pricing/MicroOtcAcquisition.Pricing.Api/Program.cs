using MicroOtcAcquisition.Contracts;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapDefaultEndpoints();

var serviceName = builder.Configuration["ServiceName"] ?? builder.Environment.ApplicationName;

app.MapGet("/", () => Results.Redirect("/service-info"));
app.MapGet("/service-info", () => ServiceInfo.Create(serviceName, "Merchant pricing and fee calculation service"));

app.Run();
