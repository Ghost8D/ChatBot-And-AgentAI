using Anthropic;
using Anthropic.Models.Messages;
using System.Text;
using System.Text.Json;

namespace PrimerChatBot.Business
{
    internal class ChatBotAnthropic
    {
        internal static async Task Run()
        {
            string llave = Environment.GetEnvironmentVariable("Anthropic_Key");
            var cliente = new AnthropicClient
            {
                ApiKey = llave
            };
            var modelo = "claude-haiku-4-5";

            Console.WriteLine("IA: ¡Hola! Puedes escribir tus preguntas o presionar Enter para salir");
            Console.WriteLine("");

            var mensajes = new List<MessageParam>();

            string SystemPromptCsharp = """
            Eres un asistente experto en C# y .NET.
            Debes responder en español y dando ejemplos.
            Las respuestas deben ser en texto plano, no usar formatos como markdown.
            """;

            while (true)
            {
                var sb = new StringBuilder();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("Tu: ");
                var entry = Console.ReadLine();
                Console.ResetColor();

                if (string.IsNullOrWhiteSpace(entry))
                {
                    break;
                }

                mensajes.Add(new MessageParam(new UserMessageParam
                {
                    Content = entry
                }));

                Console.WriteLine();
                Console.Write($"IA: ");

                var parametros = new MessageCreateParams { Model = modelo, MaxTokens = 1024, System = SystemPromptCsharp, Messages = mensajes };

                await foreach (var actualizacion in cliente.Messages.CreateStreaming(parametros))
                {
                    var texto = ExtraerTextoDelta(actualizacion);
                    if (!string.IsNullOrEmpty(texto))
                    {
                        sb.Append(texto);
                        Console.Write(texto);
                    }
                }
                mensajes.Add(new MessageParam(new AssistantMessageParam
                {
                    Content = sb.ToString()
                }));
                Console.WriteLine();
                Console.WriteLine();
            }
        }
        private static string? ExtraerTextoDelta(object? actualizacion)
        {
            var json = actualizacion.ToString();
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (!root.TryGetProperty("type", out var typeProp) || typeProp.GetString() != "content_block_delta")
                {
                    return null;
                }
                if (!root.TryGetProperty("delta", out var deltaProp) || deltaProp.GetString() != "content_block_delta")
                {
                    return null;
                }
                if (!deltaProp.TryGetProperty("type", out var deltaTypeProp) || deltaTypeProp.GetString() != "text_delta")
                {
                    return null;
                }
                if(!deltaProp.TryGetProperty("texto", out var textProp))
                {
                    return null;
                }

                return textProp.GetString();
            }
            catch(Exception ex)
            {
                throw new Exception($"Error al extraer el texto: {ex.Message}");
            }
        }
    }
}