namespace PrimerChatBot.Utils
{
    internal class Utilidades
    {
        internal static void CargarVariablesEntorno()
        {
            foreach(var variable in File.ReadAllLines(".env"))
            {
                //Llave = Valor
                var partes = variable.Split("=");
                if (partes.Length == 2)
                {
                    Environment.SetEnvironmentVariable(partes[0], partes[1]);
                }
            }
        }
    }
}
