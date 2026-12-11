# 猫の絵（8種）  ※UTF-8 BOM。breeds.ps1 の後に読み込む（E P L G Leg を使う）
function Lc($d,$s,$w,$dash='',$o=1){ "<Path Stroke='$s' StrokeThickness='$w' Opacity='$o' StrokeStartLineCap='Round' StrokeEndLineCap='Round' StrokeLineJoin='Round' $(if($dash){"StrokeDashArray='$dash' StrokeDashCap='Flat'"}) Data='$d'/>" }
function CatLeg($n,$x,$y,$wd,$c1,$c2,$st){ $s=''; if($st -and $c1 -ne '#FFFFFAF2'){ $s=Lc "M$(-$wd/2+1.5),5 L$($wd/2-1.5),6 M$(-$wd/2+1.5),11 L$($wd/2-1.5),12" $st 2 }
  Leg $n $x $y $wd $c1 $c2 8 $s }
function CatEyes($c,[double]$y,$s){ $i=''; foreach($x in 5.5,21.5){ $i+=(E $x $y (4.1*$s) (4.6*$s) $c.Lid)+(E $x $y (3.5*$s) (4*$s) $c.Eye)+(E ($x+0.4) $y (2*$s) (3.2*$s) '#FF17130F')+(E ($x+1.4) ($y-1.6) (1.1*$s) (1.1*$s) '#FFFFFFFF') }
  "<Canvas x:Name='EyeO'>$i</Canvas><Path x:Name='EyeC' Visibility='Hidden' Stroke='$($c.Ln)' StrokeThickness='1.8' StrokeStartLineCap='Round' StrokeEndLineCap='Round' Data='M2,$($y) q3.5,4 7,0 M18,$($y) q3.5,4 7,0'/>" }
function CatFace($c){ $A=$c.A;$St=$c.St;$W=$c.W; $h=''
  if($c.Fold){ $h+=(E 8 -12 22 19.5 $A) } else { 
    $h+=(P 'M-12,-16 C-13,-28 -12,-37 -9,-41 C-2,-38 4,-32 7,-26 Z' $c.EarL)+(P 'M28,-16 C29,-28 28,-37 25,-41 C18,-38 12,-32 10,-26 Z' $c.EarR)
    $h+=(P 'M-8,-23 C-9,-30 -8,-34 -7,-36 C-3,-33 0,-30 2,-27 Z' $c.In)+(P 'M24,-23 C25,-30 24,-34 23,-36 C19,-33 16,-30 15,-27 Z' $c.In)
    $h+=(E 8 -11 21 16.5 $A) }
  if($c.Cal){ $h+=(P 'M-13,-12 C-12,-24 -2,-28 6,-27.5 C7,-20 2,-13 -5,-8 C-10,-5 -13,-7 -13,-12 Z' $c.P1)+(P 'M29,-12 C28,-24 20,-27 12,-27.5 C12,-20 16,-14 22,-9 C26,-6 29,-8 29,-12 Z' $c.P2) }
  if($St){ $h+=(Lc 'M1,-25 C2,-21 2,-19 2,-18 M8,-27 L8,-19 M15,-25 C14,-21 14,-19 14,-18 M-12,-10 L-6,-9 M-11,-4 L-6,-5 M28,-10 L23,-9 M27,-4 L23,-5' $St 2.2) }
  if($W){ $h+=(P 'M13,-19 C15,-13 19,-8 23,-4 C23,3 18,6 13,6 C7,6 2,3 3,-4 C7,-8 11,-13 13,-19 Z' $W) } 
  $h+=(E 10 -2.5 5.5 4.5 $c.Mz)+(E 17 -2.5 5.5 4.5 $c.Mz)
  if($c.Fold){ $h+=(P 'M-13,-15 C-18,-23 -14,-30 -5,-29.5 C0,-29 2,-27 1,-25 C-3,-21 -7,-16 -13,-15 Z' $c.B)+(P 'M29,-15 C34,-23 30,-30 21,-29.5 C16,-29 14,-27 15,-25 C19,-21 23,-16 29,-15 Z' $c.B) }
  $h+="<Path x:Name='Tongue' Visibility='Hidden' Fill='#FFF07A8C' Data='M11,0 C11,6 16,6 16,0 Z'/>"
  $h+=(Lc 'M13.5,-4.5 L13.5,-2.5 C13,0.5 10,1 8.5,-0.5 M13.5,-2.5 C14,0.5 17,1 18.5,-0.5' $c.Ln 1.2)+(P 'M10.8,-7.5 C12,-8.5 15,-8.5 16.2,-7.5 C16,-5.5 14.5,-4.3 13.5,-4.2 C12.5,-4.3 11,-5.5 10.8,-7.5 Z' $c.Ns)
  $h+=(Lc 'M6,-3 L-10,-5 M6,-1 L-9,2 M21,-3 L37,-5 M21,-1 L36,2' $c.Wk 0.9 '' 0.8)
  $h+=(CatEyes $c $(if($c.Fold){-12.5}else{-12}) $(if($c.Fold){1.18}else{1.0}))
  # 頭を少し大きくする
  "<Canvas><Canvas.RenderTransform><ScaleTransform ScaleX='1.15' ScaleY='1.15' CenterX='4' CenterY='0'/></Canvas.RenderTransform>$h</Canvas>" }
function CatCoat($c){ $h=''
  if($c.Cal){ $h+=(P 'M40,62 C46,56 62,56 68,57 C72,70 62,78 52,76 C42,76 38,70 40,62 Z' $c.P1)+(P 'M78,57 L96,56 C102,58 102,70 94,74 C84,74 76,66 78,57 Z' $c.P2) }
  if($c.St){ if($c.Swirl){ $h+=(Lc 'M46,60 C62,56 84,58 100,60' $c.St 3)+(Lc 'M60,80 C50,78 50,66 62,65 C74,65 76,78 66,78 C61,78 60,72 65,71 M82,64 C78,72 82,80 90,82 M92,62 C89,70 92,78 98,80 M42,66 C38,74 42,80 46,82' $c.St 3.2) }
    else { $h+=(Lc 'M48,59 C45,66 47,72 50,77 M59,58 C56,65 58,71 61,76 M70,58 C67,65 69,71 72,75 M81,58 C78,65 80,71 83,75 M92,58 C89,65 91,71 94,75' $c.St 3)+(Lc 'M46,59 C62,56 84,57 98,58' $c.St 2.4) } }
  $h }
$catTail='M0,2 C-10,2 -18,-6 -18,-18 C-18,-28 -14,-34 -8,-36'
function CatTail($c){ $w=$(if($c.Fold){10}else{8}); $h=Lc $catTail $c.TailC $w
  if($c.St){ $h+="<Path Stroke='$($c.St)' StrokeThickness='$w' StrokeDashArray='0.4,0.8' Data='$catTail'/>"+(Lc 'M-13,-33 C-11,-35 -10,-36 -8,-36' $c.St $w) }
  $h }
function Art-Cat($c){ $A=$c.A;$B=$c.B; $W=$c.W; $f=$(if($W){$W}else{$A}); $f2=$(if($W){'#FFDCD6CC'}else{$B}); if($c.Sock){$f=$c.Sock;$f2='#FFDCD6CC'}
  $wd=$(if($c.Fold){11}elseif($c.Slim){8}else{9.5})
@"
$(CatLeg 'HF' 47 82 $wd $B $f2 '')$(CatLeg 'FF' 99 80 $wd $B $f2 '')
$(G 'Tail' 37 66 (CatTail $c))
$(P $(if($c.Slim){'M32,76 C31,61 46,57 62,59 L92,57 C106,55 113,66 110,77 C107,87 96,88 84,84 C70,80 60,84 50,90 C38,92 33,86 32,76 Z'}else{'M31,76 C30,60 46,55 62,57 L92,56 C108,54 115,66 112,78 C109,90 96,92 84,90 C70,88 60,90 50,92 C38,93 32,86 31,76 Z'}) $A)
$(CatCoat $c)
$(if($W){(P 'M98,62 C94,72 96,84 102,90 C111,88 115,76 111,64 Z' $W)+(P 'M56,91 C66,85 80,85 94,88 C86,93 66,93 56,91 Z' $W)})
$(CatLeg 'HN' 48 82 ($wd+1.5) $A $f $c.St)$(E 48 78 14.5 14 $(if($c.Cal){$c.P1}else{$A}))$(if($c.St){Lc 'M40,72 C46,70 52,72 56,76 M39,79 C45,77 51,79 54,83' $c.St 2.6})$(CatLeg 'FN' 97 80 ($wd+1) $(if($c.Cal){$W}else{$A}) $f $c.St)
$(P 'M88,62 C90,54 94,50 98,48 L116,52 C115,62 111,70 106,75 C98,78 90,72 88,62 Z' $A)$(if($W){P 'M101,54 C98,64 99,72 104,78 C112,74 116,62 115,53 Z' $W})
$(G 'Head' 100 52 (CatFace $c))
"@ }
# 丸くなって寝る絵（足やしっぽを別に描く）
function Art-CatCurl($c){ $A=$c.A
@"
$(P 'M32,98 C30,78 50,70 74,70 C100,70 116,82 114,100 C112,112 100,114 74,114 C46,114 34,112 32,98 Z' $A)
$(if($c.Cal){(P 'M42,84 C50,72 68,70 76,71 C78,84 66,92 54,92 C46,92 40,90 42,84 Z' $c.P1)})
$(if($c.St){Lc 'M46,80 C44,88 46,94 50,98 M57,75 C54,84 56,92 60,96 M69,72 C66,80 68,88 72,93' $c.St 3})
$(if(-not $c.St){Lc 'M46,90 C54,80 70,82 76,94' $c.B 2})$(Lc 'M40,101 C46,111 70,110 92,109' $c.B 13)$(Lc 'M40,102 C46,112 70,111 92,110' $c.TailC 10)$(if($c.St){"<Path Stroke='$($c.St)' StrokeThickness='10' StrokeDashArray='0.4,0.9' Data='M40,102 C46,112 70,111 92,110'/>"})
$(E 106 110 10 5 $c.B)$(E 106 110.5 9 4.5 $(if($c.W){$c.W}elseif($c.Sock){$c.Sock}else{$c.A}))
<Canvas x:Name='Head' Canvas.Left='88' Canvas.Top='105'>$(CatFace $c)</Canvas>
"@ }
# 毛糸玉
function Art-Yarn($f='#FFE8608A',$s='#FFB83C66'){ (E 10 10 10 10 $f)+(Lc 'M3,6 C8,3 14,5 18,10 M1,11 C7,8 13,11 16,17 M6,1.5 C4,8 5,14 9,19 M12,1 C10,8 12,14 15,18' $s 1.2)+(Lc 'M3,17 C-3,21 -9,17 -14,20' $f 1.6) }
function Art-Yarn2{ (E 10 10 10 10 '#FFE8608A')+(Lc 'M3,6 C8,3 14,5 18,10 M1,11 C7,8 13,11 16,17 M6,1.5 C4,8 5,14 9,19 M12,1 C10,8 12,14 15,18' '#FFB83C66' 1.2) }
$cw0='#FFFFFAF2'
function CatDef($n,$a,$b,$o=@{}){ $h=@{Name=$n;A=$a;B=$b;EarL=$a;EarR=$a;TailC=$a;In='#FFF3B9B0';Mz=$a;St='';W='';Eye='#FFE9B93A';Lid='#FF2A1A12';Ln='#FF5A3A28';Ns='#FFE58F93';Wk='#FFFFFFFF'}; foreach($k in @($o.Keys)){$h[$k]=$o[$k]}; $h }
$cats=@(
 @{Id='chatora';Name='茶トラ';F='Art-Cat';S=0.86;Kind='cat';Colors=@((CatDef '茶トラ' '#FFE9A04C' '#FFC97F30' @{St='#FFBE6F22';Mz='#FFF8DDB4'}),(CatDef '茶トラ白' '#FFE9A04C' '#FFC97F30' @{St='#FFBE6F22';Mz=$cw0;W=$cw0}))},
 @{Id='kijitora';Name='キジトラ';F='Art-Cat';S=0.86;Kind='cat';Colors=@((CatDef 'キジトラ' '#FF9A7F60' '#FF7A6248' @{St='#FF43352A';Mz='#FFE2D0B4';Eye='#FFC9C24A'}),(CatDef 'キジ白' '#FF9A7F60' '#FF7A6248' @{St='#FF43352A';Mz=$cw0;W=$cw0;Eye='#FFC9C24A'}))},
 @{Id='mike';Name='三毛';F='Art-Cat';S=0.84;Kind='cat';Colors=@((CatDef '三毛' $cw0 '#FFE4DCCF' @{Cal=1;P1='#FFE39A48';P2='#FF3A3438';EarL='#FFE39A48';EarR='#FF3A3438';TailC='#FF3A3438';W=$cw0;Mz=$cw0}),(CatDef 'うす三毛' $cw0 '#FFE4DCCF' @{Cal=1;P1='#FFF1CB98';P2='#FFA5A3AA';EarL='#FFF1CB98';EarR='#FFA5A3AA';TailC='#FFA5A3AA';W=$cw0;Mz=$cw0}))},
 @{Id='kuro';Name='黒猫';F='Art-Cat';S=0.86;Kind='cat';Colors=@((CatDef '黒' '#FF34343C' '#FF202026' @{In='#FF7A5560';Mz='#FF3E3E48';Ln='#FFB0A8A8';Ns='#FF5A4A50';Wk='#FFD8D8E0';Lid='#FF0E0E12';Eye='#FFF2C53A'}),(CatDef '白い靴下' '#FF34343C' '#FF202026' @{In='#FF7A5560';Mz=$cw0;Sock=$cw0;Ns='#FFE58F93';Lid='#FF0E0E12';Eye='#FFF2C53A'}))},
 @{Id='shiro';Name='白猫';F='Art-Cat';S=0.84;Kind='cat';Colors=@((CatDef '青い目' $cw0 '#FFE0D9CE' @{Eye='#FF58A8E0';Wk='#FFB8B0A4'}),(CatDef '金色の目' $cw0 '#FFE0D9CE' @{Wk='#FFB8B0A4'}))},
 @{Id='fold';Name='スコティッシュフォールド';F='Art-Cat';S=0.86;Kind='cat';Colors=@((CatDef 'クリーム' '#FFF0D6AC' '#FFD9B682' @{Fold=1;St='#FFDDB27A';Mz='#FFFFF6E6'}),(CatDef 'グレー' '#FF9CA2AC' '#FF7C828E' @{Fold=1;Mz='#FFB4BAC4';Ns='#FF6A6670';Eye='#FFE8A63A'}))},
 @{Id='ash';Name='アメリカンショートヘア';F='Art-Cat';S=0.88;Kind='cat';Colors=@((CatDef 'シルバー' '#FFC6CBD1' '#FFA2A8B0' @{Swirl=1;St='#FF444A54';Mz='#FFF0F2F4';Eye='#FF9CC45A'}),(CatDef 'ブラウン' '#FFC39A6A' '#FFA07A4C' @{Swirl=1;St='#FF4A3324';Mz='#FFEBD6B6'}))},
 @{Id='rblue';Name='ロシアンブルー';F='Art-Cat';S=0.86;Kind='cat';Colors=@(,(CatDef 'ブルー' '#FF7F8C9E' '#FF66717F' @{Slim=1;In='#FFB79AA6';Mz='#FF8B98A9';Ln='#FF3E4652';Ns='#FF55606E';Wk='#FFE6EAF0';Eye='#FF63C08A'}))}
)
