using System;
using System.Globalization;

class Program
{
    const decimal TamFiyat = 200m;
    const int Kapasite = 500;
    static string[] adlar = new string[Kapasite];
    static string[] kodlar = new string[Kapasite];
    static decimal[] tutarlar = new decimal[Kapasite];
    static int adet = 0;

    static string Oku(string soru)
    {
        while (true)
        {
            Console.Write(soru + " > ");
            string cevap = Console.ReadLine();
            if (cevap == null) Environment.Exit(0);
            if (cevap.Trim().Length > 0) return cevap.Trim();
            Console.WriteLine("Boş bırakılamaz.");
        }
    }

    static int Sayi(string soru, int alt, int ust)
    {
        int n;
        while (!int.TryParse(Oku(soru), out n) || n < alt || n > ust)
            Console.WriteLine("{0} ile {1} arasında tam sayı girin.", alt, ust);
        return n;
    }

    static decimal Fiyat(int yas, TimeSpan saat)
    {
        decimal fiyat = TamFiyat;
        if (yas < 12) fiyat *= 0.50m;
        else if (yas > 60) fiyat *= 0.75m;
        // Sabah indirimi yaş indiriminden kalan tutara uygulanır.
        if (saat < new TimeSpan(11, 30, 0)) fiyat *= 0.80m;
        return Math.Round(fiyat, 2);
    }

    // [ilk, son) aralığını toplar. Boş aralıkta durur.
    static decimal Toplam(int ilk, int son)
    {
        if (ilk >= son) return 0m;
        return (iptal[ilk] ? 0m : tutarlar[ilk]) + Toplam(ilk + 1, son);
    }

    static void Bilet(int i)
    {
        Console.WriteLine("#{0:D3}  {1}  {2}  {3:F2} TL", i+1, adlar[i], kodlar[i], tutarlar[i]);
    }

    // İptal edilen biletin numarası başka bir kişiye verilmez.
    static bool[] iptal = new bool[Kapasite];

    static string AdOku(int sira)
    {
        while (true)
        {
            string ad = Oku(sira + ". izleyicinin adı").Normalize();
            if (System.Text.RegularExpressions.Regex.IsMatch(ad,
                @"^\p{L}[\p{L}\p{M}]*(?:[ '’\-]+\p{L}[\p{L}\p{M}]*)*$"))
                return ad;
            Console.WriteLine("Geçersiz ad. Örnek: Ayşe Yılmaz");
        }
    }

    static void Iptal()
    {
        string kod = Oku("İptal edilecek bilet (ör. #001)");
        int no;
        if (kod.StartsWith("#")) kod = kod.Substring(1);
        if (!int.TryParse(kod, NumberStyles.None, CultureInfo.InvariantCulture, out no)
            || no < 1 || no > adet)
        {
            Console.WriteLine("Bilet bulunamadı.");
            return;
        }
        int i = no - 1;
        if (iptal[i])
        {
            Console.WriteLine("Bu bilet zaten iptal edilmiş.");
            return;
        }
        Bilet(i);
        if (Sayi("İptal edilsin mi? 1 Evet, 0 Hayır", 0, 1) == 0) return;
        iptal[i] = true;
        Console.WriteLine("#{0:D3} iptal edildi. İade tutarı {1:F2} TL", no, tutarlar[i]);
    }

    static void Satis()
    {
        if (adet == Kapasite) { Console.WriteLine("Kayıt sınırına ulaşıldı."); return; }
        int salon = Sayi("Salon (1-3)", 1, 3);
        TimeSpan saat;
        while (!TimeSpan.TryParseExact(Oku("Seans (ör. 09:45)"), @"hh\:mm",
                                        CultureInfo.InvariantCulture, out saat))
            Console.WriteLine("00:00 ile 23:59 arasında bir saat girin.");
        int kisi = Sayi("Kişi sayısı (1-" + (Kapasite-adet) + ")", 1, Kapasite-adet);
        int ilk = adet;
        for (int i = 1; i <= kisi; i++)
        {
            adlar[adet] = AdOku(i);
            int yas = Sayi("Yaş (0-120)", 0, 120);
            kodlar[adet] = "S" + salon + "-" + saat.ToString(@"hh\:mm");
            tutarlar[adet] = Fiyat(yas, saat);
            Bilet(adet);
            adet++;
        }
        Console.WriteLine("Satış toplamı {0:F2} TL", Toplam(ilk, adet));
    }

    static void Ara()
    {
        string metin = Oku("Ad, seans kodu veya bilet numarası (ör. #001)");
        int bulunan = 0;
        for (int i = 0; i < adet; i++)
        {
            if (iptal[i]) continue;
            if (metin.StartsWith("#", StringComparison.Ordinal)
                ? metin == "#" + (i + 1).ToString("D3")
                : adlar[i].IndexOf(metin, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                kodlar[i].IndexOf(metin, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Bilet(i);
                bulunan++;
            }
        }
        Console.WriteLine("{0} bilet bulundu.", bulunan);
    }

    static void Rapor()
    {
        int aktif = 0;
        decimal enYuksek = 0m;
        string liderler = "";
        foreach (string salon in new string[] {"S1", "S2", "S3"})
        {
            decimal gelir = 0;
            int sayac = 0;
            for (int i = 0; i < adet; i++)
                if (!iptal[i] && kodlar[i].StartsWith(salon + "-"))
                {
                    gelir += tutarlar[i];
                    sayac++;
                }
            aktif += sayac;
            if (gelir > enYuksek)
            {
                enYuksek = gelir;
                liderler = salon;
            }
            else if (gelir > 0 && gelir == enYuksek)
                liderler += ", " + salon;
            Console.WriteLine("{0}   {1} bilet   {2:F2} TL", salon, sayac, gelir);
            if (sayac == 0)
                Console.WriteLine("  Bu salonda henüz satış yok.");
            else
                Console.WriteLine("  Ortalama bilet geliri {0:F2} TL", gelir / sayac);
        }
        if (aktif > 0)
            Console.WriteLine("En yüksek hasılat: {0} ({1:F2} TL)", liderler, enYuksek);
        Console.WriteLine("Toplam izleyici sayısı {0}", aktif);
        Console.WriteLine("Genel toplam {0:F2} TL", Toplam(0, adet));
    }

    static void Main()
    {
        System.Threading.Thread.CurrentThread.CurrentCulture = new CultureInfo("tr-TR");
        Console.WriteLine("PERDE   /   Sinema gişesi    Tam bilet {0} TL", TamFiyat);
        Console.WriteLine("12 yaş altı %50, 60 yaş üstü %25, 11:30 öncesi ek %20 indirim.");
        while (true)
        {
            Console.WriteLine("\n1  Bilet sat    2  Bilet ara    3  Hasılat    4  Bilet iptal    0  Çıkış");
            switch (Sayi("Seçim", 0, 4))
            {
                case 1: Satis(); break;
                case 2: Ara(); break;
                case 3: Rapor(); break;
                case 4: Iptal(); break;
                case 0: return;
            }
        }
    }
}
