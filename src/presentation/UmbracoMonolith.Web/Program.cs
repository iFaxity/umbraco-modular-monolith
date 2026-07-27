var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddJsonFile(
        path: "appsettings.Local.json",
        optional: true,
        reloadOnChange: true
    );
}

builder.AddServiceDefaults();

// Forward Umbraco's Serilog logs to the Aspire dashboard via OTLP.
// Must run before CreateUmbracoBuilder().Build() so the ILoggerSettings
// is picked up by Umbraco's reloadable logger via ReadFrom.Services.
builder.AddSerilogOpenTelemetrySink();
builder.CreateUmbracoBuilder().AddBackOffice().AddWebsite().AddDeliveryApi().AddComposers().Build();

var app = builder.Build();

await app.BootUmbracoAsync();

app.MapDefaultEndpoints();

app.UseUmbraco()
    .WithMiddleware(u =>
    {
        u.UseBackOffice();
        u.UseWebsite();
    })
    .WithEndpoints(u =>
    {
        u.UseBackOfficeEndpoints();
        u.UseWebsiteEndpoints();
    });

await app.RunAsync();
