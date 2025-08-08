using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // Sanatçı listesi
        List<Artist> artists = new List<Artist>
        {
            new Artist { Name = "Ajda Pekkan", Genre = "Pop", DebutYear = 1968, SalesMillion = 20 },
            new Artist { Name = "Sezen Aksu", Genre = "Türk Halk Müziği / Pop", DebutYear = 1971, SalesMillion = 10 },
            new Artist { Name = "Funda Arar", Genre = "Pop", DebutYear = 1999, SalesMillion = 3 },
            new Artist { Name = "Sertab Erener", Genre = "Pop", DebutYear = 1994, SalesMillion = 5 },
            new Artist { Name = "Sıla", Genre = "Pop", DebutYear = 2009, SalesMillion = 3 },
            new Artist { Name = "Serdar Ortaç", Genre = "Pop", DebutYear = 1994, SalesMillion = 10 },
            new Artist { Name = "Tarkan", Genre = "Pop", DebutYear = 1992, SalesMillion = 40 },
            new Artist { Name = "Hande Yener", Genre = "Pop", DebutYear = 2000, SalesMillion = 7 },
            new Artist { Name = "Hadise", Genre = "Pop", DebutYear = 2005, SalesMillion = 1 },
            new Artist { Name = "Gülben Ergen", Genre = "Pop / Türk Halk Müziği", DebutYear = 1997, SalesMillion = 10 },
            new Artist { Name = "Neşet Ertaş", Genre = "Türk Halk Müziği / Türk Sanat Müziği", DebutYear = 1960, SalesMillion = 2 }
        };

        // 1. Adı 'S' ile başlayanlar
        var sBaslayanlar = artists
            .Where(a => a.Name.StartsWith('S'))
            .ToList();

        Console.WriteLine("S ile başlayan sanatçılar:");
        sBaslayanlar.ForEach(a => Console.WriteLine(a.Name));

        // 2. Albüm satışı 10 milyon üzerinde olanlar
        var cokSatanlar = artists
            .Where(a => a.SalesMillion > 10)
            .ToList();

        Console.WriteLine("\nAlbüm satışı 10 milyonun üzerinde olanlar:");
        cokSatanlar.ForEach(a => Console.WriteLine(a.Name));

        // 3. 2000 yılı öncesi çıkış yapmış ve Pop müzik yapanlar
        var eskiVePopcular = artists
            .Where(a => a.DebutYear < 2000 && a.Genre.Contains("Pop"))
            .OrderBy(a => a.DebutYear)
            .ThenBy(a => a.Name)
            .ToList();

        Console.WriteLine("\n2000 öncesi çıkış yapmış Pop sanatçılar:");
        eskiVePopcular.ForEach(a => Console.WriteLine($"{a.Name} - {a.DebutYear}"));

        // 4. En çok albüm satan
        var enCokSatan = artists
            .OrderByDescending(a => a.SalesMillion)
            .First();

        Console.WriteLine($"\nEn çok albüm satan sanatçı: {enCokSatan.Name} - {enCokSatan.SalesMillion} milyon");

        // 5. En eski çıkış yapan
        var enEskiSanatci = artists
            .OrderBy(a => a.DebutYear)
            .First();

        Console.WriteLine($"En eski çıkış yapan sanatçı: {enEskiSanatci.Name} - {enEskiSanatci.DebutYear}");

        // 6. En yeni çıkış yapan
        var enYeniSanatci = artists
            .OrderByDescending(a => a.DebutYear)
            .First();

        Console.WriteLine($"En yeni çıkış yapan sanatçı: {enYeniSanatci.Name} - {enYeniSanatci.DebutYear}");
    }
}
