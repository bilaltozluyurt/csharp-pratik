// Görev 107 · String işlemleri
// Çalıştır: dotnet run --project solutions -- 107
// Ek using'leri namespace satırının üstüne yaz.

namespace Pratik.Gorev107;

public static class G107_StringIslemleri
{
    public static void Run()
    {
        string text = "  Türkiye Cumhuriyeti Devleti Laiktir.  ";

        
        string t1 = text.Trim();
        Console.WriteLine($"Trim: [{t1}]");

        
        string[] t2 = t1.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine($"Kelime sayısı: {t2.Length}");

        
        for (int i = 0; i < t2.Length; i++)
        {
            string kelime = t2[i];
            char ilkHarf = char.ToUpper(kelime[0]);
            string kalanKisim = kelime.Substring(1);

            t2[i] = ilkHarf + kalanKisim;
        }

        string sonuc = string.Join(" ", t2);
        Console.WriteLine($"İlk harfler büyük: {sonuc}");

        
        int sayac = 0;
        string sesliHarfler = "aeıioöuüAEIİOÖUÜ";
        foreach (char karakter in t1)
        {
            if (sesliHarfler.Contains(karakter))
            {
                sayac++;
            }
        }

        Console.WriteLine($"Sesli harf sayısı: {sayac}");

        
        string tersMetin = "";
        for (int i = t1.Length - 1; i >= 0; i--)
        {
            tersMetin += t1[i];
        }

        Console.WriteLine($"Ters metin: {tersMetin}");

        
        Console.WriteLine($"kayak palindrom mu? {PalindromMu("kayak")}");
        Console.WriteLine($"kalem palindrom mu? {PalindromMu("kalem")}");

        
        t1.ToUpper();
        Console.WriteLine("Atama yapılmadan:");
        Console.WriteLine($"[{t1}]");

        t1 = t1.ToUpper();
        Console.WriteLine("Atama yapıldıktan sonra:");
        Console.WriteLine($"[{t1}]");
    }

    static bool PalindromMu(string text)
    {
        string temiz = text.ToLower().Replace(" ", "");
        //Kayak olsaydı palindrom olmazdı o yüzden metni eşitliyoruz.

        int sol = 0;
        int sag = temiz.Length - 1;

        while (sol < sag)
        {
            if (temiz[sol] != temiz[sag])
            {
                return false;
            }

            sol++;
            sag--;
        }

        return true;
    }
}

// Yardımcı tipleri (class, record, interface, enum) buraya, sınıfın dışına yaz.
/*
string bir karakter dizisidir: metin.Length uzunluğu, metin[0] ilk karakteri (char) verir. Dizilerde olduğu gibi indeks 0'dan başlar.

Sık kullanılan metotlar:
ToUpper() ve ToLower(), Trim() (baştaki ve sondaki boşlukları siler), Contains("x"), StartsWith, IndexOf (bulamazsa -1 döner), Replace("eski", "yeni"),
Substring(baslangic, uzunluk), Split(' ') (parçalara ayırıp dizi döndürür) ve string.Join(", ", dizi) (parçaları birleştirir).
string değiştirilemez (immutable): metin.ToUpper() metni değiştirmez, büyük harfli yeni bir string döndürür.
 Sonucu kullanmak için bir değişkene atamalısın: metin = metin.ToUpper();. Bu, başlangıçta en sık yapılan hatalardan biridir.
Türkçe metinlerde dikkat: "istanbul".ToUpper() bilgisayarın dil ayarına göre farklı sonuç verebilir (I/İ sorunu). Dilden bağımsız karşılaştırma için string.Equals(a, b, StringComparison.OrdinalIgnoreCase) kullanılır.

Şunu kodla
Bir cümle üzerinde:
 1) baştaki ve sondaki boşlukları temizle,
 2) kelime sayısını bul,
 3) her kelimenin ilk harfini büyük yap,
 4) sesli harfleri say,
 5) cümleyi ters çevir,
 6) bir kelimenin palindrom olup olmadığını kontrol eden bir metot yaz. Ayrıca metin.ToUpper(); yazıp sonucu atamadığında metnin değişmediğini gör.
Çıktıda görmen gereken
Kelime sayısı doğru
Her kelime büyük harfle başlar
'kayak' palindrom, 'kalem' değil
ToUpper sonucu atanmazsa metin aynı kalır

*/