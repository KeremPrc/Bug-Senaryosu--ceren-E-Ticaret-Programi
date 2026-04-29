Write-Host "Buggy version aktif ediliyor..." -ForegroundColor Yellow
Copy-Item ".\BuggyVersion\Core\Product.cs" ".\Core\Product.cs" -Force
Copy-Item ".\BuggyVersion\Core\Cart.cs" ".\Core\Cart.cs" -Force
Copy-Item ".\BuggyVersion\Core\OrderService.cs" ".\Core\OrderService.cs" -Force
Write-Host "Buggy version aktif edildi. Şimdi 'dotnet test' komutunu çalıştırın." -ForegroundColor Yellow
