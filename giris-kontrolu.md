# Geçersiz saat ve yaş sonrası satış

Test edilen dal `bilet-gelistirmeleri`. Yeni oturumda menüden 1 (Bilet sat) ve salon 1 seçildi.

| Giriş | Beklenen davranış | Gözlenen sonuç |
| --- | --- | --- |
| Seans 25:00 | Geçersiz saati reddet | “00:00 ile 23:59 arasında bir saat girin.” uyarısından sonra seans yeniden soruldu. |
| 09:05, 1 kişi, Ada, yaş -1 | Negatif yaşı reddet | “0 ile 120 arasında tam sayı girin.” uyarısından sonra yaş yeniden soruldu. |
| Yaş 11 | Satışı tek biletle tamamla | #001 Ada S1-09:05, 80,00 TL |

200 TL tam fiyat üzerinden önce %50 çocuk indirimi, ardından kalan 100 TL üzerinden %20 sabah indirimi uygulandığında 80 TL beklenir. Visual Studio’da Fiyat metodunun dönüş satırında fiyat 80,0000 olarak görüldü. Konsoldaki satış toplamı da 80,00 TL oldu.
