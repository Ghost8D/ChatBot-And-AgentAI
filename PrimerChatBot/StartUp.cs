using Anthropic;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace PrimerChatBot
{
    internal static class StartUp
    {
        public static void ConfigureServices(HostApplicationBuilder builder, string proveedor, string? modelo)
        {
            var llaveOpenAI = Environment.GetEnvironmentVariable("OPENIA_LLAVE");
            var llaveAnt = Environment.GetEnvironmentVariable("ANTHROPIC_LLAVE");

            builder.Services.AddSingleton<IChatClient>(sp =>
            {
                var client = proveedor switch
                {
                    "openai" => new OpenAI.Chat.ChatClient(modelo ?? "gpt-6-luna", llaveOpenAI).AsIChatClient(),
                    "claude" => new AnthropicClient()
                    {
                        ApiKey = llaveAnt
                    }.AsIChatClient().AsBuilder().ConfigureOptions(c => c.ModelId = modelo ?? "claude-haiku-4.5").Build(),
                    _ => throw new ArgumentException($"Proveedor Desconocido: {proveedor}" )
                };
                return client;
            });
        }
    }
}
