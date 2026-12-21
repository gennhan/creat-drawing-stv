# Kiểm thử phần LÕI của Ma_Hieu_TT05.iLogicVb ngoài Inventor:
# ghép mục CẤU HÌNH + LÕI của rule với Ma_Hieu_TT05_test.vb thành 1 Module, biên dịch bằng vbc.exe (.NET Framework 4) rồi chạy.
$ErrorActionPreference = 'Stop'
$goc = Split-Path -Parent $PSScriptRoot
$rule = Get-Content -Raw -Encoding UTF8 (Join-Path $goc 'Ma_Hieu_TT05.iLogicVb')
$test = Get-Content -Raw -Encoding UTF8 (Join-Path $PSScriptRoot 'Ma_Hieu_TT05_test.vb')

function Doan([string]$s, [string]$dau, [string]$cuoi) {
    $i = $s.IndexOf($dau); $j = $s.IndexOf($cuoi, $i + 1)
    if ($i -lt 0 -or $j -lt 0) { throw "Không thấy đoạn '$dau' ... '$cuoi' trong rule" }
    return $s.Substring($i, $j - $i)
}
$cauHinh = Doan $rule "' ============================ CẤU HÌNH" "' ============================ TRẠNG THÁI"
$loi = Doan $rule "' ==== LÕI" "' ==== HẾT LÕI ===="

$tam = Join-Path ([System.IO.Path]::GetTempPath()) ("MaHieuTT05_" + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $tam | Out-Null
$vb = Join-Path $tam 'KiemThu.vb'
$exe = Join-Path $tam 'KiemThu.exe'
$noiDung = "Imports System`r`nImports System.Collections.Generic`r`nImports System.Text.RegularExpressions`r`nImports Microsoft.VisualBasic`r`nModule KiemThu`r`n" +
           $cauHinh + "`r`n" + $loi + "`r`n" + $test + "`r`nEnd Module`r`n"
[System.IO.File]::WriteAllText($vb, $noiDung, (New-Object System.Text.UTF8Encoding $true))

$vbc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\vbc.exe'
& $vbc /nologo /utf8output /optionstrict- /out:$exe $vb
if ($LASTEXITCODE -ne 0) { throw "Biên dịch lỗi (file ghép: $vb)" }
& $exe
$kq = $LASTEXITCODE
Remove-Item -Recurse -Force $tam
exit $kq
