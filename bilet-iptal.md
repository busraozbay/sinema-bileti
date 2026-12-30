# Bilet iptalinden sonra hasılat kontrolü

**Test edilen dal** — `bilet-gelistirmeleri` (menüde 4 — Bilet iptal).

Amaç, iptal edilen biletin ücretinin ve izleyicisinin toplamdan düşüldüğünü, diğer salondaki satışın korunduğunu kontrol etmek.

## Uygulama adımları

1. Yeni oturumda S1 salonunda 09:05 seansına Ada için 11 yaş girerek bir bilet sat (#001, 80 TL).
2. Aynı oturumda S2 salonunda 11:30 seansına Ada için 60 yaş girerek bir bilet sat (#002, 200 TL).
3. Menüden 3 ile hasılatı kontrol et.
4. Menüden 4 seç, `#001` gir ve 1 (Evet) ile onayla.
5. Menüden tekrar 3 seç ve iki raporu karşılaştır.

## Gözlenen sonuçlar

Program “#001 iptal edildi. İade tutarı 80,00 TL” mesajını gösterdi.

| Ölçüm | İptal öncesi | İptal sonrası |
| --- | ---: | ---: |
| S1 | 1 bilet / 80 TL | 0 bilet / 0 TL |
| S2 | 1 bilet / 200 TL | 1 bilet / 200 TL |
| S3 | 0 bilet / 0 TL | 0 bilet / 0 TL |
| Toplam izleyici | 2 | 1 |
| Genel hasılat | 280 TL | 200 TL |

**Sonuç** — Test geçti. Hasılat tam olarak iade tutarı kadar azaldı (280 − 80 = 200 TL). Aynı isimle satılan diğer biletin bulunduğu S2 salonunun geliri ve bilet sayısı değişmedi.
