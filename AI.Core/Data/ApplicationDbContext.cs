using AI.Core.Entities;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AI.Core.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        protected ApplicationDbContext()
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Persona>().HasData(new Persona { Id = 1, Nombre = "Victor May", Email= "victor.may@hotmail.com", Salario = 5000, Activo = true },
                new Persona { Id = 2, Nombre = "Manuel Hernandez", Email = "manuel.hernandez@hotmail.com", Salario = 3000, Activo = false },
                new Persona { Id = 3, Nombre = "David Mendez", Email = "manuel.hernandes@hotmail.com", Salario = 4500, Activo = true },
                new Persona {Id = 4, Nombre = "Antonio Aguilar", Email = "antonio.aguilar@hotmail.com", Salario = 4500, Activo = true },
                new Persona {Id = 5, Nombre = "Mario Aguilar", Email = "Mario.aguilar@hotmail.com", Salario = 4800, Activo = true });
        }

        public DbSet<Persona> Personas { get; set; }
    }
}
