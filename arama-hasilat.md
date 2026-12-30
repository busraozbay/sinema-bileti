# Aynı isimle iki satış ve salon hasılatı

Test edilen dal `bilet-gelistirmeleri`. Aynı oturumda aşağıdaki iki satış yapıldı.

| Bilet | Ad | Salon | Saat | Yaş | Tutar |
| --- | --- | --- | --- | ---: | ---: |
| #001 | Ada | S1 | 09:05 | 11 | 80 TL |
| #002 | Ada | S2 | 11:30 | 60 | 200 TL |

İkinci satışta yaş tam 60 ve seans tam 11:30 olduğu için iki indirim de uygulanmamalı. Visual Studio ve satış ekranında fiyat 200 TL olarak görüldü.

1. Menüden 2 seçilip Ada arandığında #001 ve #002 birlikte listelendi. Program “2 bilet bulundu.” yazdı.
2. Menüden 3 seçildiğinde S1 için 1 bilet ve 80 TL, S2 için 1 bilet ve 200 TL gösterildi. S3 için 0 bilet ve 0 TL ile satış olmadığı bilgisi görüntülendi.
3. En yüksek hasılat S2 için 200 TL olarak gösterildi. İzleyici sayısı 2 ve genel toplam 280 TL çıktı. Bu değerler iki satışın adedi ve toplamıyla uyumlu.
