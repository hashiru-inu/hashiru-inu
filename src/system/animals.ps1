# 増やした犬種（7種）と、ほかの動物（9種）  ※UTF-8 BOM。breeds.ps1・cats.ps1 の後に読み込む
# 絵の決まりは犬と同じ：横160×縦118、地面 y=114。足は Leg、頭は G 'Head'、しっぽは G 'Tail'
$cw='#FFFFFAF2'; $cw2='#FFE2D8C8'
# ---- 犬 ----
function Art-Beagle($c){ $A=$c.A;$B=$c.B;$K=$c.K;$W=$cw
@"
$(Leg 'HF' 48 82 10 $cw2 $cw2 0)$(Leg 'FF' 98 82 10 $cw2 $cw2 0)
$(G 'Tail' 40 60 "$(L 'M1,2 C-6,-6 -9,-18 -6,-28' $A 7)$(L 'M-6.5,-25 C-6.8,-28 -6.5,-30 -6,-32' $W 7)")
$(P 'M34,72 C33,56 48,53 62,55 L92,50 C107,48 114,60 112,72 C110,86 98,88 84,85 L58,90 C42,93 35,84 34,72 Z' $A)
$(P 'M37,64 C42,54 58,53 70,54 L88,51 C93,58 90,68 80,70 C64,72 46,72 37,64 Z' $K)
$(P 'M58,90 C66,84 80,82 96,84 C88,88 70,91 58,90 Z' $W)$(P 'M98,50 C96,62 98,76 104,86 C114,82 116,66 112,52 Z' $W)
$(Leg 'HN' 48 82 12 $W $W 0)$(E 48.5 78 15 15 $A)$(Leg 'FN' 96 82 12 $W $W 0)
$(P 'M84,60 C86,48 90,42 96,38 L114,46 C112,52 106,58 104,66 C98,74 88,72 84,60 Z' $A)$(P 'M100,56 C98,64 100,72 104,78 C110,72 112,62 110,54 Z' $W)
$(G 'Head' 102 46 "$(E 6 -10 19 17 $A)$(P 'M9,-27 C12,-26 14,-18 14,-10 L8,-10 C7,-16 7,-22 9,-27 Z' $W)$(P 'M2,-2 C8,-10 14,-9 18,-9 C26,-11 34,-9 36,-5 C38,0 32,4 24,5 C14,9 2,10 -4,5 C-5,1 -2,0 2,-2 Z' $W)$(Tng 23 3)$(L 'M34,-3 C31,2 24,3 18,1' $mouthC 1.6)$(Nose 35.5 -7.5)$(Eye 14 -13 0.95)$(G 'Ear' -3 -17 (P 'M2,-3 C-10,-2 -14,12 -12,26 C-10,34 0,33 3,25 C6,15 7,4 2,-3 Z' $B))")
"@ }
function Art-Pug($c){ $A=$c.A;$B=$c.B;$K=$c.K
@"
$(Leg 'HF' 50 86 11 $B $B 0)$(Leg 'FF' 98 86 11 $B $B 0)
$(G 'Tail' 38 64 (L 'M2,2 C-6,-2 -8,-11 -2,-13 C4,-15 7,-9 2,-6' $A 6))
$(P 'M34,76 C33,60 46,58 60,60 L90,54 C108,52 116,66 114,78 C112,92 100,94 86,91 L58,93 C42,94 35,86 34,76 Z' $A)
$(P 'M40,64 C52,58 76,58 92,55 C86,62 60,66 40,64 Z' $B 0.5)
$(Leg 'HN' 50 86 13 $A $A 0)$(E 50 81 15 14 $A)$(Leg 'FN' 96 86 13 $A $A 0)
$(P 'M84,64 C84,52 90,46 96,44 L116,52 C114,62 108,70 102,74 C94,76 86,74 84,64 Z' $A)
$(G 'Head' 102 52 "$(P 'M14,-25 C18,-32 25,-30 25,-23 C21,-22 17,-23 14,-25 Z' $K)$(E 7 -10 20 18 $A)$(P 'M-13,-18 C-18,-27 -11,-33 -4,-29 C-4,-24 -8,-19 -13,-18 Z' $K)$(L 'M6,-22 C10,-24 15,-24 19,-22 M8,-18 C12,-20 16,-20 20,-18' $B 1.4)$(E 21 -3 10 10.5 $K)$(Tng 20 5)$(L 'M28,-2 C27,3 23,5 19,4 M28,-2 C26,1 23,1 21,0' $c.ML 1.4)$(Nose 28.5 -7 1.1 '#FF0E0E10')$(Eye 12 -13 1.15 '#FF14100E' $c.ML '#FFFFFFFF')")
"@ }
function Art-Maltese($c){ $A=$c.A;$S=$c.S
@"
$(Leg 'HF' 52 96 11 $S $S 0)$(Leg 'FF' 96 96 11 $S $S 0)
$(G 'Tail' 42 68 (Fluff '-4,-6,8 -8,-13,8 -2,-18,7 4,-14,6 -12,-6,6' $A))
$(P 'M38,84 C36,66 50,62 64,63 L92,62 C108,60 114,72 112,84 L110,104 L103,100 L97,106 L90,101 L82,106 L74,101 L66,106 L58,101 L50,106 L44,100 L39,104 Z' $A)
$(Fluff '50,72,12 64,68,12 78,68,12 92,70,12' $A)
$(L 'M50,90 l-2,10 M62,88 l-1,12 M76,88 l1,12 M90,86 l1,12 M102,82 l1,14' $S 1.6)
$(Leg 'HN' 52 96 13 $A $A 0)$(Leg 'FN' 94 96 13 $A $A 0)
$(G 'Head' 102 60 "$(Fluff '-2,-10,15 8,-12,16 4,0,13 -6,-2,10' $A)$(Fluff '4,-28,6 8,-31,5 3,-33,5' $A)$(P 'M1,-29 L-5,-33 L-5,-25 Z M3,-29 L10,-33 L10,-25 Z' $c.R)$(E 2.5 -29 2.4 2.4 $c.R2)$(Fluff '16,0,9 22,-2,8 12,6,8 20,6,7' $A)$(Tng 17 5)$(L 'M24,0 C22,4 18,4 15,2 M24,0 C25,3 27,3 28,1' $mouthC 1.4)$(Nose 25 -5)$(Eye 15 -11 1.05)$(G 'Ear' -5 -13 (P 'M2,-4 C-10,-4 -15,8 -13,22 L-8,19 L-5,26 L0,20 L5,22 C8,12 8,2 2,-4 Z' $S))")
"@ }
function Art-Collie($c){ $A=$c.A;$B=$c.B;$W=$cw
@"
$(Leg 'HF' 46 80 10 $B $cw2 14)$(Leg 'FF' 98 80 10 $cw2 $cw2 0)
$(G 'Tail' 38 62 "$(P 'M3,-3 C-10,-1 -19,10 -23,24 C-24,31 -18,33 -14,28 C-12,18 -4,8 5,4 Z' $A)$(P 'M-23,24 C-24,31 -18,33 -14,28 C-16,26 -19,25 -23,24 Z' $W)")
$(P 'M32,72 C31,56 46,52 62,54 L92,50 C107,48 114,60 112,72 C110,86 98,88 84,85 L58,90 C42,93 33,84 32,72 Z' $A)
$(P 'M60,90 C68,84 80,82 96,84 C88,88 72,91 60,90 Z' $W)
$(Leg 'HN' 46 80 12 $A $W 14)$(E 46.5 76 15 15 $A)$(Leg 'FN' 96 80 12 $W $W 0)
$(P 'M84,60 C86,48 90,42 96,38 L114,46 C112,52 106,58 104,66 C98,74 88,72 84,60 Z' $A)
$(P 'M90,46 C86,56 88,70 96,82 C108,86 116,70 114,52 C108,44 96,42 90,46 Z' $W)
$(G 'Head' 102 46 "$(P 'M6,-22 C8,-32 12,-38 16,-38 C20,-34 20,-26 18,-18 Z' $B)$(E 5 -10 19 17 $A)$(P 'M-12,-16 C-14,-28 -10,-36 -6,-38 C-2,-36 2,-30 4,-22 Z' $A)$(P 'M-6,-38 C-2,-36 1,-32 2,-28 C-2,-30 -5,-33 -6,-38 Z' $B)$(P 'M10,-28 C13,-26 14,-18 13,-10 L8,-10 C8,-18 8,-24 10,-28 Z' $W)$(P 'M2,-2 C8,-10 14,-9 18,-9 C26,-11 34,-9 36,-5 C38,0 32,4 24,5 C14,9 2,10 -4,5 C-5,1 -2,0 2,-2 Z' $W)$(Tng 23 3)$(L 'M34,-3 C31,2 24,3 18,1' $mouthC 1.6)$(Nose 35.5 -7.5)$(Eye 15 -13 0.95 '#FF2A1A12' $c.Lid)")
"@ }
function Art-Schnauzer($c){ $A=$c.A;$B=$c.B;$W=$c.W
@"
$(Leg 'HF' 50 84 10 $B $c.W2 12)$(Leg 'FF' 98 84 10 $c.W2 $c.W2 0)
$(G 'Tail' 38 60 (L 'M1,2 C-2,-4 -2,-10 0,-15' $A 6))
$(P 'M36,72 C35,60 46,56 60,57 L92,55 C106,54 112,62 111,74 L110,86 C100,88 70,88 52,88 C40,88 36,80 36,72 Z' $A)
$(P 'M54,84 L58,93 L64,88 L70,94 L76,88 L82,94 L88,88 L94,93 L100,86 L104,84 Z' $W)
$(Leg 'HN' 50 84 12 $A $W 14)$(E 50 79 14 13 $A)$(Leg 'FN' 96 84 12 $W $W 0)
$(P 'M84,62 C86,50 90,44 96,40 L114,48 C112,54 106,60 104,68 C98,76 88,74 84,62 Z' $A)
$(G 'Head' 102 46 "$(P 'M6,-22 C10,-30 16,-32 20,-28 L16,-19 Z' $B)$(P 'M-10,-14 C-10,-26 4,-28 14,-24 C24,-20 34,-16 38,-10 L38,-2 C30,2 10,4 -6,2 C-12,-2 -11,-8 -10,-14 Z' $A)$(P 'M-8,-23 C-4,-32 4,-32 7,-26 L-1,-15 Z' $A)$(P 'M-6,-24 C-3,-29 3,-29 5,-26 L-1,-19 Z' $B)$(P 'M9,-19 C14,-21 20,-20 24,-17 L23,-14 C18,-16 13,-16 9,-16 Z' $W)$(P 'M14,-11 C24,-13 36,-11 41,-6 L40,4 L36,10 L32,6 L28,12 L24,6 L20,10 L16,4 C12,2 12,-6 14,-11 Z' $W)$(Nose 39.5 -8 1.0)$(Eye 15 -12.5 0.9)")
"@ }
function Art-Bernard($c){ $A=$c.A;$Pc=$c.Pc;$K=$c.K;$W=$cw
@"
$(Leg 'HF' 46 80 13 $cw2 $cw2 0)$(Leg 'FF' 98 80 13 $cw2 $cw2 0)
$(G 'Tail' 34 60 "$(P 'M3,-3 C-8,0 -15,12 -17,27 C-17,34 -11,35 -9,30 C-8,20 -2,10 5,5 Z' $Pc)$(P 'M-17,27 C-17,34 -11,35 -9,30 C-11,28 -14,27 -17,27 Z' $W)")
$(P 'M28,72 C26,54 44,48 62,50 L92,48 C108,46 116,60 114,74 C112,90 98,92 84,90 L56,92 C38,94 29,86 28,72 Z' $A)
$(P 'M38,58 C46,46 72,46 92,48 C98,58 90,70 72,72 C56,74 42,70 38,58 Z' $Pc)
$(Leg 'HN' 46 80 15 $A $A 0)$(E 46 76 16 16 $Pc)$(Leg 'FN' 96 80 15 $A $A 0)
$(P 'M84,58 C86,46 90,40 96,36 L116,44 C114,52 108,58 106,66 C100,76 88,72 84,58 Z' $A)
$(G 'Head' 102 44 "$(E 6 -10 21 19 $Pc)$(P 'M10,-29 C14,-28 16,-18 15,-10 L8,-10 C7,-18 7,-24 10,-29 Z' $W)$(E 15 -13 6.5 5 $K)$(P 'M1,-4 C10,-10 26,-10 34,-7 C41,-4 41,4 35,8 C25,12 10,12 -1,8 C-5,4 -3,-1 1,-4 Z' $W)$(Tng 22 6)$(L 'M37,-1 C33,5 25,7 18,5' $mouthC 1.6)$(Nose 37 -5.5 1.2)$(Eye 15 -13 0.9)$(G 'Ear' -4 -18 (P 'M2,-3 C-10,-2 -14,8 -12,20 C-10,27 0,27 3,20 C6,12 6,4 2,-3 Z' $c.E))")
"@ }
function Art-Husky($c){ $A=$c.A;$B=$c.B;$W=$cw
@"
$(Leg 'HF' 48 82 10 $B $cw2 12)$(Leg 'FF' 98 82 10 $cw2 $cw2 0)
$(G 'Tail' 40 60 "$(L 'M2,4 C-8,-2 -12,-18 0,-24 C10,-26 14,-16 8,-11' $A 12)$(L 'M-6,-6 C-8,-14 -4,-20 2,-21' $W 4)")
$(P 'M34,72 C33,56 48,53 62,55 L92,50 C107,48 114,60 112,72 C110,86 98,88 84,85 L58,90 C42,93 35,84 34,72 Z' $A)
$(P 'M56,90 C64,82 80,80 98,82 C90,88 70,91 56,90 Z' $W)$(P 'M98,50 C96,62 98,76 104,86 C114,82 116,66 112,52 Z' $W)
$(Leg 'HN' 48 82 12 $A $W 14)$(E 48.5 78 15 15 $A)$(Leg 'FN' 96 82 12 $W $W 0)
$(P 'M84,60 C86,48 90,42 96,38 L114,46 C112,52 106,58 104,66 C98,74 88,72 84,60 Z' $A)$(P 'M100,52 C98,62 100,72 104,80 C112,74 114,62 112,50 Z' $W)
$(G 'Head' 102 46 "$(P 'M6,-22 C8,-34 13,-42 16,-44 C21,-36 21,-26 18,-17 Z' $B)$(E 5 -10 19 17 $A)$(P 'M-8,-6 C-6,-14 2,-16 8,-14 C12,-21 18,-21 20,-14 C26,-14 34,-10 38,-6 C40,0 32,6 22,7 C10,9 -4,8 -9,3 C-10,0 -9,-3 -8,-6 Z' $W)$(P 'M10,-28 C13,-28 14,-20 13,-15 C11,-17 9,-17 8,-15 C7,-20 8,-26 10,-28 Z' $A)$(P 'M-13,-16 C-14,-30 -11,-40 -8,-44 C-1,-38 5,-29 5,-22 Z' $A)$(P 'M-9,-21 C-10,-30 -8,-36 -7,-38 C-3,-34 1,-28 1,-23 Z' '#FFF3C8C0')$(Tng 23 3)$(L 'M34,-3 C31,2 24,3 18,1' $mouthC 1.6)$(Nose 35.5 -7.5)$(Eye 15 -12.5 0.95 $c.Eye '#FF2A1A12' '#FF2A1A12')")
"@ }
$breeds+=@(
 @{Id='beagle';Name='ビーグル';F='Art-Beagle';S=0.92;Geo=@(102,46,34,-3);Colors=@(
   @{Name='トライカラー';A='#FFCF8E4C';B='#FFB07034';K='#FF2E2A28'},@{Name='レモン＆ホワイト';A='#FFEAC98E';B='#FFD2AE6E';K='#FFE2BC7C'})},
 @{Id='pug';Name='パグ';F='Art-Pug';S=0.82;Geo=@(102,52,26,-3);Colors=@(
   @{Name='フォーン';A='#FFE6CB98';B='#FFC9A872';K='#FF2A2624';ML='#FF5A3A28'},@{Name='ブラック';A='#FF34343A';B='#FF202024';K='#FF1C1C20';ML='#FFB0A8A0'})},
 @{Id='maltese';Name='マルチーズ';F='Art-Maltese';S=0.74;Drop=7;Geo=@(102,60,23,-1);Colors=@(
   @{Name='ホワイト（ピンクのリボン）';A='#FFFFFDF8';S='#FFE8E2D6';R='#FFE8608A';R2='#FFC8406A'},@{Name='ホワイト（水色のリボン）';A='#FFFFFDF8';S='#FFE8E2D6';R='#FF5AB4E0';R2='#FF3A8CC0'})},
 @{Id='collie';Name='ボーダーコリー';F='Art-Collie';S=1.05;Geo=@(102,46,34,-3);Colors=@(
   @{Name='ブラック＆ホワイト';A='#FF2B2B30';B='#FF1B1B1F';Lid='#FF8A8A90'},@{Name='レッド＆ホワイト';A='#FF9A5A34';B='#FF7A4224';Lid='#FF3A1C0C'})},
 @{Id='schnauzer';Name='ミニチュアシュナウザー';F='Art-Schnauzer';S=0.86;Geo=@(102,46,38,-4);Colors=@(
   @{Name='ソルト＆ペッパー';A='#FF8E9096';B='#FF6E7076';W='#FFDDDAD4';W2='#FFBDBAB4'},@{Name='ブラック＆シルバー';A='#FF2E2E34';B='#FF1E1E22';W='#FFCACACE';W2='#FFA6A6AC'})},
 @{Id='bernard';Name='セントバーナード';F='Art-Bernard';S=1.32;Geo=@(102,44,36,-4);Colors=@(
   @{Name='レッド＆ホワイト';A='#FFFFF8EE';Pc='#FFB0642E';K='#FF5A3420';E='#FF8E4A20'},@{Name='ブリンドル';A='#FFFFF8EE';Pc='#FF8E5A36';K='#FF3A2418';E='#FF6A3E22'})},
 @{Id='husky';Name='シベリアンハスキー';F='Art-Husky';S=1.12;Geo=@(102,46,34,-3);Colors=@(
   @{Name='グレー（青い目）';A='#FF7E848E';B='#FF5E646E';Eye='#FF3A8AD0'},@{Name='ブラック（青い目）';A='#FF34363C';B='#FF222428';Eye='#FF3A8AD0'},@{Name='レッド（茶色い目）';A='#FFB0683A';B='#FF8E4E26';Eye='#FF5A3418'})}
)
# ---- ほかの動物 ----
# 絵は Microsoft の Fluent Emoji（MIT ライセンス。LICENSE_FluentEmoji.txt）を使う
# 1枚の絵なので、足は見えない形で持たせて（engine.cs が使う）、跳ねて進む
# $picDir は絵のあるフォルダ（app.ps1 が決める）
function Pic-Uri($f){ (New-Object Uri (Join-Path $picDir $f)).AbsoluteUri.Replace("'",'%27').Replace('&','&amp;') }
function Art-Img($c){ $h=[double]$c.H; $w=$h*[double]$c.R; $x=74-$w/2; $top=114-$h; $o='#00000000'
  $fl=$(if($c.Flip){"<Image.RenderTransform><ScaleTransform ScaleX='-1' CenterX='$($w/2)'/></Image.RenderTransform>"}else{''})
  $legs="<Canvas Visibility='Hidden'>$(Leg 'HF' 56 96 8 $o $o 0)$(Leg 'FF' 92 96 8 $o $o 0)$(Leg 'HN' 58 96 8 $o $o 0)$(Leg 'FN' 94 96 8 $o $o 0)</Canvas>"
  "$legs<Canvas x:Name='Tail' Canvas.Left='$x' Canvas.Top='100'/><Canvas x:Name='Head' Canvas.Left='$($x+$w*0.75)' Canvas.Top='$($top+$h*0.3)'/><Image Source='$(Pic-Uri $c.Img)' Width='$w' Height='$h' Canvas.Left='$x' Canvas.Top='$top' Stretch='Fill'>$fl</Image>$(if($c.Crown){$c.Crown.Replace('XX',[string]($x+$w*$c.CX)).Replace('YY',[string]($top+$h*$c.CY))})" }
$crown="<Canvas Canvas.Left='XX' Canvas.Top='YY'><Path Fill='#FFF4C430' Stroke='#FFC08A12' StrokeThickness='1' StrokeLineJoin='Round' Data='M0,11 L1.5,1 L6,6.5 L10,0 L14,6.5 L18.5,1 L20,11 Z'/><Ellipse Width='3.4' Height='3.4' Canvas.Left='8.3' Canvas.Top='6' Fill='#FFE8485A'/><Ellipse Width='2.4' Height='2.4' Canvas.Left='2.8' Canvas.Top='7' Fill='#FF4AA8E8'/><Ellipse Width='2.4' Height='2.4' Canvas.Left='14.8' Canvas.Top='7' Fill='#FF4AA8E8'/></Canvas>"
$animals=@(
 @{Id='rabbit';Name='うさぎ';F='Art-Img';Pic=1;S=0.95;Drop=4;Kind='etc';Like='cat';Cry='ぴょん！';Geo=@(105,70,6,0);Colors=@(,@{Name='うさぎ';Img='an_rabbit.png';H=74;R=1.036;Flip=$true})},
 @{Id='hamster';Name='ハムスター';F='Art-Img';Pic=1;S=0.95;Drop=4;Kind='etc';Like='cat';Cry='キュッ！';Geo=@(100,78,6,0);Colors=@(,@{Name='ハムスター';Img='an_hamster.png';H=60;R=1.08;Flip=$false})},
 @{Id='fox';Name='キツネ';F='Art-Img';Pic=1;S=0.95;Drop=4;Kind='etc';Like='dog';Cry='コン！';Geo=@(100,74,6,0);Colors=@(,@{Name='キツネ';Img='an_fox.png';H=66;R=0.973;Flip=$false})},
 @{Id='raccoon';Name='アライグマ';F='Art-Img';Pic=1;S=0.95;Drop=4;Kind='etc';Like='dog';Cry='キュルル！';Geo=@(104,77,6,0);Colors=@(,@{Name='アライグマ';Img='an_raccoon.png';H=62;R=1.219;Flip=$false})},
 @{Id='panda';Name='パンダ';F='Art-Img';Pic=1;S=0.95;Drop=4;Kind='etc';Like='dog';Cry='パンダー！';Geo=@(106,72,6,0);Colors=@(,@{Name='パンダ';Img='an_panda.png';H=70;R=1.138;Flip=$false})},
 @{Id='squirrel';Name='シマリス';F='Art-Img';Pic=1;S=0.95;Drop=4;Kind='etc';Like='cat';Cry='キュキュッ！';Geo=@(104,71,6,0);Colors=@(,@{Name='シマリス';Img='an_chipmunk.png';H=72;R=1.036;Flip=$true})},
 @{Id='monkey';Name='さる';F='Art-Img';Pic=1;S=0.95;Drop=4;Kind='etc';Like='dog';Cry='キキッ！';Geo=@(109,68,6,0);Colors=@(,@{Name='さる';Img='an_monkey.png';H=76;R=1.138;Flip=$true})},
 @{Id='beaver';Name='ビーバー';F='Art-Img';Pic=1;S=0.95;Drop=4;Kind='etc';Like='cat';Cry='カリカリ！';Geo=@(104,72,6,0);Colors=@(,@{Name='ビーバー';Img='an_beaver.png';H=70;R=1.076;Flip=$true})},
 @{Id='alpaca';Name='アルパカ';F='Art-Img';Pic=1;S=0.95;Drop=4;Kind='etc';Like='dog';Cry='フェー！';Geo=@(111,54,6,0);Colors=@(,@{Name='アルパカ';Img='an_llama.png';H=100;R=0.93;Flip=$true})},
 @{Id='owl';Name='ふくろう';F='Art-Img';Pic=1;S=0.95;Drop=4;Kind='etc';Like='cat';Cry='ホーホー！';Geo=@(97,70,6,0);Colors=@(,@{Name='ふくろう';Img='an_owl.png';H=74;R=0.785;Flip=$false})},
 @{Id='penguin';Name='ペンギン';F='Art-Img';Pic=1;S=0.95;Drop=4;Kind='etc';Like='dog';Cry='ペンペン！';Geo=@(103,71,6,0);Colors=@(,@{Name='ペンギン';Img='an_penguin.png';H=72;R=1.0;Flip=$false})},
 @{Id='bee';Name='はち';F='Art-Img';Pic=1;S=0.95;Drop=4;Kind='etc';Like='cat';Cry='ブーン！';Geo=@(97,82,6,0);Colors=@(,@{Name='はち';Img='an_honeybee.png';H=54;R=1.076;Flip=$true})},
 @{Id='queenbee';Name='女王蜂';F='Art-Img';Pic=1;S=0.95;Drop=4;Kind='etc';Like='cat';Cry='女王さまよ！';Geo=@(100,78,6,0);Colors=@(,@{Name='女王蜂';Img='an_honeybee.png';H=60;R=1.076;Flip=$true;Crown=$crown;CX=0.62;CY=-0.08})},
 @{Id='whale';Name='クジラ';F='Art-Img';Pic=1;S=0.95;Drop=4;Kind='etc';Like='dog';Cry='ザブーン！';Geo=@(105,65,6,0);Colors=@(,@{Name='クジラ';Img='an_whale.png';H=82;R=0.945;Flip=$true})}
)
