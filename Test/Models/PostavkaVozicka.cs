namespace Test.Models;

public class PostavkaVozicka
{
    public string UporabnikId { get; set; } = string.Empty;
    public int KnjigaId { get; set; }
    public Knjiga Knjiga { get; set; } = null!;
    public int Kolicina { get; set; } = 1;
}
