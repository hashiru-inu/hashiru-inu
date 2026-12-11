# 走る犬アプリ 本体  ※保存は UTF-8 BOM つき
param([switch]$Auto,[switch]$Updated,[string]$Cfg='',[string]$StartDir='',[string]$ShotUi='',[int]$Test=0)
$ErrorActionPreference='Stop'
$sfx=$(if($Test -or $ShotUi){'Test'}else{''})
$opened=New-Object Threading.EventWaitHandle($false,[Threading.EventResetMode]::AutoReset,"Local\HashiruInuOpen$sfx")
$made=$false; $mutex=New-Object Threading.Mutex($true,"Local\HashiruInuApp$sfx",[ref]$made)
# もう走っているときは、走っている方に「設定を開いて」と伝えて終わる
if(-not $made){ if(-not $Auto){ [void]$opened.Set() }; exit }
Add-Type -AssemblyName PresentationFramework,PresentationCore,WindowsBase,System.Windows.Forms
. (Join-Path $PSScriptRoot 'breeds.ps1')
. (Join-Path $PSScriptRoot 'cats.ps1')
$picDir=$PSScriptRoot
. (Join-Path $PSScriptRoot 'animals.ps1')
$kinds=@($breeds)+@($cats)+@($animals)
# 犬・猫・ほかの動物のどれか
function Get-Grp($b){ if($b.Kind -eq 'cat'){'cat'}elseif($b.Kind -eq 'etc'){'etc'}else{'dog'} }
if(-not $Cfg){ $Cfg=Join-Path $PSScriptRoot 'settings.json' }
if(-not $StartDir){ $StartDir=[Environment]::GetFolderPath('Startup') }
$startLnk=Join-Path $StartDir '走る犬.lnk'
Add-Type -Path (Join-Path $PSScriptRoot 'engine.cs'),(Join-Path $PSScriptRoot 'norimono.cs') -ReferencedAssemblies PresentationFramework,PresentationCore,WindowsBase,System.Xaml,System.Core
$nsx="xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'"
function Load-X($text){ [xml]$doc=$text; [Windows.Markup.XamlReader]::Load((New-Object System.Xml.XmlNodeReader $doc)) }
function Find-Breed($id){ foreach($b in $kinds){ if($b.Id -eq $id){ return $b } }; $breeds[0] }
function Find-Color($b,$name){ foreach($c in $b.Colors){ if($c.Name -eq $name){ return $c } }; $b.Colors[0] }
# ---- 設定 ----
$set=@{Area=0;Count=2;CatN=1;EtcN=0;Upd=1;Peek=1;Mouse=1;Dance=2;Ride=1;Size=1;Speed=1;Ball=2;Meal=2;Auto=$false;Dogs=@(
  @{Breed='corgi';Color='レッド＆ホワイト';Name=''},@{Breed='dachs';Color='ブラック＆タン';Name=''},
  @{Breed='shiba';Color='赤';Name=''},@{Breed='toypoodle';Color='アプリコット';Name=''});Cats=@(
  @{Breed='chatora';Color='茶トラ';Name=''},@{Breed='mike';Color='三毛';Name=''},@{Breed='kuro';Color='黒';Name=''},@{Breed='fold';Color='クリーム';Name=''});Etcs=@(
  @{Breed='rabbit';Color='うさぎ';Name=''},@{Breed='penguin';Color='ペンギン';Name=''},@{Breed='monkey';Color='さる';Name=''},@{Breed='panda';Color='パンダ';Name=''})}
$firstRun=-not (Test-Path -LiteralPath $Cfg)
if(-not $firstRun){ try{
  $j=Get-Content -LiteralPath $Cfg -Raw -Encoding UTF8|ConvertFrom-Json
  foreach($q in @('Count',0,4),@('CatN',0,4),@('EtcN',0,4),@('Upd',0,1),@('Peek',0,1),@('Mouse',0,1),@('Dance',0,2),@('Ride',0,1),@('Size',0,2),@('Speed',0,2),@('Ball',0,3),@('Meal',0,3),@('Area',0,1)){ if($null -eq $j.($q[0])){continue}; $v=[int]$j.($q[0]); if($v -ge $q[1] -and $v -le $q[2]){ $set[$q[0]]=$v } }
  $set.Auto=[bool]$j.Auto
  for($i=0;$i -lt 4 -and $i -lt @($j.Dogs).Count;$i++){ $o=@($j.Dogs)[$i]; $b=Find-Breed $o.Breed; if((Get-Grp $b) -eq 'dog'){ $set.Dogs[$i]=@{Breed=$b.Id;Color=(Find-Color $b $o.Color).Name;Name=[string]$o.Name} } }
  for($i=0;$i -lt 4 -and $j.Cats -and $i -lt @($j.Cats).Count;$i++){ $o=@($j.Cats)[$i]; $b=Find-Breed $o.Breed; if($b.Kind -eq 'cat'){ $set.Cats[$i]=@{Breed=$b.Id;Color=(Find-Color $b $o.Color).Name;Name=[string]$o.Name} } }
  for($i=0;$i -lt 4 -and $j.Etcs -and $i -lt @($j.Etcs).Count;$i++){ $o=@($j.Etcs)[$i]; $b=Find-Breed $o.Breed; if($b.Kind -eq 'etc'){ $set.Etcs[$i]=@{Breed=$b.Id;Color=(Find-Color $b $o.Color).Name;Name=[string]$o.Name} } }
}catch{} }
if($set['Count']+$set['CatN']+$set['EtcN'] -lt 1){ $set['Count']=1 }
function Save-Set{ [IO.File]::WriteAllText($Cfg,($set|ConvertTo-Json -Depth 5),(New-Object Text.UTF8Encoding $true)) }
function Set-AutoLnk{
  if($set.Auto){ $k=(New-Object -ComObject WScript.Shell).CreateShortcut($startLnk); $k.TargetPath=Join-Path $env:SystemRoot 'System32\WindowsPowerShell\v1.0\powershell.exe'
    $k.Arguments="-NoProfile -STA -ExecutionPolicy Bypass -WindowStyle Hidden -File `"$PSCommandPath`" -Auto"; $k.WindowStyle=7;$k.WorkingDirectory=$PSScriptRoot;$k.IconLocation=(Join-Path $PSScriptRoot 'hashiru.ico');$k.Save() }
  elseif(Test-Path -LiteralPath $startLnk){ Remove-Item -LiteralPath $startLnk -Force } }
$sizeK=0.75,1.0,1.4; $spdK=0.7,1.0,1.35
$ballT=@($null,@(480,720),@(180,360),@(60,120)); $danceT=@($null,@(1800,2700),@(900,1500)); $mealT=@($null,@(1200,1800),@(600,900),@(240,360))
# ---- 犬 ----
# 頭の付け根 HX,HY と、そこから鼻先までの NX,NY
$geo=@{toypoodle=@(102,50,30,-3);chihuahua=@(102,48,28,-4);dachs=@(108,60,44,0);pomeranian=@(100,54,29,-4);shihtzu=@(102,60,23,-1);yorkie=@(102,58,28,-3);shiba=@(102,46,34,-3);corgi=@(104,50,38,-4);frenchie=@(102,52,28,-3);golden=@(106,44,36,-3);labrador=@(106,44,37,-3)}
# ---- 成長 ----
# 来た日は births.json に覚える（キーは 0～3=犬、4～7=猫、8～11=ほかの動物）
$birthF=Join-Path (Split-Path $Cfg) ([IO.Path]::GetFileNameWithoutExtension($Cfg)+'_births.json')
$births=@{}
if(Test-Path -LiteralPath $birthF){ try{ $bj=Get-Content -LiteralPath $birthF -Raw -Encoding UTF8|ConvertFrom-Json; foreach($p in $bj.PSObject.Properties){ $births[$p.Name]=@{Breed=[string]$p.Value.Breed;Born=[string]$p.Value.Born;Grow=[bool]$p.Value.Grow;Cel=@($p.Value.Cel|Where-Object{$null -ne $_}|ForEach-Object{[int]$_})} } }catch{} }
function Get-Today{ if($env:HI_TODAY){ [datetime]::ParseExact($env:HI_TODAY,'yyyy-MM-dd',$null) }else{ [datetime]::Today } }
function Save-Births{ [IO.File]::WriteAllText($birthF,($births|ConvertTo-Json -Depth 5),(New-Object Text.UTF8Encoding $true)) }
function New-Birth($breed,$grow){ @{Breed=$breed;Born=(Get-Today).ToString('yyyy-MM-dd');Grow=$grow;Cel=@()} }
# まだ覚えていない子を登録する。$adult=もとからいた子は大人
function Sync-Births($adult){ $ch=$false
  foreach($i in (Get-Use $set)){ $o=Get-Slot $set $i; $k="$i"; if(-not $births.ContainsKey($k)){ $births[$k]=New-Birth $o.Breed (-not $adult); $ch=$true } elseif($births[$k].Breed -ne $o.Breed){ $births[$k]=New-Birth $o.Breed $true; $ch=$true } }
  if($ch){ Save-Births } }
function Get-Days($i){ $r=$births["$i"]; if(-not $r){ return 0 }; $b=Get-Today; try{ $b=[datetime]::ParseExact($r.Born,'yyyy-MM-dd',$null) }catch{}; [Math]::Max([int]0,[int]((Get-Today)-$b).TotalDays) }
function Get-Grow($i){ $r=$births["$i"]; if(-not $r -or -not $r.Grow){ return @{K=1.0;Head=1.0;Eye=1.0;Stage=2.0;Text=''} }
  $n=Get-Days $i; $lin={param($a,$b,$u) $a+($b-$a)*[Math]::Max(0.0,[Math]::Min(1.0,$u))}
  if($n -lt 7){ $u=$n/7.0; return @{K=(& $lin 0.5 0.66 $u);Head=(& $lin 1.32 1.2 $u);Eye=(& $lin 1.25 1.15 $u);Stage=0.0;Text="${n}日目・赤ちゃん"} }
  if($n -lt 30){ $u=($n-7)/23.0; return @{K=(& $lin 0.66 1.0 $u);Head=(& $lin 1.2 1.0 $u);Eye=(& $lin 1.15 1.0 $u);Stage=1.0;Text="${n}日目・子ども"} }
  @{K=1.0;Head=1.0;Eye=1.0;Stage=2.0;Text="${n}日目・大人"} }
# 7・30・100・365日のお祝い（その日に1回）
function Show-Cheer{ $ix=0; foreach($i in (Get-Use $set)){ $r=$births["$i"]; if($r -and $r.Grow){ $n=Get-Days $i; $hit=@(7,30,100,365|Where-Object{$n -eq $_ -and $r.Cel -notcontains $_}); if($hit.Length -and $ix -lt [HI.Eng]::Pets.Count){ [HI.Eng]::Cheer([HI.Eng]::Pets[$ix],"祝 ${n}日"); $r.Cel=@($r.Cel)+$hit; Save-Births } }; $ix++ } }
function New-Dog($slot,$gi){
  $g=Get-Grow $gi
  $b=Find-Breed $slot.Breed; $c=Find-Color $b $slot.Color; $scale=0.66*$b.S*$sizeK[$set.Size]*$g.K; $art=& $b.F $c; $isCat=($b.Kind -eq 'cat' -or $b.Like -eq 'cat'); $curl=''
  $dirt="<Canvas x:Name='Dirt' Visibility='Hidden'><Path Fill='#FF8A5F3C' Data='M44,115 C50,104 58,101 66,103 C72,99 82,104 86,115 Z'/><Path Fill='#FF9D7049' Data='M52,111 C57,105 63,105 68,108 Z'/><Ellipse Width='38' Height='9' Canvas.Left='100' Canvas.Top='109' Fill='#FF5A3A22'/><Ellipse Width='28' Height='5' Canvas.Left='105' Canvas.Top='111' Fill='#FF3A2414'/><Path x:Name='Bone' Visibility='Hidden' Fill='#FFFFFAEE' Stroke='#FFC9BFA8' StrokeThickness='0.8' Data='M112,106 C107,107 107,101 111,101 C110,96 116,96 117,100 L128,96 C127,91 133,90 134,94 C139,94 138,100 134,100 C134,105 128,104 128,101 L118,105 C118,110 112,110 112,106 Z'/>"+((0..5|ForEach-Object{"<Ellipse x:Name='Cl$_' Width='$(3+$_%3)' Height='$(3+$_%3)' Fill='$(@('#FF6B4528','#FF8A5F3C')[$_%2])'/>"}) -join '')+'</Canvas>'
  if($b.Kind -eq 'cat'){ $curl=(Art-CatCurl $c).Replace("<Canvas x:Name='EyeO'>","<Canvas Visibility='Hidden'>").Replace("x:Name='EyeC' Visibility='Hidden'",'') -replace " x:Name='[^']*'",''; $curl="<Canvas x:Name='Curl' Visibility='Hidden'>$curl</Canvas>" }
  $w=Load-X "<Canvas $nsx Width='$(190*$scale)' Height='$(144*$scale)' Cursor='Hand'><Canvas x:Name='All' Width='190' Height='144'><Canvas Canvas.Left='16' Canvas.Top='16'><Ellipse x:Name='Shadow' Width='112' Height='9' Canvas.Left='20' Canvas.Top='111' Fill='#30000000'/><Canvas x:Name='Body'>$art</Canvas>$curl$dirt</Canvas></Canvas><TextBlock x:Name='Zzz' Visibility='Hidden' Text='z z Z' FontFamily='Arial' FontStyle='Italic' FontWeight='Bold' FontSize='15' Foreground='White' Canvas.Left='$(60*$scale)' Canvas.Top='$(26*$scale)'/></Canvas>"
  $q=$(if($b.Geo){$b.Geo}elseif($isCat){@(100,52,15,-1)}else{$geo[$b.Id]}); $dr=0.0; if($b.Drop){$dr=[double]$b.Drop}
  $d=New-Object HI.Pet -ArgumentList @($w,$b.Id,$isCat,[double]$scale,[Math]::Sqrt($b.S*(0.5+0.5*$g.K)),[double]$spdK[$set.Speed],[double]$g.Stage,$dr,[double[]]$q,[double]$g.Head)
  if($g.Eye -ne 1){ foreach($n in 'EyeO','EyeC'){ $el=$w.FindName($n); if(-not $el){ continue }; $bd=$(if($n -eq 'EyeO'){[Windows.Media.VisualTreeHelper]::GetDescendantBounds($el)}else{$el.Data.Bounds}); if(-not $bd.IsEmpty){ $el.RenderTransform=New-Object Windows.Media.ScaleTransform($g.Eye,$g.Eye,($bd.X+$bd.Width/2),($bd.Y+$bd.Height/2)) } } }
  # マウスを乗せると頭の上に出る名札（engine.cs の StepTag）
  $d.Name=$(if($slot.Name){$slot.Name}else{$b.Name}); $d.Img=[bool]$b.Pic
  $d.Sub=(@($(if($slot.Name){$b.Name}),$g.Text)|Where-Object{$_}) -join '・'
  if($b.Cry){ $d.Cry=$b.Cry }
  $d }
function New-Prop($wd,$ht,$art){ Load-X "<Canvas $nsx Width='$wd' Height='$ht' IsHitTestVisible='False' Opacity='0'>$art</Canvas>" }
$ball=New-Prop 18 18 "<Canvas><Canvas.RenderTransform><RotateTransform CenterX='9' CenterY='9'/></Canvas.RenderTransform><Canvas x:Name='Red'><Ellipse Width='16' Height='16' Canvas.Left='1' Canvas.Top='1' Fill='#FFE03030' Stroke='#FFA01818' StrokeThickness='1'/><Path Data='M2,9 C6,5 12,5 16,9' Stroke='White' StrokeThickness='2'/><Ellipse Width='4' Height='3' Canvas.Left='5' Canvas.Top='3' Fill='#B0FFFFFF'/></Canvas><Canvas x:Name='Yarn' Visibility='Hidden'><Canvas.RenderTransform><ScaleTransform ScaleX='0.88' ScaleY='0.88'/></Canvas.RenderTransform>$(Art-Yarn2)</Canvas></Canvas>"
$bowls=@(foreach($q in @('#FFF08A24','#FFB86010'),@('#FF3B82D6','#FF225A9E'),@('#FF4CAF6A','#FF2E7D46'),@('#FFE87AA4','#FFB84E78'),@('#FF8E6BD0','#FF62449E'),@('#FF2FB5BA','#FF187E84'),@('#FFE8C23A','#FFB08E1E'),@('#FF8A9AA6','#FF5E6C76')){
  New-Prop 44 24 "<Path x:Name='Food' Fill='#FF8A5A2E' Data='M7,12 C10,1 34,1 37,12 Z'><Path.RenderTransform><ScaleTransform CenterY='12' CenterX='22'/></Path.RenderTransform></Path><Ellipse Width='38' Height='6' Canvas.Left='3' Canvas.Top='8' Fill='$($q[1])'/><Path Fill='$($q[0])' Data='M3,11 C10,15 34,15 41,11 L37,22 L7,22 Z'/>" })
# ---- 画面（何枚でも、左から右へつないで1本の道にする） ----
$script:area=$null
function Get-Area{
  $all=[Windows.Forms.Screen]::AllScreens; $pri=[Windows.Forms.Screen]::PrimaryScreen; $k=[Windows.SystemParameters]::PrimaryScreenWidth/$pri.Bounds.Width
  $seg=@()
  # 主な画面を先に取り、上下に重なる画面は使わない
  foreach($q in @($all|Sort-Object @{e={-not $_.Primary}},@{e={$_.Bounds.X}})){
    $r=$q.WorkingArea; $hit=$false; foreach($o in $seg){ if($r.Left -lt $o.PR -and $r.Right -gt $o.PL){$hit=$true} }
    if(-not $hit){ $seg+=@{PL=$r.Left;PR=$r.Right;L=$r.Left*$k;R=$r.Right*$k;T=$r.Top*$k;B=$r.Bottom*$k} } }
  $seg=@($seg|Sort-Object {$_.L})
  # 間が離れている画面はつながない（主な画面側だけ残す）
  $pm=0; for($i=0;$i -lt $seg.Count;$i++){ if($seg[$i].PL -le $pri.WorkingArea.Left -and $seg[$i].PR -ge $pri.WorkingArea.Right){$pm=$i} }
  $lo=$pm; while($lo -gt 0 -and $seg[$lo].PL-$seg[$lo-1].PR -lt 200){$lo--}
  $hi=$pm; while($hi -lt $seg.Count-1 -and $seg[$hi+1].PL-$seg[$hi].PR -lt 200){$hi++}
  $seg=@($seg[$lo..$hi]); $top=9e9;$bot=-9e9; foreach($o in $seg){ $top=[Math]::Min($top,$o.B-240);$bot=[Math]::Max($bot,$o.B) }
  @{K=$k;Segs=$seg;Left=$seg[0].L;Right=$seg[-1].R;Width=$seg[-1].R-$seg[0].L;Top=$top;Bottom=$bot;Key=(($seg|ForEach-Object{"$($_.L),$($_.R),$($_.T),$($_.B)"}) -join '|')} }
# ---- 動き（本体は engine.cs） ----
$script:day=Get-Today
function Set-Menu{ $on=(-not [HI.Eng]::Ev) -and (-not [HI.Eng]::Rest); $mBall.IsEnabled=$on; $mMeal.IsEnabled=$on; $mDance.IsEnabled=$on; $mDrv.IsEnabled=-not [HI.Eng]::Rest; $mFly.IsEnabled=-not [HI.Eng]::Rest; $mDog.IsEnabled=$on; }
function Switch-Rest{ [HI.Eng]::SetRest(-not [HI.Eng]::Rest); $mRest.Header=$(if([HI.Eng]::Rest){'起こす'}else{'休ませる'}) }
# 0～3が犬、4～7が猫、8～11がほかの動物
function Get-Use($t){ for($i=0;$i -lt $t['Count'];$i++){$i}; for($i=0;$i -lt $t['CatN'];$i++){4+$i}; for($i=0;$i -lt $t['EtcN'];$i++){8+$i} }
function Get-Slot($t,$i){ if($i -lt 4){$t['Dogs'][$i]}elseif($i -lt 8){$t['Cats'][$i-4]}else{$t['Etcs'][$i-8]} }
function Slot-Grp($i){ if($i -lt 4){'dog'}elseif($i -lt 8){'cat'}else{'etc'} }
function Slot-Label($i){ if($i -lt 4){"犬$($i+1)"}elseif($i -lt 8){"猫$($i-3)"}else{"動物$($i-7)"} }
# 乗り物の運転手になる顔の絵（首の付け根が原点）
function New-Head($slot){ try{ $b=Find-Breed $slot.Breed
  # 1枚の絵の子は、絵をそのまま運転手にする
  if($b.Pic){ $c=Find-Color $b $slot.Color; $bi=New-Object Windows.Media.Imaging.BitmapImage; $bi.BeginInit(); $bi.UriSource=[Uri](Join-Path $PSScriptRoot $c.Img); $bi.CacheOption='OnLoad'; $bi.EndInit()
    $src=$(if($c.Flip){ New-Object Windows.Media.Imaging.TransformedBitmap($bi,(New-Object Windows.Media.ScaleTransform(-1,1))) }else{ $bi }); $src.Freeze()
    $o=New-Object HI.Driver; $o.Img=$src; $o.H=34.0; $o.W=34.0*[double]$c.R; $o.X=-$o.W/2; $o.Y=-28.0; return $o }
  $w=Load-X "<Canvas $nsx Width='300' Height='300'><Canvas Canvas.Left='0'>$(& $b.F (Find-Color $b $slot.Color))</Canvas></Canvas>"; $hd=$w.FindName('Head'); [void]$hd.Parent.Children.Remove($hd); $hd.RenderTransform=$null; [Windows.Controls.Canvas]::SetLeft($hd,100);[Windows.Controls.Canvas]::SetTop($hd,100); $c=New-Object Windows.Controls.Canvas; $c.Width=200;$c.Height=200; [void]$c.Children.Add($hd); $c.Measure((New-Object Windows.Size 200,200)); $c.Arrange((New-Object Windows.Rect 0,0,200,200)); $c.UpdateLayout()
  $q=[Windows.Media.VisualTreeHelper]::GetDescendantBounds($hd); $r=New-Object Windows.Media.Imaging.RenderTargetBitmap 400,400,192,192,([Windows.Media.PixelFormats]::Pbgra32); $r.Render($c); $x0=[Math]::Max(0,[int](($q.X+100)*2));$y0=[Math]::Max(0,[int](($q.Y+100)*2));$ww=[Math]::Min(400-$x0,[int]($q.Width*2));$hh=[Math]::Min(400-$y0,[int]($q.Height*2)); $i=New-Object Windows.Media.Imaging.CroppedBitmap $r,(New-Object Windows.Int32Rect $x0,$y0,$ww,$hh); $i.Freeze(); $o=New-Object HI.Driver; $o.Img=$i;$o.X=$x0/2-100;$o.Y=$y0/2-100;$o.W=$ww/2;$o.H=$hh/2; $o }catch{ $null } }
function Build-Dogs{
  [HI.Car]::Off(); [HI.Eng]::Clear(); [HI.Eng]::Wide=[bool]$set.Area; [HI.Eng]::PeekOn=[bool]$set['Peek']; [HI.Eng]::MouseOn=[bool]$set['Mouse']; [HI.Eng]::DanceT=[double[]]@($danceT[$set['Dance']]|Where-Object{$_}); [HI.Eng]::BallT=[double[]]@($ballT[$set.Ball]|Where-Object{$_}); [HI.Eng]::MealT=[double[]]@($mealT[$set.Meal]|Where-Object{$_})
  foreach($i in (Get-Use $set)){ $d=New-Dog (Get-Slot $set $i) $i; $d.W.ContextMenu=$m; [HI.Eng]::Add($d) }
  [HI.Car]::RideOn=[bool]$set['Ride']; [HI.Car]::Heads.Clear(); foreach($i in (Get-Use $set)){ [HI.Car]::Heads.Add((New-Head (Get-Slot $set $i))) }; [HI.Car]::Reset()
  [HI.Eng]::Timers(); Set-Menu; Show-Cheer }
# ---- 選ぶ画面 ----
function Copy-Set($s){ @{Area=$s['Area'];Count=$s['Count'];CatN=$s['CatN'];EtcN=$s['EtcN'];Upd=$s['Upd'];Peek=$s['Peek'];Mouse=$s['Mouse'];Dance=$s['Dance'];Ride=$s['Ride'];Size=$s.Size;Speed=$s.Speed;Ball=$s.Ball;Meal=$s.Meal;Auto=$s.Auto;Dogs=@(foreach($d in $s.Dogs){@{Breed=$d.Breed;Color=$d.Color;Name=$d.Name}});Cats=@(foreach($d in $s.Cats){@{Breed=$d.Breed;Color=$d.Color;Name=$d.Name}});Etcs=@(foreach($d in $s.Etcs){@{Breed=$d.Breed;Color=$d.Color;Name=$d.Name}})} }
function New-Pic($id,$col,$w,$h){ $b=Find-Breed $id; $art=& $b.F (Find-Color $b $col)
  Load-X "<Viewbox $nsx Width='$w' Height='$h' IsHitTestVisible='False'><Canvas Width='170' Height='122'><Canvas Canvas.Left='14' Canvas.Top='4'><Ellipse Width='112' Height='9' Canvas.Left='20' Canvas.Top='110' Fill='#22000000'/>$art</Canvas></Canvas></Viewbox>" }
function Brush($c){ New-Object Windows.Media.SolidColorBrush ([Windows.Media.ColorConverter]::ConvertFromString($c)) }
function Update-Ui{
  $u=$script:ui; $t=$script:tmp
  $u.Slots.Children.Clear()
  $use=@(Get-Use $t); if($use -notcontains $script:sel){ $script:sel=$use[0] }; $few=($use.Count -le 4)
  foreach($i in $use){ $d=Get-Slot $t $i; $b=Find-Breed $d.Breed
    $bt=New-Object Windows.Controls.Button; $bt.Tag=$i; $bt.Margin='4'; $bt.Width=168; $bt.Height=$(if($few){140}else{106}); $bt.Cursor='Hand'
    $bt.Background=Brush $(if($i -eq $script:sel){'#FFDDF6F5'}else{'#FFE6F0F2'}); $bt.BorderBrush=Brush $(if($i -eq $script:sel){'#FF12B2B8'}else{'#FFD0D8DA'}); $bt.BorderThickness=$(if($i -eq $script:sel){3}else{1})
    $sp=New-Object Windows.Controls.StackPanel; [void]$sp.Children.Add((New-Pic $d.Breed $d.Color $(if($few){130}else{86}) $(if($few){92}else{60})))
    $tx=New-Object Windows.Controls.TextBlock; $tx.Text="$(Slot-Label $i)　$($b.Name)"; $tx.FontWeight='Bold'; $tx.FontSize=12.5; $tx.HorizontalAlignment='Center'; [void]$sp.Children.Add($tx)
    $tx=New-Object Windows.Controls.TextBlock; $tx.Text=$(if($d.Name){$d.Name}else{$d.Color}); $tx.FontSize=12; $tx.Foreground=Brush '#FF56666A'; $tx.HorizontalAlignment='Center'; [void]$sp.Children.Add($tx)
    $bt.Content=$sp; $bt.Add_Click({param($snd,$e) $script:sel=$snd.Tag; Update-Ui}); [void]$u.Slots.Children.Add($bt) }
  $cur=Get-Slot $t $script:sel; $grp=Slot-Grp $script:sel; $cb=Find-Breed $cur.Breed
  $u.SelT.Text=$(if($grp -eq 'dog'){"$(Slot-Label $script:sel)の犬種（押すと替わります）"}else{"$(Slot-Label $script:sel)の種類（押すと替わります）"})
  foreach($bt in $u.Gal.Children){ $bt.Visibility=$(if((Get-Grp (Find-Breed $bt.Tag)) -eq $grp){'Visible'}else{'Collapsed'}); $on=($bt.Tag -eq $cur.Breed); $bt.BorderBrush=Brush $(if($on){'#FF12B2B8'}else{'#FFD0D8DA'}); $bt.BorderThickness=$(if($on){3}else{1}); $bt.Background=Brush $(if($on){'#FFDDF6F5'}else{'#FFE6F0F2'}) }
  $u.Cols.Children.Clear()
  foreach($c in $cb.Colors){ $r=New-Object Windows.Controls.RadioButton; $r.Content=$c.Name; $r.Tag=$c.Name; $r.Margin='0,0,16,0'; $r.VerticalAlignment='Center'; $r.FontSize=14; $r.GroupName='col'; $r.IsChecked=($c.Name -eq $cur.Color)
    $r.Add_Click({param($snd,$e) (Get-Slot $script:tmp $script:sel).Color=$snd.Tag; Update-Ui}); [void]$u.Cols.Children.Add($r) }
  $g=$script:tmpB["$($script:sel)"]; $u.Gr0.IsChecked=($g -and -not $g.Grow); $u.Gr1.IsChecked=(-not $g -or $g.Grow)
  if($u.Nm.Text -ne $cur.Name){ $script:quiet=$true; $u.Nm.Text=$cur.Name; $script:quiet=$false } }
function Add-Choices($panel,$key,$labels,$base){
  for($i=0;$i -lt $labels.Count;$i++){ $r=New-Object Windows.Controls.RadioButton; $r.Content=$labels[$i]; $r.Tag=@($key,($i+$base)); $r.GroupName=$key; $r.Margin='0,0,18,0'; $r.FontSize=14; $r.VerticalAlignment='Center'; $r.IsChecked=($script:tmp[$key] -eq $i+$base)
    $r.Add_Click({param($snd,$e) $script:tmp[$snd.Tag[0]]=$snd.Tag[1]; if($snd.Tag[0] -in 'Count','CatN','EtcN'){
      # みんな0にはできない
      $pn=@{Count=$script:ui.PCount;CatN=$script:ui.PCat;EtcN=$script:ui.PEtc}
      if($script:tmp['Count']+$script:tmp['CatN']+$script:tmp['EtcN'] -lt 1){ $script:tmp[$snd.Tag[0]]=1; $pn[$snd.Tag[0]].Children[1].IsChecked=$true }
      elseif($snd.Tag[1] -gt 0){ $script:sel=@{Count=0;CatN=4;EtcN=8}[$snd.Tag[0]] }; Update-Ui }}); [void]$panel.Children.Add($r) } }
function Save-Ui{
  foreach($k in 'Count','CatN','EtcN','Etcs','Upd','Peek','Mouse','Dance','Ride','Cats','Size','Speed','Ball','Meal','Area','Dogs'){ $set[$k]=$script:tmp[$k] }; $set.Auto=[bool]$script:ui.Au.IsChecked
  try{ Save-Set; Set-AutoLnk }catch{ [void][Windows.MessageBox]::Show("保存できませんでした。`n$($_.Exception.Message)",'走る犬') }
  if([HI.Eng]::Rest){ Switch-Rest }
  Sync-Births $false
  # 育ち方を変えた子：育てるに変えたら今日が0日目
  foreach($k in @($script:tmpB.Keys)){ if($script:tmpB[$k].Set -and $births.ContainsKey($k) -and $births[$k].Grow -ne $script:tmpB[$k].Grow){ $births[$k]=New-Birth $births[$k].Breed $script:tmpB[$k].Grow } }; try{ Save-Births }catch{}
  Build-Dogs; $script:uiW.Close() }
function Push-Front{ $script:uiW.Topmost=$true; [void]$script:uiW.Activate(); $script:ft=New-Object Windows.Threading.DispatcherTimer; $script:ft.Interval=[TimeSpan]::FromSeconds(1.5); $script:ft.Add_Tick({ $script:ft.Stop(); if($script:uiW){ $script:uiW.Topmost=$false } }); $script:ft.Start() }
function Show-Ui{
  if($script:uiW){ if($script:uiW.WindowState -eq 'Minimized'){$script:uiW.WindowState='Normal'}; Push-Front; return }
  $script:tmp=Copy-Set $set; $script:sel=0; $script:tmpB=@{}; foreach($k in @($births.Keys)){ $script:tmpB[$k]=@{Grow=$births[$k].Grow} }; $script:quiet=$false
  $w=Load-X @"
<Window $nsx Title="走る犬　－　犬・猫・動物を選ぶ" Width="780" SizeToContent="Height" MaxHeight="$([Windows.SystemParameters]::WorkArea.Height)" WindowStartupLocation="CenterScreen" ResizeMode="CanMinimize" Background="#FFF3F8F8" FontFamily="Yu Gothic UI,Meiryo" FontSize="14">
 <DockPanel>
  <Border DockPanel.Dock="Top" Background="#FF0E8388" Padding="20,10"><TextBlock Text="走らせる犬・猫・動物を選んでください" Foreground="White" FontSize="19" FontWeight="Bold"/></Border>
  <Border DockPanel.Dock="Bottom" Background="White" Padding="20,10" BorderBrush="#FFD0D8DA" BorderThickness="0,1,0,0"><DockPanel LastChildFill="False">
   <CheckBox x:Name="Au" DockPanel.Dock="Left" VerticalAlignment="Center" VerticalContentAlignment="Center" Content="パソコンをつけたとき、自動で走らせる"/>
   <Button x:Name="Ok" DockPanel.Dock="Right" Content="この子たちを走らせる" FontSize="16" FontWeight="Bold" Padding="22,8" Background="#FF0E8388" Foreground="White" BorderThickness="0" Cursor="Hand" IsDefault="True"/>
   <Button x:Name="Ng" DockPanel.Dock="Right" Content="変えずに閉じる" Padding="14,8" Margin="0,0,10,0" Cursor="Hand" IsCancel="True"/></DockPanel></Border>
  <ScrollViewer VerticalScrollBarVisibility="Auto"><StackPanel Margin="20,10">
   <StackPanel Orientation="Horizontal" Margin="0,0,0,4"><TextBlock Text="犬の数" FontWeight="Bold" Width="110"/><StackPanel x:Name="PCount" Orientation="Horizontal"/></StackPanel>
   <StackPanel Orientation="Horizontal" Margin="0,0,0,4"><TextBlock Text="猫の数" FontWeight="Bold" Width="110"/><StackPanel x:Name="PCat" Orientation="Horizontal"/></StackPanel>
   <StackPanel Orientation="Horizontal" Margin="0,0,0,4"><TextBlock Text="ほかの動物の数" FontWeight="Bold" Width="110"/><StackPanel x:Name="PEtc" Orientation="Horizontal"/></StackPanel>
   <WrapPanel x:Name="Slots" HorizontalAlignment="Center"/>
   <TextBlock x:Name="SelT" FontWeight="Bold" Margin="0,8,0,2"/>
   <WrapPanel x:Name="Gal"/>
   <StackPanel Orientation="Horizontal" Margin="0,8,0,0"><TextBlock Text="毛の色" FontWeight="Bold" Width="110"/><StackPanel x:Name="Cols" Orientation="Horizontal"/></StackPanel>
   <StackPanel Orientation="Horizontal" Margin="0,8,0,0"><TextBlock Text="名前" FontWeight="Bold" Width="110" VerticalAlignment="Center"/><TextBox x:Name="Nm" Width="190" Padding="4,3" MaxLength="20"/><TextBlock Text="　マウスを乗せると頭の上に出ます（なくてもよい）" Foreground="#FF56666A" VerticalAlignment="Center"/></StackPanel>
   <StackPanel Orientation="Horizontal" Margin="0,8,0,0"><TextBlock Text="育ち方" FontWeight="Bold" Width="110"/><RadioButton x:Name="Gr1" GroupName="gr" Content="赤ちゃんから育てる（30日で大人）" Margin="0,0,18,0"/><RadioButton x:Name="Gr0" GroupName="gr" Content="初めから大人"/></StackPanel>
   <Separator Margin="0,10"/>
   <StackPanel Orientation="Horizontal" Margin="0,0,0,7"><TextBlock Text="走る場所" FontWeight="Bold" Width="110"/><StackPanel x:Name="PArea" Orientation="Horizontal"/></StackPanel>
   <StackPanel Orientation="Horizontal"><TextBlock Text="大きさ" FontWeight="Bold" Width="110"/><StackPanel x:Name="PSize" Orientation="Horizontal"/></StackPanel>
   <StackPanel Orientation="Horizontal" Margin="0,7,0,0"><TextBlock Text="速さ" FontWeight="Bold" Width="110"/><StackPanel x:Name="PSpeed" Orientation="Horizontal"/></StackPanel>
   <StackPanel Orientation="Horizontal" Margin="0,7,0,0"><TextBlock Text="ボール・毛糸玉" FontWeight="Bold" Width="110"/><StackPanel x:Name="PBall" Orientation="Horizontal"/></StackPanel>
   <StackPanel Orientation="Horizontal" Margin="0,7,0,0"><TextBlock Text="ご飯" FontWeight="Bold" Width="110"/><StackPanel x:Name="PMeal" Orientation="Horizontal"/></StackPanel>
   <StackPanel Orientation="Horizontal" Margin="0,7,0,0"><TextBlock Text="のぞき見" FontWeight="Bold" Width="110"/><StackPanel x:Name="PPeek" Orientation="Horizontal"/></StackPanel>
   <StackPanel Orientation="Horizontal" Margin="0,7,0,0"><TextBlock Text="マウス" FontWeight="Bold" Width="110"/><StackPanel x:Name="PMouse" Orientation="Horizontal"/></StackPanel>
   <StackPanel Orientation="Horizontal" Margin="0,7,0,0"><TextBlock Text="ダンス" FontWeight="Bold" Width="110"/><StackPanel x:Name="PDance" Orientation="Horizontal"/></StackPanel>
   <StackPanel Orientation="Horizontal" Margin="0,7,0,0"><TextBlock Text="車・飛行機に乗る" FontWeight="Bold" Width="110" FontSize="13"/><StackPanel x:Name="PRide" Orientation="Horizontal"/></StackPanel>
   <StackPanel Orientation="Horizontal" Margin="0,7,0,0"><TextBlock Text="新しい版" FontWeight="Bold" Width="110"/><StackPanel x:Name="PUpd" Orientation="Horizontal"/></StackPanel>
  </StackPanel></ScrollViewer>
 </DockPanel>
</Window>
"@
  $u=@{}; foreach($n in 'Au','Ok','Ng','PArea','PCount','PCat','PEtc','Slots','SelT','Gal','Cols','Nm','Gr0','Gr1','PSize','PSpeed','PBall','PMeal','PPeek','PMouse','PDance','PRide','PUpd'){ $u[$n]=$w.FindName($n) }; $script:ui=$u; $script:uiW=$w
  try{ $w.Icon=[Windows.Media.Imaging.BitmapFrame]::Create([Uri](Join-Path $PSScriptRoot 'hashiru.ico')) }catch{}
  foreach($b in $kinds){ $bt=New-Object Windows.Controls.Button; $bt.Tag=$b.Id; $bt.Width=114; $bt.Height=92; $bt.Margin='2'; $bt.Cursor='Hand'; $sp=New-Object Windows.Controls.StackPanel; [void]$sp.Children.Add((New-Pic $b.Id $b.Colors[0].Name 90 62)); $tx=New-Object Windows.Controls.TextBlock; $tx.Text=$b.Name.Replace('スコティッシュ','スコティッシュ '); $tx.FontSize=$(if($b.Name.Length -gt 10){9.5}else{11.5}); $tx.HorizontalAlignment='Center'; [void]$sp.Children.Add($tx); $bt.Content=$sp
    $bt.Add_Click({param($snd,$e) $x=Get-Slot $script:tmp $script:sel; if($x.Breed -ne $snd.Tag){ $x.Breed=$snd.Tag; $x.Color=(Find-Breed $snd.Tag).Colors[0].Name; $script:tmpB["$($script:sel)"]=@{Grow=$true} }; Update-Ui}); [void]$u.Gal.Children.Add($bt) }
  Add-Choices $u.PCount 'Count' @('0匹','1匹','2匹','3匹','4匹') 0
  Add-Choices $u.PCat 'CatN' @('0匹','1匹','2匹','3匹','4匹') 0
  Add-Choices $u.PEtc 'EtcN' @('0匹','1匹','2匹','3匹','4匹') 0
  Add-Choices $u.PArea 'Area' @('画面の下だけ','画面全体（上や真ん中も走る）') 0
  Add-Choices $u.PSize 'Size' @('小','中','大') 0
  Add-Choices $u.PSpeed 'Speed' @('ゆっくり','ふつう','はやい') 0
  Add-Choices $u.PBall 'Ball' @('出さない','少なめ（8～12分）','ふつう（3～6分）','多め（1～2分）') 0
  Add-Choices $u.PMeal 'Meal' @('出さない','少なめ（20～30分）','ふつう（10～15分）','多め（4～6分）') 0
  Add-Choices $u.PMouse 'Mouse' @('追いかけない','たまに追いかける（4～8分に1回）') 0
  Add-Choices $u.PDance 'Dance' @('しない','少なめ（30～45分）','ふつう（15～25分）') 0
  Add-Choices $u.PRide 'Ride' @('乗らない','たまに乗る（4～8分）') 0
  Add-Choices $u.PUpd 'Upd' @('自分で入れ直す','自動で新しくする（インターネットで確かめる）') 0
  Add-Choices $u.PPeek 'Peek' @('しない','フォルダを開いたら、のぞきに来る') 0
  $u.Au.IsChecked=$set.Auto
  $u.Gr0.Add_Click({ $script:tmpB["$($script:sel)"]=@{Grow=$false;Set=$true} }); $u.Gr1.Add_Click({ $script:tmpB["$($script:sel)"]=@{Grow=$true;Set=$true} })
  $u.Nm.Add_TextChanged({ if(-not $script:quiet){ $z=$script:ui.Nm.Text.Trim(); $y=Get-Slot $script:tmp $script:sel; $y.Name=$z; foreach($q in $script:ui.Slots.Children){ if($q.Tag -eq $script:sel){ $q.Content.Children[2].Text=$(if($z){$z}else{$y.Color}) } } } })
  $u.Ok.Add_Click({ Save-Ui }); $u.Ng.Add_Click({ $script:uiW.Close() })
  $w.Add_Closed({ $script:uiW=$null })
  Update-Ui; $w.Show(); Push-Front }
# ---- 画面下の帯 ----
$m=New-Object Windows.Controls.ContextMenu
function New-Item2($h,$act){ $i=New-Object Windows.Controls.MenuItem; $i.Header=$h; $i.Add_Click($act); [void]$m.Items.Add($i); $i }
$mBall=New-Item2 'ボール・毛糸玉を投げる' { [HI.Eng]::StartBall() }
$mMeal=New-Item2 'ご飯をあげる' { [HI.Eng]::StartMeal() }
$mDance=New-Item2 'ダンスをする' { [HI.Eng]::StartDance() }
$mDrv=New-Item2 'みんなが車を運転する' { [void][HI.Car]::Drive() }
$mFly=New-Item2 'みんなが飛行機に乗る' { [void][HI.Car]::Flight() }
$mDog=New-Item2 '飛行機どうしで撃ち合う' { [void][HI.Car]::Fight() }
[void]$m.Items.Add((New-Object Windows.Controls.Separator))
$mRest=New-Item2 '休ませる' { Switch-Rest }
$mSet=New-Item2 '犬・猫・動物を選ぶ・設定' { Show-Ui }
$mQuit=New-Item2 '終了' { $app.Shutdown() }
$app=New-Object Windows.Application; $app.ShutdownMode='OnExplicitShutdown'
$app.Add_DispatcherUnhandledException({param($snd,$e) if(-not $Test){ try{ [IO.File]::AppendAllText((Join-Path $PSScriptRoot 'error.txt'),"$(Get-Date -f s) $($e.Exception.Message)`r`n") }catch{} } })
$script:areaKey=''
function Set-Area{ $q=Get-Area; if($q.Key -ne $script:areaKey){ $script:areaKey=$q.Key; $script:area=$q; $sg=New-Object 'Collections.Generic.List[HI.Seg]'; foreach($o in $q.Segs){ $x=New-Object HI.Seg; $x.L=$o.L;$x.R=$o.R;$x.T=$o.T;$x.B=$o.B; $sg.Add($x) }; [HI.Eng]::Segs=$sg; [HI.Eng]::PxK=$q.K; if([HI.Eng]::Ev){ [HI.Eng]::StopEv(1) } } }
Set-Area
$ball.Children[0].RenderTransform=New-Object Windows.Media.RotateTransform(0,9,9)
[HI.Eng]::Ball=$ball; [HI.Eng]::Bowls=[Windows.Controls.Canvas[]]$bowls; [HI.Eng]::Changed=[Action]{ Set-Menu }
[HI.Eng]::AddHost($ball,18,18,$true); foreach($b in $bowls){ [HI.Eng]::AddHost($b,64,36,$true) }
Sync-Births (-not $firstRun)
[HI.Eng]::MakeTag(); Build-Dogs; [HI.Eng]::Start()
# 新しくなったときは、みんなでお祝いする
if($Updated){ foreach($p in [HI.Eng]::Pets){ [HI.Eng]::Cheer($p,'新しくなったよ') } }
# ---- 自動で新しくする（update.ps1 を見えない窓で動かす。起動の1分後と、6時間ごと） ----
function Start-Update{ if(-not $set['Upd'] -or $Test -or $ShotUi){ return }; $q=Join-Path $PSScriptRoot 'update.ps1'; if(-not (Test-Path -LiteralPath $q)){ return }
  try{ Start-Process (Join-Path $env:SystemRoot 'System32\WindowsPowerShell\v1.0\powershell.exe') -ArgumentList "-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File `"$q`"" -WindowStyle Hidden }catch{} }
$script:ut=New-Object Windows.Threading.DispatcherTimer; $script:ut.Interval=[TimeSpan]::FromMinutes(1); $script:ut.Add_Tick({ $script:ut.Interval=[TimeSpan]::FromHours(6); Start-Update }); $script:ut.Start()
# 画面の変化と日付の変わり目を見る
$dt2=New-Object Windows.Threading.DispatcherTimer; $dt2.Interval=[TimeSpan]::FromSeconds(3); $dt2.Add_Tick({ Set-Area; if([HI.Eng]::Err -and -not $Test){ try{ [IO.File]::AppendAllText((Join-Path $PSScriptRoot 'error.txt'),[HI.Eng]::Err) }catch{}; [HI.Eng]::Err='' }; if((Get-Today) -ne $script:day -and -not [HI.Eng]::Ev -and -not $script:uiW){ $script:day=Get-Today; Build-Dogs } }); $dt2.Start()
$wt=New-Object Windows.Threading.DispatcherTimer([Windows.Threading.DispatcherPriority]::Input);$wt.Interval=[TimeSpan]::FromMilliseconds(400);$wt.Add_Tick({ if($opened.WaitOne(0)){ Show-Ui } });$wt.Start()
if(($firstRun -and -not $Auto -and -not $Test) -or $ShotUi){ Show-Ui }
if($ShotUi){ $script:st=New-Object Windows.Threading.DispatcherTimer;$script:st.Interval=[TimeSpan]::FromSeconds(2);$script:st.Add_Tick({ $script:st.Stop(); $c=$script:uiW.Content; $b=New-Object Windows.Media.Imaging.RenderTargetBitmap([int]($c.ActualWidth*1.5),[int]($c.ActualHeight*1.5),144,144,[Windows.Media.PixelFormats]::Pbgra32);$b.Render($c);$en=New-Object Windows.Media.Imaging.PngBitmapEncoder;$en.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($b));$f=[IO.File]::Create($ShotUi);$en.Save($f);$f.Close(); $app.Shutdown() });$script:st.Start() }
if($Test){ . (Join-Path $PSScriptRoot 'test.ps1') }
[void]$app.Run()
$mutex.ReleaseMutex()
