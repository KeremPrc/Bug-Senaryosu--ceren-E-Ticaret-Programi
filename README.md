# ECommerceApp - C# NUnit Test Ödevi

Bu proje, basit bir e-ticaret sisteminin C# ile modellenmesi ve NUnit kullanılarak test edilmesi amacıyla hazırlanmıştır.

Projede kullanıcı şu akışı gerçekleştirir:

1. Ürün seçer.
2. Ürünü sepete ekler.
3. Sipariş oluşturur.
4. Ödeme yapar.

Ödev gereksinimine uygun olarak projede şu test türleri bulunmaktadır:

- Unit Test / White Box Test
- Black Box Test
- Gray Box Test
- Integration Test

Ayrıca projede bilerek hatalı yazılmış kodlar da bulunmaktadır. Böylece testlerin bu hataları nasıl yakaladığı sunumda gösterilebilir.

---

## 1. Proje Dosya Yapısı

```text
ECommerceApp_TESLIM/
 ├── Core/
 │    ├── Product.cs
 │    ├── Cart.cs
 │    └── OrderService.cs
 │
 ├── Tests/
 │    ├── UnitTests/
 │    │    ├── CartWhiteBoxTests.cs
 │    │    ├── CartBlackBoxTests.cs
 │    │    └── OrderGrayBoxTests.cs
 │    │
 │    ├── IntegrationTests/
 │    │    └── OrderIntegrationTests.cs
 │    │
 │    └── ECommerceApp.Tests.csproj
 │
 ├── FixedVersion/
 │    └── Core/
 │         ├── Product.cs
 │         ├── Cart.cs
 │         └── OrderService.cs
 │
 ├── BuggyVersion/
 │    └── Core/
 │         ├── Product.cs
 │         ├── Cart.cs
 │         └── OrderService.cs
 │
 ├── Documentation/
 │    ├── TestSenaryolari.md
 │    ├── OdevRaporu.md
 │    └── Report.md
 │
 ├── Scripts/
 │    ├── Activate-BuggyVersion.ps1
 │    └── Activate-FixedVersion.ps1
 │
 ├── activate_buggy.bat
 ├── activate_fixed.bat
 ├── ECommerceApp.csproj
 ├── ECommerceApp.sln
 ├── Program.cs
 └── README.md
```

---

## 2. Kullanılan Teknolojiler

- C#
- .NET 8
- NUnit
- NUnit3TestAdapter
- Microsoft.NET.Test.Sdk
- Console Application

---

## 3. Kurulum

Bilgisayarda .NET SDK kurulu olmalıdır.

Kontrol için terminal veya PowerShell açıp şunu yazın:

```powershell
dotnet --version
```

Sürüm numarası geliyorsa .NET kurulu demektir. Kurulu değilse .NET 8 SDK kurulmalıdır.

---

## 4. Projeyi Çalıştırma

PowerShell veya terminal ile proje klasörüne girin:

```powershell
cd C:\Users\USER\Desktop\ECommerceApp_TESLIM
```

Paketleri geri yükleyin:

```powershell
dotnet restore
```

Projeyi derleyin:

```powershell
dotnet build
```

Ana uygulamayı çalıştırın:

```powershell
dotnet run --project ECommerceApp.csproj
```

Beklenen örnek çıktı:

```text
ECommerceApp demo started.
Sepetteki ürün adedi: 3
Toplam tutar: 26000 TL
Sipariş oluşturuldu mu? True
Ödeme başarılı mı? True
Sipariş durumu: Paid
```

Bu çıktı, örnek kullanıcı akışının çalıştığını gösterir.

---

## 5. Testleri Çalıştırma

Testleri çalıştırmak için:

```powershell
dotnet test
```

Düzeltilmiş sürümde beklenen sonuç:

```text
Başarılı! - Başarısız: 0, Başarılı: 16, Atlanan: 0, Toplam: 16
```

Bu sonuç, tüm testlerin geçtiğini gösterir.

---

## 6. Bugları Gösterme

Projede iki sürüm vardır:

| Klasör | Açıklama |
|---|---|
| `FixedVersion` | Hataları düzeltilmiş çalışan sürüm |
| `BuggyVersion` | Bilerek hata bırakılmış sürüm |

Ana uygulama her zaman `Core` klasöründeki dosyaları kullanır. Bu yüzden bugları göstermek için `BuggyVersion/Core` dosyalarını `Core` klasörüne kopyalamak gerekir.

### 6.1. Buggy sürümü aktif etme

Kolay yöntem:

```powershell
.\activate_buggy.bat
```

veya PowerShell scripti ile:

```powershell
.\Scripts\Activate-BuggyVersion.ps1
```

Sonra testleri çalıştırın:

```powershell
dotnet test
```

Buggy sürümde beklenen sonuç yaklaşık olarak şöyledir:

```text
Başarısız: 8
Başarılı: 8
Toplam: 16
```

Bu başarısız testler, sistemdeki bugların testler tarafından yakalandığını gösterir.

### 6.2. Fixed sürüme geri dönme

```powershell
.\activate_fixed.bat
```

veya:

```powershell
.\Scripts\Activate-FixedVersion.ps1
```

Sonra yeniden testleri çalıştırın:

```powershell
dotnet test
```

Tekrar beklenen sonuç:

```text
Başarısız: 0
Başarılı: 16
Toplam: 16
```

---

## 7. Test Senaryoları Özeti

Projede toplam 16 test case vardır.

| No | Test Adı | Test Türü | Amaç | Fixed Sonuç | Buggy Sonuç |
|---|---|---|---|---|---|
| 1 | AddProduct_WhenValidProductAndQuantityOne_ShouldAddProductToCart | White Box | Geçerli ürün ekleme | Pass | Pass |
| 2 | AddProduct_WhenQuantityTwo_ShouldAddTwoProductsToCart | White Box | Döngü ile 2 ürün ekleme | Pass | Pass |
| 3 | AddProduct_WhenQuantityZero_ShouldThrowException | White Box | 0 adet ürün engellenmeli | Pass | Fail |
| 4 | AddProduct_WhenQuantityNegative_ShouldThrowException | White Box | Negatif adet ürün engellenmeli | Pass | Fail |
| 5 | AddProduct_WhenQuantityGreaterThanStock_ShouldThrowException | Black Box | Stoktan fazla ekleme engellenmeli | Pass | Fail |
| 6 | GetTotalPrice_WhenCartHasMultipleProducts_ShouldReturnCorrectTotal | Black Box | Toplam fiyat doğru hesaplanmalı | Pass | Fail |
| 7 | RemoveProduct_WhenProductExists_ShouldRemoveProductFromCart | Black Box | Sepetten ürün çıkarma | Pass | Pass |
| 8 | GetTotalPrice_WhenCartIsEmpty_ShouldReturnZero | Black Box | Boş sepet toplamı 0 olmalı | Pass | Pass |
| 9 | CreateOrder_WhenCartIsEmpty_ShouldReturnFalse | Gray Box | Boş sepetle sipariş oluşmamalı | Pass | Fail |
| 10 | CreateOrder_WhenCartHasProduct_ShouldReturnTrue | Gray Box | Dolu sepetle sipariş oluşmalı | Pass | Pass |
| 11 | Pay_WhenAmountIsPositive_ShouldReturnTrue | Gray Box | Pozitif ödeme başarılı olmalı | Pass | Pass |
| 12 | Pay_WhenAmountIsNegative_ShouldReturnFalse | Gray Box | Negatif ödeme reddedilmeli | Pass | Fail |
| 13 | GetOrderStatus_WhenPaymentIsSuccessful_ShouldReturnPaid | Gray Box | Ödenmiş sipariş durumu Paid olmalı | Pass | Pass |
| 14 | FullOrderProcess_WhenValidCartAndPayment_ShouldCompleteSuccessfully | Integration | Tam sipariş akışı doğru çalışmalı | Pass | Fail |
| 15 | FullOrderProcess_WhenCartIsEmpty_ShouldNotCreateOrder | Integration | Boş sepetle tam süreç başarısız olmalı | Pass | Fail |
| 16 | FullOrderProcess_WhenPaymentAmountIsNegative_ShouldFailPayment | Integration | Negatif ödeme entegrasyon senaryosu | Pass | Pass |

Ödev gereksiniminde minimum 10 test case istenmiştir. Bu projede 16 test case hazırlanmıştır.

---

## 8. Bilerek Eklenen Buglar

| Bug No | Dosya | Hatalı Davranış | Yakalanan Testler |
|---|---|---|---|
| BUG 1 | `Cart.cs` | 0 veya negatif adet ürün eklenebiliyor | Test 3, Test 4 |
| BUG 2 | `Cart.cs` | Stoktan fazla ürün eklenebiliyor | Test 5 |
| BUG 3 | `Cart.cs` | Toplam fiyat yanlış hesaplanıyor | Test 6, Test 14 |
| BUG 4 | `OrderService.cs` | Boş sepetle sipariş oluşturulabiliyor | Test 9, Test 15 |
| BUG 5 | `OrderService.cs` | Negatif ödeme kabul edilebiliyor | Test 12 |

---

## 9. Sunumda Gösterilecek Komut Sırası

### Aşama 1: Fixed sürümü göster

```powershell
.\activate_fixed.bat
dotnet test
```

Beklenen: 16 test başarılı.

### Aşama 2: Buggy sürümü aktif et

```powershell
.\activate_buggy.bat
dotnet test
```

Beklenen: Bazı testler fail olur. Bu, testlerin bugları yakaladığını gösterir.

### Aşama 3: Fixed sürüme geri dön

```powershell
.\activate_fixed.bat
dotnet test
```

Beklenen: 16 test tekrar başarılı olur.

---

## 10. Rapor Dosyaları

Ödev tesliminde özellikle şu dosyalar önemlidir:

- `README.md`
- `Documentation/TestSenaryolari.md`
- `Documentation/OdevRaporu.md`
- `Documentation/Report.md`

`Documentation/Report.md` dosyasında özellikle hangi testlerin fail olduğu ve neden fail olduğu açıklanmıştır.

---

## Buggy sürüm aktif edildiği halde testler fail olmuyorsa

Böyle bir durumda eski derlenmiş `bin` / `obj` klasörleri kullanılıyor olabilir. Güncel `activate_buggy.bat` ve `activate_fixed.bat` dosyaları bu klasörleri otomatik temizler.

Yine de manuel yapmak istersen:

```powershell
.\activate_buggy.bat
dotnet clean
dotnet test
```

BuggyVersion aktifken beklenen sonuç bazı testlerin fail olmasıdır. FixedVersion aktifken beklenen sonuç 16 testin tamamının başarılı olmasıdır.
