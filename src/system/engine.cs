// 走る犬 動きの本体（C# 5 で書く。Add-Type で読み込む）
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace HI {
public class Seg { public double L, R, T, B; }
public class Act { public string S; public double T; public Act(string s, double t) { S = s; T = t; } }

// ばね：ふわっと動き出して、ふわっと止まる
public class Spring {
  public double X, V, W, Z;
  public Spring(double w, double z) { W = w; Z = z; }
  public void Step(double to, double dt) {
    int n = Math.Max(1, (int)Math.Ceiling(dt / 0.008)); double h = dt / n;
    for (int i = 0; i < n; i++) { V += (W * W * (to - X) - 2 * Z * W * V) * h; X += V * h; }
  }
}

// 足：太もも・すね・足先の3つ
public class Leg {
  public RotateTransform R1 = new RotateTransform(), R2 = new RotateTransform(), R3 = new RotateTransform();
  public double HX, HY, L1, L2, A1, A2, A3; public int Side; public double Off;
  public Leg(FrameworkElement root, string n) {
    FrameworkElement a = (FrameworkElement)root.FindName(n), b = (FrameworkElement)root.FindName(n + "2"), c = (FrameworkElement)root.FindName(n + "3");
    a.RenderTransform = R1; b.RenderTransform = R2; c.RenderTransform = R3;
    HX = Canvas.GetLeft(a); HY = Canvas.GetTop(a); L1 = Canvas.GetTop(b); L2 = Canvas.GetTop(c);
    Side = n[0] == 'H' ? 1 : -1; Off = n == "HN" ? 0 : n == "FN" ? 1 : n == "HF" ? 2 : 3;
  }
  public double Len { get { return L1 + L2; } }
}
// 1つの足の目標：地面に着ける（x,上げ,足先の垂れ）か、角度で決める
public struct Foot { public bool Fk; public double X, Lift, Dr, A1, A2, A3;
  public static Foot Ground(double x, double lift, double dr) { Foot f = new Foot(); f.X = x; f.Lift = lift; f.Dr = dr; return f; }
  public static Foot Ang(double a, double b, double c) { Foot f = new Foot(); f.Fk = true; f.A1 = a; f.A2 = b; f.A3 = c; return f; } }

public class Pet {
  public Canvas W; public bool Cat, Grow; public double K, Stage; // Stage 0赤ちゃん 1子ども 2大人
  public bool Img; // 1枚の絵の子（足が動かないので、跳ねて進む）
  public string Id, Name, Sub, Cry, State = "run", Cheer; public double CheerEnd; // Sub は名札の2行目、Cry は車に乗ったときの声
  public double Drop = 14, SDrop = 17, Ang = -15, RY = -7, RR = -11, Run, Walk, MX, MY, EX, ERot, EHead, BK = 1;
  public double X, Y, F, Vx, Sl, Until, T0, Ph, Jump = -1, Bl, GaitT, Acc; public int Dir = 1; public bool Hold, Bone; public Pet Tgt;
  public List<Act> Q = new List<Act>();
  public Leg[] Legs; // HN HF FN FF
  public Spring Rot = new Spring(13, 0.9), Ty = new Spring(13, 0.9), Head = new Spring(12, 0.75), Tail = new Spring(11, 0.5), Ear = new Spring(15, 0.35), Fl = new Spring(13, 0.95), Face = new Spring(16, 1.0), Tx = new Spring(20, 0.9);
  RotateTransform rBody = new RotateTransform(0, 40, 88), rHead = new RotateTransform(), rTail = new RotateTransform(), rEar = new RotateTransform();
  TranslateTransform tBody = new TranslateTransform(); ScaleTransform sBody = new ScaleTransform(1, 1, 74, 85), sAll = new ScaleTransform(1, 1, 95, 0), sCurl = new ScaleTransform(1, 1, 74, 114), sBreath = new ScaleTransform(1, 1, 74, 100);
  FrameworkElement body, curl, dirt, bone, eyeO, eyeC, tongue, shadow; FrameworkElement[] cl = new FrameworkElement[6]; TextBlock zzz; double curlO, zY = double.NaN; bool wasSing; string last = "", dug = "";
  Foot[] ft = new Foot[4];
  public double Wd { get { return 190 * K; } }
  public double TailX { get { return Ty.X; } }

  public Pet(Canvas w, string id, bool cat, double k, double runK, double spd, double stage, double drop, double[] geo, double headK) {
    W = w; Id = id; Cat = cat; K = k; Stage = stage; Bl = Eng.Rnd.NextDouble() * 5;
    Run = 165 * runK * spd; Walk = 36 * spd; if (stage < 0.5) { Run *= 0.5; Walk *= 0.62; } else if (stage < 1.5) { Run *= 1.0; Walk *= 0.9; }
    if (drop > 0) { Drop = SDrop = drop; Ang = -9; }
    if (id == "dachs") { RY = 4; RR = -7; }
    ERot = cat ? 22 : 12; EHead = cat ? 10 : 41;
    double r1 = ERot * Math.PI / 180, r2 = (ERot + EHead) * Math.PI / 180;
    MX = geo[0] + geo[2] * headK + 10; MY = geo[1] + geo[3] * headK + 24;
    EX = 56 + (geo[0] - 40) * Math.Cos(r1) - (geo[1] - 88) * Math.Sin(r1) + headK * (geo[2] * Math.Cos(r2) - geo[3] * Math.Sin(r2));
    Legs = new string[] { "HN", "HF", "FN", "FF" }.Select(n => new Leg(w, n)).ToArray();
    body = Find("Body"); curl = Find("Curl"); dirt = Find("Dirt"); bone = Find("Bone"); eyeO = Find("EyeO"); eyeC = Find("EyeC"); tongue = Find("Tongue"); shadow = Find("Shadow"); zzz = (TextBlock)w.FindName("Zzz");
    for (int i = 0; i < 6; i++) cl[i] = Find("Cl" + i);
    TransformGroup g = new TransformGroup(); g.Children.Add(sBreath); g.Children.Add(sBody); g.Children.Add(rBody); g.Children.Add(tBody); body.RenderTransform = g;
    TransformGroup h = new TransformGroup(); h.Children.Add(new ScaleTransform(headK, headK)); h.Children.Add(rHead); Find("Head").RenderTransform = h;
    Find("Tail").RenderTransform = rTail; if (Find("Ear") != null) Find("Ear").RenderTransform = rEar;
    if (curl != null) { curl.RenderTransform = sCurl; curl.Opacity = 0; curl.Visibility = Visibility.Hidden; }
    TransformGroup a = new TransformGroup(); a.Children.Add(sAll); a.Children.Add(new ScaleTransform(k, k)); Find("All").RenderTransform = a;
    Face.X = 1; Fl.X = 1;
  }
  FrameworkElement Find(string n) { return W.FindName(n) as FrameworkElement; }
  static double Sin(double x) { return Math.Sin(x); }
  static double Smooth(double u) { u = u < 0 ? 0 : u > 1 ? 1 : u; return u * u * (3 - 2 * u); }
  public bool Moving { get { return State == "run" || State == "walk" || State == "chase" || State == "ball" || State == "carry" || State == "togo" || State == "todance" || State == "mouse" || State == "peekrun"; } }

  public bool Dancing { get { return State == "dstep" || State == "dhip" || State == "dtwo" || State == "dspin" || State == "dpose"; } }
  public void SetState(string s, double now) { if (s != State) { State = s; T0 = now; } }

  // 歩く・走るときの足。地面に着いている足は、進んだ分だけ正確に後ろへ送る
  void Gait(double dt, double now, ref double rot, ref double ty, ref double hd) {
    double v = Math.Abs(Vx) / K; double w = Smooth((Math.Abs(Vx) - Walk * 1.3) / Math.Max(20, Run * 0.75 - Walk * 1.3));
    double len = Legs[0].Len, A = len * (0.42 + 0.20 * w), duty = 0.62 - 0.22 * w;
    double f = v * duty / (2 * A); if (f > 4.2) f = 4.2; if (v < 3) A *= v / 3;
    Ph = (Ph + f * dt) % 1.0;
    double go = Smooth(v / 12);
    for (int i = 0; i < 4; i++) {
      Leg l = Legs[i];
      double ow = i == 0 ? 0 : i == 2 ? 0.75 : i == 1 ? 0.5 : 0.25, or = i == 0 ? 0 : i == 1 ? 0.12 : i == 2 ? 0.52 : 0.64;
      double p = (Ph + ow + (or - ow) * w + 2) % 1.0, x, lift = 0, dr = 0;
      if (p < duty) x = A - 2 * A * p / duty;
      else { double u = (p - duty) / (1 - duty); x = -A + 2 * A * Smooth(u); lift = Sin(Math.PI * u) * len * (0.22 + 0.22 * w) * go; dr = Sin(Math.PI * Math.Min(1, u * 1.25)) * (28 + 22 * w) * go; }
      ft[i] = Foot.Ground(x, lift, dr);
    }
    double t = Ph * 2 * Math.PI;
    rot = w * 4.2 * Math.Cos(t + 0.5); ty = 1.8 + (1 - w) * -0.7 * Sin(2 * t) * go + w * (-3.2 - 3.4 * Sin(t + 0.2)); hd = -rot * 0.8 + (1 - w) * 2.2 * Sin(2 * t) * go;
    if (Stage < 0.5) { rot += 2.4 * Sin(now * 5.3) * go; hd += 4 * Sin(now * 3.1) * go; } // よちよち
  }

  public void Pose(double now, double dt) {
    double rot = 0, ty = 0, tx = 0, hd = 0, tail = 0, ear = 0, fl = 1, q = now - T0; string st = State; double n = now;
    for (int i = 0; i < 4; i++) ft[i] = Foot.Ground(0, 0, 0);
    double rate = 16;
    bool air = Jump >= 0 || st == "peekup" || st == "peekdown"; double jp = Jump >= 0 ? Jump / 0.7 : Math.Min(1, q / 0.65);
    if (air) { ft[0] = Foot.Ang(50, 14, 20); ft[1] = Foot.Ang(44, 18, 20); ft[2] = Foot.Ang(-58, 22, 20); ft[3] = Foot.Ang(-50, 26, 20); rot = -10 + 22 * Smooth(jp); tail = 20; ear = -25; hd = -rot * 0.5; }
    else if (Moving || (st == "sit" && Math.Abs(Vx) > 12)) {
      Gait(dt, now, ref rot, ref ty, ref hd); GaitT = Math.Min(1, GaitT + dt * 4); rate = 16 + 60 * GaitT;
      double sp = Math.Min(1, Math.Abs(Vx) / Math.Max(1, Run)); double t = Ph * 2 * Math.PI;
      if (Img) { double go2 = Math.Min(1, Math.Abs(Vx) / K / 12); ty = -Math.Abs(Sin(t)) * (5 + 7 * sp) * go2; rot = -5 * Math.Cos(t) * go2; hd = 0; }
      if (Cat) tail = sp > 0.5 ? -35 + 8 * Sin(t) : 8 + 5 * Sin(n * 3); else tail = sp > 0.5 ? 13 * Sin(t) : 11 * Sin(n * 8);
      ear = sp * (-14 + 12 * Sin(t));
    }
    else {
      GaitT = 0;
      switch (st) {
        case "sit": case "look": case "groom": case "scratch":
          rot = Ang; ty = Drop; ft[0] = Foot.Ground(15, 0, 0); ft[1] = Foot.Ground(12, 0, 0); ft[3] = Foot.Ground(-2, 0, 0);
          hd = -rot * 0.6 + 2.5 * Sin(n * 1.2); tail = Cat ? -40 + 8 * Sin(n * 1.6) : 14 * Sin(n * 9);
          if (st == "look") { hd = -rot * 0.6 + (Sin(q * 1.5) > 0 ? 17 : -9); if (!Cat) tail = 10 * Sin(n * 7); }
          if (st == "groom") { double z = Sin(n * 7); ft[2] = Foot.Ang(-72 + 5 * z, -62 + 7 * z, 0); hd = 20 + 7 * z; tail = -40 + 6 * Sin(n * 1.6); }
          if (st == "scratch") { double z = Sin(n * 24); rate = 45; ft[0] = Foot.Ang(-66 + 5 * z, -64 + 20 * z, 0); hd = 24 + 3 * z; tail = -20; ear = 8 * z; }
          break;
        case "eat": rot = ERot; hd = EHead + (Cat ? 3 * Sin(n * 8) : 5 * Sin(n * 9)); ft[2] = Foot.Ground(11, 0, 0); ft[3] = Foot.Ground(7, 0, 0); tail = Cat ? 5 * Sin(n * 2) : 18 * Sin(n * 10); ear = -30; break;
        case "tug": { double z = Sin(n * 15); rot = 10 + 2 * z; tx = -5 - 2 * z; ty = 3; hd = -14 + 7 * Sin(n * 11); ft[0] = Foot.Ground(-9, 0, 0); ft[1] = Foot.Ground(-6, 0, 0); ft[2] = Foot.Ground(14, 0, 0); ft[3] = Foot.Ground(10, 0, 0); tail = Cat ? -30 + 12 * Sin(n * 6) : 22 * Sin(n * 14); ear = -20; rate = 30; break; }
        case "stretch": rot = 14; hd = -18; ft[2] = Foot.Ground(19, 0, 0); ft[3] = Foot.Ground(15, 0, 0); ft[0] = Foot.Ground(-3, 0, 0); tail = Cat ? 12 + 4 * Sin(n * 3) : 20 * Sin(n * 11); break;
        case "roll": {
          double a = Sin(n * 3.4), b = Sin(n * 5.1);
          if (q < 0.5 || n > Until - 0.5) { ty = 17; Lie(); hd = 16; }
          else { fl = -1; rot = RR + 3 * a; ty = RY; ft[0] = Foot.Ang(42 + 12 * b, -48 + 14 * a, 0); ft[1] = Foot.Ang(28 - 12 * a, -40 - 14 * b, 0); ft[2] = Foot.Ang(-40 + 14 * a, 62 + 16 * b, 30); ft[3] = Foot.Ang(-26 - 14 * b, 52 - 16 * a, 30); hd = 82 + 5 * a; tail = (Cat ? -78 : -58) + 8 * b; ear = 20; }
          break; }
        case "loaf": ty = 19; ft[0] = Foot.Ground(17, 0, 0); ft[1] = Foot.Ground(15, 0, 0); ft[2] = Foot.Ang(72, -150, 75); ft[3] = Foot.Ang(72, -150, 75); hd = 2 + 2 * Sin(n * 0.9); tail = -62 + 5 * Sin(n * 1.3); break;
        case "lie": ty = SDrop; Lie(); hd = 2 + 3 * Sin(n * 1.1); tail = 6 * Sin(n * 4); break;
        case "wiggle": rot = 12 + 2 * Sin(n * 15); ft[2] = Foot.Ground(13, 0, 0); ft[3] = Foot.Ground(9, 0, 0); ft[0] = Foot.Ground(4, Math.Max(0, 3 * Sin(n * 15)), 0); ft[1] = Foot.Ground(2, Math.Max(0, -3 * Sin(n * 15)), 0); hd = -14; tail = -8 + 14 * Sin(n * 8); rate = 30; break;
        case "dig": { double z = n * 17; rot = 13 + 1.5 * Sin(z); ft[2] = Foot.Ground(13 - 10 * Math.Cos(z), Math.Max(0, 9 * Sin(z)), 25 * Math.Max(0, Sin(z))); ft[3] = Foot.Ground(13 + 10 * Math.Cos(z), Math.Max(0, -9 * Sin(z)), 25 * Math.Max(0, -Sin(z))); hd = (Cat ? 6 : 26) + 4 * Sin(z); tail = (Cat ? -8 : 0) + 14 * Sin(n * 9); ear = -14; rate = 50; break; }
        case "shake": { double z = Sin(n * 30); rot = 3.2 * z; ty = 1.5; hd = 20 * Sin(n * 30 + 1); tail = 30 * z; ear = 40 * z; rate = 40; break; }
        case "tumble": rot = 12; ty = 11; hd = 22; ft[2] = Foot.Ang(-98, 4, 70); ft[3] = Foot.Ang(-92, 4, 70); ft[0] = Foot.Ground(-8, 4, 20); tail = 20; ear = -20; break;
        case "party": { double z = Math.Abs(Sin(n * 6)); rot = -6 * z; ty = -9 * z; hd = -6; tail = 24 * Sin(n * 14); ear = -20 * z; break; }
        case "peek": hd = Sin(q * 1.9) > 0.1 ? 11 : -8; tail = 12 * Sin(n * 7); ear = -6; break;
        // ---- ダンス（みんな同じ拍で動く。1秒に2拍） ----
        case "dstep": { double z = Sin(n * 6.283); tx = 6 * z; rot = 4 * z; ty = 2.5 * Math.Abs(Sin(n * 6.283)); ft[2] = Foot.Ground(2 + 5 * Math.Max(0, z), 13 * Math.Max(0, z), 30 * Math.Max(0, z)); ft[3] = Foot.Ground(0, 13 * Math.Max(0, -z), 30 * Math.Max(0, -z)); ft[0] = Foot.Ground(0, 8 * Math.Max(0, -z), 20 * Math.Max(0, -z)); ft[1] = Foot.Ground(0, 8 * Math.Max(0, z), 20 * Math.Max(0, z)); hd = -rot + 9 * Sin(n * 12.566); tail = 24 * z; ear = -10 * z; rate = 34; break; }
        case "dhip": { double z = Sin(n * 12.566); tx = 5 * z; rot = 13 + 4 * z; ft[2] = Foot.Ground(15, 0, 0); ft[3] = Foot.Ground(11, 0, 0); ft[0] = Foot.Ground(3, 6 * Math.Max(0, z), 0); ft[1] = Foot.Ground(1, 6 * Math.Max(0, -z), 0); hd = -16 + 5 * Sin(n * 6.283); tail = (Cat ? -20 : 0) + 42 * z; rate = 40; break; }
        case "dtwo": { double z = Sin(n * 12.566), up = Stage < 0.5 ? -22 : SDrop != 17 || Legs[0].Len < 24 ? -26 : -44; rot = up + 4 * Sin(n * 6.283); tx = 4 * Sin(n * 6.283) + up * -0.2; ty = 1 + 2.5 * z; ft[0] = Foot.Ground(13, 0, 0); ft[1] = Foot.Ground(6, 0, 0); ft[2] = Foot.Ang(-52 + 30 * z, -42, 25); ft[3] = Foot.Ang(-44 - 30 * z, -42, 25); hd = -up * 0.75 + 6 * z; tail = (Cat ? 10 : 18) * z; ear = 12 * z; rate = 34; break; }
        case "dspin": { double z = Sin(n * 12.566), y = Math.Abs(Sin(n * 6.283)); ty = -7 * y; rot = -4; ft[0] = Foot.Ground(0, 6 * y, 12); ft[1] = Foot.Ground(0, 6 * y, 12); ft[2] = Foot.Ground(3, 12 * Math.Max(0, z) + 6 * y, 20); ft[3] = Foot.Ground(3, 12 * Math.Max(0, -z) + 6 * y, 20); hd = -4; tail = 20; ear = -12; rate = 34; break; }
        case "dpose": rot = Ang - 4; ty = Drop; ft[0] = Foot.Ground(15, 0, 0); ft[1] = Foot.Ground(12, 0, 0); ft[2] = Foot.Ang(-108, -14, 0); ft[3] = Foot.Ground(0, 0, 0); hd = -rot * 0.5 - 10; tail = Cat ? -40 + 10 * Sin(n * 6) : 22 * Sin(n * 14); rate = 26; break;
        case "sleep": ty = SDrop; Lie(); hd = 16 + 1.5 * Sin(n * 1.6); tail = -18; ear = -4; break;
        default: tail = 8 * Sin(n * 6); break;
      }
    }
    bool dance = !air && Dancing; if (dance && Stage < 0.5) { rot += 4 * Sin(n * 5.3); hd += 5 * Sin(n * 3.1); } // 赤ちゃんはよろける
    bool gait = GaitT > 0.5 && Moving && !air;
    Rot.W = Ty.W = gait ? 26 : st == "shake" ? 34 : st == "party" || st == "wiggle" || dance ? 24 : 12;
    Head.W = st == "shake" ? 34 : gait || dance ? 20 : 11; Tail.W = st == "shake" ? 30 : dance ? 22 : 13; Ear.W = st == "shake" ? 34 : 16;
    Rot.Step(rot, dt); Tx.Step(tx, dt); Ty.Step(ty, dt); Head.Step(hd, dt); Tail.Step(tail, dt); Ear.Step(ear, dt); Fl.Step(fl, dt);
    // 向きを変える：まず減速してから、振り向く
    Face.Step(Math.Abs(Vx) < Run * 0.4 || Math.Sign(Vx) == Dir ? Dir : (Face.X >= 0 ? 1 : -1), dt); if (dance && st == "dspin") { Face.X = Dir * Math.Cos(q * 5.236); Face.V = 0; } double fx = Face.X; if (fx > 1) fx = 1; if (fx < -1) fx = -1; if (Math.Abs(fx) < 0.06) fx = fx < 0 ? -0.06 : 0.06;
    rBody.Angle = Rot.X; tBody.Y = Ty.X; tBody.X = Tx.X; rHead.Angle = Head.X; rTail.Angle = Tail.X; rEar.Angle = Ear.X; sBody.ScaleY = Math.Abs(Fl.X) < 0.05 ? 0.05 : Fl.X; sAll.ScaleX = fx;
    sBreath.ScaleY = gait || air ? 1 : 1 + 0.010 * Sin(n * 2.1 + Bl);
    double k1 = 1 - Math.Exp(-dt * rate);
    for (int i = 0; i < 4; i++) Solve(Legs[i], ft[i], k1, fl < 0);
    Faces(now, dt, air, fl);
  }
  void Lie() { ft[0] = Foot.Ground(17, 0, 0); ft[1] = Foot.Ground(14, 0, 0); ft[2] = Foot.Ang(-66, -18, 80); ft[3] = Foot.Ang(-60, -22, 78); }
  // 足先の位置から、ひざの曲げ方を求める
  void Solve(Leg l, Foot f, double k, bool flip) {
    double t1, t2, t3;
    if (f.Fk) { t1 = f.A1; t2 = f.A2; t3 = f.A3; }
    else {
      double r = Rot.X * Math.PI / 180, c = Math.Cos(r), s = Math.Sin(r), px = l.HX - 40, py = l.HY - 88;
      double wx = 40 + px * c - py * s + Tx.X, wy = 88 + px * s + py * c + Ty.X;
      double dx = l.HX + f.X - wx, dy = l.HY + l.Len - f.Lift - wy; if (dy < 2) dy = 2;
      double vx = dx * c + dy * s, vy = -dx * s + dy * c, d = Math.Sqrt(vx * vx + vy * vy), mx = l.Len - 0.05, mn = Math.Abs(l.L1 - l.L2) + 3; if (d > mx) d = mx; if (d < mn) d = mn;
      double th = Math.Atan2(-vx, vy), a = Math.Acos(Math.Max(-1, Math.Min(1, (l.L1 * l.L1 + d * d - l.L2 * l.L2) / (2 * l.L1 * d)))), b = Math.Acos(Math.Max(-1, Math.Min(1, (l.L2 * l.L2 + d * d - l.L1 * l.L1) / (2 * l.L2 * d))));
      t1 = (th + l.Side * a) * 180 / Math.PI; t2 = -l.Side * (a + b) * 180 / Math.PI; t3 = -(Rot.X + t1 + t2) + f.Dr;
    }
    l.A1 += (t1 - l.A1) * k; l.A2 += (t2 - l.A2) * k; l.A3 += (t3 - l.A3) * k;
    l.R1.Angle = l.A1; l.R2.Angle = l.A2; l.R3.Angle = l.A3;
  }
  static void Vis(FrameworkElement e, bool on) { if (e != null) { Visibility v = on ? Visibility.Visible : Visibility.Hidden; if (e.Visibility != v) e.Visibility = v; } }
  void Faces(double now, double dt, bool air, double fl) {
    string st = State; bool sl = !air && st == "sleep", up = !air && st == "roll" && fl < 0;
    bool shut = !air && (sl || up || st == "groom" || st == "loaf" || st == "scratch" || (st == "stretch" && Cat)), blink = !shut && (now + Bl) % 3.7 < 0.14;
    bool cheer = Cheer != null && now < CheerEnd;
    bool dn = !air && Dancing, sing = dn && !cheer; int nt = sing ? 1 + (int)(now * 2) % 2 : 0;
    string key = sl + "" + shut + up + blink + cheer + nt;
    if (key != last) { last = key; Vis(eyeO, !(shut || blink)); Vis(eyeC, shut || blink); Vis(zzz, sl || cheer || sing || (up && Cat)); zzz.Text = cheer ? Cheer : nt == 1 ? "♪" : nt == 2 ? "♫" : sl ? "z z Z" : "ゴロゴロ"; if (!Cat) Vis(tongue, !shut || up); }
    if (sl || up) zzz.Opacity = 0.5 + 0.5 * Sin(now * 1.6); else if (cheer || sing) zzz.Opacity = 1;
    if (double.IsNaN(zY)) zY = Canvas.GetTop(zzz); if (sing != wasSing || sing) { wasSing = sing; Canvas.SetTop(zzz, sing ? -14 * K - 8 * Math.Abs(Sin(now * 6.283)) : zY); zzz.Opacity = 1; }
    if (Cat && curl != null) { // 丸くなる絵へ、ゆっくり入れ替える
      bool c = sl && now - T0 > 0.8; double o = curlO + (c ? dt : -dt) * 3.2; if (o < 0) o = 0; if (o > 1) o = 1;
      if (o != curlO) { curlO = o; curl.Opacity = Math.Min(1, o * 1.6); body.Opacity = Math.Min(1, (1 - o) * 1.6); Vis(curl, o > 0); Vis(body, o < 1); }
      if (o > 0) sCurl.ScaleY = 1 + 0.014 * Sin(now * 1.8);
    }
    string dg = !air && st == "dig" && Math.Abs(Vx) < 15 ? (Bone && now > Until - 1.6 ? "bone" : "dig") : "";
    if (dg != dug) { dug = dg; Vis(dirt, dg != ""); Vis(bone, dg == "bone"); }
    if (dg != "") for (int i = 0; i < 6; i++) { double u = (now * 1.7 + i / 6.0) % 1.0; Canvas.SetLeft(cl[i], 104 - (44 + 9 * i) * u); Canvas.SetTop(cl[i], 110 - (80 + 12 * (i % 3)) * u + (84 + 12 * (i % 3)) * u * u); }
    Vis(shadow, !air);
  }
}

public class Host { public Window W; public IntPtr P; public int X = -99999, Y = -99999; }
public class Event { public string Kind; public double T0, X, H, VX, VH, F, Sl, End; public int Hits, Steals, Fin; public double Safe, Wait, TugT; public Pet Own, Riv, Last; public double[] Bx, Food; public int[] Face; }

public static class Eng {
  [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
  [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
  [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int w, int t, uint f);
  [DllImport("winmm.dll")] static extern uint timeBeginPeriod(uint p);
  public static Random Rnd = new Random(); public static List<Pet> Pets = new List<Pet>(); public static List<Seg> Segs = new List<Seg>(); public static double PxK = 1; public static bool Wide, Rest;
  public static double[] BallT, MealT; public static double NextBall = 1e12, NextMeal = 1e12, Now, Prev; public static Event Ev; public static Canvas Ball; public static Canvas[] Bowls; public static Action Changed;
  static Dictionary<FrameworkElement, Host> hosts = new Dictionary<FrameworkElement, Host>(); static System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew(); static DispatcherTimer timer; public static int Frames; public static List<double> Gaps, Cost; public static string Err = "";
  static double R() { return Rnd.NextDouble(); }
  public static double Left { get { return Segs[0].L; } } public static double Right { get { return Segs[Segs.Count - 1].R; } }
  public static double Time { get { return clock.Elapsed.TotalSeconds; } }

  public static void AddHost(Canvas el, double wd, double ht, bool thru) {
    Window h = new Window(); h.Title = "走る犬"; h.WindowStyle = WindowStyle.None; h.AllowsTransparency = true; h.Background = null; h.ShowInTaskbar = false; h.ShowActivated = false; h.ResizeMode = ResizeMode.NoResize; h.Width = wd; h.Height = ht; h.Left = -30000; h.Top = -30000;
    Canvas cv = new Canvas(); cv.Children.Add(el); h.Content = cv; h.Show(); IntPtr p = new WindowInteropHelper(h).Handle;
    SetWindowLong(p, -20, GetWindowLong(p, -20) | 0x08000080 | (thru ? 0x20 : 0)); SetWindowPos(p, (IntPtr)1, 0, 0, 0, 0, 0x13);
    Host o = new Host(); o.W = h; o.P = p; hosts[el] = o;
  }
  static double Pad(Pet p) { return 36 * p.K; }
  internal static void At(FrameworkElement el, double x, double y) { Host h = hosts[el]; int ix = (int)Math.Round(x / PxK), iy = (int)Math.Round(y / PxK); if (ix != h.X || iy != h.Y) { h.X = ix; h.Y = iy; SetWindowPos(h.P, IntPtr.Zero, ix, iy, 0, 0, 0x4615); } }
  public static void Clear() { tagP = null; if (tag != null) tag.Opacity = 0; StopPeek(); StopMouse(); if (Ev != null) StopEv(0); foreach (Pet p in Pets) { hosts[p.W].W.Close(); hosts.Remove(p.W); } Pets.Clear(); }
  public static void Add(Pet p) {
    p.X = Left + R() * Math.Max(1, Right - Left - p.Wd); Seg g = Segs[0]; foreach (Seg s in Segs) if (p.X >= s.L && p.X < s.R) g = s;
    p.F = NewF(g, 140 * p.K); p.Sl = (R() - 0.5) * 1.4; p.Dir = R() < 0.5 ? 1 : -1; p.Face.X = p.Dir; p.Until = Now + 2 + R() * 3;
    double pad = Eng.Pad(p); AddHost(p.W, p.W.Width, p.W.Height + pad, false); Canvas.SetTop(p.W, pad); Pets.Add(p); Canvas w = p.W; w.MouseLeftButtonDown += delegate { DoJump(p); };
  }

  // ---- フォルダの窓が開いたら、のぞきに来る（窓の位置と種類だけを見る。名前や中身は見ない） ----
  [StructLayout(LayoutKind.Sequential)] struct RC { public int L, T, R, B; }
  delegate bool EnumCb(IntPtr h, IntPtr p);
  [DllImport("user32.dll")] static extern bool EnumWindows(EnumCb cb, IntPtr p);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, System.Text.StringBuilder s, int n);
  [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
  [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
  [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out RC r, int n);
  public static bool PeekOn = true; public static Pet Peeker; public static int PeekCount; static HashSet<IntPtr> known; static IntPtr peekH; static double peekScan, peekT, peekNext, peekX, peekF0, peekWait; static bool peekFront; static IntPtr waitH;
  static bool Rect(IntPtr h, out RC r) { r = new RC(); return IsWindowVisible(h) && !IsIconic(h) && DwmGetWindowAttribute(h, 9, out r, 16) == 0 && r.R - r.L > 150; }
  static void Z(Pet d, IntPtr after) { SetWindowPos(hosts[d.W].P, after, 0, 0, 0, 0, 0x13); }
  internal static Seg SegAt(double x) { foreach (Seg s in Segs) if (x >= s.L && x < s.R) return s; return null; }
  static void Scan() {
    if (Now < peekScan) return; peekScan = Now + 0.35;
    HashSet<IntPtr> cur = new HashSet<IntPtr>(); System.Text.StringBuilder sb = new System.Text.StringBuilder(64);
    EnumWindows(delegate(IntPtr h, IntPtr p) { if (IsWindowVisible(h) && !IsIconic(h)) { sb.Length = 0; GetClassName(h, sb, 64); if (sb.ToString() == "CabinetWClass") cur.Add(h); } return true; }, IntPtr.Zero);
    if (known != null && PeekOn) foreach (IntPtr h in cur) if (!known.Contains(h)) { waitH = h; peekWait = Now + 0.7; }
    known = cur;
    if (waitH != IntPtr.Zero && Now > peekWait) { IntPtr h = waitH; waitH = IntPtr.Zero; if (Now > peekNext) Peek(h); }
    if (Peeker != null && (Peeker.State == "peek" || Peeker.State == "peekup")) { if (peekFront) Z(Peeker, IntPtr.Zero); else Z(Peeker, peekH); }
  }
  public static void Peek(IntPtr h) {
    RC r; if (Peeker != null || Ev != null || Rest || !PeekOn || Pets.Count == 0 || !Rect(h, out r)) return;
    double l = r.L * PxK, w = (r.R - r.L) * PxK, t = r.T * PxK; Pet best = null; double bd = 1e12;
    foreach (Pet d in Pets) { if (d.Jump >= 0 || d.State == "party" || Chasers.Contains(d)) continue; double q = Math.Abs(d.X + d.Wd / 2 - l - w / 2) + (d.State == "sleep" ? 3000 : 0); if (q < bd) { bd = q; best = d; } }
    if (best == null) return;
    double lo = l + w * 0.08, hi = Math.Max(lo, l + w * 0.92 - best.Wd); peekX = Math.Max(lo, Math.Min(hi, best.X)); peekX = Math.Max(Left, Math.Min(Right - best.Wd, peekX));
    Seg g = SegAt(peekX + best.Wd / 2); if (g == null) return;
    peekFront = t - g.T < best.MY * best.K + 4; // 上にすき間がない（画面いっぱいなど）ときは、窓の手前に来て見る
    peekH = h; peekT = Now; Peeker = best; best.Q.Clear(); best.Hold = false; best.Until = 1e9; best.SetState("peekrun", Now); PeekCount++;
  }
  static double PeekFoot(Pet d, RC r) { return r.T * PxK + (134 - d.MY - 2) * d.K; }
  public static void StopPeek() { Pet d = Peeker; if (d == null) return; Peeker = null; peekNext = Now + 25; if (hosts.ContainsKey(d.W)) Z(d, (IntPtr)1); d.Hold = false; if (d.Until > 1e8) Set(d, "sit", 2); }
  static void StepPeek(double dt) {
    Scan(); Pet d = Peeker; if (d == null) return;
    RC r; bool ok = Rect(peekH, out r) && PeekOn; double q = Now - d.T0;
    if (d.State == "peekrun") {
      if (!ok || Now - peekT > 12) { StopPeek(); return; }
      double gap = peekX - d.X; if (Math.Abs(gap) > 8) d.Dir = Math.Sign(gap);
      else { d.Vx = 0; peekF0 = d.F; if (peekFront) { Z(d, IntPtr.Zero); d.SetState("peek", Now); } else { Z(d, peekH); d.SetState("peekup", Now); } }
    } else if (d.State == "peekup") {
      if (!ok) { d.SetState("peekdown", Now); peekX = d.F; return; }
      double u = Math.Min(1, q / 0.65), to = PeekFoot(d, r); d.F = peekF0 + (to - peekF0) * u * u * (3 - 2 * u); if (u >= 1) d.SetState("peek", Now);
    } else if (d.State == "peek") {
      if (!ok || q > 6.5) { if (peekFront) { StopPeek(); Set(d, "look", 1.5); } else { peekX = d.F; d.SetState("peekdown", Now); } return; }
      if (!peekFront) { double s = Math.Sin(q * 2.4 - 1.2), dip = s < -0.45 ? (-0.45 - s) / 0.55 : 0; d.F = PeekFoot(d, r) + dip * 26 * d.K; }
    } else if (d.State == "peekdown") {
      double u = Math.Min(1, q / 0.6), to = peekF0; d.F = peekX + (to - peekX) * u * u; if (u >= 1) { d.F = to; StopPeek(); Set(d, "look", 2); }
    } else Peeker = null;
  }
  static bool InPeek(Pet d) { return d == Peeker && (d.State == "peekup" || d.State == "peekdown" || d.State == "peek"); }

  // ---- たまに、マウスを追いかける ----
  [StructLayout(LayoutKind.Sequential)] struct PNT { public int X, Y; }
  [DllImport("user32.dll")] static extern bool GetCursorPos(out PNT p);
  public static bool MouseOn = true; public static List<Pet> Chasers = new List<Pet>(); public static int MouseCount; public static double NextMouse = 1e12; static double mouseEnd;
  public static void StartMouse() {
    if (Chasers.Count > 0 || Ev != null || Peeker != null || Rest || Pets.Count == 0 || !MouseOn) return;
    PNT c; GetCursorPos(out c); double mx = c.X * PxK; if (mx < Left || mx > Right) return;
    int n = R() < 0.6 ? 1 : 2; foreach (Pet d in Pets.Where(p => p.State != "sleep" && p.Jump < 0).OrderBy(p => Math.Abs(p.X + p.Wd / 2 - mx)).Take(n)) { d.Q.Clear(); d.Until = 1e9; d.SetState("mouse", Now); Chasers.Add(d); }
    if (Chasers.Count > 0) { MouseCount++; mouseEnd = Now + 12 + R() * 5; }
  }
  public static void StopMouse() { foreach (Pet d in Chasers) { d.Hold = false; if (d.Until > 1e8) Set(d, "sit", 1.5 + R() * 2); } Chasers.Clear(); NextMouse = Now + 240 + R() * 240; }
  static void StepMouse(double dt) {
    if (Chasers.Count == 0) { if (Now > NextMouse) { NextMouse = Now + 30; StartMouse(); } return; }
    if (Now > mouseEnd || !MouseOn) { StopMouse(); return; }
    PNT c; GetCursorPos(out c); double mx = c.X * PxK, my = c.Y * PxK;
    foreach (Pet d in Chasers) {
      double gap = mx - (d.X + 95 * d.K), near = 40 + 22 * Chasers.IndexOf(d); ToF(d, Limit(Wide ? my + 40 * d.K : d.F, d.X + 95 * d.K, 140 * d.K), dt); bool far = Wide && Math.Abs(my + 40 * d.K - d.F) > 40;
      if (d.State == "mouse") { if (Math.Abs(gap) > 12) d.Dir = Math.Sign(gap); if (Math.Abs(gap) < near && !far && d.Jump < 0) d.SetState(d.Cat ? "wiggle" : "look", Now); }
      else {
        if (Math.Abs(gap) > 14) d.Dir = Math.Sign(gap);
        if (Math.Abs(gap) > near + 70 || far) d.SetState("mouse", Now);
        else if (Now - d.T0 > 1.5 && d.Jump < 0) { d.Jump = 0; d.SetState(d.State == "look" ? "wiggle" : "look", Now); } // 見上げて、飛びつく
      }
    }
  }
  // ---- みんなでダンス ----
  public static bool DanceOn { get { return DanceT != null && DanceT.Length > 1; } } public static double[] DanceT; public static double NextDance = 1e12; public static int DanceCount, Kicks, Grabs, Tugs, BallFins;
  static string[] dances = { "dstep", "dhip", "dtwo", "dspin" };
  static void Solo(Pet d) { int k = Rnd.Next(4), m = (k + 1 + Rnd.Next(3)) % 4; d.Q.Add(new Act(dances[k], 3.2)); d.Q.Add(new Act(dances[m], 3.2)); d.Q.Add(new Act("dpose", 2)); Next(d); }
  public static void StartDance() {
    if (Ev != null || Rest || Pets.Count == 0) return; StopPeek(); StopMouse();
    int n = Pets.Count; Seg g = Segs.OrderByDescending(s => s.R - s.L).First(); double sum = Pets.Sum(p => p.Wd * 0.82), room = g.R - g.L - 60, fit = Math.Min(1, room / Math.Max(1, sum + 40)), x = g.L + 20 + R() * Math.Max(0, room - sum - 40);
    Ev = new Event(); Ev.Kind = "dance"; Ev.T0 = Now; Ev.F = NewF(g, 220); Ev.Bx = new double[n]; Ev.Face = new int[n];
    // いまの並び順のまま横一列へ（真ん中を向く）
    int c = 0; foreach (Pet d in Pets.OrderBy(p => p.X)) { int i = Pets.IndexOf(d); Ev.Bx[i] = Math.Max(g.L, Math.Min(g.R - d.Wd, x)); x += d.Wd * 0.82 * fit; Ev.Face[i] = c < (n + 1) / 2 ? 1 : -1; c++; }
    HoldAll("todance"); DanceCount++; Note();
  }
  static void StepDance(Event e, double dt) {
    bool all = true; double t = Now - e.End; string now = e.End == 0 ? "sit" : t < 14.4 ? dances[(int)(t / 3.6)] : "dpose";
    for (int i = 0; i < Pets.Count; i++) { Pet d = Pets[i];
      if (d.State == "todance") { double gap = e.Bx[i] - d.X; ToF(d, e.F, dt); bool near = Math.Abs(gap) < 8; d.Hold = near; if (near && Math.Abs(e.F - d.F) < 3) { d.Hold = false; d.Dir = e.Face[i]; d.SetState("sit", Now); } else { all = false; if (!near) d.Dir = Math.Sign(gap); } }
      else { d.Dir = e.Face[i]; if (d.State != now) { d.SetState(now, Now); if (now == "dpose" && d.Jump < 0) d.Jump = 0; } } }
    if (e.End == 0 && ((all && Now - e.T0 > 1.5) || Now - e.T0 > 14)) e.End = Now + 0.8;
    if (e.End > 0 && t > 17.2) StopEv(2);
  }
  public static void Timers() { NextDance = NextTime(DanceT); NextMouse = Now + 120 + R() * 180; NextBall = NextTime(BallT); NextMeal = NextTime(MealT); }
  static double NextTime(double[] t) { return t == null || t.Length < 2 ? 1e12 : Now + t[0] + R() * (t[1] - t[0]); }

  public static double Edge(double x, bool bottom) {
    Func<Seg, double> f = delegate(Seg s) { return bottom ? s.B : s.T; };
    for (int i = 0; i < Segs.Count - 1; i++) { double u = (x - (Segs[i].R - 90)) / 180; if (u < 0) return f(Segs[i]); if (u < 1) return f(Segs[i]) + (f(Segs[i + 1]) - f(Segs[i])) * u * u * (3 - 2 * u); }
    return f(Segs[Segs.Count - 1]);
  }
  static double Limit(double f, double x, double tall) { double b = Edge(x, true); if (!Wide) return b; double t = Edge(x, false) + tall; if (f < t) f = t; if (f > b) f = b; return f; }
  static double NewF(Seg g, double tall) { return Wide ? g.T + tall + R() * Math.Max(1, g.B - g.T - tall) : g.B; }
  static void ToF(Pet d, double to, double dt) { double q = to - d.F, s = 0.8 * d.Run * dt; d.F += Math.Abs(q) <= s ? q : Math.Sign(q) * s; }

  static Act[] A(params object[] o) { List<Act> r = new List<Act>(); for (int i = 0; i < o.Length; i += 2) r.Add(new Act((string)o[i], Convert.ToDouble(o[i + 1]))); return r.ToArray(); }
  static Act[][] catActs = { A("walk", 2, "roll", 6, "sit", 2), A("sit", 2.5, "groom", 5, "loaf", 8), A("wiggle", 1.7, "pounce", 1.1, "look", 3), A("sit", 2, "scratch", 2.6, "shake", 0.8), A("look", 4, "walk", 3), A("loaf", 7, "sleep", 10), A("roll", 5, "roll", 4, "groom", 4), A("wiggle", 1.6, "pounce", 1, "roll", 4), A("walk", 2, "dig", 4.5, "look", 2.5), A("roll", 6, "loaf", 6) };
  static Act[][] dogActs = { A("walk", 2, "roll", 6, "shake", 1.1), A("sit", 2, "scratch", 2.6, "shake", 0.9), A("stretch", 1.8, "pounce", 1.2), A("sit", 1.5, "look", 4.5), A("lie", 6, "sleep", 9), A("roll", 5, "roll", 4, "shake", 1), A("look", 3, "wiggle", 1.4, "pounce", 1.2), A("lie", 5, "roll", 5, "lie", 3), A("walk", 2, "dig", 6, "shake", 1.1), A("look", 2, "dig", 5, "sit", 2.5) };
  static Act[][] babyActs = { A("walk", 2.5, "tumble", 1.1, "shake", 0.8, "sit", 2), A("walk", 2, "tumble", 1, "walk", 2), A("sit", 2, "look", 4, "sleep", 14), A("roll", 6, "sleep", 12), A("wiggle", 2, "tumble", 1, "look", 2), A("lie", 5, "sleep", 16) };
  static void Set(Pet d, string s, double t) { d.State = s; d.T0 = Now; d.Until = Now + t; }
  static void Next(Pet d) {
    string was = d.State;
    if (d.Q.Count > 0) { Act n = d.Q[0]; d.Q.RemoveAt(0);  Set(d, n.S == "pounce" ? "run" : n.S, n.T * (0.85 + 0.3 * R())); if (n.S == "pounce") d.Jump = 0; d.Bone = !d.Cat && R() < 0.5; return; }
    if ((was == "sleep" || was == "loaf" || was == "lie") && R() < 0.75) { Set(d, "stretch", 2.2); if (R() < 0.5) d.Q.Add(new Act("shake", 0.9)); return; }
    bool baby = d.Stage < 0.5, kid = !baby && d.Stage < 1.5;
    if (R() < (baby ? 0.6 : kid ? 0.35 : 0.45)) { Act[][] a = baby ? babyActs : d.Cat ? catActs : dogActs; d.Q.AddRange(a[Rnd.Next(a.Length)]); Next(d); return; }
    if (DanceOn && R() < 0.07) { Solo(d); return; }
    double k = R();
    if (kid) k = k * 0.85; // 子どもはよく走り、あまり寝ない
    if (baby) { if (k < 0.15) Set(d, "run", 2 + R() * 2); else if (k < 0.5) Set(d, "walk", 3 + R() * 4); else if (k < 0.65) Set(d, "sit", 4 + R() * 4); else Set(d, "sleep", 12 + R() * 14); }
    else if (k < 0.35) Set(d, "run", 3 + R() * 4); else if (k < 0.6) Set(d, "walk", 3 + R() * 5); else if (k < 0.75) Set(d, "chase", 5 + R() * 4); else if (k < 0.9) Set(d, "sit", 4 + R() * 5); else Set(d, "sleep", 8 + R() * 10);
    if (d.State == "chase") { Pet[] o = Pets.Where(p => p != d).ToArray(); if (o.Length > 0) { Pet t = o[Rnd.Next(o.Length)]; d.Tgt = t; if (t.State != "run") { t.Q.Clear(); Set(t, "run", d.Until - Now); } } else d.State = "run"; }
    if ((d.State == "run" || d.State == "walk") && R() < 0.5) d.Dir = -d.Dir;
    d.Sl = (R() - 0.5) * 1.4;
  }
  static void HoldAll(string s) { foreach (Pet d in Pets) { d.SetState(s, Now); d.Until = 1e9; d.Q.Clear(); } }
  internal static void Note2() { Note(); }
  internal static void RemoveHost(FrameworkElement el) { hosts[el].W.Close(); hosts.Remove(el); }
  internal static List<IntPtr> Folders() { List<IntPtr> r = new List<IntPtr>(); System.Text.StringBuilder sb = new System.Text.StringBuilder(64); EnumWindows(delegate(IntPtr h, IntPtr p) { if (IsWindowVisible(h) && !IsIconic(h)) { sb.Length = 0; GetClassName(h, sb, 64); if (sb.ToString() == "CabinetWClass") r.Add(h); } return true; }, IntPtr.Zero); return r; }
  internal static bool WinRect(IntPtr h, out Rect r) { RC q; bool ok = Rect(h, out q); r = ok ? new Rect(q.L * PxK, q.T * PxK, (q.R - q.L) * PxK, (q.B - q.T) * PxK) : new Rect(); return ok; }
  static void Note() { if (Changed != null) Changed(); }
  public static void StartBall() {
    if (Ev != null || Rest || Pets.Count == 0) return; StopPeek(); StopMouse();
    int dir = R() < 0.5 ? 1 : -1, nc = Pets.Count(p => p.Cat); bool yarn = nc > 0 && (nc == Pets.Count || R() < 0.5);
    ((FrameworkElement)Ball.FindName("Yarn")).Visibility = yarn ? Visibility.Visible : Visibility.Hidden; ((FrameworkElement)Ball.FindName("Red")).Visibility = yarn ? Visibility.Hidden : Visibility.Visible;
    Ev = new Event(); Ev.Kind = "ball"; Ev.T0 = Now; Ev.X = dir > 0 ? Left : Right - 18; Ev.H = 120; Ev.VX = dir * (380 + R() * 160); Ev.VH = 60; Ev.F = NewF(dir > 0 ? Segs[0] : Segs[Segs.Count - 1], 180); Ev.Sl = Wide ? (R() - 0.5) * 0.4 : 0;
    Ev.Hits = yarn ? 3 + Rnd.Next(3) : 4 + Rnd.Next(4); Ev.Steals = Pets.Count > 1 ? 3 + Rnd.Next(3) : 0; Ev.Safe = Now + 1.2; Ball.Opacity = 1; HoldAll("ball"); Note();
  }
  public static void StartMeal() {
    if (Ev != null || Rest || Pets.Count == 0) return; StopPeek(); StopMouse();
    int n = Pets.Count; double x = 0; double[] pos = new double[n]; int[] face = new int[n];
    for (int i = 0; i < n; i++) { Pet d = Pets[i]; d.BK = Math.Max(0.6, Math.Min(1.4, d.K / 0.66)); if (i % 2 == 0) { x += d.EX * d.K; pos[i] = x; face[i] = 1; x += 34 * d.BK + 14; } else { pos[i] = x + 10; face[i] = -1; x += 10 + d.EX * d.K + 20; } }
    Seg[] fit = Segs.Where(s => s.R - s.L >= x + 220).ToArray(); Seg g = fit.Length > 0 ? fit[Rnd.Next(fit.Length)] : Segs.OrderByDescending(s => s.R - s.L).First();
    double off = g.L + 100 + R() * Math.Max(1, g.R - g.L - x - 200);
    Ev = new Event(); Ev.Kind = "meal"; Ev.T0 = Now; Ev.Bx = pos.Select(p => p + off).ToArray(); Ev.Face = face; Ev.F = NewF(g, 220); Ev.Food = pos.Select(p => 1.0).ToArray();
    for (int i = 0; i < n; i++) { Canvas b = Bowls[i]; double k = Pets[i].BK; b.LayoutTransform = new ScaleTransform(k, k); At(b, Ev.Bx[i] - 22 * k, Ev.F - 24 * k); b.Opacity = 1; Food(i, 1); }
    HoldAll("togo"); Note();
  }
  static void Food(int i, double v) { ((ScaleTransform)((FrameworkElement)Bowls[i].FindName("Food")).RenderTransform).ScaleY = v; }
  public static void StopEv(double sit) { Ev = null; Ball.Opacity = 0; foreach (Canvas b in Bowls) b.Opacity = 0; foreach (Pet d in Pets) { d.Hold = false; if (d.Until > 1e8) Set(d, "sit", sit + R() * 2); } Note(); }
  public static void SetRest(bool on) { Rest = on; StopPeek(); StopMouse(); if (Ev != null) StopEv(0); foreach (Pet d in Pets) { d.Until = 0; d.Q.Clear(); } Note(); }
  public static void DoJump(Pet d) { if (d.Jump >= 0 || InPeek(d)) return; d.Jump = 0; if (!Rest && Ev == null && d.State == "sleep") Set(d, "run", 4); }
  public static void Cheer(Pet d, string text) { d.Cheer = text; d.CheerEnd = Now + 9; d.Q.Clear(); Set(d, "party", 8); if (DanceOn) NextDance = Now + 10; }
  static double Off(Pet d, double m, int dir) { return (dir > 0 ? m : 190 - m) * d.K; }
  // ---- ボール・毛糸玉：けって回し、うばい合い、引っぱり合い、最後にみんなで喜ぶ ----
  static double Mid(Pet d) { return d.X + 95 * d.K; }
  static void Grab(Event e, Pet d) { e.Own = d; e.Riv = null; e.Safe = Now + 1.2; e.End = Now + (Pets.Count > 1 ? 5 : 4); Grabs++; foreach (Pet o in Pets) { o.SetState("chase", Now); o.Tgt = d; o.Hold = false; } d.SetState("carry", Now); d.Sl = (R() - 0.5) * 1.2; }
  static void Kick(Event e, Pet d) {
    e.Hits--; e.Last = d; e.Safe = Now + 0.5; Kicks++; bool yarn = d.Cat; Pet to = null; foreach (Pet o in Pets) if (o != d && (to == null || R() < 0.4)) to = o;
    double want = to != null && R() < 0.7 ? Math.Sign(Mid(to) - e.X) : d.Dir; if (want == 0) want = d.Dir; if (e.X < Left + 150) want = 1; if (e.X > Right - 170) want = -1;
    e.VH = yarn ? 170 + R() * 150 : 330 + R() * 220; e.VX = want * (yarn ? 230 + R() * 120 : 170 + R() * 150); if (to != null && want * (Mid(to) - e.X) > 0) e.VX = want * Math.Min(420, (Math.Abs(Mid(to) - e.X) + 40) / (2 * e.VH / 900 * (yarn ? 1.6 : 1))); if (e.H < 4) e.H = 4; e.Sl = Wide ? (R() - 0.5) * 0.7 : 0; if (d.Jump < 0) d.Jump = 0;
  }
  static void StepBall(Event e, double dt) {
    if (e.Fin > 0) { // 勝った子が決めポーズ、ほかの子は跳びはねる
      Pet w = e.Own; e.H = 34 + 40 * Math.Abs(Math.Sin((Now - e.TugT) * 4)); e.X = Mid(w) - 9; ((RotateTransform)Ball.Children[0].RenderTransform).Angle += dt * 300; At(Ball, e.X, w.Y + 134 * w.K - 20 - 80 * w.K - e.H);
      foreach (Pet o in Pets) if (o.Jump < 0 && R() < dt * (o == w ? 0.2 : 0.9)) o.Jump = 0; if (Now > e.End) StopEv(2); return; }
    if (e.Own == null) {
      e.X += e.VX * dt; e.VH -= 900 * dt; e.H += e.VH * dt; if (e.H < 0) { e.H = 0; e.VH = e.VH < -60 ? -e.VH * 0.68 : 0; } e.VX *= Math.Exp(-0.35 * dt);
      if (e.X < Left) { e.X = Left; e.VX = Math.Abs(e.VX) * 0.8; } else if (e.X > Right - 18) { e.X = Right - 18; e.VX = -Math.Abs(e.VX) * 0.8; }
      ((RotateTransform)Ball.Children[0].RenderTransform).Angle += e.VX * dt * 6; e.F = Limit(e.F + e.Sl * Math.Abs(e.VX) * dt, e.X + 9, 180); At(Ball, e.X, e.F - 20 - e.H);
      Pet near = null; double best = 1e9; foreach (Pet d in Pets) { double q = Math.Abs(e.X + 9 - Mid(d)) + Math.Abs(e.F - d.F) + (d == e.Last && Now < e.Safe + 1.2 && Pets.Count > 1 ? 500 : 0); if (q < best) { best = q; near = d; } }
      int ix = 0; foreach (Pet d in Pets) { // いちばん近い子が取りに行き、ほかの子は左右で待つ
        double side = 0; if (d != near && e.Hits > 0) { side = ((ix % 2 == 0) ? 1 : -1) * (110 + 60 * (ix / 2)); ix++; if (e.X + side < Left + 60 || e.X + side > Right - 60) side = -side; }
        double gap = e.X + 9 + side - Mid(d), dy = e.F - d.F, reach = Math.Max(20, 55 * d.K); ToF(d, e.F, dt); d.Hold = Math.Abs(gap) <= 15 && Math.Abs(dy) > 14; if (side != 0 && Math.Abs(gap) < 30) { d.Hold = true; d.Dir = side > 0 ? -1 : 1; } else if (Math.Abs(gap) > 15) d.Dir = Math.Sign(gap); gap = e.X + 9 - Mid(d);
        if (Now < e.Safe || Math.Abs(dy) > 16 || Math.Abs(gap) > reach) continue; bool done = e.Hits <= 0 || Now - e.T0 > 22;
        if (done) { if (e.H < 34) { Grab(e, d); break; } }
        else if (e.H < 70 && (d != e.Last || Pets.Count == 1 || Now > e.Safe + 1.2)) { Kick(e, d); break; } }
      return; }
    Pet a = e.Own;
    if (e.Riv != null) { // 引っぱり合い
      Pet b = e.Riv; double q = Now - e.TugT, m = e.X + 5 * Math.Sin(q * 11) + 4 * Math.Sin(q * 5); a.Hold = b.Hold = true; double wa = m - Off(a, a.MX, a.Dir), wb = m - Off(b, b.MX, b.Dir), g = 1 - Math.Exp(-dt * 10); a.X += (wa - a.X) * g; b.X += (wb - b.X) * g; b.F += (a.F - b.F) * g; At(Ball, m - 9, a.Y + (a.MY + a.TailX) * a.K - 9);
      foreach (Pet o in Pets) if (o != a && o != b) { o.Hold = Math.Abs(Mid(o) - m) < 130; if (o.Hold && o.Jump < 0 && R() < dt * 0.8) o.Jump = 0; }
      if (q > e.Wait) { Pet w = R() < 0.65 ? b : a, l = w == a ? b : a; int dir = w.Dir; Grab(e, w); w.Dir = -dir; l.SetState("shake", Now); e.Wait = Now + 0.8; e.Last = l; }
      return; }
    At(Ball, a.X + 95 * a.K + (a.MX - 95) * a.K * Math.Max(-1, Math.Min(1, a.Face.X)) - 9, a.Y + (a.MY + a.TailX) * a.K - 9);
    if (e.Last != null && e.Last != a && e.Last.State == "shake" && Now > e.Wait) e.Last.SetState("chase", Now);
    if (e.Steals > 0 && Now > e.Safe) foreach (Pet o in Pets) {
      if (o == a || o.State != "chase" || o.Jump >= 0 || a.Jump >= 0 || Math.Abs(o.F - a.F) > 18 || Math.Abs(Mid(o) - Mid(a)) > 70 + 60 * (o.K + a.K) * 0.5) continue;
      e.Steals--;
      if (R() < 0.5) { Tugs++; e.Riv = o; e.TugT = Now; e.Wait = 1.8 + R() * 1.4; bool right = Mid(a) < Mid(o); a.Dir = right ? 1 : -1; o.Dir = -a.Dir; e.X = (Mid(a) + Mid(o)) / 2; e.X = Math.Max(Left + 150, Math.Min(Right - 150, e.X)); a.SetState("tug", Now); o.SetState("tug", Now); a.Vx = o.Vx = 0; }
      else { o.Jump = 0; int dir = a.Dir; Grab(e, o); o.Dir = R() < 0.6 ? -dir : dir; a.SetState("shake", Now); e.Wait = Now + 0.7; e.Last = a; }
      return; }
    if (e.Steals > 0 && Now > e.End) { e.Own = null; e.Steals--; e.Hits = 1 + Rnd.Next(2); e.Safe = Now + 0.6; e.X = Mid(a); e.F = a.F; e.H = 30; e.VH = 380; e.VX = a.Dir * 250; e.Last = a; HoldAll("ball"); if (Now - e.T0 > 45) e.Steals = 0; return; } // つかまらないので、放り投げて仕切り直し
    if (Now > e.End || Now - e.T0 > 60) { e.Fin = 1; BallFins++; e.TugT = Now; e.End = Now + 3.2; foreach (Pet o in Pets) { o.Hold = true; o.Dir = Mid(o) < Mid(a) ? 1 : -1; o.SetState(o == a ? "dpose" : "wiggle", Now); if (o.Jump < 0) o.Jump = 0; } }
  }
  static void StepEv(double dt) {
    if (Rest) return;
    if (Car.On && Ev == null) return;
    if (Ev == null && (Peeker != null || Chasers.Count > 0)) return;
    if (Ev == null) { if (Now > NextMeal) { NextMeal = NextTime(MealT); StartMeal(); } else if (Now > NextDance) { NextDance = NextTime(DanceT); StartDance(); } else if (Now > NextBall) { NextBall = NextTime(BallT); StartBall(); } return; }
    Event e = Ev; if (Now - e.T0 > 70) { StopEv(3); return; }
    if (e.Kind == "dance") { StepDance(e, dt); return; }
    if (e.Kind == "ball") {
      StepBall(e, dt);
    } else {
      bool done = true;
      for (int i = 0; i < Pets.Count; i++) { Pet d = Pets[i];
        if (d.State == "togo") { done = false; double tx = e.Bx[i] - Off(d, d.EX, e.Face[i]), gap = tx - d.X; ToF(d, e.F, dt); bool near = Math.Abs(gap) < 8; d.Hold = near; if (near) d.Dir = e.Face[i]; if (near && Math.Abs(e.F - d.F) < 3) { d.Hold = false; d.SetState("eat", Now); } else if (!near) d.Dir = Math.Sign(gap); }
        else if (d.State == "eat") { done = false; double tx = e.Bx[i] - Off(d, d.EX, e.Face[i]); d.X += (tx - d.X) * (1 - Math.Exp(-dt * 8)); d.F += (e.F - d.F) * (1 - Math.Exp(-dt * 8)); e.Food[i] = Math.Max(0, e.Food[i] - dt / 8); Food(i, e.Food[i]); if (e.Food[i] <= 0) d.SetState("sit", Now); } }
      if (e.End == 0 && done) e.End = Now + 3; if (e.End > 0 && Now > e.End) StopEv(2);
    }
  }
  public static void Step(double dt) {
    Car.Step(dt); StepPeek(dt); StepMouse(dt); StepEv(dt); StepTag(dt); int ix = 0;
    foreach (Pet d in Pets) {
      if (Rest) { d.SetState("sleep", Now); d.Q.Clear(); } else if (Now > d.Until) Next(d);
      string st = d.State; double v = 0;
      if (st == "run") v = d.Run; else if (st == "walk") v = d.Walk;
      else if (st == "chase") { v = d.Run + 25; if (d.Tgt != null) { double gap = d.Tgt.X - d.X; if (Math.Abs(gap) > 65) d.Dir = Math.Sign(gap); ToF(d, d.Tgt.F, dt); } }
      else if (st == "mouse") v = d.Run + 45;
      else if (st == "peekrun") v = Math.Max(Math.Min(d.Run + 70, 3.5 * Math.Abs(peekX - d.X) + 25), Math.Abs(peekX - d.X) / 2.5 > d.Run + 70 ? Math.Abs(peekX - d.X) / 2.5 : 0);
      else if (st == "ball" || st == "carry") v = d.Run + (st == "carry" ? 0 : 50);
      else if (st == "togo") { v = d.Run + 50; int i = Pets.IndexOf(d); if (Ev != null && Ev.Bx != null && i < Ev.Bx.Length) v = Math.Min(v, Math.Max(30, 3.2 * Math.Abs(Ev.Bx[i] - Off(d, d.EX, Ev.Face[i]) - d.X))); }
      else if (st == "todance") { v = d.Run + 50; int i = Pets.IndexOf(d); if (Ev != null && Ev.Bx != null && i < Ev.Bx.Length) v = Math.Min(v, Math.Max(30, 3.2 * Math.Abs(Ev.Bx[i] - d.X))); }
      if (d.Hold) v = 0;
      // 加速・減速（向きと逆に動いているときは、しっかり止まってから）
      double want = d.Dir * v, acc = st == "eat" ? 18 : Math.Sign(d.Vx) != d.Dir && Math.Abs(d.Vx) > 5 ? 7 : 4.5; d.Vx += (want - d.Vx) * Math.Min(1, dt * acc); if (v == 0 && Math.Abs(d.Vx) < 1.5) d.Vx = 0;
      d.X += d.Vx * dt; if (st == "run" || st == "walk" || st == "carry") d.F += d.Sl * Math.Abs(d.Vx) * dt;
      double max = Right - d.Wd; bool tu = st == "todance" || d.Dancing || st == "eat" || st == "togo" || st == "peekrun" || InPeek(d); if (d.X < Left) { d.X = Left; if (!tu) d.Dir = 1; if (d.Vx < 0) d.Vx *= 0.5; } else if (d.X > max) { d.X = max; if (!tu) d.Dir = -1; if (d.Vx > 0) d.Vx *= 0.5; }
      // 端の手前で先に折り返す
      if ((st == "run" || st == "walk") && ((d.Dir < 0 && d.X < Left + 30) || (d.Dir > 0 && d.X > max - 30))) d.Dir = -d.Dir;
      double f0 = d.F; if (!InPeek(d)) d.F = Limit(f0, d.X + 95 * d.K, 140 * d.K); if (d.F != f0) d.Sl = -d.Sl;
      double y = d.F - 134 * d.K; if (d.Jump >= 0) { d.Jump += dt; if (d.Jump > 0.7) d.Jump = -1; else y -= Math.Min(50, 76 * d.K) * 4 * (d.Jump / 0.7) * (1 - d.Jump / 0.7); }
      d.Y = y; At(d.W, d.X, y - Pad(d)); d.Acc += dt; ix++;
      bool busy = d.Jump >= 0 || Math.Abs(d.Vx) > 1 || Now - d.T0 < 1.2 || (st != "sit" && st != "look" && st != "lie" && st != "loaf" && st != "sleep" && st != "groom" && st != "eat");
      if (busy || (Frames + ix) % 2 == 0) { d.Pose(Now, d.Acc); d.Acc = 0; }
    }
  }
  // ---- 名札：マウスを乗せた子の頭の上に名前を出す ----
  [StructLayout(LayoutKind.Sequential)] struct PT { public int X, Y; }
  [DllImport("user32.dll")] static extern bool GetCursorPos(out PT p);
  [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h, uint c);
  static Canvas tag; static TextBlock tagN, tagS; static Pet tagP; static double tagO; const double TW = 320, TH = 64;
  public static void MakeTag() {
    if (tag != null) return;
    tag = new Canvas(); tag.Width = TW; tag.Height = TH; tag.IsHitTestVisible = false; tag.Opacity = 0;
    Grid g = new Grid(); g.Width = TW; g.Height = TH;
    StackPanel sp = new StackPanel(); sp.VerticalAlignment = VerticalAlignment.Bottom; sp.HorizontalAlignment = HorizontalAlignment.Center;
    Border b = new Border(); b.CornerRadius = new CornerRadius(10); b.Padding = new Thickness(12, 3, 12, 4); b.BorderThickness = new Thickness(2);
    b.Background = new SolidColorBrush(Color.FromArgb(0xF4, 0xFF, 0xFD, 0xF8)); b.BorderBrush = new SolidColorBrush(Color.FromRgb(0x0E, 0x83, 0x88));
    StackPanel tx = new StackPanel();
    tagN = new TextBlock(); tagN.FontFamily = new FontFamily("Yu Gothic UI, Meiryo"); tagN.FontWeight = FontWeights.Bold; tagN.FontSize = 15; tagN.Foreground = new SolidColorBrush(Color.FromRgb(0x2E, 0x3A, 0x3C)); tagN.HorizontalAlignment = HorizontalAlignment.Center;
    tagS = new TextBlock(); tagS.FontFamily = tagN.FontFamily; tagS.FontSize = 11; tagS.Foreground = new SolidColorBrush(Color.FromRgb(0x56, 0x66, 0x6A)); tagS.HorizontalAlignment = HorizontalAlignment.Center;
    tx.Children.Add(tagN); tx.Children.Add(tagS); b.Child = tx; sp.Children.Add(b);
    System.Windows.Shapes.Path tri = new System.Windows.Shapes.Path(); tri.Data = Geometry.Parse("M0,0 L14,0 L7,7 Z"); tri.Fill = b.BorderBrush; tri.HorizontalAlignment = HorizontalAlignment.Center; tri.Margin = new Thickness(0, -1, 0, 0);
    sp.Children.Add(tri); g.Children.Add(sp); tag.Children.Add(g);
    AddHost(tag, TW, TH, true);
  }
  // マウスの位置にいる子（窓の中で、絵の上にマウスがあるとき）
  static bool Over(Pet p, PT c) {
    if (!p.W.IsMouseOver || p.W.Opacity < 0.5) return false; Host h = hosts[p.W];
    return c.X >= h.X && c.X < h.X + h.W.Width / PxK && c.Y >= h.Y && c.Y < h.Y + h.W.Height / PxK;
  }
  static void StepTag(double dt) {
    if (tag == null) return;
    PT c; Pet hit = null; if (GetCursorPos(out c)) foreach (Pet p in Pets) if (Over(p, c)) { hit = p; break; }
    if (hit != null && hit != tagP) {
      tagP = hit; tagN.Text = hit.Name ?? ""; tagS.Text = hit.Sub ?? ""; tagS.Visibility = string.IsNullOrEmpty(hit.Sub) ? Visibility.Collapsed : Visibility.Visible;
      // 名札をその子のすぐ上の重なりに置く（ほかの窓に隠れないように）
      IntPtr me = hosts[tag].P, up = GetWindow(hosts[hit.W].P, 3); if (up != IntPtr.Zero && up != me) SetWindowPos(me, up, 0, 0, 0, 0, 0x13);
    }
    double o = tagO + (hit != null ? dt * 8 : -dt * 4); if (o < 0) o = 0; if (o > 1) o = 1;
    if (o != tagO) { tagO = o; tag.Opacity = o; }
    if (tagP != null && tagO > 0) At(tag, tagP.X + tagP.Wd / 2 - TW / 2, tagP.Y + 14 * tagP.K - TH);
    else if (tagO <= 0) tagP = null;
  }
  public static void Start() {
    timeBeginPeriod(1); Prev = Time; Now = Prev; Timers();
    timer = new DispatcherTimer(DispatcherPriority.Input); timer.Interval = TimeSpan.FromMilliseconds(5);
    timer.Tick += delegate {
      double t = Time, gap = t - Prev; if (gap < 0.0150) return;
      bool calm = Ev == null && !Car.On; if (calm) foreach (Pet p in Pets) if (p.Jump >= 0 || Math.Abs(p.Vx) > 1 || p.State == "shake" || p.State == "scratch" || p.State == "dig" || p.State == "wiggle" || p.State == "party" || p.Dancing || p.State == "roll" || t - p.T0 < 1.2) { calm = false; break; }
      if (calm && gap < 0.033) return;
      Prev = t; Now = t; Frames++; try { Step(Math.Min(0.1, gap)); } catch (Exception x) { if (Err.Length < 2000) Err += x + "\n"; }
      if (Gaps != null) { Gaps.Add(gap * 1000); Cost.Add((Time - t) * 1000); }
    };
    timer.Start();
  }
}
}
