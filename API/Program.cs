using System.Net.Http.Headers;
using API.DependencyInjection;
using API.Helpers;
using API.Services.Contracts;
using API.Services.Implementation;
using API.Settings;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
IConfigurationRoot configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();
builder.Services.Configure<AfrigoSettings>(configuration.GetSection(nameof(AfrigoSettings)));
AfrigoSettings afrigoSettings = configuration.GetSection(nameof(AfrigoSettings)).Get<AfrigoSettings>()!;
builder.Services.AddScoped<IAfrigoProxyService, AfrigoProxyService>();

// builder.Services.AddHttpClient(afrigoSettings.ClientName, client =>
// {
//     client.BaseAddress = new Uri(afrigoSettings.BaseUrl);
//     client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
//     client.Timeout = TimeSpan.FromSeconds(afrigoSettings.Timeout);
// });

builder.Services.AddHttpClient(afrigoSettings.ClientName, client =>
{
    var isDevEnv = builder.Environment.IsDevelopment();
    System.Console.WriteLine($"Is Development Environment: {isDevEnv}");
    client.BaseAddress = new Uri(isDevEnv ? "https://localhost:5283" : afrigoSettings.BaseUrl);
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    client.Timeout = TimeSpan.FromSeconds(afrigoSettings.Timeout);
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
});

builder.Services.ConfigureSwaggerDoc();

WebApplication app = builder.Build();

app.ProtectSwaggerWithPassword();
app.UseSwagger();
app.UseSwaggerUI();

app.UseGlobalExceptionHandler(app.Environment.IsDevelopment());
app.UseHttpsRedirection();
app.UseRouting();
app.MapControllers();
app.Run();
