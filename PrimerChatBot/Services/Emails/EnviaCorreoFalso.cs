using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace PrimerChatBot.Services.Emails
{
    internal class EnviaCorreoFalso
    {
        [Description("Envía un correo electrónico falso a la dirección proporcionada.")]
        public Task EnviarCorreoFalso(
            [Description("Cuerpo del correo.")] string cuerpo, 
            [Description("Asunto del correo.")] string asunto, 
            [Description("Correo del destinatario.")] string destinatario)
        {
            Console.WriteLine($"Enviando correo falso a: {destinatario}");

            Console.WriteLine($"""

                Destinatario: {destinatario}
                Asunto: {asunto}

                Cuerpo:

                {cuerpo}

                """);

            Console.WriteLine($"Correo Enviado");
            return Task.CompletedTask;
        }
    }
}
