using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var sqlPassword = builder.AddParameter("sql-password", value: "P@ssw0rd!", secret: true);

var sql = builder
    .AddSqlServer("sql")
    .WithPassword(sqlPassword)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDataVolume();

var umbracoDb = sql.AddDatabase("umbracoDbDSN", "umbraco");

builder
    .AddProject<UmbracoMonolith_Web>("web")
    .WithReference(umbracoDb)
    .WithHttpsEndpoint(port: 5000, name: "https")
    .WithExternalHttpEndpoints()
    .WithEnvironment("ConnectionStrings__umbracoDbDSN_ProviderName", "Microsoft.Data.SqlClient")
    .WithEnvironment("Umbraco__CMS__WebRouting__UmbracoApplicationUrl", "https://localhost:5000")
    .WaitFor(umbracoDb);

builder.Build().Run();
