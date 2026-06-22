# Tải ảnh đồ thể thao vào wwwroot
$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectRoot = Split-Path -Parent $scriptPath
$productsPath = Join-Path $projectRoot "wwwroot\media\products"
$imagesPath = Join-Path $projectRoot "wwwroot\images"

New-Item -ItemType Directory -Path $productsPath -Force | Out-Null
New-Item -ItemType Directory -Path $imagesPath -Force | Out-Null

$productImages = @{
    "nike-airmax.jpg"          = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=600&q=80"
    "adidas-shirt.jpg"         = "https://images.unsplash.com/photo-1556821840-3a63f95609a7?w=600&q=80"
    "adidas-ultraboost.jpg"    = "https://images.unsplash.com/photo-1606107557195-0e29a4b5b4aa?w=600&q=80"
    "nike-shorts.jpg"          = "https://images.unsplash.com/photo-1591195853828-11db59a44f6b?w=600&q=80"
    "nike-ball.jpg"            = "https://images.unsplash.com/photo-1614632537424-1d4652dea8a0?w=600&q=80"
    "puma-shoes.jpg"           = "https://images.unsplash.com/photo-1608231387042-66d1773070a5?w=600&q=80"
    "yonex-racket.jpg"         = "https://images.unsplash.com/photo-1626224583764-f87db24ac4ea?w=600&q=80"
    "under-armour-bag.jpg"     = "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=600&q=80"
    "boxing-gloves.jpg"        = "https://images.unsplash.com/photo-1594736797933-d0401ba2fe65?w=600&q=80"
    "basketball.jpg"           = "https://images.unsplash.com/photo-1546519638-68e109498ffc?w=600&q=80"
    "nike-pro-shirt.jpg"       = "https://images.unsplash.com/photo-1571019614242-c5c5dee9f50b?w=600&q=80"
    "adidas-running.jpg"       = "https://images.unsplash.com/photo-1460353581641-37baddab0fa2?w=600&q=80"
    "nike-jordan.jpg"          = "https://images.unsplash.com/photo-1600269452121-4f2416e55c28?w=600&q=80"
    "real-madrid-jersey.jpg"   = "https://images.unsplash.com/photo-1574629810360-7efbbe195018?w=600&q=80"
    "asics-running.jpg"        = "https://images.unsplash.com/photo-1595950653106-6c9ebd614d3a?w=600&q=80"
    "hydro-flask.jpg"          = "https://images.unsplash.com/photo-1602143407151-7111542de6e8?w=600&q=80"
    "jump-rope.jpg"            = "https://images.unsplash.com/photo-1518611012118-696072aa579a?w=600&q=80"
    "tennis-skirt.jpg"         = "https://images.unsplash.com/photo-1599581196355-5d914ad1d5c7?w=600&q=80"
}

$bannerImages = @{
    "sport-hero.jpg"       = "https://images.unsplash.com/photo-1517836357463-d25dfeac3438?w=800&q=80"
    "sport-banner1.jpg"    = "https://images.unsplash.com/photo-1571902943202-507ec2618e8f?w=1200&q=80"
    "sport-banner2.jpg"    = "https://images.unsplash.com/photo-1534438327276-14e5300c3a48?w=1200&q=80"
    "sport-sale.jpg"       = "https://images.unsplash.com/photo-1476480862126-209bfaa8c1d8?w=800&q=80"
    "sport-breadcrumb.jpg" = "https://images.unsplash.com/photo-1517649763962-0c62306601b7?w=1200&q=80"
    "empty-sport.jpg"      = "https://images.unsplash.com/photo-1518611012118-696072aa579a?w=600&q=80"
    "sport-logo.jpg"       = "https://images.unsplash.com/photo-1461896836934- voices?w=1200&q=80"
}

# Fix typo in sport-logo URL
$bannerImages["sport-logo.jpg"] = "https://images.unsplash.com/photo-1461896836934-ffe607ba8211?w=1200&q=80"

foreach ($entry in $productImages.GetEnumerator()) {
    $dest = Join-Path $productsPath $entry.Key
    try {
        Invoke-WebRequest -Uri $entry.Value -OutFile $dest -UseBasicParsing
        Write-Host "OK: $($entry.Key)" -ForegroundColor Green
    } catch {
        Write-Host "FAIL: $($entry.Key) - $_" -ForegroundColor Red
    }
}

foreach ($entry in $bannerImages.GetEnumerator()) {
    $dest = Join-Path $imagesPath $entry.Key
    try {
        Invoke-WebRequest -Uri $entry.Value -OutFile $dest -UseBasicParsing
        Write-Host "OK: $($entry.Key)" -ForegroundColor Green
    } catch {
        Write-Host "FAIL: $($entry.Key) - $_" -ForegroundColor Red
    }
}

Write-Host "`nHoàn tất tải ảnh thể thao!" -ForegroundColor Cyan
