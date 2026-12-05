YİĞİT ŞEHİR SÜRÜŞÜ 3D — UNITY GARAGE EDITION
Unity Editor: 2022.3.62f1 LTS

AÇMA:
1) ZIP'i çıkartın.
2) Unity Hub > Add/Open > bu klasörü seçin.
3) Package Manager, glTFast paketini indirip kuracaktır (internet gerekir).
4) Açılışta GameBootstrap sahneyi ve 3D showroom'u kodla oluşturur.
5) Play'e basın.

Araçlar Assets/StreamingAssets/Vehicles içindeki gerçek GLB dosyalarıdır:
- Bugatti_Chiron.glb
- BMW_330i.glb

Garaj: araç seçimi, dokunmatik/yatay sürükleme ile kamera döndürme, +/- yakınlaştırma.
Sürüşe Başla: uzun şehir yolu, gaz/fren/sol/sağ, tampon/İç/Dış kamera, garaja dönüş.

ÖNEMLİ SINIRLAR:
- GLB modelleri dış kaynaklı dosyalar olarak aynen eklenmiştir; Unity glTFast paketi ile oyun çalışırken yüklenir.
- İç kamera, modelin gerçek kokpit geometrisi mevcutsa kokpite yakın konumdan görünüm sağlar; GLB'de kokpit modeli yoksa gerçek direksiyon/kabin kendiliğinden oluşmaz.
- Model tekerlek animasyonu, GLB içindeki wheel/tire/rim isimli düğümleri döndürmeyi dener. İsimlendirme farklıysa tekerlekler otomatik bulunmayabilir.
- Bu ortamda Unity Editor/Android Build çalıştırılamadı; bu nedenle APK veya cihazda test edildiği iddia edilmez.
