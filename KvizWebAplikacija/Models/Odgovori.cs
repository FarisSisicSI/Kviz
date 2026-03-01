namespace KvizWebAplikacija.Models
{
    public class Odgovori
    {
        public int Id { get; set; }
        public int IdPitanja { get; set; }
        public string Odgovor1 { get; set; }
        public string? Odgovor2 { get; set; }
        public string? Odgovor3 { get; set; }
        public string? Odgovor4 { get; set; }
        public bool TacanOdgovor1 { get; set; }
        public bool TacanOdgovor2 { get; set; }
        public bool TacanOdgovor3 { get; set; }
        public bool TacanOdgovor4 { get; set; }
    }
}
