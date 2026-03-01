namespace KvizWebAplikacija.Models
{
    public class Pitanja
    {
        public int Id { get; set; }
        public int IdTipPitanja { get; set; }
        public int IdKategorija { get; set; }
        public int? IdKviz { get; set; }
        public string TekstPitanja { get; set; }
        public string? SlikaPitanja { get; set; }
        public int Bodovi { get; set; }
    }
}
