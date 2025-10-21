using Microsoft.Extensions.Options;
using OpenAI;
using VoiceToTextAgentApi.Services;
using VoiceToTextAgentApi.Services.IServces;
using VoiceToTextAgentApi.Settings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    // Remove jQuery form value provider to prevent issues with file uploads
    var jqueryProvider = options.ValueProviderFactories.OfType<Microsoft.AspNetCore.Mvc.ModelBinding.JQueryFormValueProviderFactory>().FirstOrDefault();
    if (jqueryProvider != null)
    {
        options.ValueProviderFactories.Remove(jqueryProvider);
    }
});

builder.Services.AddOpenApi();


builder.Services.Configure<OpenAISettings>(builder.Configuration.GetSection("OpenAISettings"));

builder.Services.AddSingleton<OpenAIClient>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<OpenAISettings>>().Value;
    return new OpenAIClient(settings.ApiKey);
});

builder.Services.AddScoped<IVoiceToTextService, VoiceToTextService>();
builder.Services.AddScoped<IChatService, ChatService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUi(options =>
    {
        options.DocumentPath = "/openapi/v1.json";
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
