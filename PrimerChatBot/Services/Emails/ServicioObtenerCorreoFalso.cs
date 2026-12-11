using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace PrimerChatBot.Services.Emails
{
    internal class ServicioObtenerCorreoFalso
    {
        [Description("Genera un correo electrónico falso basado en el nombre proporcionado.")]
        public string ObtenerCorreoFalso([Description("Nombre de la persona")] string nombre)
        {
            return $"{nombre}@ejemplo.com";
        }
    }
}
