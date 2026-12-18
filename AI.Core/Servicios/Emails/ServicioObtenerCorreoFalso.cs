using System.ComponentModel;

namespace AI.Core.Servicios.Emails
{
    public class ServicioObtenerCorreoFalso
    {
        [Description("Genera un correo electrónico falso basado en el nombre proporcionado.")]
        public string ObtenerCorreoFalso([Description("Nombre de la persona")] string nombre)
        {
            return $"{nombre}@ejemplo.com";
        }
    }
}
