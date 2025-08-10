using Cadastro_de_Tarefas.Models;
using Microsoft.EntityFrameworkCore;

namespace Cadastro_de_Tarefas.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Tarefa> Tarefas { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }
    }
}
