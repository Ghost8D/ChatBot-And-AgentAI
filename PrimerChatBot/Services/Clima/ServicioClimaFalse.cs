using System;
using System.Collections.Generic;
using System.Text;

namespace PrimerChatBot.Services.Clima
{
    internal class ServicioClimaFalse : IServicioClima
    {
        public async Task<string> ObtenerClima(string ciudad)
        {
            return ciudad.ToLower() switch
            {
                "méxico" => "El clima en México es soleado con una temperatura de 25°C.",
                "madrid" => "El clima en Madrid es nublado con una temperatura de 18°C.",
                "nueva york" => "El clima en Nueva York es lluvioso con una temperatura de 15°C.",
                _ => $"No se tiene información del clima para la ciudad: {ciudad}."
            };
        }
    }
}
