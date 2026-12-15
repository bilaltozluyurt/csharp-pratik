// Görev 108 · Metotlar
// Çalıştır: dotnet run --project solutions -- 108
// Ek using'leri namespace satırının üstüne yaz.

namespace Pratik.Gorev108;

public static class G108_Metotlar
{
    public static void Run()
    {
        string ad = Console.ReadLine() ?? string.Empty;
        Selamla(ad);
    }

    public static bool CiftMi(int sayi)
    {
        return sayi % 2 == 0;
    }
    public static long Faktoriyel(int sayi)
    {
        long sonuc = 1;

        for (int i = 2; i <= sayi; i++)
        {
            sonuc *= i;
        }

        return sonuc;
    }
    public static int EnBuyuk(int[] dizi)
    {
        if (dizi is null)
        {
            throw new ArgumentNullException(nameof(dizi));
        }

        if (dizi.Length == 0)
        {
            throw new ArgumentException("Dizi boş olamaz.", nameof(dizi));
        }

        int enBuyuk = dizi[0];

        for (int i = 1; i < dizi.Length; i++)
        {
            if (dizi[i] > enBuyuk)
            {
                enBuyuk = dizi[i];
            }
        }

        return enBuyuk;
    }
    static void Selamla(string ad)
    {
        if (string.IsNullOrWhiteSpace(ad))
        {
            Console.WriteLine("Merhaba, misafir!");
            return;
        }

        Console.WriteLine($"Merhaba, {ad.Trim()}!");
    }
    public static bool AsalMi(int sayi)
    {
        if (sayi < 2)
        {
            return false;
        }

        for (int i = 2; i <= sayi / i; i++)
        {
            if (sayi % i == 0)
            {
                return false;
            }
        }

        return true;
    }
}

// Yardımcı tipleri (class, record, interface, enum) buraya, sınıfın dışına yaz.
