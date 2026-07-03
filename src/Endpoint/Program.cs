using PinPredict.Oms.Application;
using PinPredict.Oms.Endpoint;
using PinPredict.Oms.Infrastructure;
using PinPredict.Oms.Infrastructure.Persistence;
using ServiceStack;

const string DefaultLocalConnectionString =
    "Server=localhost;Port=3307;Database=Oms;User ID=root;Password=pinpredict;SslMode=Disabled;";

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var connectionStringKey = $"{DatabaseOptions.SectionName}:{nameof(DatabaseOptions.ConnectionString)}";
if (string.IsNullOrWhiteSpace(builder.Configuration[connectionStringKey]))
{
    builder.Configuration[connectionStringKey] = DefaultLocalConnectionString;
}

builder.Services.AddHttpContextAccessor();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseServiceStack(new AppHost());

app.Run();
