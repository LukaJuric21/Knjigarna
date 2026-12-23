namespace Test.Models;

public class PostavkaNakupa
{
    public int Id { get; set; }
    public int NakupId { get; set; }

    // Kopija podatkov ob nakupu, ki ostane tudi po spremembi ali izbrisu knjige.
    public int KnjigaId { get; set; }
    public string Naslov { get; set; } = string.Empty;
    public string Avtor { get; set; } = string.Empty;
    public decimal Cena { get; set; }
    public int Kolicina { get; set; }
}
