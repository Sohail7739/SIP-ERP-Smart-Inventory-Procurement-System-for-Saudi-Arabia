# Test script for Smart Inventory API
Write-Host "Testing Smart Inventory API..." -ForegroundColor Green

$baseUrl = "http://localhost:5094"

# Test 1: Check if API is running
Write-Host "`n1. Testing API Health..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "$baseUrl/swagger" -Method GET -TimeoutSec 10
    if ($response.StatusCode -eq 200) {
        Write-Host "✅ API is running successfully!" -ForegroundColor Green
    }
} catch {
    Write-Host "❌ API is not running. Please start the API with 'dotnet run'" -ForegroundColor Red
    exit 1
}

# Test 2: Test Authentication
Write-Host "`n2. Testing Authentication..." -ForegroundColor Yellow
$loginData = @{
    username = "admin"
    password = "admin123"
} | ConvertTo-Json

try {
    $loginResponse = Invoke-WebRequest -Uri "$baseUrl/api/v1/auth/login" -Method POST -Body $loginData -ContentType "application/json" -TimeoutSec 10
    if ($loginResponse.StatusCode -eq 200) {
        $loginResult = $loginResponse.Content | ConvertFrom-Json
        $token = $loginResult.token
        Write-Host "✅ Authentication successful! Token received." -ForegroundColor Green
    }
} catch {
    Write-Host "❌ Authentication failed. Check credentials." -ForegroundColor Red
    exit 1
}

# Test 3: Test Products API
Write-Host "`n3. Testing Products API..." -ForegroundColor Yellow
$headers = @{
    "Authorization" = "Bearer $token"
    "Content-Type" = "application/json"
}

try {
    $productsResponse = Invoke-WebRequest -Uri "$baseUrl/api/v1/products" -Method GET -Headers $headers -TimeoutSec 10
    if ($productsResponse.StatusCode -eq 200) {
        $products = $productsResponse.Content | ConvertFrom-Json
        Write-Host "✅ Products API working! Found $($products.items.Count) products." -ForegroundColor Green
    }
} catch {
    Write-Host "❌ Products API failed." -ForegroundColor Red
}

# Test 4: Test Branches API
Write-Host "`n4. Testing Branches API..." -ForegroundColor Yellow
try {
    $branchesResponse = Invoke-WebRequest -Uri "$baseUrl/api/v1/branches" -Method GET -Headers $headers -TimeoutSec 10
    if ($branchesResponse.StatusCode -eq 200) {
        $branches = $branchesResponse.Content | ConvertFrom-Json
        Write-Host "✅ Branches API working! Found $($branches.Count) branches." -ForegroundColor Green
    }
} catch {
    Write-Host "❌ Branches API failed." -ForegroundColor Red
}

# Test 5: Test Vendors API
Write-Host "`n5. Testing Vendors API..." -ForegroundColor Yellow
try {
    $vendorsResponse = Invoke-WebRequest -Uri "$baseUrl/api/v1/vendors" -Method GET -Headers $headers -TimeoutSec 10
    if ($vendorsResponse.StatusCode -eq 200) {
        $vendors = $vendorsResponse.Content | ConvertFrom-Json
        Write-Host "✅ Vendors API working! Found $($vendors.items.Count) vendors." -ForegroundColor Green
    }
} catch {
    Write-Host "❌ Vendors API failed." -ForegroundColor Red
}

Write-Host "`n🎉 API Testing Complete!" -ForegroundColor Green
Write-Host "You can now access the Swagger documentation at: $baseUrl/swagger" -ForegroundColor Cyan
