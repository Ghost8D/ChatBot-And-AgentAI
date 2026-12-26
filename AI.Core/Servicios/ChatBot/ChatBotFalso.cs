using AI.Core.DTOs;

namespace AI.Core.Servicios.ChatBot
{
    public class ChatBotFalso : IChatBot
    {
        public List<MensajeChatUI> Conversacion { get; } = [];

        public bool EstaProcesando => false;

        public SolicitudAprobacionUI? AprobacionPendiente => throw new NotImplementedException();

        public event Action? OnChange;

        public void CancelarRespuestaActual()
        {
            
        }

        public async Task EnviarMensajeAsync(string textoUsuario, CancellationToken cancellationToken = default)
        {
            Conversacion.Add(new MensajeChatUI
            {
                Rol = RolMensaje.Usuario,
                Texto = textoUsuario
            });
            NotificarCambio();
            await Task.Delay(5000);
            Conversacion.Add(new MensajeChatUI
            {
                Rol = RolMensaje.IA,
                Texto = "Este es un mensaje de prueba. Aún no estás conectado a un proveedor."
            });
            NotificarCambio();
        }

        private void NotificarCambio() => OnChange?.Invoke();

        public Task ResolverAprobacionAsync(string textoUsuario, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task ResolverAprobacionAsync(bool aprobada, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public void SetearModelo(string modelo)
        {
            throw new NotImplementedException();
        }
    }
}
