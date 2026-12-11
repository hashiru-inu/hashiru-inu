// 乗り物：犬や猫の運転・飛行機・飛行機どうしの撃ち合い（C# 5。engine.cs と一緒に読み込む）
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;

namespace HI {
// 乗り物：犬や猫の運転・飛行機（スーパーカーは依頼でやめた。前の版は「レース前」など）
public class Driver { public ImageSource Img; public double X, Y, W, H; }
class Veh { public Canvas El; public ScaleTransform Flip; public RotateTransform Tilt; public RotateTransform[] Wh; public System.Windows.Shapes.Path[] Body; public Image Head; public ScaleTransform PropS; public SkewTransform Scarf; public TextBlock Txt; public TranslateTransform Nod = new TranslateTransform(); public double V, Lag, A, W, Ph, K, LX, LY; public Ellipse[] Puff; public bool Seen; }
public static class Car {
  public static bool RideOn = true, On;  public static string Mode = ""; public static double NextRide = 1e12, X, Y; public static int Dir = 1, Drives, Flights, Fights, Downs, Shots; public static List<Driver> Heads = new List<Driver>();
  static List<Veh> run = new List<Veh>(); static Veh dogCar, plane, plane2; static double t0; static Pet rider, rider2; static int tick;
  const double WD = 240, HT = 240; static string[][] cols = { new string[] { "#FFE0242B", "#FFA3121A" }, new string[] { "#FFFFC21A", "#FFC98A00" }, new string[] { "#FF1F6FE0", "#FF124695" }, new string[] { "#FFF2F4F6", "#FFB4BDC4" }, new string[] { "#FF53C22B", "#FF2F8414" }, new string[] { "#FFFF7A1A", "#FFC4520A" } };
  static double R() { return Eng.Rnd.NextDouble(); }
  public static void TimerRide() { NextRide = RideOn ? Eng.Now + 240 + R() * 240 : 1e12; }
  public static void Reset() { Off(); TimerRide(); }
  internal static string Wheel(string n, int x) { return "<Canvas x:Name='" + n + "' Canvas.Left='" + x + "' Canvas.Top='38'><Ellipse Width='26' Height='26' Fill='#FF15181B'/><Ellipse Width='18' Height='18' Canvas.Left='4' Canvas.Top='4' Fill='#FFC9D0D5'/><Path Stroke='#FF3A4147' StrokeThickness='2.2' Data='M13,5 L13,21 M5,13 L21,13 M7.3,7.3 L18.7,18.7 M18.7,7.3 L7.3,18.7'/><Ellipse Width='5' Height='5' Canvas.Left='10.5' Canvas.Top='10.5' Fill='#FF15181B'/></Canvas>"; }
  static void Fill(Veh v, string[] k) { BrushConverter bc = new BrushConverter(); if (v.Body.Length > 0) v.Body[0].Fill = (Brush)bc.ConvertFromString(k[0]); for (int i = 1; i < v.Body.Length; i++) v.Body[i].Fill = (Brush)bc.ConvertFromString(k[1]); }
  // 絵の原点は車輪の接地点（ax, ay）。窓の (95,120) に合わせる
  static Veh Build(string art, double ax, double ay, double k, string[] body, double cx, double cy, double hw) {
    Veh v = new Veh(); v.K = k; v.El = new Canvas(); v.El.Width = WD; v.El.Height = HT; v.El.Opacity = 0; v.El.IsHitTestVisible = false;
    Canvas c = (Canvas)System.Windows.Markup.XamlReader.Parse("<Canvas xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>" + art + "</Canvas>");
    v.Flip = new ScaleTransform(k, k); v.Tilt = new RotateTransform(); TransformGroup g = new TransformGroup(); g.Children.Add(new TranslateTransform(-ax, -ay)); g.Children.Add(v.Tilt); g.Children.Add(v.Flip); g.Children.Add(new TranslateTransform(120, 150)); c.RenderTransform = g; v.El.Children.Add(c);
    v.Body = body.Select(n => (System.Windows.Shapes.Path)c.FindName(n)).ToArray(); List<RotateTransform> w = new List<RotateTransform>(); for (int i = 0; i < 2; i++) { Canvas q = c.FindName("W" + i) as Canvas; if (q != null) { RotateTransform r = new RotateTransform(0, 13, 13); q.RenderTransform = r; w.Add(r); } } v.Wh = w.ToArray();
    v.Head = c.FindName("Head") as Image; FrameworkElement p = c.FindName("Prop") as FrameworkElement; if (p != null) { v.PropS = new ScaleTransform(1, 1, 0, 24); p.RenderTransform = v.PropS; } FrameworkElement sc = c.FindName("Scarf") as FrameworkElement; if (sc != null) { v.Scarf = new SkewTransform(); sc.RenderTransform = v.Scarf; }
    v.Txt = new TextBlock(); v.Txt.Width = WD; v.Txt.TextAlignment = TextAlignment.Center; v.Txt.FontFamily = new FontFamily("Yu Gothic UI"); v.Txt.FontWeight = FontWeights.Bold; v.Txt.FontSize = 17; v.Txt.Foreground = Brushes.White; v.El.Children.Add(v.Txt); if (v.Head != null) v.Head.RenderTransform = v.Nod;
    if (v.Head != null) { v.A = cx; v.W = cy; v.Ph = hw; } Eng.AddHost(v.El, WD, HT, true); return v;
  }
  static void SetHead(Veh v, Driver h) { double k = v.Ph / h.W; v.Head.Source = h.Img; v.Head.Width = h.W * k; v.Head.Height = h.H * k; Canvas.SetLeft(v.Head, v.A + h.X * k); Canvas.SetTop(v.Head, v.W + h.Y * k); }
  static void Make() {
    if (dogCar != null) return;
    dogCar = Build("<Ellipse Canvas.Left='8' Canvas.Top='58' Width='152' Height='8' Fill='#48000000'/><Path Fill='#FF6B4A33' Data='M48,40 C46,24 52,18 60,18 L64,40 Z'/><Image x:Name='Head' Stretch='Fill'/><Path Stroke='#FF3A3F44' StrokeThickness='3' Data='M104,37 L96,28'/><Path Fill='#707FC6E0' Stroke='#FFDDE6EA' StrokeThickness='2' Data='M112,38 L100,16 L103,15 L118,38 Z'/>" +
      "<Path x:Name='B1' Data='M6,56 C2,44 8,36 24,35 L108,36 C130,36 152,40 160,48 C163,54 160,58 156,59 L148,60 A16,16 0 0 0 116,60 L58,60 A16,16 0 0 0 26,60 L10,59 Z'/><Path x:Name='B2' Data='M5,50 C50,47 120,47 162,52 L161,55 C120,51 50,51 5,54 Z'/><Path Stroke='#50000000' StrokeThickness='1.4' Data='M66,37 L66,57 M104,37 L102,57'/><Rectangle Canvas.Left='92' Canvas.Top='42' Width='8' Height='2.5' Fill='#FFE8EDF0'/><Ellipse Canvas.Left='150' Canvas.Top='42' Width='9' Height='9' Fill='#FFFFF4C0' Stroke='#FFCCD3D8' StrokeThickness='1.5'/><Path Fill='#FFFF4A3A' Data='M5,44 L11,43 L11,49 L5,49 Z'/><Rectangle Canvas.Left='152' Canvas.Top='54' Width='12' Height='4' RadiusX='2' RadiusY='2' Fill='#FFD3DADF'/><Rectangle Canvas.Left='2' Canvas.Top='54' Width='12' Height='4' RadiusX='2' RadiusY='2' Fill='#FFD3DADF'/>" +
      Wheel("W0", 29) + Wheel("W1", 119), 84, 64, 0.72, new string[] { "B1", "B2" }, 68, 34, 62);
    plane = Plane(); plane2 = Plane();
  }
  static Veh Plane() {
    Veh z = Build("<Path Stroke='#FF8A5A2E' StrokeThickness='3' Data='M70,40 L66,16 M104,40 L100,16'/><Path x:Name='B3' Data='M2,24 C0,16 6,10 14,12 L30,34 L14,38 Z'/><Path x:Name='Scarf' Fill='#FFFFF1D6' Data='M58,36 C46,32 36,38 24,33 L26,40 C38,44 48,40 58,43 Z'/><Image x:Name='Head' Stretch='Fill'/><Path x:Name='B1' Data='M10,36 C30,32 52,38 60,40 L86,40 C104,36 124,36 134,42 C140,48 136,58 126,60 L70,62 C44,60 20,50 10,42 Z'/><Path x:Name='B2' Data='M12,40 C40,50 90,52 137,48 L137,52 C90,57 40,54 13,44 Z'/><Path Fill='#60BFE4F2' Stroke='#FFDDE6EA' StrokeThickness='1.5' Data='M88,39 L84,27 L92,37 Z'/><Ellipse Canvas.Left='62' Canvas.Top='54' Width='58' Height='7' Fill='#FFFFD35A' Stroke='#FFC98A00' StrokeThickness='1'/><Path Stroke='#FF5A6268' StrokeThickness='3' Data='M96,61 L88,72 M110,61 L116,72'/><Ellipse Canvas.Left='82' Canvas.Top='70' Width='12' Height='12' Fill='#FF20252A'/><Ellipse Canvas.Left='111' Canvas.Top='70' Width='12' Height='12' Fill='#FF20252A'/><Ellipse Canvas.Left='130' Canvas.Top='43' Width='12' Height='13' Fill='#FF4A5258'/><Canvas x:Name='Prop' Canvas.Left='141' Canvas.Top='25'><Ellipse Canvas.Left='-3' Width='7' Height='48' Fill='#A0D8E0E4'/></Canvas>", 78, 60, 0.85, new string[] { "B1", "B2", "B3" }, 70, 37, 58);
    z.Puff = new Ellipse[6]; for (int i = 0; i < 6; i++) { Ellipse e = new Ellipse(); e.Fill = (Brush)new BrushConverter().ConvertFromString(i % 2 == 0 ? "#FFE9ECEE" : "#FFB9C0C5"); e.Opacity = 0; z.Puff[i] = e; z.El.Children.Insert(0, e); } return z;
  }
  static Driver Pick() {
    List<int> ok = new List<int>(); for (int i = 0; i < Eng.Pets.Count && i < Heads.Count; i++) { Pet p = Eng.Pets[i]; if (Heads[i] != null && p != Eng.Peeker && !Eng.Chasers.Contains(p) && p.Jump < 0 && p.Until < 1e8 && p.State != "party") ok.Add(i); } if (ok.Count == 0) return null;
    int k = ok[Eng.Rnd.Next(ok.Count)]; rider = Eng.Pets[k]; rider.Q.Clear(); rider.State = "sit"; rider.T0 = Eng.Now; rider.Until = 1e9; rider.W.Opacity = 0; return Heads[k];
  }
  static bool Ready { get { return !On && !Eng.Rest && Eng.Segs.Count > 0; } }
  static void Begin(string m) { On = true; Mode = m; t0 = Eng.Now; Dir = R() < 0.5 ? 1 : -1; tick = 0; }
  static double[] play; static string[] says; static double petT, lx, ly, lt;
  public static bool Drive() { if (!Ready) return false; Make(); Driver h = Pick(); if (h == null) return false; Begin("drive"); Drives++; SetHead(dogCar, h); Fill(dogCar, cols[Eng.Rnd.Next(6)]); Ride(dogCar, 250 + R() * 60); return true; }
  public static bool Flight() { if (!Ready) return false; Make(); Driver h = Pick(); if (h == null) return false; Begin("fly"); Flights++; SetHead(plane, h); plane.Head.Opacity = 1; foreach (Ellipse e in plane.Puff) e.Opacity = 0; Fill(plane, cols[Eng.Rnd.Next(6)]); Ride(plane, 250 + R() * 40); return true; }
  static void Ride(Veh v, double sp) {
    run = new List<Veh> { v }; v.V = sp; v.Lag = R(); says = new string[] { rider.Cry ?? (rider.Cat ? "ニャー！" : "ワン！"), "♪", "わーい", "♪♪", "それー！" };
    // 遊ぶ時刻：車は回転と大ジャンプ、飛行機は宙返り
    double T = (Eng.Right - Eng.Left + 200) / sp; play = new double[] { T * (0.15 + 0.06 * R()), T * (0.40 + 0.08 * R()), T * (0.68 + 0.08 * R()) }; petT = 0; lt = -1; Step2(0); v.El.Opacity = 1;
  }
  public static void Off() {
    bool was = On; On = false; foreach (Veh v in run) v.El.Opacity = 0; run = new List<Veh>(); if (rider != null) { Pet p = rider; rider = null; Back(p); } if (rider2 != null) { Pet p = rider2; rider2 = null; Back(p); } if (chute != null) chute.Opacity = 0; foreach (Tr b in trs) { b.On = false; b.El.Opacity = 0; }
    if (was) TimerRide(); Mode = "";
  }
  static void Back(Pet p) { p.W.Opacity = 1; if (p.Until > 1e8) { p.State = "sit"; p.T0 = Eng.Now; p.Until = Eng.Now + 2; } }
  // ---- 飛行機どうしの撃ち合い（あそび）：弾が当たるとけむりを出して落ち、乗っていた子はパラシュートで下りる ----
  class Tr { public Canvas El; public bool On; public double X, Y, VX, VY, End; }
  static List<Tr> trs = new List<Tr>(); static Canvas chute; static Image chHead; static double hit, shotT, cx, cy, cg, sw1, sw2; static bool second, chOn, landed; static Veh win, lose; static Driver loseH; static Driver[] hs = new Driver[2];
  static void MakeFight() {
    if (chute != null) return;
    for (int i = 0; i < 5; i++) { Tr b = new Tr(); b.El = new Canvas(); b.El.Width = 14; b.El.Height = 6; Ellipse e = new Ellipse(); e.Width = 14; e.Height = 6; e.Fill = (Brush)new BrushConverter().ConvertFromString("#FFFFE45A"); b.El.Children.Add(e); b.El.Opacity = 0; Eng.AddHost(b.El, 14, 6, true); trs.Add(b); }
    chute = new Canvas(); chute.Width = 100; chute.Height = 130; chute.Opacity = 0; chute.IsHitTestVisible = false;
    chute.Children.Add((Canvas)System.Windows.Markup.XamlReader.Parse("<Canvas xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'><Path Stroke='#FFEDEFF0' StrokeThickness='1.3' Data='M8,42 L50,92 M34,44 L50,92 M66,44 L50,92 M92,42 L50,92'/><Path Fill='#FFFF6B5A' Data='M6,44 C6,14 28,4 50,4 C72,4 94,14 94,44 C88,36 72,36 66,44 C60,36 40,36 34,44 C28,36 12,36 6,44 Z'/><Path Fill='#FFFFF4E0' Data='M34,44 C32,22 42,6 50,4 C58,6 68,22 66,44 C60,36 40,36 34,44 Z'/></Canvas>"));
    chHead = new Image(); chHead.Stretch = Stretch.Fill; chute.Children.Add(chHead); Eng.AddHost(chute, 100, 130, true);
  }
  public static bool Fight() {
    if (!Ready || Eng.Ev != null) return false; Make(); MakeFight(); Driver a = Pick(); if (a == null) return false; Pet ra = rider; Driver b = Pick(); if (b == null) { rider = null; Back(ra); return false; }
    rider2 = rider; rider = ra; Begin("fight"); Fights++; hs[0] = a; hs[1] = b; int c = Eng.Rnd.Next(6); run = new List<Veh> { plane, plane2 }; SetHead(plane, a); SetHead(plane2, b); Fill(plane, cols[c]); Fill(plane2, cols[(c + 1 + Eng.Rnd.Next(5)) % 6]);
    second = R() < 0.5; hit = second ? 15.2 : 10.4; sw1 = 4.6; sw2 = 9.6; shotT = 1.5; chOn = landed = false; petT = 0; win = second ? plane : plane2; lose = second ? plane2 : plane; loseH = second ? b : a; double V = (Eng.Right - Eng.Left + 200) / 19;
    foreach (Veh v in run) { v.V = V; v.Lag = R() * 6; v.Seen = false; v.Head.Opacity = 1; v.Txt.Text = ""; foreach (Ellipse e in v.Puff) e.Opacity = 0; } StepFight(0); foreach (Veh v in run) v.El.Opacity = 1; return true;
  }
  static double Ss(double u) { u = u < 0 ? 0 : u > 1 ? 1 : u; return u * u * (3 - 2 * u); }
  static double WaveY(double t) { return 85 * Math.Sin(t * 1.15) + 35 * Math.Sin(t * 2.3 + 1); }
  static void StepFight(double dt) {
    double t = Eng.Now - t0, W = Eng.Right - Eng.Left, f = t - hit; tick++;
    // role：1なら後ろ（撃つ側）、-1なら前（逃げる側）
    double u1 = (t - sw1) / 2, u2 = second ? (t - sw2) / 2 : -1, role = 1 - 2 * Ss(u1) + 2 * Ss(u2), bump = (u1 > 0 && u1 < 1 ? Math.Sin(u1 * Math.PI) : 0) + (u2 > 0 && u2 < 1 ? Math.Sin(u2 * Math.PI) : 0); if (f > 0) role = second ? 1 : -1;
    foreach (Veh v in run) {
      bool first = v == plane; double ro = first ? role : -role, p = v.V * t - 100 - 150 * ro, x, y, an = 0; bool down = v == lose && f > 0; if (down) p -= v.V * 0.45 * f;
      x = Dir > 0 ? Eng.Left + p : Eng.Right - p; double mx = Math.Max(Eng.Left + 1, Math.Min(Eng.Right - 1, x)), bt = Eng.Edge(mx, false), bb = Eng.Edge(mx, true);
      y = bt + (bb - bt) * 0.45 + WaveY(t - 0.3 * (1 + ro)) + (first ? -95 : 95) * bump;
      double off = 0; if (!down && f > 1 && f < 3) { double a = Math.PI * (f - 1); off = 100 * Math.Sin(a); y -= 100 * (1 - Math.Cos(a)); x += Dir * off; } // 勝った方は宙返り
      if (down) { y = cy0(f, y); }
      if (v.Seen && dt > 0) { double dx = (x - v.LX) * Dir, dy = y - v.LY; an = Math.Abs(dx) + Math.Abs(dy) > 0.3 ? Math.Atan2(dy, dx) * 57.3 : v.Tilt.Angle; if (Math.Abs(an) > 60 && off == 0 && !down) an = v.Tilt.Angle; } v.Seen = true; v.LX = x; v.LY = y;
      if (down) { an = Math.Min(50, 60 * f) + 10 * Math.Sin(t * 9); for (int i = 0; i < 6; i++) { double q = (f * 1.1 + i / 6.0) % 1, s = 12 + 34 * q; Ellipse e = v.Puff[i]; e.Width = s; e.Height = s; e.Opacity = f * 1.1 < i / 6.0 && f < 0.1 ? 0 : 0.75 * (1 - q); Canvas.SetLeft(e, 120 - Dir * 62 * q - s / 2); Canvas.SetTop(e, 128 - 78 * q - s / 2); }
        if (!chOn && f > 0.55) { chOn = true; Downs++; cx = x; cy = y - 70; double k = 46 / loseH.W; chHead.Source = loseH.Img; chHead.Width = loseH.W * k; chHead.Height = loseH.H * k; Canvas.SetLeft(chHead, 50 - loseH.W * k / 2); Canvas.SetTop(chHead, 84); v.Head.Opacity = 0; Eng.At(chute, cx - 50, cy - 65); chute.Opacity = 1; }
        if (y > bb - 14) { y = bb - 14; v.El.Opacity = Math.Max(0, v.El.Opacity - dt * 2.5); } }
      if (v.El.Opacity > 0) { Place(v, x, y, an); v.PropS.ScaleY = down ? 0.9 : 0.35 + 0.65 * Math.Abs(Math.Sin(t * 31 + v.Lag)); v.Scarf.AngleY = 7 * Math.Sin(t * 8 + v.Lag); v.Nod.Y = 2.2 * Math.Sin(t * 7 + v.Lag); }
      string say = ""; if (v == win && f > 0.3 && f < 3) say = "やったー！"; else if (down && f < 1.6) say = "わー！"; else if (f < 0) { if (bump > 0.5 && ro > 0 == (u2 <= 0 || first)) say = "くるっ"; else if (ro < -0.9 && Math.Sin(t * 1.7) > 0.75) say = "にげろー"; } if (v.Txt.Text != say) v.Txt.Text = say; Canvas.SetTop(v.Txt, 48);
      if (ro > 0.9) { X = x; Y = y; } }
    // 弾
    Veh sh = role > 0 ? plane : plane2, tg = role > 0 ? plane2 : plane; bool fin = t > hit - 1.1;
    if (f < 0 && Math.Abs(role) > 0.97 && t > shotT && t > 1.5 && (fin || t % 1.6 < 0.9)) { foreach (Tr b in trs) if (!b.On) { double d = 260.0 / 520, miss = fin ? 0 : (R() < 0.5 ? -1 : 1) * (38 + 25 * R()); b.On = true; b.X = sh.LX + Dir * 55; b.Y = sh.LY - 12; b.VX = Dir * (sh.V + 520); b.VY = (tg.LY - 12 + miss - b.Y) / d; b.End = Eng.Now + (fin ? 0.42 : 0.75); b.El.Opacity = 1; Shots++; break; } shotT = t + 0.17; }
    foreach (Tr b in trs) if (b.On) { b.X += b.VX * dt; b.Y += b.VY * dt; if (Eng.Now > b.End || f > 0) { b.On = false; b.El.Opacity = 0; } else Eng.At(b.El, b.X - 7, b.Y - 3); }
    // パラシュート
    if (chOn && !landed) { double g = Eng.Edge(Math.Max(Eng.Left + 1, Math.Min(Eng.Right - 1, cx)), true); cy += 125 * dt; cg = 14 * Math.Sin(t * 1.8); Eng.At(chute, cx + cg - 50, cy - 65);
      if (cy + 62 > g) { landed = true; chute.Opacity = 0; bool ls = lose == plane2; Pet p = ls ? rider2 : rider; if (p != null) { p.X = Math.Max(Eng.Left, Math.Min(Eng.Right - p.Wd, cx + cg - p.Wd / 2)); p.F = g; p.Vx = 0; p.Until = Eng.Now + 1.3; p.State = "shake"; p.T0 = Eng.Now; p.Q.Clear(); p.Y = p.F - 134 * p.K; Eng.At(p.W, p.X, p.Y - 36 * p.K); p.W.Opacity = 1; if (ls) rider2 = null; else rider = null; } } }
    if (Eng.Now > petT) { petT = Eng.Now + 0.3; Friends(chOn && !landed ? cx : X); }
    bool gone = win.V * t - 100 > W + 320; if (gone && (landed || !chOn)) Off(); else if (t > 45) Off();
  }
  static double cy0(double f, double y) { return y + 40 * f + 130 * f * f; }
  static void Place(Veh v, double x, double y, double tilt) { v.Flip.ScaleX = Dir * v.K; v.Tilt.Angle = tilt; Eng.At(v.El, x - 120, y - 150); }
  static void Step2(double dt) {
    if (Mode == "fight") { StepFight(dt); return; }
    double t = Eng.Now - t0, W = Eng.Right - Eng.Left; tick++; Veh v = run[0]; bool car = Mode == "drive"; double p = v.V * t - 100, off = 0, up = 0, tilt = 0, spin = 1; string say = "";
    for (int i = 0; i < 3; i++) {
      double q = t - play[i]; if (q > -0.4 && q < 2.6) say = says[(i * 2 + Drives + Flights) % says.Length];
      if (car) {
        if (i == 1) { if (q > 0 && q < 2) { double u = q / 2; p -= v.V * q; spin = Math.Cos(u * 4 * Math.PI); up += 10 * Math.Abs(Math.Sin(u * 4 * Math.PI)); } else if (q >= 2) p -= v.V * 2; } // その場でくるくる
        else { if (q > -0.7 && q < 0) tilt -= 16 * Math.Sin((q + 0.7) / 0.7 * Math.PI); if (q > 0 && q < 0.9) { double u = q / 0.9; up += 4 * 85 * u * (1 - u); tilt += -18 + 36 * u; } if (q > 0.9 && q < 1.35) { double u = (q - 0.9) / 0.45; up += 4 * 18 * u * (1 - u); } } // 前輪を上げて、大ジャンプ
      } else if (q > 0 && q < 2) { double u = q / 2, a = 2 * Math.PI * u; off += 105 * Math.Sin(a); up += 105 * (1 - Math.Cos(a)); } } // 宙返り
    double x0 = p + off, x = Dir > 0 ? Eng.Left + x0 : Eng.Right - x0, mx = Math.Max(Eng.Left + 1, Math.Min(Eng.Right - 1, x)), y;
    if (car) { if (Math.Abs(spin) < 0.15) spin = spin < 0 ? -0.15 : 0.15; y = Eng.Edge(mx, true) - 1 - up - Math.Max(0, 1.5 * Math.Sin(t * 9)); Place(v, x, y, tilt + 1.2 * Math.Sin(t * 5)); v.Flip.ScaleX *= spin; }
    else {
      double bt = Eng.Edge(mx, false), hh = Eng.Edge(mx, true) - bt; y = bt + hh * (0.48 + 0.08 * v.Lag) + 60 * Math.Sin(t * 0.9 + v.Lag * 6) - up; double an = 0; if (lt >= 0 && t > lt) { double dx = (x - lx) * Dir, dy = y - ly; an = Math.Abs(dx) + Math.Abs(dy) > 0.5 ? Math.Atan2(dy, dx) * 57.3 : v.Tilt.Angle; } lx = x; ly = y; lt = t;
      Place(v, x, y, an); v.PropS.ScaleY = 0.35 + 0.65 * Math.Abs(Math.Sin(t * 31)); v.Scarf.AngleY = 7 * Math.Sin(t * 8); }
    v.Nod.Y = 2.2 * Math.Sin(t * 7); if (v.Txt.Text != say) v.Txt.Text = say; Canvas.SetTop(v.Txt, 48 + 4 * Math.Sin(t * 6)); if (tick % 2 == 0) foreach (RotateTransform r in v.Wh) r.Angle = (r.Angle + v.V * 0.034 * 4.4 / v.K) % 360;
    X = x; Y = y; if (Eng.Now > petT) { petT = Eng.Now + 0.3; Friends(x); } if (p > W + 120) Off();
  }
  // ほかの犬や猫が追いかけて、近くまで来たら跳びはねる
  static void Friends(double x) {
    foreach (Pet d in Eng.Pets) { if (d == rider || d == rider2 || d == Eng.Peeker || Eng.Chasers.Contains(d) || d.State == "sleep" || d.State == "party" || d.Until > 1e8 || d.Jump >= 0) continue; double gap = x - (d.X + d.Wd / 2); if (Math.Abs(gap) > 900) continue; d.Q.Clear(); if (Math.Abs(gap) > 130) { d.Dir = Math.Sign(gap); if (d.State != "run") { d.State = "run"; d.T0 = Eng.Now; } d.Until = Eng.Now + 0.7; } else if (R() < 0.4) { d.Jump = 0; d.Until = Eng.Now + 1; } }
  }
  public static void Step(double dt) {
    if (On) { if (Eng.Rest) Off(); else Step2(dt); return; } if (Eng.Rest) return;
    if (Eng.Now > NextRide) { NextRide = Eng.Now + 60; if (Eng.Ev == null) { double r = R(); if (r < 0.35) Drive(); else if (r < 0.65 || !Fight()) Flight(); } }
  }
}
}
