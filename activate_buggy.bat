@echo off
echo ========================================
echo BUGGY VERSION AKTIF EDILIYOR
echo ========================================
copy /Y BuggyVersion\Core\Product.cs Core\Product.cs
copy /Y BuggyVersion\Core\Cart.cs Core\Cart.cs
copy /Y BuggyVersion\Core\OrderService.cs Core\OrderService.cs

REM Eski derleme cache dosyalari temizlenir. Aksi halde dotnet test eski DLL'i kullanabilir.
if exist bin rmdir /S /Q bin
if exist obj rmdir /S /Q obj
if exist Tests\bin rmdir /S /Q Tests\bin
if exist Tests\obj rmdir /S /Q Tests\obj

echo.
echo Buggy version aktif edildi.
echo Asagida Core dosyalarindaki BUG satirlari gorunmelidir:
findstr /N /C:"BUG" Core\Cart.cs Core\OrderService.cs
echo.
echo Simdi su komutu calistirin:
echo dotnet test
echo.
