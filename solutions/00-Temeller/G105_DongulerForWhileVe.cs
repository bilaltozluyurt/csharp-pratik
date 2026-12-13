// Görev 105 · Döngüler: for, while ve foreach
// Çalıştır: dotnet run --project solutions -- 105
// Ek using'leri namespace satırının üstüne yaz.

namespace Pratik.Gorev105;

public static class G105_DongulerForWhileVe
{
    public static void Run()
    {   // 1'den 10'a kadar çarpım tablosunu iç içe for ile yazdır.
        for (int i = 1; i <= 10; i++)
        {
            for (int j = 1; j <= 10; j++)
            {
                Console.WriteLine($"{i} x {j} = {i * j}");
            }
        }
        // Bir sayının basamakları toplamını while ile bul (4721 → 14).
        int sayi = 4721;
        int toplam = 0;
        while (sayi > 0)
        {
            toplam += sayi % 10;
            sayi /= 10;
        }
        Console.WriteLine($"Basamaklar Toplamı: {toplam}");
        // 1–50 arasında 7'ye bölünen ilk sayıyı bulunca break ile çık.
        for (int i = 1; i <= 50; i++)
        {
            if (i % 7 == 0)
            {
                Console.WriteLine($"7'ye bölünen ilk sayı: {i}");
                break;
            }
        }
        // 1–10 arasındaki tek sayıları continue ile atlayıp sadece çiftleri yazdır.
        for (int i = 1; i <= 10; i++)
        {
            if (i % 2 != 0)
            {
                continue;
            }
            Console.WriteLine(i);

        }
        // Bir kelimenin harflerini foreach ile alt alta yazdır.
        string kelime = "Merhaba";
        foreach (char harf in kelime)
        {
            Console.WriteLine(harf);
        }



    }
}
/*  1) 1'den 10'a kadar çarpım tablosunu iç içe for ile yazdır. 
    2) Bir sayının basamakları toplamını while ile bul (4721 → 14).
    3) 1–50 arasında 7'ye bölünen ilk sayıyı bulunca break ile çık. 
    4) 1–10 arasındaki tek sayıları continue ile atlayıp sadece çiftleri yazdır.
    5) Bir kelimenin harflerini foreach ile alt alta yazdır.*/
// Yardımcı tipleri (class, record, interface, enum) buraya, sınıfın dışına yaz.
