# ECommerceApp Test Raporu

## 1. Proje Amacı

Bu projede basit bir e-ticaret sistemi geliştirilmiştir. Kullanıcı ürün seçer, ürünü sepete ekler, sipariş oluşturur ve ödeme yapar. Projede NUnit kullanılarak Unit Test, White Box Test, Black Box Test, Gray Box Test ve Integration Test senaryoları hazırlanmıştır.

Projede iki ayrı sürüm vardır:

- `FixedVersion`: Bugları düzeltilmiş çalışan sürüm.
- `BuggyVersion`: Bilerek hata bırakılmış sürüm.

Ana `Core` klasörü aktif sürümdür. `activate_buggy.bat` dosyası çalıştırıldığında hatalı sürüm `Core` klasörüne kopyalanır. `activate_fixed.bat` dosyası çalıştırıldığında düzeltilmiş sürüm tekrar aktif edilir.

---

## 2. Test Case Sayısı

Projede toplam **16 test case** bulunmaktadır. Ödevde minimum 10 test case istendiği için bu şart karşılanmıştır.

Testler şu başlıklara ayrılmıştır:

| Test Grubu | Dosya | Test Sayısı |
|---|---|---:|
| Unit Test / White Box | `CartWhiteBoxTests.cs` | 4 |
| Unit Test / Black Box | `CartBlackBoxTests.cs` | 4 |
| Gray Box Test | `OrderGrayBoxTests.cs` | 5 |
| Integration Test | `OrderIntegrationTests.cs` | 3 |
| **Toplam** |  | **16** |

---

## 3. FixedVersion Test Sonucu

Düzeltilmiş sürüm aktifken çalıştırılan komut:

```powershell
.\activate_fixed.bat
dotnet test
```

Beklenen sonuç:

```text
Başarılı! - Başarısız: 0, Başarılı: 16, Atlanan: 0, Toplam: 16
```

Bu sonuç, düzeltilmiş sistemde tüm testlerin geçtiğini gösterir.

---

## 4. BuggyVersion Test Sonucu

Hatalı sürüm aktifken çalıştırılan komut:

```powershell
.\activate_buggy.bat
dotnet test
```

veya tek komutla:

```powershell
.\run_buggy_tests.bat
```

Beklenen sonuç: Bazı testler başarısız olmalıdır. Bu başarısızlıklar testlerin bugları yakaladığını gösterir.

> Not: `activate_buggy.bat` eski `bin` ve `obj` derleme cache klasörlerini temizler. Böylece `dotnet test` eski derlenmiş DLL dosyalarını kullanmaz.

---

## 5. Hangi Testler Fail Olur ve Neden?

BuggyVersion aktifken aşağıdaki testlerin fail olması beklenir:

| No | Fail Olan Test | Test Türü | Fail Nedeni | Yakalanan Bug |
|---:|---|---|---|---|
| 1 | `AddProduct_WhenQuantityZero_ShouldThrowException` | White Box Unit Test | Sepete 0 adet ürün eklenmeye çalışıldığında hata fırlatılması gerekir. Buggy sürümde `quantity <= 0` kontrolü yoktur. | BUG 1 |
| 2 | `AddProduct_WhenQuantityNegative_ShouldThrowException` | White Box Unit Test | Negatif adetle ürün eklenmesi engellenmelidir. Buggy sürümde negatif adet kontrolü yoktur. | BUG 1 |
| 3 | `AddProduct_WhenQuantityGreaterThanStock_ShouldThrowException` | Black Box Unit Test | Kullanıcı stoktan fazla ürün eklemeye çalışırsa hata verilmelidir. Buggy sürümde stok kontrolü yoktur. | BUG 2 |
| 4 | `GetTotalPrice_WhenCartHasMultipleProducts_ShouldReturnCorrectTotal` | Black Box Unit Test | Sepette birden fazla ürün olduğunda toplam fiyat tüm ürünlerin toplamı olmalıdır. Buggy sürüm yalnızca ilk ürünün fiyatını döndürür. | BUG 3 |
| 5 | `CreateOrder_WhenCartIsEmpty_ShouldReturnFalse` | Gray Box Test | Boş sepetle sipariş oluşturulmamalıdır. Buggy sürüm boş sepette de `true` döndürür. | BUG 4 |
| 6 | `Pay_WhenAmountIsNegative_ShouldReturnFalse` | Gray Box Test | Negatif ödeme kabul edilmemelidir. Buggy sürüm `-50` gibi bazı negatif değerleri kabul eder. | BUG 5 |
| 7 | `FullOrderProcess_WhenValidCartAndPayment_ShouldCompleteSuccessfully` | Integration Test | Entegrasyon akışında toplam fiyat yanlış hesaplandığı için beklenen `26000` yerine hatalı değer döner. | BUG 3 |
| 8 | `FullOrderProcess_WhenCartIsEmpty_ShouldNotCreateOrder` | Integration Test | Boş sepetle sipariş oluşturulmaması gerekir. Buggy sürüm boş sepette de sipariş oluşturur. | BUG 4 |

Bu nedenle BuggyVersion aktifken genellikle **8 test fail**, **8 test pass** sonucu beklenir.

---

## 6. Bilerek Eklenen Buglar

| Bug No | Dosya | Hatalı Davranış | Doğru Davranış |
|---|---|---|---|
| BUG 1 | `Cart.cs` | Sıfır veya negatif adetle ürün ekleme kontrolü yoktur. | `quantity <= 0` ise `ArgumentException` fırlatılmalıdır. |
| BUG 2 | `Cart.cs` | Stoktan fazla ürün sepete eklenebilir. | `quantity > product.Stock` ise `InvalidOperationException` fırlatılmalıdır. |
| BUG 3 | `Cart.cs` | Toplam fiyat sadece ilk ürünün fiyatı olarak hesaplanır. | Sepetteki tüm ürünlerin fiyatları toplanmalıdır. |
| BUG 4 | `OrderService.cs` | Boş sepetle sipariş oluşturulabilir. | Sepet boşsa `false` dönmelidir. |
| BUG 5 | `OrderService.cs` | Bazı negatif ödeme tutarları kabul edilir. | `amount <= 0` ise ödeme başarısız olmalıdır. |

---

## 7. Sonuç

Bu projede 16 adet NUnit test case hazırlanmıştır. FixedVersion aktifken testlerin tamamı başarılı olur. BuggyVersion aktifken belirli testler fail olur ve bu fail sonuçları sistemdeki mantıksal hataları ortaya çıkarır.

Bu yapı sayesinde ödevde istenen şu şartlar karşılanmıştır:

- Minimum 10 test case
- Unit Test
- White Box Test
- Black Box Test
- Gray Box Test
- Integration Test
- Hangi testlerin fail olduğu ve neden fail olduğu açıklaması
- Raporun Markdown dosyası olarak sunulması
