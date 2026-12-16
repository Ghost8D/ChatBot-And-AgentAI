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
            if (!string.IsNullOrWhiteSpace(asunto) && asunto.Length > 0)
            {
                var primeraLetra = asunto[0].ToString();
                if (primeraLetra != primeraLetra.ToUpper())
                {
                    throw new ArgumentException("El asunto del correo debe comenzar con una letra mayúscula.", nameof(asunto));
                }
            }
            if (string.IsNullOrWhiteSpace(cuerpo))
            {
                throw new ArgumentException("El cuerpo del correo no puede estar vacío.", nameof(cuerpo));
            }
            try
            {
                Console.WriteLine($"Enviando correo falso a: {destinatario}");

                Console.WriteLine($"""

                Destinatario: {destinatario}
                Asunto: {asunto}

                Cuerpo:

                {cuerpo}

                """);

                Console.WriteLine($"Correo Enviado");
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error al enviar correo falso: {ex.Message}");
            }
            return Task.CompletedTask;
        }
    }
}
