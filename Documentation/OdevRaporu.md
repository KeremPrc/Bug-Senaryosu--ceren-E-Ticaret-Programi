# ECommerceApp - Ödev Raporu

## Proje Konusu

Bu projede C# kullanılarak basit bir e-ticaret sistemi geliştirilmiştir. Sistem kullanıcıların ürün seçmesini, sepete eklemesini, sipariş oluşturmasını ve ödeme yapmasını simüle eder.

## Kullanılan Teknolojiler

- C#
- .NET 8
- NUnit
- Console Application

## Sınıflar

### Product

Ürün bilgilerini tutar. Ürün Id, Name, Price ve Stock alanlarına sahiptir.

### Cart

Sepet işlemlerinden sorumludur. Ürün ekleme, ürün çıkarma, toplam fiyat hesaplama ve sepet temizleme görevlerini üstlenir.

### OrderService

Sipariş oluşturma, ödeme yapma ve sipariş durumunu belirleme işlemlerinden sorumludur.

## Test Türleri

### Unit Test / White Box

Kodun iç işleyişi dikkate alınarak yapılan testlerdir. Bu projede özellikle `Cart.AddProduct` metodunun davranışı test edilmiştir.

### Black Box Test

Kodun iç yapısına bakmadan, giriş ve çıkış davranışlarını kontrol eden testlerdir. Stok kontrolü ve toplam fiyat hesaplama gibi kullanıcı açısından görünen davranışlar test edilmiştir.

### Gray Box Test

Sistemin bazı iş kuralları bilinerek yapılan testlerdir. Boş sepetle sipariş oluşturulmaması ve negatif ödeme kabul edilmemesi gibi kurallar test edilmiştir.

### Integration Test

Birden fazla sınıfın birlikte çalışması test edilmiştir. Product, Cart ve OrderService sınıfları bir arada kullanılarak tam sipariş akışı test edilmiştir.

## Test Sayısı

Toplam 16 test case hazırlanmıştır. Ödevde minimum 10 test case istendiği için bu şart karşılanmıştır.

## Bugların Gösterimi

Proje içerisinde iki farklı sürüm vardır:

- `FixedVersion`: Hataları düzeltilmiş sürüm
- `BuggyVersion`: Bilerek hatalı yazılmış sürüm

Buggy sürümü aktif etmek için:

```powershell
.\activate_buggy.bat
dotnet test
```

Fixed sürüme dönmek için:

```powershell
.\activate_fixed.bat
dotnet test
```

## Hangi Testler Fail ve Neden?

Bu sorunun ayrıntılı cevabı `Documentation/Report.md` dosyasında verilmiştir.

## Sonuç

Bu projede NUnit testleri sayesinde e-ticaret sistemindeki hatalı davranışlar tespit edilmiştir. Fixed sürümde 16 testin tamamı başarılı olurken, Buggy sürümde 8 test fail vererek sistemdeki bugları göstermektedir.
