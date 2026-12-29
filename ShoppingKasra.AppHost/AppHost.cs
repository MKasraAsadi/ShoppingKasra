var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.ShoppingKasra>("shoppingkasra");

builder.Build().Run();
