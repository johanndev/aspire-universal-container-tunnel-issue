#:sdk Aspire.AppHost.Sdk@13.2.4
#:package Scalar.Aspire@0.9.26
#:project ./webapi/webapi.csproj

using Scalar.Aspire;

var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.webapi>("api");

var scalar = builder.AddScalarApiReference()
	.WithApiReference(api);

builder.Build().Run();
