using Microsoft.Extensions.AI;

namespace AI.Core.Servicios.ConfigModelosAI
{
    public interface IChatClientFactory
    {
        IChatClient Crear(string modelo);
    }
}
