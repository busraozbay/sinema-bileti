# Perde — Sinema bileti fiyatlandırma ve seans satış sistemi

BLI 1117, Konu 6. Visual Studio'da .NET masaüstü geliştirme ve .NET Framework 4.8 hedefleme paketiyle Sinema.sln dosyasını açın. F5 ile başlatın.

1. Bilet sat seçeneğinde salonu (1–3), saati (SS:dd, örneğin 09:05), kişi sayısını ve her izleyicinin adını ve yaşını girin.
2. Bilet ara ile adın bir kısmını veya S1-09:05 gibi bir kodu arayın.
3. Hasılat ile her salonun bilet sayısını ve gelirini kontrol edin. 0 ile çıkınca kayıtlar silinir. Bir çalıştırmada en fazla 500 bilet saklanır.

Program.cs içindeki TamFiyat sabiti 200 TL'dir. 12 yaş altına %50, 60 yaş üstüne %25 indirim uygulanır. 11:30 öncesinde kalan tutardan %20 düşülür. Toplam metodu grup ve genel hasılatı özyinelemeli hesaplar.

## Deneme
S1 saat 10:00 için 11, 12 ve 61 yaşlarında üç bilet satın. 80 + 160 + 120 = 360 TL beklenir. S2 saat 11:30 için 60 yaşında bir izleyici ekleyin. Genel toplam 560 TL olmalıdır.

## Bilet Numarasıyla Arama
Ana menüden 2 numaralı seçeneği seçiyoruz.
Aramak istediğimiz biletin numarasını #001 şeklinde giriyoruz.
Bilet bulunduğunda izleyicinin adı, salonu, seans saati
ve ödediği ücret ekranda gösteriliyor.

## Bilet iptali

Menüden 4 seçip bilet numarasını (#001 gibi) girin. Bilgileri kontrol edin. 1 iptali onaylar, 0 satış kaydını korur. Program iade tutarını gösterir. Gerçek bir ödeme işlemi yapılmaz.

İptal edilen bilet aramada görünmez, izleyici sayısına ve hasılata katılmaz. Numarası tekrar kullanılmaz. İptaller de 500 kayıt sınırına dahildir.
