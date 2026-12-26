using AI.Core.DTOs;
using AI.Core.Servicios.ConfigModelosAI;
using AI.Core.Utilidades;
using Microsoft.Extensions.AI;

namespace AI.Core.Servicios.ChatBot
{
    public class ChatBotReal : IChatBot
    {
        #region Vars...
        private readonly IChatClientFactory chatClientFactory;
        private readonly ChatOptions chatOptions;
        private readonly List<ChatMessage> mensajes = [];
        private readonly Queue<ToolApprovalRequestContent> aprobacionesPendientes = new();
        private CancellationTokenSource _ctsActual;
        private string modelo;
        #endregion

        public List<MensajeChatUI> Conversacion { get;} = [];

        public bool EstaProcesando { get; private set; }

        public event Action? OnChange;

        public SolicitudAprobacionUI? AprobacionPendiente { get; private set; }

        public ChatBotReal(IChatClientFactory chatClientFactory, ChatOptions chatOptions)
        {
            modelo = ModelosAI.ObtenerModeloPorDefecto();
            this.chatClientFactory = chatClientFactory;
            this.chatOptions = chatOptions;
            //Prompt de configuracion...
            string SystemPromptGeneral = """
            Eres un asistente que responde preguntas generales.
            Debes responder en español.
            Las respuestas deben ser en texto plano, no usar formatos como markdown.
            Las respuestas deben ser concisas a menos que te indiquen lo contrario.
            Si un tool falla, lee el mensaje de la excepcion para ver si puedes arreglarlo haciendo algun ajuste.
            Comunicale al usuario cualquier ajuste que vayas a hacer.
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

            if(EstaProcesando || AprobacionPendiente is not null)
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
                await ProcesarRespuesta(_ctsActual.Token);
            }
            catch(OperationCanceledException)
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

        private async Task ProcesarRespuesta(CancellationToken cancellationToken = default)
        {
            var updates = new List<ChatResponseUpdate>();

            var cliente = chatClientFactory.Crear(modelo);

            await foreach (var update in cliente.GetStreamingResponseAsync(mensajes, chatOptions, cancellationToken: cancellationToken))
            {
                updates.Add(update);
                foreach(var content in update.Contents)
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
                foreach(var solicitud in solicitudesAprobacion)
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
            if(aprobacionesPendientes.Count == 0)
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
        
        public async Task ResolverAprobacionAsync(bool aprobada, CancellationToken cancellationToken = default)
        {
            if (AprobacionPendiente is null || EstaProcesando)
                return;

            try
            {
                EstaProcesando = true;
                _ctsActual = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                var respuestaAprobacion = AprobacionPendiente.SolicitudAprobacion.CreateResponse(aprobada);
                mensajes.Add(new ChatMessage(ChatRole.User, [respuestaAprobacion]));
                AprobacionPendiente = null;

                Conversacion.Add(new MensajeChatUI()
                {
                    Rol = RolMensaje.Sistema,
                    Texto = aprobada ? "Accion Aprobada por el usuario" : "Accion Rechazada por el usuario"
                });

                AprobacionPendiente = null;
                MostrarSiguienteAprobacionPendiente();

                if (AprobacionPendiente is not null)
                {
                    EstaProcesando = false;
                    NotificarCambio();
                    return;
                }

                Conversacion.Add(new MensajeChatUI()
                {
                    Rol = RolMensaje.IA,
                    Texto = string.Empty
                });

                NotificarCambio();
                await ProcesarRespuesta(_ctsActual.Token);
            }
            catch(OperationCanceledException)
            {
                ManejarOperacionCancelada();
            }
            finally
            {
                ManejarFinally();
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

        public void SetearModelo(string modelo)
        {
            this.modelo = modelo;
        }
    }
}
