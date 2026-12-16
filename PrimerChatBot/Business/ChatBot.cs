using Microsoft.Extensions.AI;
using System.Text;

namespace PrimerChatBot.Business
{
    internal class ChatBot
    {
        internal static async Task Run (IChatClient client)
        {
            Console.WriteLine("IA: ¡Hola! Puedes escribir tus preguntas o presionar Enter para salir");
            Console.WriteLine("");

            var mensajes = new List<ChatMessage>();

            //Prompt de configuracion...
            string SystemPromptGeneral = """
            Eres un asistente que responde preguntas generales.
            Debes responder en español.
            Las respuestas deben ser en texto plano, no usar formatos como markdown.

            Si un tool falla, lee el mensaje de la excepcion para ver si puedes arreglarlo haciendo algun ajuste.
            Comunicale al usuario cualquier ajuste que vayas a hacer.
            """;
            string SystemPromptCsharp = """
            Eres un asistente experto en C# y .NET.
            Debes responder en español y dando ejemplos.
            Las respuestas deben ser en texto plano, no usar formatos como markdown.

            Si un tool falla, lee el mensaje de la excepcion para ver si puedes arreglarlo haciendo algun ajuste.
            Comunicale al usuario cualquier ajuste que vayas a hacer.
            """;

            //Configuracion del SystemPrompt
            mensajes.Add(new ChatMessage(role: ChatRole.System, SystemPromptGeneral));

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

                while (true)
                {
                    var updates = new List<ChatResponseUpdate>();

                    await foreach (var responseUpdate in client.GetStreamingResponseAsync(mensajes))
                    {
                        updates.Add(responseUpdate);

                        foreach(var contenido in responseUpdate.Contents)
                        {
                           if (contenido is TextContent contenidoTexto)
                            {
                                Console.Write(contenidoTexto);
                            }
                        }
                    }
                    var respuesta = updates.ToChatResponse();
                    mensajes.AddMessages(respuesta);

                    var solicitudAprobacion = respuesta.Messages
                        .SelectMany(m => m.Contents).OfType<ToolApprovalRequestContent>()
                        .FirstOrDefault();

                    if(solicitudAprobacion is not null)
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("La IA requiere tu aprobación para realizar una accion sensible.");

                        if (solicitudAprobacion.ToolCall is FunctionCallContent functionCall)
                        {
                            Console.WriteLine($"Tool: {ConvertirNombreFuncion(functionCall.Name)}");

                            if (functionCall.Arguments is not null)
                            {
                               foreach (var argumento in functionCall.Arguments)
                                {
                                    Console.WriteLine($"Argumento: {argumento.Key} = {argumento.Value}");
                                }
                            }
                        }
                        Console.ResetColor();
                        Console.Write("¿Deseas aprobar la acción? (s/n): ");
                        var aprobada = Console.ReadLine()?.Trim().ToLower() == "s";
                        var respuestaAprobacion = solicitudAprobacion.CreateResponse(aprobada);

                        mensajes.Add(new ChatMessage(ChatRole.User, [respuestaAprobacion]));

                        Console.WriteLine();
                        Console.Write("IA: ");
                        continue;
                    }
                    Console.WriteLine();
                    Console.WriteLine();
                    break;
                }
            }
        }
        private static string ConvertirNombreFuncion(string nombreFuncion)
        {
            return nombreFuncion switch
            {
                "ObtenerClima" => "Obtener el clima de una ciudad",
                "EvaluarCondiciones" => "Evaluar las condiciones climáticas y dar recomendaciones",
                "ObtenerCorreoFalso" => "Generar un correo electrónico falso basado en un nombre",
                "EnviarCorreoFalso" => "Enviar un correo electrónico falso a una dirección específica",
                _ => nombreFuncion
            };
        }
    }
}