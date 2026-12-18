using AI.Core.DTOs;
using Microsoft.Extensions.AI;

namespace AI.Core.Servicios.ChatBot
{
    public class ChatBotReal : IChatBot
    {
        #region Vars...
        private readonly IChatClient cliente;
        private readonly List<ChatMessage> mensajes = [];
        #endregion

        public List<MensajeChatUI> Conversacion { get;} = [];

        public bool EstaProcesando { get; private set; }

        public event Action? OnChange;

        public ChatBotReal(IChatClient cliente)
        {
            this.cliente = cliente;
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
        }

        public async Task EnviarMensajeAsync(string textoUsuario, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(textoUsuario))
            return;

            if(EstaProcesando)
            return;

            EstaProcesando = true;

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

            await ProcesarRespuesta(cancellationToken);
        }

        private async Task ProcesarRespuesta(CancellationToken cancellationToken = default)
        {
            var updates = new List<ChatResponseUpdate>();
            await foreach (var update in cliente.GetStreamingResponseAsync(mensajes, cancellationToken: cancellationToken))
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
            EstaProcesando = false;
        }

        private void NotificarCambio() => OnChange?.Invoke();
        
        public Task ResolverAprobacionAsync(string textoUsuario, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
