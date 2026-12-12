// Görev 101 · C# programının yapısı
// Çalıştır: dotnet run --project solutions -- 101
// Ek using'leri namespace satırının üstüne yaz.

namespace Pratik.Gorev101;

public static class G101_CSharpProgramininYapisi
{
    public static void Run()
    {
        Console.WriteLine("Furkan");
        Console.WriteLine("Bilgisayar Mühendisliği");
        Console.WriteLine("yazılım");

        string ad= "Furkan";
        string bolum= "Bilgisayar Mühendisliği";
        string learn= "yazılım";
        Console.WriteLine($"Ad: {ad}, Bölüm: {bolum}, Öğrenilen: {learn}");

    }
}
/*Ekrana bir ad, bölüm ve bugün öğrenmek istediğin konuyu üç ayrı satırda yazdır. Sonra aynı bilgileri değişkenlere koyup tek bir Console.WriteLine ve string interpolation ile tek satırda yazdır. Bir satırın sonundaki ; işaretini bilerek silip derleyicinin verdiği hatayı oku, sonra düzelt.
Çıktıda görmen gereken
Önce üç satır, sonra tek satırlık bir özet görünür
; unutulunca CS1002 (; expected) hatası alınır*/

// Yardımcı tipleri (class, record, interface, enum) buraya, sınıfın dışına yaz.
