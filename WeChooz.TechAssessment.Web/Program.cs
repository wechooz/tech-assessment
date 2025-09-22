using WeChooz.TechAssessment.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddWeChoozServices(builder.Configuration, builder.Environment);

var app = builder.Build();

await app.ConfigureWeChoozPipelineAsync();

app.Run();

public partial class Program { }