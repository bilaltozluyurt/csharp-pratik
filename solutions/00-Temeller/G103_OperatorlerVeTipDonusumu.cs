// Görev 103 · Operatörler ve tip dönüşümü
// Çalıştır: dotnet run --project solutions -- 103
// Ek using'leri namespace satırının üstüne yaz.

namespace Pratik.Gorev103;

public static class G103_OperatorlerVeTipDonusumu
{
    public static void Run()
    {
        int sayi = 81;
        Console.WriteLine($"{sayi} çift mi tek mi?   {(sayi % 2 == 0 ? "ÇİFT " : "TEK ")}");       
        Console.WriteLine(7/2); 
        Console.WriteLine(7/2.0);
        /*Bir değişken üzerinde ++ ve += kullan. Sonra "42", "3,5" ve "abc" metinlerini int.TryParse ile sayıya çevirmeyi dene ve her biri için başarılı olup olmadığını yazdır.*/
        int a = 5;
        a++;
        a += 10;
        Console.WriteLine($"a: {a}");

        string st1= "42";
        string st2= "3,5";
        string st3= "abc";
        
        
        if (int.TryParse(st1, out int result1))
        Console.WriteLine($"'{st1}' -> {result1}");
            else 
        Console.WriteLine($"'{st1}' -> Dönüştürülemedi");
        if(int.TryParse(st2,out int result2))
        Console.WriteLine($"'{st2}' -> {result2}");
            else
        Console.WriteLine($"'{st2}' -> Dönüştürülemedi");

        if (int.TryParse(st3, out int result3))
        Console.WriteLine($"'{st3}' -> {result3}");
            else    
        Console.WriteLine($"'{st3}' -> Dönüştürülemedi");

        
    }
}

// Yardımcı tipleri (class, record, interface, enum) buraya, sınıfın dışına yaz.
