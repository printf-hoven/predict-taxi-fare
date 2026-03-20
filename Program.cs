// Install-Package Microsoft.ML
// Install-Package Microsoft.ML.Fastree
// Install-Package Microsoft.ML.Extensions

using Microsoft.Extensions.ML;

using MyProject.ML;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddPredictionEnginePool<ModelInput, ModelOutput>().FromFile("ML/model.mlnet");

var app = builder.Build();

app.MapRazorPages();

app.Run();
