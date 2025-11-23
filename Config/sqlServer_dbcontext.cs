using _02_CRUD.Modelos;
using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace _02_CRUD.Config
{
    public class sqlServer_dbcontext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var cn = ConfigurationManager.ConnectionStrings["cn"].ConnectionString;
                optionsBuilder.UseSqlServer(cn);
            }
        }

        // Tablas de la base de datos
        public DbSet<ClienteModel> Clientes { get; set; }
        public DbSet<Usuario_Model> Usuarios { get; set; }
        public DbSet<Rol_Model> Roles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relacion Rol -> Usuarios (1 a muchos)
            modelBuilder.Entity<Usuario_Model>()
                .HasOne(u => u.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(u => u.Id_Rol)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
