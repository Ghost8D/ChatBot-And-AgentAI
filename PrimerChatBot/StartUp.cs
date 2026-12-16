using Anthropic;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PrimerChatBot.Services.Clima;
using PrimerChatBot.Services.Emails;

namespace PrimerChatBot
{
    internal static class StartUp
    {
        public static void ConfigureServices(HostApplicationBuilder builder, string proveedor, string? modelo)
        {
            var llaveOpenAI = Environment.GetEnvironmentVariable("OPENIA_LLAVE");
            var llaveAnt = Environment.GetEnvironmentVariable("ANTHROPIC_LLAVE");

            builder.Services.AddTransient<IServicioClima, ServicioClimaOpenWeather>();
            builder.Services.AddTransient<ServicioEvaluaCondiciones>();
            builder.Services.AddTransient<ServicioObtenerCorreoFalso>();
            builder.Services.AddTransient<EnviaCorreoFalso>();
            builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.None);
            builder.Services.AddHttpClient();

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
                return client.AsBuilder()
                .ConfigureOptions(o => {
                    o.MaxOutputTokens = 2000;
                    o.Tools = [..Tools.Tools.GetTools(sp)];
                    o.Reasoning = new ReasoningOptions { Effort = ReasoningEffort.None }; //El modelo no hará razonamiento, solo responderá a la pregunta o ejecutará la herramienta.
                    //o.Temperature = 1f; //Para modelos, gpt 5.6 o mayores, esto ya no se puede modificar.
                })
                //.Use(async (mensajes, opciones, next, cancellationToken) =>
                //{
                //    Console.WriteLine();
                //    Console.ForegroundColor = ConsoleColor.Green;
                //    Console.WriteLine("Antes de llamar al modelo...");
                //    Console.ResetColor();

                //    //SIG MIDLEWARE...
                //    await next(mensajes, opciones, cancellationToken);

                //    Console.WriteLine();
                //    Console.ForegroundColor = ConsoleColor.Green;
                //    Console.WriteLine("Despues de llamar al modelo...");
                //    Console.ResetColor();

                //})
                .UseFunctionInvocation(null, c => { c.IncludeDetailedErrors = true; }).Use(async(mensajes, opciones, next, cancellationToken) =>
                {
                    await next(mensajes, opciones, cancellationToken);
                })
                .Build(sp);
            });
        }
    }
}
