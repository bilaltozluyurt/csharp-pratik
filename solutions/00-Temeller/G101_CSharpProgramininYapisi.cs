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


// Yardımcı tipleri (class, record, interface, enum) buraya, sınıfın dışına yaz.
