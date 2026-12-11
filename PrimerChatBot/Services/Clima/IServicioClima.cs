namespace PrimerChatBot.Services.Clima
{
    internal interface IServicioClima
    {
        Task<string> ObtenerClima(string ciudad);
    }
}