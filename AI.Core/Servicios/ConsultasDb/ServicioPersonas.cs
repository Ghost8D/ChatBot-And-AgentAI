using AI.Core.Data;
using AI.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace AI.Core.Servicios.ConsultasDb
{
    public class ServicioPersonas(IDbContextFactory<ApplicationDbContext> dbContext) : IServicioPersonas
    {
        public async Task<IEnumerable<Persona>> ObtenerPersonas()
        {
            using var context = dbContext.CreateDbContext();
            return await context.Personas.ToListAsync();
        }
    }
}
