// Görev 106 · Diziler
// Çalıştır: dotnet run --project solutions -- 106
// Ek using'leri namespace satırının üstüne yaz.

namespace Pratik.Gorev106;

public static class G106_Diziler
{
    public static void Run()
    {
        int[] dizi = { 8, 17, 19, 23, 31, 37, 43, 99 };
        int enBuyuk = dizi[0], enKucuk = dizi[0], toplam = 0;
        for (int i = 0; i < dizi.Length; i++)
        {
            if (dizi[i] > enBuyuk) enBuyuk = dizi[i];
            if (dizi[i] < enKucuk) enKucuk = dizi[i];
            toplam += dizi[i];
        }
        double ortalama = (double)toplam / dizi.Length;
        Console.WriteLine($"En büyük {enBuyuk}, en küçük {enKucuk}, toplam {toplam}, ortalama {ortalama:F2}");

        //iki uçtan ters çevir

        for(int sol=0, sag=dizi.Length - 1; sol<sag;sol++,sag--)
        {
            int gecici= dizi[sol];
            dizi[sol]=dizi[sag];
            dizi[sag]=gecici;
        }
        Console.WriteLine(string.Join(",",dizi));
         try
        {
            Console.WriteLine(dizi[dizi.Length]);   
        }
        catch (IndexOutOfRangeException e)
        {
            Console.WriteLine($"Hata yakalandı: {e.Message}");
        }

    }
}

// Yardımcı tipleri (class, record, interface, enum) buraya, sınıfın dışına yaz.
/*

Şunu kodla
Bir int dizisinde en büyük ve en küçük elemanı, toplamı ve ortalamayı hazır metot kullanmadan tek döngüyle bul. Diziyi yeni bir dizi oluşturmadan, iki uçtan yer değiştirerek ters çevir. 
Son olarak dizinin uzunluğunu aşan bir indekse erişip hatayı gör, sonra try/catch ile yakala.
Çıktıda görmen gereken
En büyük, en küçük, toplam ve ortalama doğru
Dizi yerinde ters çevrilir
IndexOutOfRangeException yakalanır, program çökmez*/