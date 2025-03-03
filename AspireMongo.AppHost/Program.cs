using AspireMongo.AppHost;

var builder = DistributedApplication.CreateBuilder(args);

var username = builder.AddParameter("mongo-user", "admin");
var password = builder.AddParameter("mongo-password", "admin");

var mongo = builder
    .AddMongoDB("mongo", 27017, username, password)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithReplicaSet("Dockerfiles");

var mongodb = mongo
    .AddDatabase("mongoDatabase");

var mongoReplicaSet = builder
    .AddMongoReplicaSet("mongoDb", mongodb.Resource);

  builder
     .AddProject<Projects.AspireMongo_ApiService>("apiservice")
     .WithReference(mongoReplicaSet)
     .WaitFor(mongoReplicaSet);

builder.Build().Run();
