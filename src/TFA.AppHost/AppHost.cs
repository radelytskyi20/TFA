var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithPgAdmin();

var db = postgres.AddDatabase("tfadb");
var identityDb = postgres.AddDatabase("tfaidentitydb");

var encryptionKey = builder.AddParameter("openiddict-encryption-key", secret: true);

var identity = builder.AddProject<Projects.TFA_Identity>("tfa-identity")
    .WithReference(identityDb)
    .WithEnvironment("OpenIddict__EncryptionKey", encryptionKey)
    .WaitFor(identityDb);

builder.AddProject<Projects.TFA_API>("tfa-api")
    .WithReference(db)
    .WithReference(identity)
    .WithEnvironment("OpenIddict__EncryptionKey", encryptionKey)
    .WaitFor(db);

builder.Build().Run();