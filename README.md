# Perde — Sinema bileti fiyatlandırma ve seans satış sistemi

BLI 1117, Konu 6. Visual Studio'da .NET masaüstü geliştirme ve .NET Framework 4.8 hedefleme paketiyle Sinema.sln dosyasını açın. F5 ile başlatın.

1. Bilet sat seçeneğinde salonu (1–3), saati (SS:dd, örneğin 09:05), kişi sayısını ve her izleyicinin adını ve yaşını girin.
2. Bilet ara ile adın bir kısmını veya S1-09:05 gibi bir kodu arayın.
3. Hasılat ile her salonun bilet sayısını ve gelirini kontrol edin. 0 ile çıkınca kayıtlar silinir. Bir çalıştırmada en fazla 500 bilet saklanır.

Program.cs içindeki TamFiyat sabiti 200 TL'dir. 12 yaş altına %50, 60 yaş üstüne %25 indirim uygulanır. 11:30 öncesinde kalan tutardan %20 düşülür. Toplam metodu grup ve genel hasılatı özyinelemeli hesaplar.

## Deneme
S1 saat 10:00 için 11, 12 ve 61 yaşlarında üç bilet satın. 80 + 160 + 120 = 360 TL beklenir. S2 saat 11:30 için 60 yaşında bir izleyici ekleyin. Genel toplam 560 TL olmalıdır.

## Çalışma sürümü
Bu kopyada Codex tarafından hazırlanan geliştirmeler bulunur. GitHub ana dalı ve teslim raporu ayrı tutulmuştur.
- Bilet arama menüsünde #002 yazarak ikinci bileti bulabilirsiniz. # ile başlayan sorgular tam numara olarak değerlendirilir.
- Hasılat ekranında satış yapılan her salon için bilet başına ortalama gelir ve tüm salonlar için toplam izleyici sayısı gösterilir.
- Örnekte S1 ortalaması 120 TL, S2 ortalaması 200 TL, toplam 4 izleyici ve 560 TL beklenir. S3 için satış yoktur.
- Windows PowerShell ile proje klasöründe .\Test-Perde.ps1 çalıştırılarak temel fiyat ve satış kontrolleri yinelenebilir.

## Yeni yerel sürüm • Codex
Ad girerken rakam veya boş ad kabul edilmez. Harf, boşluk, kısa çizgi ve kesme işareti kullanabilirsiniz.
Menüde 4 ile bilet numarasını girin (#001 veya 1). Bilet gösterilince 1 iptal eder, 0 vazgeçer. İade tutarı bilgilendirme amaçlıdır. İptal edilen kayıt aramaya, izleyici sayısına ya da hasılata katılmaz. Numaralar yeniden kullanılmaz. Oturum sınırı iptaller dahil 500 kayıttır.
Menüde 3 en yüksek gelirli salonu gösterir. Eşitlikte tüm liderler listelenir. Satış yoksa lider gösterilmez.
