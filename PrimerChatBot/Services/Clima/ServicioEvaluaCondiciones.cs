using System;
using System.Collections.Generic;
using System.Text;

namespace PrimerChatBot.Services.Clima
{
    internal class ServicioEvaluaCondiciones
    {
        public string EvaluarCondiciones(string condicionClima)
        {
            condicionClima = condicionClima.ToLower(); // Convertir a minúsculas para facilitar la comparación
            //Para evaluar las condiciones del clima y dar recomendaciones

            //Lluvia
            if (condicionClima.Contains("lluvia") || 
                condicionClima.Contains("lovizna") || 
                condicionClima.Contains("precipitaciones"))
                return "Parece que va a llover. No olvides llevar un paraguas.";

            //Tormentas
            if (condicionClima.Contains("tormentas") || 
                condicionClima.Contains("tormentosos") || 
                condicionClima.Contains("relámpagos"))
                return "Parece que va a haber tormentas. Evita salir.";

            //Nieve / Nevadas / Ventisca
            if (condicionClima.Contains("nieve") || 
                condicionClima.Contains("nevadas") || 
                condicionClima.Contains("ventisca"))
                return "Condiciones frias y posiblemente peligrosas. Sal solo si es necesario.";

            //Neblina / Niebla
            if (condicionClima.Contains("neblina") || 
                condicionClima.Contains("niebla"))
                return "Parece que va a haber neblina. La visibilidad puede ser limitada.";

            //Soleado
            if (condicionClima.Contains("soleado"))
                return "Excelente clima para salir.";

            //Nublado
            if (condicionClima.Contains("nublado"))
                return "Puedes salir, pero no es clima ideal.";

            return "Condiciones climáticas normales.";
        }
    }
}
