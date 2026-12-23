using Test.Models;

namespace Test.Services;

public class KnjigaService
{
    public List<Knjiga> IsciPoNaslovu(
        IEnumerable<Knjiga> knjige,
        string? naslov)
    {
        if (string.IsNullOrWhiteSpace(naslov))
        {
            return knjige.ToList();
        }

        string iskaniNaslov = naslov.Trim();

        return knjige
            .Where(k => k.Naslov.Contains(
                iskaniNaslov,
                StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Knjiga> RazvrstiKnjige(
        IEnumerable<Knjiga> knjige, string polje, bool padajoce)
    {
        IOrderedEnumerable<Knjiga>? urejene = polje switch
        {
            "naslov" => padajoce
                ? knjige.OrderByDescending(k => k.Naslov, StringComparer.CurrentCultureIgnoreCase)
                : knjige.OrderBy(k => k.Naslov, StringComparer.CurrentCultureIgnoreCase),
            "avtor" => padajoce
                ? knjige.OrderByDescending(k => k.Avtor, StringComparer.CurrentCultureIgnoreCase)
                : knjige.OrderBy(k => k.Avtor, StringComparer.CurrentCultureIgnoreCase),
            "cena" => padajoce
                ? knjige.OrderByDescending(k => k.Cena)
                : knjige.OrderBy(k => k.Cena),
            "datum" => padajoce
                ? knjige.OrderByDescending(k => k.DatumDodajanja)
                : knjige.OrderBy(k => k.DatumDodajanja),
            _ => null
        };

        // Pri enakih vrednostih je dodatno merilo ID knjige.
        return urejene == null
            ? knjige.ToList()
            : urejene.ThenBy(k => k.Id).ToList();
    }
}
