using Microsoft.Extensions.AI;
using System.Text;

namespace PrimerChatBot.Business
{
    internal class ChatBotOpenAI
    {
        internal static async Task Run()
        {
            #region Variables..
            var modelo = "gpt-6-luna";
            var llave = Environment.GetEnvironmentVariable("OPENIA_LLAVE");
            var client = new OpenAI.Chat.ChatClient(modelo, llave).AsIChatClient();
            #endregion

            Console.WriteLine("IA: ¡Hola! Puedes escribir tus preguntas o presionar Enter para salir");
            Console.WriteLine("");

            var mensajes = new List<ChatMessage>();

            //Prompt de configuracion...
            string SystemPromptGeneral = """
            Eres un asistente que responde preguntas generales.
            Debes responder en español.
            Las respuestas deben ser en texto plano, no usar formatos como markdown.
            """;
                    string SystemPromptCsharp = """
            Eres un asistente experto en C# y .NET.
            Debes responder en español y dando ejemplos.
            Las respuestas deben ser en texto plano, no usar formatos como markdown.
            """;

            //Configuracion del SystemPrompt
            mensajes.Add(new ChatMessage(role: ChatRole.System, SystemPromptCsharp));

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

                mensajes.Add(new ChatMessage(role: ChatRole.User, entry));

                Console.WriteLine();
                Console.Write($"IA: ");

                await foreach (var fragmento in client.GetStreamingResponseAsync(mensajes))
                {
                    sb.Append(fragmento);
                    Console.Write(fragmento);
                }

                mensajes.Add(new ChatMessage(role: ChatRole.Assistant, sb.ToString()));
                Console.WriteLine();
                Console.WriteLine();
            }
        }
    }
}
