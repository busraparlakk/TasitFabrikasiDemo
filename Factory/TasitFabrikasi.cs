using TasitFabrikasiDemo.Models;

namespace TasitFabrikasiDemo.Factory;

// Soyut Creator
public abstract class TasitFabrikasi
{
    // *** KRİTİK NOKTA: Yaratma sorumluluğunu alt sınıflara devreden "Factory Method" ***
    protected abstract ITasit FactoryMethod(string tasitTipi);

    // Değişmeyecek iş mantığı: Ürünü kullanır ama "hangi sınıf" olduğunu bilmez.
    public string TasitUret(string tasitTipi)
    {
        ITasit tasit = FactoryMethod(tasitTipi);
        string sonuc = $"Fabrika: {tasitTipi} tipi taşıt üretiliyor.\n";
        sonuc += tasit.Calistir();
        return sonuc;
    }
}
