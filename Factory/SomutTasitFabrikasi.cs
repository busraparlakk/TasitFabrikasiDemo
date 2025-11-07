using TasitFabrikasiDemo.Models;

namespace TasitFabrikasiDemo.Factory;

public class SomutTasitFabrikasi : TasitFabrikasi
{
    protected override ITasit FactoryMethod(string tasitTipi)
    {
        switch (tasitTipi.ToLowerInvariant())
        {
            case "motosiklet":
                return new Motosiklet();

            case "araba":
                return new Araba();
            case "kamyon":
                return new Kamyon();
            // "motosiklet"i birazdan ekleyeceğiz
            default:
                throw new ArgumentException($"Bilinmeyen tip: {tasitTipi}");
        }
    }
}
