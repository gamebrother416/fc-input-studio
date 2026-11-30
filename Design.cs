using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FCInput {
static class Design {
 public static Color Accent(Settings s){return Color.FromArgb(s.AccentArgb);}
 public static void Draw(Graphics g,Size size,bool pad,Snapshot input,Settings s,bool editing){
  var state=g.Save();g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;g.ScaleTransform(size.Width/480f,size.Height/255f);
  if(pad)Controller(g,input,s);else Keyboard(g,input,s);
  if(editing){using(var p=new Pen(Accent(s),1)){p.DashStyle=DashStyle.Dash;g.DrawRoundedRectangle(p,new RectangleF(2,2,475,250),12);}Text(g,"드래그하여 이동",new RectangleF(10,234,200,16),10,Accent(s),false);}
  g.Restore(state);
 }
 static void Keyboard(Graphics g,Snapshot i,Settings s){
  Keys[] top={Keys.Q,Keys.W,Keys.E},home={Keys.A,Keys.S,Keys.D,Keys.F};
  for(int n=0;n<3;n++)Key(g,new RectangleF(70+n*49,65,43,43),top[n].ToString(),i.Keys.Contains(top[n]),s);
  for(int n=0;n<4;n++)Key(g,new RectangleF(82+n*49,114,43,43),home[n].ToString(),i.Keys.Contains(home[n]),s);
  Key(g,new RectangleF(12,163,77,43),"SHIFT",i.Keys.Contains(Keys.ShiftKey),s);Key(g,new RectangleF(99,163,43,43),"Z",i.Keys.Contains(Keys.Z),s);Key(g,new RectangleF(197,163,43,43),"C",i.Keys.Contains(Keys.C),s);
  Key(g,new RectangleF(367,114,43,43),"↑",i.Keys.Contains(Keys.Up),s);Key(g,new RectangleF(318,163,43,43),"←",i.Keys.Contains(Keys.Left),s);Key(g,new RectangleF(367,163,43,43),"↓",i.Keys.Contains(Keys.Down),s);Key(g,new RectangleF(416,163,43,43),"→",i.Keys.Contains(Keys.Right),s);
 }
 static void Controller(Graphics g,Snapshot i,Settings s){
  bool ps=s.Skin==1,nt=s.Skin==2;Color shell=ps?Color.FromArgb(223,228,237):nt?Color.FromArgb(42,48,57):Color.FromArgb(39,45,56);Color low=ps?Color.FromArgb(170,181,199):Color.FromArgb(17,22,31);
  using(var path=new GraphicsPath()){
   path.AddBezier(126,55,151,48,173,61,193,64);path.AddBezier(193,64,223,70,257,70,287,64);path.AddBezier(287,64,307,61,329,48,354,55);
   path.AddBezier(354,55,382,61,392,88,401,120);path.AddBezier(401,120,415,161,436,223,410,242);path.AddBezier(410,242,389,256,366,211,344,186);
   path.AddBezier(344,186,309,199,290,210,240,210);path.AddBezier(240,210,190,210,171,199,136,186);path.AddBezier(136,186,114,211,91,256,70,242);path.AddBezier(70,242,44,223,65,161,79,120);path.AddBezier(79,120,88,88,98,61,126,55);path.CloseFigure();
   using(var b=new LinearGradientBrush(new Point(0,50),new Point(0,250),shell,low))g.FillPath(b,path);using(var p=new Pen(Color.FromArgb(142,157,178),s.OutlineWidth))g.DrawPath(p,path);
  }
  using(var b=new SolidBrush(ps?Color.FromArgb(27,34,47):Color.FromArgb(24,30,40))){
   g.FillEllipse(b,78,131,40,83);g.FillEllipse(b,362,131,40,83);
   if(ps)g.FillRoundedRectangle(b,new RectangleF(175,70,130,76),15);
  }
  string lt=ps?"L2":nt?"ZL":"LT",rt=ps?"R2":nt?"ZR":"RT",lb=ps?"L1":nt?"L":"LB",rb=ps?"R1":nt?"R":"RB";
  Key(g,new RectangleF(103,12,57,18),lt,i.Buttons.Contains("LT"),s);Key(g,new RectangleF(320,12,57,18),rt,i.Buttons.Contains("RT"),s);Key(g,new RectangleF(93,35,80,18),lb,i.Buttons.Contains("LB"),s);Key(g,new RectangleF(307,35,80,18),rb,i.Buttons.Contains("RB"),s);
  if(ps){using(var b=new SolidBrush(Color.FromArgb(45,55,72)))g.FillRoundedRectangle(b,new RectangleF(190,77,100,43),8);using(var p=new Pen(Color.FromArgb(107,150,220),1.3f))g.DrawRoundedRectangle(p,new RectangleF(190,77,100,43),8);Stick(g,187,174,i.LX,i.LY,i.Buttons.Contains("LS"),s);Dpad(g,126,111,i,s);}
  else{Stick(g,126,106,i.LX,i.LY,i.Buttons.Contains("LS"),s);Dpad(g,186,168,i,s);}
  Stick(g,294,174,i.RX,i.RY,i.Buttons.Contains("RS"),s);
  string[] labels=ps?new[]{"△","□","○","×"}:nt?new[]{"X","Y","A","B"}:new[]{"Y","X","B","A"};
  string[] actions={"Y","X","B","A"};Color[] colors={Color.FromArgb(218,194,118),Color.FromArgb(130,181,237),Color.FromArgb(234,141,150),Color.FromArgb(135,219,179)};
  if(ps)colors=new[]{Color.FromArgb(124,219,198),Color.FromArgb(215,157,221),Color.FromArgb(231,145,153),Color.FromArgb(145,181,240)};
  int[] xs={354,327,381,354},ys={88,115,115,142};for(int n=0;n<4;n++)Circle(g,xs[n],ys[n],12,labels[n],colors[n],i.Buttons.Contains(actions[n]),s);
  Circle(g,ps?163:216,ps?131:113,8,nt?"−":"◧",Color.FromArgb(182,196,214),i.Buttons.Contains("BACK"),s);Circle(g,ps?317:264,ps?131:113,8,nt?"+":"≡",Color.FromArgb(182,196,214),i.Buttons.Contains("START"),s);
  if(!ps)Circle(g,240,83,9,nt?"⌂":"X",Color.FromArgb(184,201,221),false,s);
 }
 static void Dpad(Graphics g,int x,int y,Snapshot i,Settings s){
  using(var path=new GraphicsPath()){path.AddPolygon(new[]{new Point(x-9,y-26),new Point(x+9,y-26),new Point(x+9,y-9),new Point(x+26,y-9),new Point(x+26,y+9),new Point(x+9,y+9),new Point(x+9,y+26),new Point(x-9,y+26),new Point(x-9,y+9),new Point(x-26,y+9),new Point(x-26,y-9),new Point(x-9,y-9)});using(var b=new SolidBrush(Color.FromArgb(17,23,33)))g.FillPath(b,path);using(var p=new Pen(Color.FromArgb(108,127,152),s.OutlineWidth))g.DrawPath(p,path);}
  string[] dirs={"UP","DOWN","LEFT","RIGHT"};int[] xs={x-8,x-8,x-25,x+9},ys={y-25,y+9,y-8,y-8};string[] symbols={"↑","↓","←","→"};for(int n=0;n<4;n++){var r=new RectangleF(xs[n],ys[n],16,16);if(i.Dpad.Contains(dirs[n]))using(var b=new SolidBrush(Accent(s)))g.FillRoundedRectangle(b,r,3);Text(g,symbols[n],r,10,i.Dpad.Contains(dirs[n])?Color.FromArgb(14,24,29):Color.FromArgb(183,199,221),true);}
 }
 static void Stick(Graphics g,int x,int y,float dx,float dy,bool click,Settings s){
  using(var b=new SolidBrush(Color.FromArgb(12,18,27)))g.FillEllipse(b,x-28,y-28,56,56);using(var p=new Pen(Color.FromArgb(103,124,153),s.OutlineWidth))g.DrawEllipse(p,x-28,y-28,56,56);
  float cx=x+dx*12,cy=y-dy*12;Color color=click||dx!=0||dy!=0?Accent(s):Color.FromArgb(44,56,73);using(var b=new LinearGradientBrush(new PointF(cx-18,cy-18),new PointF(cx+18,cy+18),color,ControlPaint.Dark(color)))g.FillEllipse(b,cx-19,cy-19,38,38);using(var p=new Pen(click||dx!=0||dy!=0?Color.FromArgb(210,250,241):Color.FromArgb(142,161,187),1))g.DrawEllipse(p,cx-19,cy-19,38,38);
 }
 static void Circle(Graphics g,int x,int y,int radius,string label,Color color,bool active,Settings s){using(var b=new SolidBrush(active?Accent(s):Color.FromArgb(24,31,43)))g.FillEllipse(b,x-radius,y-radius,2*radius,2*radius);using(var p=new Pen(active?Color.FromArgb(225,255,245):Color.FromArgb(104,123,148),s.OutlineWidth))g.DrawEllipse(p,x-radius,y-radius,2*radius,2*radius);Text(g,label,new RectangleF(x-radius,y-radius,2*radius,2*radius),radius<10?10:15,active?Color.FromArgb(15,28,33):color,true);}
 static void Key(Graphics g,RectangleF r,string label,bool active,Settings s){
  using(var b=new SolidBrush(active?Accent(s):Color.FromArgb(32,43,59)))g.FillRoundedRectangle(b,r,6);using(var p=new Pen(active?Color.FromArgb(207,255,240):Color.FromArgb(100,121,151),s.OutlineWidth))g.DrawRoundedRectangle(p,r,6);if(r.Height>30)using(var p=new Pen(active?ControlPaint.Dark(Accent(s)):Color.FromArgb(17,24,35),2))g.DrawLine(p,r.X+6,r.Bottom-3,r.Right-6,r.Bottom-3);
  Text(g,label,r,label.Length>3?10:r.Height<22?11:15,active?Color.FromArgb(13,30,33):Color.FromArgb(223,232,247),true);
 }
 public static void Text(Graphics g,string text,RectangleF rect,float size,Color color,bool center){using(var f=new Font("Malgun Gothic",size,FontStyle.Bold,GraphicsUnit.Pixel))using(var b=new SolidBrush(color))using(var sf=new StringFormat{Alignment=center?StringAlignment.Center:StringAlignment.Near,LineAlignment=StringAlignment.Center})g.DrawString(text,f,b,rect,sf);}
}
}


