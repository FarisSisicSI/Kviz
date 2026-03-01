using Microsoft.EntityFrameworkCore;

namespace KvizWebAplikacija.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Kategorije> Kategorije { get; set; } = null!;
        public DbSet<Kviz> Kviz { get; set; } = null!;
        public DbSet<KvizKorisnik> KvizKorisnik { get; set; } = null!;
        public DbSet<Uloga> Uloga { get; set; } = null!;
        public DbSet<TipPitanja> TipPitanja { get; set; } = null!;
        public DbSet<Pitanja> Pitanja { get; set; } = null!;
        public DbSet<Odgovori> Odgovori { get; set; } = null!;
        public DbSet<Lokacija> Lokacija { get; set; } = null!;
        public DbSet<KorisnikKviz> KorisnikKviz { get; set; } = null!;
        public DbSet<Korisnik> Korisnik { get; set; } = null!;





    }
}
