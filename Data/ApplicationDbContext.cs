using Microsoft.EntityFrameworkCore;
public class ApplicationDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

        optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=BarberiaDB;" +
            "Trusted_Connection=True;TrustServerCertificate=True;");
   
    }


    public DbSet<Cliente> Clientes { get; set; }

    public DbSet<Barbero> Barberos { get; set; }
    public DbSet<Servicio> Servicios { get; set; }
}
