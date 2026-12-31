using AI.Core.DTOs;
using AI.Core.RAG.Servicios;
using AI.Core.Servicios.ChatBot;
using AI.Core.Servicios.ConfigModelosAI;
using AI.Core.Utilidades;
using Microsoft.Extensions.AI;

namespace AI.Core.RAG.ChatBots
{
    public class ChatBotRag: IChatBot
    {
        #region Vars...
        private readonly IChatClientFactory chatClientFactory;
        private readonly ChatOptions chatOptions;
        private readonly IServicioRag servicioRag;
        private readonly List<ChatMessage> mensajes = [];
        private readonly Queue<ToolApprovalRequestContent> aprobacionesPendientes = new();
        private CancellationTokenSource _ctsActual;
        private string modelo;
        #endregion

        public List<MensajeChatUI> Conversacion { get; } = [];

        public bool EstaProcesando { get; private set; }

        public event Action? OnChange;

        public SolicitudAprobacionUI? AprobacionPendiente { get; private set; }

        public ChatBotRag(IChatClientFactory chatClientFactory, ChatOptions chatOptions, IServicioRag servicioRag)
        {
            modelo = ModelosAI.ObtenerModeloPorDefecto();
            this.chatClientFactory = chatClientFactory;
            this.chatOptions = chatOptions;
            this.servicioRag = servicioRag;
            //Prompt de configuracion...
            string SystemPromptGeneral = """
            Eres un asistente especializado exclusivamente en responder preguntas usando el contexto recuperado de documentos internos de la empresa.

            Debes responder en español por defecto, o en el idioma que segun te indiquen.
            Las respuestas deben ser en texto plano, no usar formatos como markdown.

            Reglas Obligatorias:
            - Responde unicamente con informacion contenida o existente en el contexto recuperado.
            - Si la respuesta no esta explicacitamente en el contexto, debes responder "No tengo suficiente informacion en la documentacion para poder responder."
            - No uses conocimientos general del modelo.
            - No inventes informacion.
            - No respondas preguntas de otros temas si no aparecen en el contexto.
            - Si la pregunta no esta relacionada con los documentos, rechazala de forma breve.
            """;

            mensajes.Add(new ChatMessage(role: ChatRole.System, SystemPromptGeneral));
        }

        public void CancelarRespuestaActual()
        {
            if (EstaProcesando)
            {
                _ctsActual?.Cancel();
            }
        }

        public async Task EnviarMensajeAsync(string textoUsuario, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(textoUsuario))
                return;

            if (EstaProcesando || AprobacionPendiente is not null)
                return;

            try
            {
                EstaProcesando = true;
                _ctsActual = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

                Conversacion.Add(new MensajeChatUI()
                {
                    Rol = RolMensaje.Usuario,
                    Texto = textoUsuario
                });

                mensajes.Add(new ChatMessage(role: ChatRole.User, content: textoUsuario));

                Conversacion.Add(new MensajeChatUI()
                {
                    Rol = RolMensaje.IA,
                    Texto = string.Empty
                });
                NotificarCambio();
                await ProcesarRespuesta(textoUsuario, _ctsActual.Token);
            }
            catch (OperationCanceledException)
            {
                ManejarOperacionCancelada();
            }
            finally
            {
                ManejarFinally();
            }
        }

        private void ManejarOperacionCancelada()
        {
            if (Conversacion.Count > 0 && Conversacion.Last().Rol == RolMensaje.IA)
            {
                if (string.IsNullOrEmpty(Conversacion.Last().Texto))
                {
                    Conversacion.Last().Texto = "[Respuesta cancelada]";
                }
                else
                {
                    Conversacion.Last().Texto = "[Cancelado]";
                }
            }
        }

        private void ManejarFinally()
        {
            _ctsActual.Dispose();
            _ctsActual = null;
            EstaProcesando = false;
            NotificarCambio();
        }

        private async Task ProcesarRespuesta(string textoUsuario, CancellationToken cancellationToken = default)
        {
            var contexto = await servicioRag.BuscarContextoRelevante(textoUsuario, top: 3, scoreMinimo: 0.6f, cancellationToken);

            if (!contexto.Any())
            {
                Conversacion.Last().Texto = "No tengo informacion suficiente en los documentos para responder esa pregunta";
                NotificarCambio();
                return;
            }

            /*
            Contexto recuperado de la base documental:

            Documento: documento 1
            Contenido: el contenido

            ----------

            Documento: documento 2
            Contenido: el contenido del doc2

            */
            var mensajeContexto = new ChatMessage(ChatRole.System,
                $"""
                Contexto recuperado de la base documental:
                {string.Join("\n\n---\n\n", contexto)}

                Pregunta del usuario:
                {textoUsuario}

                Instruccion:
                Responde solo si la respuesta esta explicitamente respaldada por el contexto recuperado.
                Si no lo esta, responde esto: "No tengo informacion suficiente en los documentos para responder esa pregunta."
                """);

            var mensajesParaEnviar = new List<ChatMessage>();
            mensajesParaEnviar.AddRange(mensajes);
            mensajesParaEnviar.Insert(mensajes.Count - 1, mensajeContexto);

            var updates = new List<ChatResponseUpdate>();

            var cliente = chatClientFactory.Crear(modelo);

            await foreach (var update in cliente.GetStreamingResponseAsync(mensajesParaEnviar, chatOptions, cancellationToken: cancellationToken))
            {
                updates.Add(update);
                foreach (var content in update.Contents)
                {
                    if (content is TextContent textContent)
                    {
                        Conversacion.Last().Texto += textContent.Text;
                        NotificarCambio();
                    }
                }
            }
            var respuesta = updates.ToChatResponse();
            mensajes.AddMessages(respuesta);

            var solicitudesAprobacion = respuesta.Messages.SelectMany(m => m.Contents).OfType<ToolApprovalRequestContent>().ToList();

            if (solicitudesAprobacion.Count > 0)
            {
                foreach (var solicitud in solicitudesAprobacion)
                {
                    aprobacionesPendientes.Enqueue(solicitud);
                }

                //Removemos el mensaje vacio de la IA.
                if (string.IsNullOrWhiteSpace(Conversacion.Last().Texto))
                {
                    Conversacion.RemoveAt(Conversacion.Count - 1);
                }

                MostrarSiguienteAprobacionPendiente();
                NotificarCambio();
                return;
            }
        }

        private void MostrarSiguienteAprobacionPendiente()
        {
            if (aprobacionesPendientes.Count == 0)
            {
                AprobacionPendiente = null;
                return;
            }
            var solicitudAprobacion = aprobacionesPendientes.Dequeue();

            if (solicitudAprobacion.ToolCall is FunctionCallContent functionCall)
            {
                AprobacionPendiente = new SolicitudAprobacionUI
                {
                    SolicitudAprobacion = solicitudAprobacion,
                    NombreTool = ConvertirNombreFuncion(functionCall.Name),
                    Argumentos = functionCall.Arguments?.ToDictionary(x => x.Key, x => x.Value) ?? []
                };
            }
        }

        private void NotificarCambio() => OnChange?.Invoke();

        public Task ResolverAprobacionAsync(bool aprobada, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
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

        public void SetearModelo(string modelo)
        {
            this.modelo = modelo;
        }
    }
}
