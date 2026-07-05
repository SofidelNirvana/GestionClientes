using Microsoft.EntityFrameworkCore;
using GestionClientes.Models;

namespace GestionClientes.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // ¡CAMBIA 'TU_PASSWORD' POR LA CONTRASEÑA QUE PUSISTE EN MYSQL!
            string connectionString = "Server=localhost;Database=SistemaClientes;User=root;Password=1234;";

            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }
    }
}