// Görev 109 · List ve Dictionary temelleri
// Çalıştır: dotnet run --project solutions -- 109
// Ek using'leri namespace satırının üstüne yaz.

using Microsoft.EntityFrameworkCore.Query.Internal;

namespace Pratik.Gorev109;

public static class G109_ListVeDictionaryTemelleri
{
    public static void Run()
    {
        List<string> alisverisListesi = new List<string>();
        // Listeye eleman ekleme
        alisverisListesi.Add("Elma");
        alisverisListesi.Add("Armut");
        alisverisListesi.Add("Muz");
        alisverisListesi.Add("Portakal");
        Console.WriteLine($"Alışveriş Listesi: {string.Join(", ", alisverisListesi)}");

       
        // Listeden eleman silme
        alisverisListesi.Remove("Muz");
        // Listede eleman kontrolü  
        
        if(alisverisListesi.Contains("Muz"))
        {
            Console.WriteLine("Muz listede var.");
        }
        else
        {
            Console.WriteLine("Muz listede yok.");
        }
        // Listeyi alfabetik sıraya göre sıralama
        alisverisListesi.Sort();
        Console.WriteLine("Alfabetik Sıralama:");
        Console.WriteLine($"Liste: {string.Join(", ", alisverisListesi)}");
        // Listeyi numaralı yazdırma    

        Console.WriteLine("Numaralı Liste:");
        for(int i = 0; i < alisverisListesi.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {alisverisListesi[i]}");
        }

        // Cümledeki kelimelerin sayısını sayma
        string cumle = "Bir elma bir armut bir muz bir portakal";
        cumle = cumle.ToLower(); // Büyük/küçük harf duyarlılığını önlemek için küçük harfe çevir
        Dictionary<string, int> sozcukSayaci = new Dictionary<string, int>();
        Console.WriteLine("Kelime Sayacı:");
        
        foreach (string kelime in cumle.Split(' '))
        {
            if (sozcukSayaci.ContainsKey(kelime))
            {
                sozcukSayaci[kelime]++;
            }
            else
            {
                sozcukSayaci[kelime] = 1;
            }
        }
        foreach (var kvp in sozcukSayaci)
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        }
        
        
        
    }
}

// Yardımcı tipleri (class, record, interface, enum) buraya, sınıfın dışına yaz.
/*
*Bir alışveriş listesi (List<string>) oluştur: +
*dört ürün ekle, birini sil, +
*bir ürünün listede olup olmadığını kontrol et, +
*alfabetik sırala ve numaralı yazdır. 
*Sonra bir cümlede her kelimenin kaç kez geçtiğini Dictionary<string, int> ile say ve sonucu yazdır.

****Çıktıda görmen gereken****
*Liste alfabetik sırada ve numaralı yazılır
*Silinen ürün listede yok
*Tekrar eden kelimelerin sayısı doğru (ör. bir: 3)*/