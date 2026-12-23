namespace Test.Models
{
    public class PriljubljenaKnjiga
    {
        public string UporabnikId { get; set; } = string.Empty;
        public int KnjigaId { get; set; }
        public Knjiga Knjiga { get; set; } = null!;
    }
}