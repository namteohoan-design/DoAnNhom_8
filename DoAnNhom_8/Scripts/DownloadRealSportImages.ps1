# Tải ảnh sản phẩm thể thao thật từ Unsplash
$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectRoot = Split-Path -Parent $scriptPath
$productsPath = Join-Path $projectRoot "wwwroot\media\products"

New-Item -ItemType Directory -Path $productsPath -Force | Out-Null

$productImages = @{
    # Giày đá bóng (10 sản phẩm)
    "nike-mercurial-vapor-15.jpg"          = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=600&q=80"
    "adidas-predator-elite.jpg"            = "https://images.unsplash.com/photo-1606107557195-0e29a4b5b4aa?w=600&q=80"
    "puma-future-7-ultimate.jpg"           = "https://images.unsplash.com/photo-1608231387042-66d1773070a5?w=600&q=80"
    "adidas-f50-elite.jpg"                 = "https://images.unsplash.com/photo-1518063319789-7217e6706b04?w=600&q=80"
    "puma-ultra-ultimate.jpg"              = "https://images.unsplash.com/photo-1531565637446-32307b194362?w=600&q=80"
    "nike-tiempo-legend-10.jpg"            = "https://images.unsplash.com/photo-1551244072-5d12893278ab?w=600&q=80"
    "puma-king-ultimate.jpg"               = "https://images.unsplash.com/photo-1563227812-0ea4c22e6cc8?w=600&q=80"

    # Áo đấu (10 sản phẩm)
    "real-madrid-jersey-2425.jpg"          = "https://images.unsplash.com/photo-1574629810360-7efbbe195018?w=600&q=80"
    "manchester-united-jersey-2425.jpg"    = "https://images.unsplash.com/photo-1575361204480-aadea25e6e68?w=600&q=80"
    "manchester-city-jersey-2425.jpg"      = "https://images.unsplash.com/photo-1559827291-72ee739d0d9a?w=600&q=80"
    "barcelona-jersey-2425.jpg"            = "https://images.unsplash.com/photo-1571019614242-c5c5dee9f50b?w=600&q=80"
    "bayern-munich-jersey-2425.jpg"        = "https://images.unsplash.com/photo-1556821840-3a63f95609a7?w=600&q=80"
    "vietnam-jersey-2024.jpg"              = "https://images.unsplash.com/photo-1574629810360-7efbbe195018?w=600&q=80"
    "argentina-jersey-copa2024.jpg"        = "https://images.unsplash.com/photo-1551244072-5d12893278ab?w=600&q=80"

    # Bóng đá (10 sản phẩm)
    "adidas-euro-2024-fussballliebe.jpg"   = "https://images.unsplash.com/photo-1518063319789-7217e6706b04?w=600&q=80"
    "adidas-ucl-2425.jpg"                  = "https://images.unsplash.com/photo-1551958219-acbc608c6377?w=600&q=80"
    "puma-teamfinal.jpg"                   = "https://images.unsplash.com/photo-1552667466-07770ae110d0?w=600&q=80"
    "nike-academy-team-ball.jpg"           = "https://images.unsplash.com/photo-1516738901171-8eb4fc13bd20?w=600&q=80"
    "dong-luc-galaxy-uhv-205.jpg"          = "https://images.unsplash.com/photo-1511886929837-354d827aae26?w=600&q=80"

    # Phụ kiện (10 sản phẩm)
    "nike-mercurial-lite-guards.jpg"       = "https://images.unsplash.com/photo-1518611012118-696072aa579a?w=600&q=80"
    "adidas-predator-league-guards.jpg"    = "https://images.unsplash.com/photo-1518611012118-696072aa579a?w=600&q=80"
    "tat-chong-truot-fox40.jpg"            = "https://images.unsplash.com/photo-1591195853828-11db59a44f6b?w=600&q=80"
    "nike-academy-backpack.jpg"            = "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=600&q=80"
    "adidas-tiro-backpack.jpg"             = "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=600&q=80"
    "adidas-wristband.jpg"                 = "https://images.unsplash.com/photo-1602143407151-7111542de6e8?w=600&q=80"
    "bang-quan-co-chan.jpg"                = "https://images.unsplash.com/photo-1602143407151-7111542de6e8?w=600&q=80"
    "nike-hyperfuel-bottle.jpg"            = "https://images.unsplash.com/photo-1602143407151-7111542de6e8?w=600&q=80"
}

Write-Host "Bắt đầu tải các ảnh thể thao thật từ Unsplash..." -ForegroundColor Cyan

foreach ($entry in $productImages.GetEnumerator()) {
    $dest = Join-Path $productsPath $entry.Key
    try {
        Invoke-WebRequest -Uri $entry.Value -OutFile $dest -UseBasicParsing
        Write-Host "OK: $($entry.Key)" -ForegroundColor Green
    } catch {
        Write-Host "FAIL: $($entry.Key) - $_" -ForegroundColor Red
    }
}

Write-Host "`nSao chép các ảnh còn lại cho đủ 40 sản phẩm..." -ForegroundColor Cyan

$copies = @{
    "nike-phantom-gx-ii.jpg"               = "nike-mercurial-vapor-15.jpg"
    "adidas-copa-pure-2.jpg"               = "adidas-predator-elite.jpg"
    "nike-mercurial-vapor-15-tf.jpg"       = "nike-tiempo-legend-10.jpg"
    "chelsea-jersey-2425.jpg"              = "manchester-city-jersey-2425.jpg"
    "arsenal-jersey-2425.jpg"              = "manchester-united-jersey-2425.jpg"
    "liverpool-jersey-2425.jpg"            = "vietnam-jersey-2024.jpg"
    "nike-flight-pl.jpg"                   = "nike-academy-team-ball.jpg"
    "puma-orbita-serie-a.jpg"              = "puma-teamfinal.jpg"
    "dong-luc-uhv-207.jpg"                 = "dong-luc-galaxy-uhv-205.jpg"
    "nike-strike-team.jpg"                 = "adidas-tiro-league-ball.jpg"
    "adidas-predator-gloves.jpg"           = "adidas-wristband.jpg"
    "nike-vapor-grip-3-gloves.jpg"         = "adidas-wristband.jpg"
}

foreach ($entry in $copies.GetEnumerator()) {
    $src = Join-Path $productsPath $entry.Value
    $dest = Join-Path $productsPath $entry.Key
    if (Test-Path $src) {
        Copy-Item $src $dest -Force
        Write-Host "COPIED: $($entry.Key) <- $($entry.Value)" -ForegroundColor Green
    } else {
        Write-Host "MISSING SRC: $($entry.Value)" -ForegroundColor Red
    }
}

Write-Host "`nHoàn tất dọn dẹp và sao chép ảnh thể thao!" -ForegroundColor Cyan
