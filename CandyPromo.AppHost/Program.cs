var builder = DistributedApplication.CreateBuilder(args);

// БД
var postgresData = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .AddDatabase("postgres-data");

// Миграция БД
var migrationService = builder.AddProject<Projects.CandyPromo_Data_MigrationService>("data-migration-service")
    .WaitFor(postgresData)
    .WithReference(postgresData);

// Сервер API
var api = builder
    .AddProject<Projects.CandyPromo_Server>("candypromo-server")
    .WithReference(postgresData)
    .WaitFor(migrationService);

#if !BACKEND

// Клиент react
builder.AddJavaScriptApp("react", "../candypromo.client")
    .WithReference(api)
    .WaitFor(api)
    .WithEnvironment("BROWSER", "none") // Disable opening browser on npm start
    .WithHttpsEndpoint(port: 7200, targetPort: 7237, env: "PORT")
    .WithExternalHttpEndpoints()
    .PublishAsDockerFile();
#endif

builder.Build().Run();