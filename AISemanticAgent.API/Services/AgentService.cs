using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace AISemanticAgent.API.Services;

public class AgentService(Kernel kernel, IConfiguration configuration)
{
    public async Task<string> Execute(string message)
    {
        //Integração com a OpenAI
        var chat = kernel.GetRequiredService<IChatCompletionService>();
        var history = new ChatHistory();

        //Passaando o prompt para a API da OpenAI
        //SYSTEM MESSAGE -> treinamento da IA (Engenharia de prompt)
        history.AddSystemMessage(configuration.GetSection("Prompt:AgentService").Value!);

        //Passando o input do usuário
        //USER MESSAGE -> input do usuário
        history.AddUserMessage(message);

        //Executando e permitindo que o Agente de IA execute as funções mapeadas com [KernelFunction]
        var result = await chat.GetChatMessageContentAsync(history,
            new OpenAIPromptExecutionSettings
            {
                ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
            }, kernel);

        //Retornar a resposta
        return result.Content ?? string.Empty;
    }
}