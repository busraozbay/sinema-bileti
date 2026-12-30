# Proje dizininde Windows PowerShell ile çalıştırın.
$ErrorActionPreference = 'Stop'
$source = Join-Path $PSScriptRoot 'Program.cs'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$exe = Join-Path $env:TEMP ("Perde-" + [guid]::NewGuid() + ".exe")
function Test-Sale($time, $age, $price) {
    $result = ('1','1',$time,'1','Ada',$age,'0' | & $exe) -join " "
    if ($result -notlike "*#001  Ada  S1-$time  $price,00 TL*") { throw "$time / $age -> $result" }
    Write-Output "OK  $time  $age yas  $price TL"
}
try {
    & $compiler /nologo "/out:$exe" $source
    if ($LASTEXITCODE -ne 0) { throw 'Derleme hatasi' }
    Test-Sale '11:29' 11 80
    Test-Sale '11:29' 12 160
    Test-Sale '11:29' 60 160
    Test-Sale '11:29' 61 120
    Test-Sale '11:30' 11 100
    Test-Sale '11:30' 12 200
    Test-Sale '11:30' 60 200
    Test-Sale '11:30' 61 150
    $result = ('1','1','25:00','10:00','3','Ada','11','Can','12','Ece','61','1','2','11:30','1','Ali','60','2','ada','3','0' | & $exe) -join " "
    foreach ($expected in '00:00 ile 23:59','1 bilet bulundu','S1   3 bilet   360,00 TL','S2   1 bilet   200,00 TL','S3   0 bilet   0,00 TL','Genel toplam 560,00 TL') {
        if (-not $result.Contains($expected)) { throw "Eksik sonuc: $expected" }
        Write-Output "OK  $expected"
    }
    $result = ('1','1','09:05','1','Ada','11','1','2','11:30','1','Ada','60',
        '4','#001','0','3','4','#001','1','4','#001','2','#001','2','Ada','3','0' | & $exe) -join " "
    foreach ($expected in 'Genel toplam 280,00 TL','İade tutarı 80,00 TL','zaten iptal',
        '0 bilet bulundu','1 bilet bulundu','S1   0 bilet','S2   1 bilet   200,00 TL',
        'Toplam izleyici sayısı 1','Genel toplam 200,00 TL') {
        if (-not $result.Contains($expected)) { throw "Eksik sonuc: $expected" }
        Write-Output "OK  $expected"
    }
} finally {
    if (Test-Path -LiteralPath $exe) { Remove-Item -LiteralPath $exe }
}
