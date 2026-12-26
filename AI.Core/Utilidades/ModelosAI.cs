namespace AI.Core.Utilidades
{
    public static class ModelosAI
    {
        private static readonly Dictionary<string, string> Modelos = new(StringComparer.OrdinalIgnoreCase)
        {
            ["gpt-6-luna"] = "openai",
            ["claude-haiku-4-5"] = "claude"
        };
        public static string ObtenerProveedor(string modelo)
        {
            if(Modelos.TryGetValue(modelo, out var proveedor))
            {
                return proveedor;
            }
            throw new ArgumentException($"Modelo no soportado: {modelo}");
        }
        public static IEnumerable<string> ObtenerModelosDisponibles() => Modelos.Keys;
        public static string ObtenerModeloPorDefecto() => "gpt-6-luna";
    }
}
