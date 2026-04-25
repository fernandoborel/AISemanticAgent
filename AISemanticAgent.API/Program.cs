using AISemanticAgent.API.Repositories;
using AISemanticAgent.API.Services;
using Microsoft.SemanticKernel;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

//Capturar a string de conexão do banco de dados
var connectionString = builder.Configuration.GetConnectionString("BDClientes");

//Injeção de dependência do repositório
builder.Services.AddScoped(s => new ClienteRepository(connectionString!));

//Configurações do Kernel Semantico
builder.Services.AddScoped(s => {

    var model = builder.Configuration["OpenAI:Model"];
    var apiKey = builder.Configuration["OpenAI:ApiKey"];

    var kernelBuilder = Kernel.CreateBuilder();

    kernelBuilder.AddOpenAIChatCompletion(
            modelId: model!, //modelo do LLM (ChatGPT)
            apiKey: apiKey! //chave de integração
        );

    var kernel = kernelBuilder.Build();

    var plugin = s.GetRequiredService<ClienteRepository>();

    kernel.ImportPluginFromObject(plugin, "clientes");

    return kernel;
});

//Injeção de dependência do Agente de IA
builder.Services.AddScoped<AgentService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.MapControllers();
app.Run();