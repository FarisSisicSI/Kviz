using Microsoft.AspNetCore.Identity;

namespace KvizWebAplikacija.Models
{
    public class Korisnik
    {
        public int Id { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Email { get; set; }
        public string Lozinka { get; set; }
        public int IdUloga { get; set; }
    }
}
