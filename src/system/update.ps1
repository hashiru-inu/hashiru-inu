# 走る犬：新しい版があれば入れ替える  ※UTF-8 BOM
# app.ps1 が起動のあとと6時間ごとに、見えない窓で動かす。
# 1. GitHub の version.json を見る（いまの版より新しくなければ、何もしないで終わる）
# 2. 書いてあるファイルを全部取ってきて、中身（SHA256）が合うか確かめる。1つでも合わなければ何も変えない
# 3. 走っている本体を止めて、ファイルを入れ替えて、走り直す（設定・名前・育った日数はさわらない）
param([string]$Base=$PSScriptRoot,[string]$Url='https://raw.githubusercontent.com/hashiru-inu/hashiru-inu/main')
$ErrorActionPreference='Stop'
$log=Join-Path $Base 'update_log.txt'
function Log($t){ try{ $old=@(); if(Test-Path -LiteralPath $log){ $old=@(Get-Content -LiteralPath $log -Encoding UTF8|Select-Object -Last 40) }; [IO.File]::WriteAllLines($log,[string[]]($old+"$(Get-Date -Format s) $t"),(New-Object Text.UTF8Encoding $true)) }catch{} }
function Get-Bytes($u){
  $r=[Net.HttpWebRequest]::Create($u); $r.Timeout=30000; $r.ReadWriteTimeout=30000; $r.UserAgent='hashiru-inu-updater'
  $r.CachePolicy=New-Object Net.Cache.RequestCachePolicy([Net.Cache.RequestCacheLevel]::NoCacheNoStore)
  $s=$r.GetResponse(); try{ $m=New-Object IO.MemoryStream; $s.GetResponseStream().CopyTo($m); ,$m.ToArray() }finally{ $s.Close() } }
function Hash($b){ $h=[Security.Cryptography.SHA256]::Create(); ([BitConverter]::ToString($h.ComputeHash([byte[]]$b))).Replace('-','').ToLower() }
function Read-Ver($b){ ([Text.Encoding]::UTF8.GetString([byte[]]$b).TrimStart([char]0xFEFF))|ConvertFrom-Json }
try{
  [Net.ServicePointManager]::SecurityProtocol=[Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12
  $lv=Join-Path $Base 'version.json'; $mine=[version]'0.0'
  if(Test-Path -LiteralPath $lv){ try{ $mine=[version](Read-Ver ([IO.File]::ReadAllBytes($lv))).version }catch{} }
  $vb=Get-Bytes "$Url/version.json"; $v=Read-Ver $vb; $new=[version]$v.version
  if($new -le $mine){ exit 0 }
  Log "新しい版 $new が見つかりました（いまは $mine）"
  # 全部そろって、中身が合ったときだけ入れ替える
  $got=@{}
  foreach($p in $v.files.PSObject.Properties){ $n=$p.Name
    if($n -notmatch '^[A-Za-z0-9_.-]+$' -or $n -eq 'version.json'){ throw "ファイル名がおかしいので、やめました: $n" }
    $b=Get-Bytes "$Url/src/system/$n"; if((Hash $b) -ne [string]$p.Value){ throw "$n の中身が合わないので、やめました" }; $got[$n]=$b }
  foreach($n in $got.Keys){ [IO.File]::WriteAllBytes((Join-Path $Base "$n.new"),[byte[]]$got[$n]) }
  # 走っている本体を止める（絵のファイルを使っているので、止めてから入れ替える）
  $main=Join-Path $Base 'app.ps1'
  Get-CimInstance Win32_Process -Filter "Name='powershell.exe'"|Where-Object{$_.ProcessId -ne $PID -and $_.CommandLine -and $_.CommandLine.Contains($main)}|ForEach-Object{ Stop-Process -Id $_.ProcessId -Force }
  Start-Sleep -Milliseconds 1200
  foreach($n in $got.Keys){ Move-Item -LiteralPath (Join-Path $Base "$n.new") -Destination (Join-Path $Base $n) -Force }
  [IO.File]::WriteAllBytes($lv,[byte[]]$vb)
  Log "$new に入れ替えました"
  Start-Process (Join-Path $env:SystemRoot 'System32\WindowsPowerShell\v1.0\powershell.exe') -ArgumentList "-NoProfile -STA -ExecutionPolicy Bypass -WindowStyle Hidden -File `"$main`" -Auto -Updated" -WindowStyle Hidden
}catch{
  Log "うまくいきませんでした（いまの版のまま動きます）: $($_.Exception.Message)"
  Get-ChildItem -LiteralPath $Base -Filter '*.new' -ErrorAction SilentlyContinue|Remove-Item -Force -ErrorAction SilentlyContinue
  # 止めたあとで失敗したときは、走り直す
  try{ $main=Join-Path $Base 'app.ps1'; if(-not (Get-CimInstance Win32_Process -Filter "Name='powershell.exe'"|Where-Object{$_.ProcessId -ne $PID -and $_.CommandLine -and $_.CommandLine.Contains($main)})){ Start-Process (Join-Path $env:SystemRoot 'System32\WindowsPowerShell\v1.0\powershell.exe') -ArgumentList "-NoProfile -STA -ExecutionPolicy Bypass -WindowStyle Hidden -File `"$main`" -Auto" -WindowStyle Hidden } }catch{}
}
