WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
    builder.Configuration.AddJsonFile(
        "appsettings.Local.json",
        optional: true,
        reloadOnChange: true
    );

builder.AddServiceDefaults();

builder.CreateUmbracoBuilder().AddBackOffice().AddWebsite().AddComposers().AddDeliveryApi().Build();

WebApplication app = builder.Build();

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
