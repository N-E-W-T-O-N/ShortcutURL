using Microsoft.Extensions.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache");

var username = builder.AddParameter("username",value:"pguser", secret: true);
var password = builder.AddParameter("password",value:"pass$word" ,secret: true);

var pg = builder.AddPostgres("pgsql", userName: username, password: password); //.WithImageTag("latest")

if (builder.Environment.IsDevelopment())
{
    pg.WithPgAdmin(c => c.WithImageTag("latest")).WithPgWeb(c => c.WithImageTag("latest"));
}

var db=pg.WithDataVolume(name:"pgdb",isReadOnly: false)
    .AddDatabase("pgdb",databaseName:"current")

    ;



var server = builder.AddProject<Projects.ShortcutURL_Server>("server")
    .WithReference(cache)
    .WaitFor(cache)
    .WithReference(db)
    .WaitFor(db)
    .WithHttpHealthCheck("/health")
    .WithExternalHttpEndpoints();

var webfrontend = builder.AddViteApp("webfrontend", "../frontend")
    .WithReference(server)
    .WaitFor(server);

server.PublishWithContainerFiles(webfrontend, "wwwroot");

await builder.Build().RunAsync();
