var builder = DistributedApplication.CreateBuilder(args);

var includeInfrastructure = bool.TryParse(
    builder.Configuration["Aspire:IncludeInfrastructure"],
    out var parsedIncludeInfrastructure) && parsedIncludeInfrastructure;

var gateway = builder.AddProject<Projects.MicroOtcAcquisition_Gateway_Api>("gateway")
    .WithEnvironment("ServiceName", "Gateway");

var auth = builder.AddProject<Projects.MicroOtcAcquisition_Auth_Api>("auth")
    .WithEnvironment("ServiceName", "Auth");

gateway.WithReference(auth);

var merchant = builder.AddProject<Projects.MicroOtcAcquisition_Merchant_Api>("merchant")
    .WithEnvironment("ServiceName", "Merchant");

gateway.WithReference(merchant);

var customer = builder.AddProject<Projects.MicroOtcAcquisition_Customer_Api>("customer")
    .WithEnvironment("ServiceName", "Customer");

var channel = builder.AddProject<Projects.MicroOtcAcquisition_Channel_Api>("channel")
    .WithEnvironment("ServiceName", "Channel");

var onboarding = builder.AddProject<Projects.MicroOtcAcquisition_Onboarding_Api>("onboarding")
    .WithEnvironment("ServiceName", "Onboarding");

var account = builder.AddProject<Projects.MicroOtcAcquisition_Account_Api>("account")
    .WithEnvironment("ServiceName", "Account");

var ledger = builder.AddProject<Projects.MicroOtcAcquisition_Ledger_Api>("ledger")
    .WithEnvironment("ServiceName", "Ledger");

var payment = builder.AddProject<Projects.MicroOtcAcquisition_Payment_Api>("payment")
    .WithEnvironment("ServiceName", "Payment");

var pricing = builder.AddProject<Projects.MicroOtcAcquisition_Pricing_Api>("pricing")
    .WithEnvironment("ServiceName", "Pricing");

var routing = builder.AddProject<Projects.MicroOtcAcquisition_Routing_Api>("routing")
    .WithEnvironment("ServiceName", "Routing");

var settlement = builder.AddProject<Projects.MicroOtcAcquisition_Settlement_Api>("settlement")
    .WithEnvironment("ServiceName", "Settlement");

var callback = builder.AddProject<Projects.MicroOtcAcquisition_Callback_Api>("callback")
    .WithEnvironment("ServiceName", "Callback");

var notification = builder.AddProject<Projects.MicroOtcAcquisition_Notification_Api>("notification")
    .WithEnvironment("ServiceName", "Notification");

if (includeInfrastructure)
{
    var postgres = builder.AddPostgres("postgres")
        .WithDataVolume()
        .AddDatabase("otc");

    var redis = builder.AddRedis("redis")
        .WithDataVolume();

    var rabbitmq = builder.AddRabbitMQ("rabbitmq")
        .WithDataVolume();

    gateway.WithReference(redis).WaitFor(redis);

    auth.WithReference(postgres).WithReference(redis).WaitFor(postgres).WaitFor(redis);
    merchant.WithReference(postgres).WaitFor(postgres);
    customer.WithReference(postgres).WaitFor(postgres);
    channel.WithReference(postgres).WaitFor(postgres);
    account.WithReference(postgres).WaitFor(postgres);
    pricing.WithReference(postgres).WaitFor(postgres);
    routing.WithReference(postgres).WithReference(redis).WaitFor(postgres).WaitFor(redis);

    onboarding.WithReference(postgres).WithReference(rabbitmq).WaitFor(postgres).WaitFor(rabbitmq);
    ledger.WithReference(postgres).WithReference(rabbitmq).WaitFor(postgres).WaitFor(rabbitmq);
    payment.WithReference(postgres).WithReference(redis).WithReference(rabbitmq).WaitFor(postgres).WaitFor(redis).WaitFor(rabbitmq);
    settlement.WithReference(postgres).WithReference(rabbitmq).WaitFor(postgres).WaitFor(rabbitmq);
    callback.WithReference(postgres).WithReference(rabbitmq).WaitFor(postgres).WaitFor(rabbitmq);
    notification.WithReference(postgres).WithReference(rabbitmq).WaitFor(postgres).WaitFor(rabbitmq);
}

builder.AddNpmApp("admin-portal", "../frontend/admin-portal")
    .WithReference(gateway)
    .WithHttpEndpoint(env: "PORT")
    .WithExternalHttpEndpoints();

builder.AddNpmApp("merchant-portal", "../frontend/merchant-portal")
    .WithReference(gateway)
    .WithHttpEndpoint(env: "PORT")
    .WithExternalHttpEndpoints();

builder.Build().Run();
