Write-Host "Fixed version aktif ediliyor..." -ForegroundColor Green
Copy-Item ".\FixedVersion\Core\Product.cs" ".\Core\Product.cs" -Force
Copy-Item ".\FixedVersion\Core\Cart.cs" ".\Core\Cart.cs" -Force
Copy-Item ".\FixedVersion\Core\OrderService.cs" ".\Core\OrderService.cs" -Force
Write-Host "Fixed version aktif edildi. Şimdi 'dotnet test' komutunu çalıştırın." -ForegroundColor Green
