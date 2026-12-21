using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using AI.Core.Servicios.Clima;
using AI.Core.Servicios.Emails;
using AI.Core.Servicios.ConsultasDb;

namespace AI.Core.Utilidades
{
    public static class Tools
    {
        public static IEnumerable<AITool> GetTools(this IServiceProvider serviceProvider)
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

            //Obtenemos el servicio de correo falso del contenedor de servicios
            var servicioCorreoFalso = serviceProvider.GetRequiredService<ServicioObtenerCorreoFalso>();
            yield return AIFunctionFactory.Create(servicioCorreoFalso.ObtenerCorreoFalso);

            var sercivioEnviarCorreoFalso = serviceProvider.GetRequiredService<EnviaCorreoFalso>();
            var funcionEnviarCorreoFalso = AIFunctionFactory.Create(sercivioEnviarCorreoFalso.EnviarCorreoFalso);
            //Pide autorizacion para enviar el correo falso, ya que es una acción que puede tener implicaciones de seguridad.
            yield return new ApprovalRequiredAIFunction(funcionEnviarCorreoFalso);

            var servicioDb = serviceProvider.GetRequiredService<IServicioPersonas>();
            yield return AIFunctionFactory.Create(servicioDb.ObtenerPersonas);

        }
    }
}
