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
    $run = ('1','1','12:00','1','123','Ada','20','1','2','12:00','1','Can','20','3','4','#001','0','2','#001','4','#001','1','4','1','2','#001','3','4','999','4','2','1','3','1','3','12:00','1','Ece','20','0' | & $exe) -join " "
    foreach ($item in '#001  Ada','S1, S2 (200,00 TL)','1 bilet bulundu','#001 iptal edildi','zaten iptal','0 bilet bulundu','S2 (200,00 TL)','Genel toplam 200,00 TL','Bilet bulunamad','Genel toplam 0,00 TL','#003  Ece') {
        if (-not $run.Contains($item)) { throw "Eksik sonuc: $item" }
        Write-Output "OK  $item"
    }
} finally {
    if (Test-Path -LiteralPath $exe) { Remove-Item -LiteralPath $exe }
}

