# 走る犬：入れる／やめる  ※UTF-8 BOM
param([ValidateSet('in','out')][string]$Mode='in',[string]$Base=(Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'HashiruInu'),[string]$Desk=[Environment]::GetFolderPath('Desktop'))
$ErrorActionPreference='Stop'
$lnk=Join-Path $Desk '走る犬.lnk'; $main=Join-Path $Base 'app.ps1'; $old=Join-Path $Base 'hashiru_inu.ps1'
function Stop-Dog{ Get-CimInstance Win32_Process -Filter "Name='powershell.exe'"|Where-Object{$_.ProcessId -ne $PID -and $_.CommandLine -and ($_.CommandLine.Contains($main) -or $_.CommandLine.Contains($old))}|ForEach-Object{Stop-Process -Id $_.ProcessId -Force} }
try{
  Stop-Dog; Start-Sleep -Milliseconds 800
  if($Mode -eq 'in'){
    [void](New-Item -ItemType Directory -Force $Base)
    foreach($q in 'soldiers.cs','error.txt'){ $q=Join-Path $Base $q; if(Test-Path -LiteralPath $q){ Remove-Item -LiteralPath $q -Force } }
    foreach($n in 'app.ps1','breeds.ps1','cats.ps1','animals.ps1','engine.cs','norimono.cs','hashiru.ico'){ Copy-Item (Join-Path $PSScriptRoot $n) $Base -Force; Unblock-File (Join-Path $Base $n) }
    if(Test-Path -LiteralPath $old){ Remove-Item -LiteralPath $old -Force }
    $k=(New-Object -ComObject WScript.Shell).CreateShortcut($lnk)
    $k.TargetPath=Join-Path $env:SystemRoot 'System32\WindowsPowerShell\v1.0\powershell.exe'
    $k.Arguments="-NoProfile -STA -ExecutionPolicy Bypass -WindowStyle Hidden -File `"$main`""
    $k.WindowStyle=7;$k.WorkingDirectory=$Base;$k.IconLocation=(Join-Path $Base 'hashiru.ico');$k.Save()
    # Windowsにアイコンを描き直してもらう
    try{ Add-Type -Namespace SH -Name N -MemberDefinition '[DllImport("shell32.dll")] public static extern void SHChangeNotify(int e,uint f,System.IntPtr a,System.IntPtr b);'; [SH.N]::SHChangeNotify(0x08000000,0x1000,[IntPtr]::Zero,[IntPtr]::Zero) ; Start-Process (Join-Path $env:SystemRoot 'System32\ie4uinit.exe') -ArgumentList '-show' -WindowStyle Hidden }catch{}
    Start-Process $lnk
    Write-Host ''; Write-Host '入りました。数秒で動物たちが出ます。'
    Write-Host 'はじめての人は、選ぶ画面も開きます。前から使っている人の子は、そのまま残っています。'
    Write-Host '次からは、デスクトップの「走る犬」をダブルクリックしてください。'
  }else{
    $auto=Join-Path ([Environment]::GetFolderPath('Startup')) '走る犬.lnk'
    foreach($q in @($lnk,$auto,$old)+@('app.ps1','breeds.ps1','cats.ps1','animals.ps1','engine.cs','norimono.cs','soldiers.cs','inu.ico','hashiru.ico','settings.json','settings_births.json','error.txt'|ForEach-Object{Join-Path $Base $_})){ if(Test-Path -LiteralPath $q){Remove-Item -LiteralPath $q -Force} }
    if((Test-Path -LiteralPath $Base) -and -not (Get-ChildItem -LiteralPath $Base -Force)){ Remove-Item -LiteralPath $Base }
    Write-Host ''; Write-Host '犬と猫を止めて、アイコンと本体を消しました。'
  }
  exit 0
}catch{ Write-Host ''; Write-Host 'うまくいきませんでした。この画面の写真を、渡してくれた人に見せてください。'; Write-Host $_.Exception.Message; exit 1 }