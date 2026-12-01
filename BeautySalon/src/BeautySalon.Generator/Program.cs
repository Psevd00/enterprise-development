using BeautySalon.Generator;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.Services.Configure<GeneratorOptions>(builder.Configuration.GetSection("Generator"));

await builder.Build().RunAsync();
