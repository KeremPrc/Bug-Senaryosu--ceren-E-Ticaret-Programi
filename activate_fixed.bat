@echo off
echo ========================================
echo FIXED VERSION AKTIF EDILIYOR
echo ========================================
copy /Y FixedVersion\Core\Product.cs Core\Product.cs
copy /Y FixedVersion\Core\Cart.cs Core\Cart.cs
copy /Y FixedVersion\Core\OrderService.cs Core\OrderService.cs

REM Eski derleme cache dosyalari temizlenir.
if exist bin rmdir /S /Q bin
if exist obj rmdir /S /Q obj
if exist Tests\bin rmdir /S /Q Tests\bin
if exist Tests\obj rmdir /S /Q Tests\obj

echo.
echo Fixed version aktif edildi.
echo Core dosyalarinda BUG satiri gorunmemelidir:
findstr /N /C:"BUG" Core\Cart.cs Core\OrderService.cs
echo.
echo Simdi su komutu calistirin:
echo dotnet test
echo.
