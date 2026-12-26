using AI.Core.Utilidades;
using Anthropic;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;

namespace AI.Core.Servicios.ConfigModelosAI
{
    public class ChatClientFactory(IConfiguration configuration, IServiceProvider sp) : IChatClientFactory
    {
        public IChatClient Crear(string modelo)
        {
            var llaveOpenAI = configuration.GetValue<string>("OPENIA_LLAVE");
            var llaveAnthropic = configuration.GetValue<string>("ANTHROPIC_LLAVE");

            var proveedor = ModelosAI.ObtenerProveedor(modelo);

            var client = proveedor switch
            {
                "openai" => new OpenAI.Chat.ChatClient(modelo, llaveOpenAI).AsIChatClient(),
                "claude" => new AnthropicClient()
                {
                    ApiKey = llaveAnthropic
                }.AsIChatClient().AsBuilder().ConfigureOptions(c => c.ModelId = modelo).Build(),
                _ => throw new ArgumentException($"Proveedor Desconocido: {proveedor}")
            };
            return client.AsBuilder()
            .UseFunctionInvocation(null, c => { c.IncludeDetailedErrors = true; })
            .Build(sp);
        }
    }
}
