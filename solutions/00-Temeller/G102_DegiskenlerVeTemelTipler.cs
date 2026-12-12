// Görev 102 · Değişkenler ve temel tipler
// Çalıştır: dotnet run --project solutions -- 102
// Ek using'leri namespace satırının üstüne yaz.

namespace Pratik.Gorev102;

public static class G102_DegiskenlerVeTemelTipler
{
    public static void Run()
    {
        string urunAdi = "Espresso";
        int adet = 12;
        decimal birimFiyat = 38.50m;
        bool stoktaVar = true;
        char kategori = 'K';

        decimal toplam = adet * birimFiyat;
        Console.WriteLine($"{urunAdi} ({kategori}): {adet} adet x {birimFiyat} TL = {toplam} TL, stokta: {stoktaVar}");

        var Message= "String var ile tanımlandı";
        const double Pi = 3.14159;
        Console.WriteLine($"{Message}, Pi: {Pi}");

        int biggestInt = int.MaxValue;
        Console.WriteLine($"int.MaxValue = {biggestInt}");
        Console.WriteLine($"int.MaxValue + 1 = {biggestInt + 1}");   // taşma: negatife dönecek

        Console.WriteLine(0.1 + 0.2); // double ile
        Console.WriteLine(0.1m + 0.2m); // decimal ile
    }
}

// Yardımcı tipleri (class, record, interface, enum) buraya, sınıfın dışına yaz.
