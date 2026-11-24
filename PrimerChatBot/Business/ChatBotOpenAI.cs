using OpenAI.Chat;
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
            var client = new ChatClient(modelo, llave);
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
            mensajes.Add(new SystemChatMessage(SystemPromptCsharp));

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

                mensajes.Add(new UserChatMessage(entry));

                Console.WriteLine();
                Console.Write($"IA: ");
                //Modo de mensaje streaming
                var stream = client.CompleteChatStreamingAsync(mensajes);
                await foreach (var actualizacion in stream)
                {
                    foreach (var contenido in actualizacion.ContentUpdate)
                    {
                        sb.Append(contenido.Text);
                        Console.Write(contenido.Text);
                    }
                }

                mensajes.Add(new AssistantChatMessage(sb.ToString()));
                Console.WriteLine();
                Console.WriteLine();
            }
        }
    }
}
