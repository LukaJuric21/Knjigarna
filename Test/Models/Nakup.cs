namespace Test.Models;

public class Nakup
{
    public int Id { get; set; }
    public string UporabnikId { get; set; } = string.Empty;
    public DateTime DatumNakupa { get; set; } = DateTime.UtcNow;
    public List<PostavkaNakupa> Postavke { get; set; } = new();
}
