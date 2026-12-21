using AI.Core.Entities;
using System.ComponentModel;

namespace AI.Core.Servicios.ConsultasDb
{
    [Description("Servicio para interactuar con personas")]
    public interface IServicioPersonas
    {
        [Description("Obtiene un listado de todas las personas")]
        Task<IEnumerable<Persona>> ObtenerPersonas();
    }
}