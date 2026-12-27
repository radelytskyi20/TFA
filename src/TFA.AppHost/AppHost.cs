var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithPgAdmin();

var db = postgres.AddDatabase("tfadb");
var identityDb = postgres.AddDatabase("tfaidentitydb");

var encryptionKey = builder.AddParameter("openiddict-encryption-key", secret: true);
var seedUserPassword = builder.AddParameter("identity-seed-password", secret: true);

const string identityIssuer = "https://localhost:7139/";
const string apiUrl = "https://localhost:7137";
const string clientOrigin = "http://localhost:5173";

var identity = builder.AddProject<Projects.TFA_Identity>("tfa-identity")
    .WithReference(identityDb)
    .WithEnvironment("OpenIddict__EncryptionKey", encryptionKey)
    .WithEnvironment("OpenIddict__Issuer", identityIssuer)
    .WithEnvironment("Client__Origin", clientOrigin)
    .WithEnvironment("SeedUser__Email", "alice@tfa.local")
    .WithEnvironment("SeedUser__Password", seedUserPassword)
    .WaitFor(identityDb);

var api = builder.AddProject<Projects.TFA_API>("tfa-api")
    .WithReference(db)
    .WithReference(identity)
    .WithEnvironment("OpenIddict__EncryptionKey", encryptionKey)
    .WithEnvironment("OpenIddict__Issuer", identityIssuer)
    .WithEnvironment("Client__Origin", clientOrigin)
    .WaitFor(db)
    .WaitFor(identity);

builder.AddViteApp("tfa-client", "../../frontend")
    .WithHttpEndpoint(port: 5173)
    .WithReference(identity)
    .WithReference(api)
    .WithEnvironment("VITE_IDENTITY_URL", identityIssuer.TrimEnd('/'))
    .WithEnvironment("VITE_API_URL", apiUrl)
    .WaitFor(identity)
    .WaitFor(api);

builder.Build().Run();