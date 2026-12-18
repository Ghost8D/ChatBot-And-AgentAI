namespace AI.Core.Servicios.Clima
{
    public interface IServicioClima
    {
        Task<string> ObtenerClima(string ciudad);
    }
}