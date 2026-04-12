# Taşıt Fabrikası Demo

## Proje Hakkında
Bu proje, nesne yönelimli programlama (OOP) prensiplerini kullanarak farklı taşıt türlerinin üretimini ve yönetimini simüle eden bir fabrika sistemidir.

Amaç, kalıtım (inheritance), soyutlama (abstraction), çok biçimlilik (polymorphism) ve kapsülleme (encapsulation) gibi temel OOP kavramlarını pratik bir senaryo üzerinden göstermektir.

## Özellikler
- Farklı taşıt türlerinin (örneğin araba, uçak vb.) modellenmesi  
- Ortak bir üst sınıf üzerinden türeyen alt sınıflar  
- Fabrika tasarım yaklaşımıyla nesne üretimi  
- Genişletilebilir ve modüler yapı  

## Kullanılan Teknolojiler
- Programlama Dili: (buraya kullandığın dili yaz)  
- Paradigma: Nesne Yönelimli Programlama (OOP)

## Proje Yapısı
```
TasitFabrikasiDemo/
│
├── Models/          # Taşıt sınıfları
├── Factory/         # Fabrika sınıfları
├── Interfaces/      # Arayüzler (varsa)
├── Main/            # Uygulama giriş noktası
```

## Temel Kavramlar

### Kalıtım (Inheritance)
Tüm taşıt türleri ortak bir üst sınıftan türetilmiştir.

### Çok Biçimlilik (Polymorphism)
Farklı taşıt türleri aynı metotları kendi davranışlarına göre uygular.

### Soyutlama (Abstraction)
Taşıtların ortak özellikleri soyut sınıflar veya arayüzler ile tanımlanmıştır.

### Fabrika Deseni (Factory Pattern)
Nesne oluşturma süreci merkezi bir yapı üzerinden yönetilir.

## Kurulum ve Çalıştırma

1. Repoyu klonla:
```bash
git clone https://github.com/busraparlakk/TasitFabrikasiDemo.git
```

2. Proje dizinine gir:
```bash
cd TasitFabrikasiDemo
```

3. Projeyi çalıştır:
```bash
# kullandığın dile göre değiştir
dotnet run
# veya
java Main.java
# veya
python main.py
```

## Kullanım
Program çalıştırıldığında farklı taşıt türleri oluşturulur ve bu taşıtların özellikleri konsola yazdırılır.

Yeni bir taşıt türü eklemek için:
- Üst sınıftan türeyen yeni bir sınıf oluştur  
- Gerekli metotları override et  
- Fabrika yapısına entegre et  

## Geliştirme Notları
Bu proje eğitim amaçlı geliştirilmiştir ve OOP kavramlarının anlaşılmasına odaklanır. Gerçek dünya uygulamalarına uyarlanabilir şekilde genişletilebilir.

## Katkı Sağlama
Katkıda bulunmak için:
1. Fork oluştur  
2. Yeni bir branch aç  
3. Değişikliklerini commit et  
4. Pull request gönder  

## Lisans
Bu proje eğitim amaçlıdır. İsteğe bağlı olarak MIT lisansı eklenebilir.
