using AI.Core.DTOs;

namespace AI.Core.Servicios.ChatBot
{
    public interface IChatBot
    {
        List<MensajeChatUI> Conversacion { get; }
        bool EstaProcesando { get; }
        SolicitudAprobacionUI? AprobacionPendiente { get; }
        event Action? OnChange;

        void SetearModelo(string modelo);
        void CancelarRespuestaActual();
        Task EnviarMensajeAsync(string textoUsuario, CancellationToken cancellationToken = default);
        Task ResolverAprobacionAsync(bool aprobada, CancellationToken cancellationToken = default);
    }
}
