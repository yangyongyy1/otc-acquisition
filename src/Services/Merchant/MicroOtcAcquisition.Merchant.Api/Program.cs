using MicroOtcAcquisition.Contracts;
using MicroOtcAcquisition.Security;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddOpenApi();
builder.Services.AddMicroOtcJwtAuthentication(builder.Configuration);
builder.Services.AddMicroOtcAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapDefaultEndpoints();

var serviceName = builder.Configuration["ServiceName"] ?? builder.Environment.ApplicationName;

app.MapGet("/", () => Results.Redirect("/service-info"));
app.MapGet("/service-info", () => ServiceInfo.Create(serviceName, "Merchant lifecycle and configuration service"));
app.MapGet("/admin/merchants/me", (ICurrentUser currentUser) => Results.Ok(new
{
    currentUser.UserId,
    currentUser.UserName,
    currentUser.UserType,
    currentUser.MerchantId,
    currentUser.Roles,
    currentUser.Permissions
})).RequireAuthorization("platform.merchants.manage");

app.Run();
