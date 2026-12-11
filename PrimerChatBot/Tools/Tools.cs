using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using PrimerChatBot.Services;

namespace PrimerChatBot.Tools
{
    internal static class Tools
    {
        internal static IEnumerable<AITool> GetTools(this IServiceProvider serviceProvider)
        {
            //Creamos y devolvemos una Lista invocable Enumerable de herramientas disponibles para la IA (AITools)

            //Obtenemos el servicio de clima del contenedor de servicios
            var servicioClima = serviceProvider.GetRequiredService<IServicioClima>();

            yield return AIFunctionFactory.Create(
                servicioClima.ObtenerClima, new AIFunctionFactoryOptions
                {
                    Name = "ObtenerClima",
                    Description = "Obtiene el clima actual de una ciudad específica o indicada.",
                }
            );

            //Obtenemos el servicio de evaluación de condiciones del contenedor de servicios
            var servicioEvalucaCondiciones = serviceProvider.GetRequiredService<ServicioEvaluaCondiciones>();
            
            yield return AIFunctionFactory.Create(
                servicioEvalucaCondiciones.EvaluarCondiciones, new AIFunctionFactoryOptions
                {
                    Name = "EvaluarCondiciones",
                    Description = "Evalúa las condiciones climáticas y devuelve un mensaje de recomendación.",
                }
            );
        }
    }
}
