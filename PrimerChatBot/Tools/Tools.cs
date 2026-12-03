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
            var servicioClima = serviceProvider.GetRequiredService<IServicioClima>();

            yield return AIFunctionFactory.Create(
                servicioClima.ObtenerClima, new AIFunctionFactoryOptions
                {
                    Name = "ObtenerClima",
                    Description = "Obtiene el clima actual de una ciudad específica o indicada.",
                }
            );
        }
    }
}
