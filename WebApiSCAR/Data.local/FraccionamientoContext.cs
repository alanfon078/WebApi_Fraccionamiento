using Microsoft.EntityFrameworkCore;
// Creacion del contexto de la base de datos
namespace WebApiSCAR.Models
{
    public class FraccionamientoContext : DbContext
    {
        public FraccionamientoContext(DbContextOptions<FraccionamientoContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 🔑 Claves primarias
            modelBuilder.Entity<User>().HasKey(u => u.Id);
            modelBuilder.Entity<Residente>().HasKey(r => r.Id_Residente);
            modelBuilder.Entity<Vehiculo>().HasKey(v => v.Id_Vehiculo);
            modelBuilder.Entity<Invitado>().HasKey(i => i.Id_Invitado);
            modelBuilder.Entity<BitacoraRegistro>().HasKey(r => r.Id_Registro);
                
            // 🔗 Relaciones
            modelBuilder.Entity<Residente>()
                .HasOne(r => r.User)
                .WithOne()
                .HasForeignKey<Residente>(r => r.UserId);

            modelBuilder.Entity<Vehiculo>()
                .HasOne(v => v.Residente)
                .WithMany(r => r.Vehiculos)
                .HasForeignKey(v => v.Id_Residente);

            modelBuilder.Entity<Invitado>()
                .HasOne(i => i.Residente)
                .WithMany(r => r.Invitados)
                .HasForeignKey(i => i.Id_Residente);

            // 🎯 CONVERSIÓN DE ENUMS A STRING
            modelBuilder.Entity<BitacoraRegistro>()
                .Property(r => r.Estado)
                .HasConversion<string>();

            modelBuilder.Entity<BitacoraRegistro>()
                .Property(r => r.Tipo)
                .HasConversion<string>();
        }

        public DbSet<User> User { get; set; }
        public DbSet<Residente> Residentes { get; set; }
        public DbSet<Invitado> Invitados { get; set; }
        public DbSet<BitacoraRegistro> BitacorasRegistro { get; set; }

    }
}
