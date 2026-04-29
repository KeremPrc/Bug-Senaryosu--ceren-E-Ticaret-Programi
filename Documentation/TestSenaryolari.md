# ECommerceApp - Test Senaryoları

Bu dosyada e-ticaret sistemi için hazırlanan test case listesi verilmiştir. Ödevde minimum 10 test case istenmiştir; bu projede toplam 16 test case vardır.

| No | Test Adı | Test Türü | Girdi / Durum | Beklenen Sonuç | Buggy Sürümde Sonuç |
|---|---|---|---|---|---|
| 1 | AddProduct_WhenValidProductAndQuantityOne_ShouldAddProductToCart | Unit / White Box | 1 geçerli ürün, quantity = 1 | Ürün sepete eklenir | Pass |
| 2 | AddProduct_WhenQuantityTwo_ShouldAddTwoProductsToCart | Unit / White Box | 1 geçerli ürün, quantity = 2 | Sepette 2 ürün olur | Pass |
| 3 | AddProduct_WhenQuantityZero_ShouldThrowException | Unit / White Box | quantity = 0 | ArgumentException fırlatılır | Fail |
| 4 | AddProduct_WhenQuantityNegative_ShouldThrowException | Unit / White Box | quantity = -3 | ArgumentException fırlatılır | Fail |
| 5 | AddProduct_WhenQuantityGreaterThanStock_ShouldThrowException | Black Box | Stok 2, eklenmek istenen 5 | InvalidOperationException fırlatılır | Fail |
| 6 | GetTotalPrice_WhenCartHasMultipleProducts_ShouldReturnCorrectTotal | Black Box | 500 TL + 1000 TL ürün | Toplam 1500 TL döner | Fail |
| 7 | RemoveProduct_WhenProductExists_ShouldRemoveProductFromCart | Black Box | Sepette var olan ürün silinir | Sepet ürün sayısı azalır | Pass |
| 8 | GetTotalPrice_WhenCartIsEmpty_ShouldReturnZero | Black Box | Boş sepet | Toplam 0 döner | Pass |
| 9 | CreateOrder_WhenCartIsEmpty_ShouldReturnFalse | Gray Box | Boş sepet | Sipariş oluşturulmaz, false döner | Fail |
| 10 | CreateOrder_WhenCartHasProduct_ShouldReturnTrue | Gray Box | Dolu sepet | Sipariş oluşturulur, true döner | Pass |
| 11 | Pay_WhenAmountIsPositive_ShouldReturnTrue | Gray Box | amount = 25000 | Ödeme başarılı olur | Pass |
| 12 | Pay_WhenAmountIsNegative_ShouldReturnFalse | Gray Box | amount = -50 | Ödeme başarısız olur | Fail |
| 13 | GetOrderStatus_WhenPaymentIsSuccessful_ShouldReturnPaid | Gray Box | isPaid = true | Paid döner | Pass |
| 14 | FullOrderProcess_WhenValidCartAndPayment_ShouldCompleteSuccessfully | Integration | Laptop + Mouse sipariş akışı | Tüm süreç başarılı olur | Fail |
| 15 | FullOrderProcess_WhenCartIsEmpty_ShouldNotCreateOrder | Integration | Boş sepet sipariş akışı | Sipariş oluşturulmaz | Fail |
| 16 | FullOrderProcess_WhenPaymentAmountIsNegative_ShouldFailPayment | Integration | amount = -200 | Ödeme başarısız olur | Pass |

## Kısa Değerlendirme

Buggy sürüm aktif edildiğinde fail olan testler, sistemdeki bilinçli hataları yakalar. Fixed sürüm aktif edildiğinde aynı testlerin tamamı başarılı olur.
