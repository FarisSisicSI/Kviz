namespace KvizWebAplikacija.Models
{
    public class KorisnikKviz
    {
        public int Id { get; set; }
        public int IdKorisnika { get; set; }
        public int IdKviza { get; set; }
        public int IdPitanja { get; set; }
        public string OdabraniOdgovor { get; set; }
        public int TacanOdgovor { get; set; }
    }
}
