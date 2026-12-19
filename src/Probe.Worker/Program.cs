using Probe.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.Configure<ProbeOptions>(builder.Configuration.GetSection(ProbeOptions.SectionName));

builder.Services.AddHttpClient("probe");
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
