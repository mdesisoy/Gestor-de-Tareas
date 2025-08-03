using Gestor_de_Tareas.Models;
using Microsoft.EntityFrameworkCore;

namespace Gestor_de_Tareas.Data
{
    public class AppDbContext : DbContext //Emula una base de datos y crea tabla
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { } //Inyección de dependencias

        public DbSet<Tarea> Tareas { get; set; }
        public DbSet<Etiqueta> Etiquetas { get; set; }
    }
}
