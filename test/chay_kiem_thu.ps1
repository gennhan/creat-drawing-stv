# Kiểm thử phần LÕI của 2 rule ngoài Inventor: ghép mục CẤU HÌNH + LÕI của rule với file test cùng tên thành
# 1 Module, biên dịch bằng vbc.exe (.NET Framework 4) rồi chạy.
$ErrorActionPreference = 'Stop'
$goc = Split-Path -Parent $PSScriptRoot
$vbc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\vbc.exe'

function Doan([string]$s, [string]$dau, [string]$cuoi) {
    $i = $s.IndexOf($dau); $j = $s.IndexOf($cuoi, $i + 1)
    if ($i -lt 0 -or $j -lt 0) { throw "Không thấy đoạn '$dau' ... '$cuoi' trong rule" }
    return $s.Substring($i, $j - $i)
}

$kq = 0
foreach ($ten in 'Ma_Hieu_TT05', 'Creat_Drawing_STV') {
    $rule = Get-Content -Raw -Encoding UTF8 (Join-Path $goc "$ten.iLogicVb")
    $test = Get-Content -Raw -Encoding UTF8 (Join-Path $PSScriptRoot "${ten}_test.vb")
    $cauHinh = Doan $rule "' ============================ CẤU HÌNH" "' ============================ TRẠNG THÁI"
    $loi = Doan $rule "' ==== LÕI" "' ==== HẾT LÕI ===="

    $tam = Join-Path ([System.IO.Path]::GetTempPath()) ("${ten}_" + [guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Path $tam | Out-Null
    $vb = Join-Path $tam 'KiemThu.vb'
    $exe = Join-Path $tam 'KiemThu.exe'
    $noiDung = "Imports System`r`nImports System.Collections.Generic`r`nImports System.Text.RegularExpressions`r`nImports Microsoft.VisualBasic`r`nModule KiemThu`r`n" +
               $cauHinh + "`r`n" + $loi + "`r`n" + $test + "`r`nEnd Module`r`n"
    [System.IO.File]::WriteAllText($vb, $noiDung, (New-Object System.Text.UTF8Encoding $true))
    & $vbc /nologo /utf8output /optionstrict- /out:$exe $vb
    if ($LASTEXITCODE -ne 0) { throw "Biên dịch lỗi $ten (file ghép: $vb)" }
    Write-Output "== $ten"
    & $exe
    if ($LASTEXITCODE -ne 0) { $kq = 1 }
    Remove-Item -Recurse -Force $tam
}
exit $kq
