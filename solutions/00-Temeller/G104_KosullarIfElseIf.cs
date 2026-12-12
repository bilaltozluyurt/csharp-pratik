// Görev 104 · Koşullar: if, else if ve switch
// Çalıştır: dotnet run --project solutions -- 104
// Ek using'leri namespace satırının üstüne yaz.

namespace Pratik.Gorev104;

public static class G104_KosullarIfElseIf
{
    public static void Run()
    {
        int not = 0;

        if (not < 0 || not > 100)
        {
            Console.WriteLine("Geçersiz not");
        }
        else if (not >= 90)
        {
            Console.WriteLine("AA");
        }
        else if (not >= 80)
        {
            Console.WriteLine("BA");
        }
        else if (not >= 70)
        {
            Console.WriteLine("BB");
        }
        else if (not >= 60)
        {
            Console.WriteLine("CB");
        }
        else if (not >= 50)
        {
            Console.WriteLine("CC");
        }
        else
        {
            Console.WriteLine("FF");
        }
        int yas= 25;
        Console.WriteLine(yas>=18 ? "Reşit" : "Reşit Değil");

        Console.WriteLine(GunAdi(3));
        
       

    }

    static string GunAdi(int gunNo) => gunNo switch
    {
        1 => "Pazartesi",
        2 => "Salı",
        3 => "Çarşamba",
        4 => "Perşembe",
        5 => "Cuma",
        6 => "Cumartesi",
        7 => "Pazar",
        _ => "Geçersiz gün numarası"
    };
}

// Yardımcı tipleri (class, record, interface, enum) buraya, sınıfın dışına yaz.
