var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithPgAdmin();

var db = postgres.AddDatabase("tfadb");

builder.AddProject<Projects.TFA_API>("tfa-api")
    .WithReference(db)
    .WaitFor(db);

var identity = builder.AddProject<Projects.TFA_Identity>("tfa-identity")
    .WithReference(postgres);

builder.AddProject<Projects.TFA_API>("tfa-api")
    .WithReference(postgres)
    .WithReference(identity);

builder.Build().Run();