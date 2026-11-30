using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Xml.Serialization;

[assembly: System.Reflection.AssemblyTitle("FC Input Studio")]
[assembly: System.Reflection.AssemblyProduct("FC Input Studio")]

[assembly: System.Reflection.AssemblyFileVersion("0.4.2.0")]
[assembly: System.Reflection.AssemblyVersion("0.4.2.0")]
namespace FCInput {
public class Binding { public string Button; public string Key; public Binding() {} public Binding(string b,string k){Button=b;Key=k;} }
public class Settings {
 public int Skin=0,AccentArgb=unchecked((int)0xFF39E1B7),OutlineWidth=1; public bool FollowGame=false; public int KeyboardX=-1,KeyboardY=-1,PadX=-1,PadY=-1;
 public int KeyboardScale=100,PadScale=100,Opacity=90,Deadzone=25,Device=0,InputMode=0;
 public bool ShowKeyboard=true,ShowPad=true;
 public List<Binding> Bindings=new List<Binding>();
 public static Settings Defaults(){var s=new Settings(); string[] b={"A","B","X","Y","LB","RB","LT","RT","LS","RS","START","BACK","UP","DOWN","LEFT","RIGHT","RS UP","RS DOWN","RS LEFT","RS RIGHT"};string[] k={"S","D","A","W","Q","Z","C","E","R","V","Enter","Escape","Up","Down","Left","Right","ShiftKey+Up","ShiftKey+Down","ShiftKey+Left","ShiftKey+Right"};for(int i=0;i<b.Length;i++)s.Bindings.Add(new Binding(b[i],k[i]));return s;}
}
static class Native {
 [StructLayout(LayoutKind.Sequential)] public struct Pad {public ushort Buttons;public byte LT,RT;public short LX,LY,RX,RY;}
 [StructLayout(LayoutKind.Sequential)] public struct State {public uint Packet;public Pad Gamepad;}
 [DllImport("xinput1_4.dll")] public static extern uint XInputGetState(uint id,out State state);
 [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int key);
 [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h,int n);
 [DllImport("user32.dll")] public static extern int SetWindowLong(IntPtr h,int n,int v);
 [DllImport("user32.dll")] public static extern bool RegisterHotKey(IntPtr h,int id,uint mod,uint key);
 [DllImport("user32.dll")] public static extern bool UnregisterHotKey(IntPtr h,int id);
 [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
 public static bool Down(Keys key){return GetAsyncKeyState((int)key)<0;}
}
public class Snapshot {
 public HashSet<string> Buttons=new HashSet<string>(); public HashSet<string> Dpad=new HashSet<string>(); public HashSet<Keys> Keys=new HashSet<Keys>();
 public float LX,LY,RX,RY; public string Status="패드 검색 중";
}
static class Engine {
 static Dictionary<string,Keys[]> cache=new Dictionary<string,Keys[]>(); public static Keys[] Parse(string value){Keys[] cached;if(cache.TryGetValue(value,out cached))return cached;var result=new List<Keys>();foreach(string word in value.Split('+')){Keys key;if(!Enum.TryParse<Keys>(word.Trim(),true,out key)||key==Keys.None||(int)key>255)throw new FormatException("키 이름을 확인하세요: "+word);result.Add(key);}cached=result.ToArray();if(cache.Count>500)cache.Clear();cache[value]=cached;return cached;}
 public static HashSet<string> ReadPad(Native.Pad p,int dead){var set=new HashSet<string>();string[] names={"UP","DOWN","LEFT","RIGHT","START","BACK","LS","RS","LB","RB"};int[] masks={1,2,4,8,16,32,64,128,256,512};for(int i=4;i<names.Length;i++)if((p.Buttons&masks[i])!=0)set.Add(names[i]);string[] face={"A","B","X","Y"};for(int i=0;i<4;i++)if((p.Buttons&(4096<<i))!=0)set.Add(face[i]);if(p.LT>30)set.Add("LT");if(p.RT>30)set.Add("RT");int threshold=32767*dead/100;if(p.LX>threshold)set.Add("RIGHT");if(p.LX< -threshold)set.Add("LEFT");if(p.LY>threshold)set.Add("UP");if(p.LY< -threshold)set.Add("DOWN");if(p.RX>threshold)set.Add("RS RIGHT");if(p.RX< -threshold)set.Add("RS LEFT");if(p.RY>threshold)set.Add("RS UP");if(p.RY< -threshold)set.Add("RS DOWN");return set;}
 public static Snapshot Translate(Settings s,HashSet<Keys> physical,Native.Pad? pad){var r=new Snapshot();if(s.InputMode!=1&&pad.HasValue){r.Buttons=ReadPad(pad.Value,s.Deadzone);string[] directions={"UP","DOWN","LEFT","RIGHT"};for(int i=0;i<4;i++)if((pad.Value.Buttons&(1<<i))!=0)r.Dpad.Add(directions[i]);float dz=s.Deadzone/100f;r.LX=Math.Abs(pad.Value.LX/32768f)>dz?pad.Value.LX/32768f:0;r.LY=Math.Abs(pad.Value.LY/32768f)>dz?pad.Value.LY/32768f:0;r.RX=Math.Abs(pad.Value.RX/32768f)>dz?pad.Value.RX/32768f:0;r.RY=Math.Abs(pad.Value.RY/32768f)>dz?pad.Value.RY/32768f:0;}
 var physicalButtons=new HashSet<string>(r.Buttons);
 foreach(var b in s.Bindings){Keys[] keys=Parse(b.Key);if(s.InputMode!=2){bool active=true;foreach(Keys key in keys)if(!physical.Contains(key))active=false;
 // A modified combination takes precedence over the corresponding plain key.
 if(active)foreach(var other in s.Bindings){Keys[] more=Parse(other.Key);if(more.Length<=keys.Length)continue;bool includes=true,held=true;foreach(Keys key in keys)if(Array.IndexOf(more,key)<0)includes=false;foreach(Keys key in more)if(!physical.Contains(key))held=false;if(includes&&held){active=false;break;}}
 if(active)r.Buttons.Add(b.Button);}
 if(physicalButtons.Contains(b.Button))foreach(Keys key in keys)r.Keys.Add(key);
 }
 if(s.InputMode!=2)r.Keys.UnionWith(physical);
 if(!pad.HasValue||s.InputMode==1||(r.LX==0&&r.LY==0)){r.LX=(r.Buttons.Contains("RIGHT")?1:0)-(r.Buttons.Contains("LEFT")?1:0);r.LY=(r.Buttons.Contains("UP")?1:0)-(r.Buttons.Contains("DOWN")?1:0);}if(!pad.HasValue||s.InputMode==1||(r.RX==0&&r.RY==0)){r.RX=(r.Buttons.Contains("RS RIGHT")?1:0)-(r.Buttons.Contains("RS LEFT")?1:0);r.RY=(r.Buttons.Contains("RS UP")?1:0)-(r.Buttons.Contains("RS DOWN")?1:0);}
 return r;}
}
class Overlay : Form {
 public bool IsPad,Editing; public Snapshot State=new Snapshot();public Settings Config;Point drag;public Action Changed;
 public Overlay(bool pad,Settings config){IsPad=pad;Config=config;FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;BackColor=Color.Fuchsia;TransparencyKey=Color.Fuchsia;DoubleBuffered=true;AutoScaleMode=AutoScaleMode.None;Text=pad?"FC Input · 패드":"FC Input · 키보드";MouseDown+=(o,e)=>{drag=e.Location;};MouseMove+=(o,e)=>{if(Editing&&e.Button==MouseButtons.Left){Left+=e.X-drag.X;Top+=e.Y-drag.Y;if(Changed!=null)Changed();}};}
 protected override bool ShowWithoutActivation{get{return true;}}
 protected override CreateParams CreateParams{get{var p=base.CreateParams;p.ExStyle|=0x08000000|0x80;return p;}}
 public void Apply(bool editing){Editing=editing;int style=Native.GetWindowLong(Handle,-20);Native.SetWindowLong(Handle,-20,editing?style&~0x20:style|0x20);int scale=IsPad?Config.PadScale:Config.KeyboardScale;Size=new Size(480*scale/100,255*scale/100);Opacity=Config.Opacity/100d;Invalidate();}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);Draw(e.Graphics,ClientSize,IsPad,State,Config,Editing);}
 public static void Draw(Graphics g,Size size,bool pad,Snapshot state,Settings config,bool editing){Design.Draw(g,size,pad,state,config,editing);}
}
static class GraphicsExtensions {
 static GraphicsPath Round(RectangleF r,float radius){var p=new GraphicsPath();float d=radius*2;p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.X,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;}
 public static void FillRoundedRectangle(this Graphics g,Brush b,RectangleF r,float radius){using(var p=Round(r,radius))g.FillPath(b,p);}
 public static void DrawRoundedRectangle(this Graphics g,Pen b,RectangleF r,float radius){using(var p=Round(r,radius))g.DrawPath(b,p);}
}
partial class ControlPanel : Form {
 Settings config; Overlay keyboard,pad; Timer timer=new Timer();CheckBox edit,showK,showP;Label status;ComboBox input,device;DataGridView grid;NotifyIcon tray;bool hidden,imported;string configPath;bool hotkeys=true;
 static Label AddText(Control p,string text,int size,bool bold){var l=new Label{Text=text,AutoSize=true,MaximumSize=new Size(710,0),Font=new Font("Malgun Gothic",size*1.4f,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel),Margin=new Padding(0,0,0,10)};p.Controls.Add(l);return l;}
 static void ButtonFor(Control p,string text,Action action){var b=new Button{Text=text,AutoSize=true,Height=34};b.Click+=(o,e)=>action();p.Controls.Add(b);}
 static ComboBox Choice(Control p,string title,string[] items,int selected){var row=new FlowLayoutPanel{AutoSize=true};row.Controls.Add(new Label{Text=title,Width=110,Height=28});var c=new ComboBox{Width=230,DropDownStyle=ComboBoxStyle.DropDownList};c.Items.AddRange(items);c.SelectedIndex=Math.Max(0,Math.Min(items.Length-1,selected));row.Controls.Add(c);p.Controls.Add(row);return c;}
 static void Slider(Control p,string title,int min,int max,int value,Action<int> changed){var row=new FlowLayoutPanel{AutoSize=true};row.Controls.Add(new Label{Text=title,Width=160,Height=28});var slider=new TrackBar{Minimum=min,Maximum=max,Value=Math.Max(min,Math.Min(max,value)),Width=400,Height=32,TickStyle=TickStyle.None};var label=new Label{Text=slider.Value.ToString(),Width=50};slider.ValueChanged+=(o,e)=>{label.Text=slider.Value.ToString();changed(slider.Value);};row.Controls.Add(slider);row.Controls.Add(label);p.Controls.Add(row);}
 void Open(){edit.Checked=false;Show();WindowState=FormWindowState.Normal;Activate();}
 protected override void WndProc(ref Message m){if(m.Msg==0x312){int id=m.WParam.ToInt32();if(id==1){hidden=!hidden;Apply();}if(id==2)edit.Checked=!edit.Checked;if(id==3)Open();}base.WndProc(ref m);}
 void Apply(){if(keyboard==null||edit==null)return;config.ShowKeyboard=showK.Checked;config.ShowPad=showP.Checked;keyboard.Apply(edit.Checked);pad.Apply(edit.Checked);keyboard.Visible=config.ShowKeyboard&&!hidden&&(!Visible||edit.Checked);pad.Visible=config.ShowPad&&!hidden&&(!Visible||edit.Checked);RefreshStudio();}
 void Remember(){config.KeyboardX=keyboard.Left;config.KeyboardY=keyboard.Top;config.PadX=pad.Left;config.PadY=pad.Top;}
 static Point Clamp(Point p){foreach(var screen in Screen.AllScreens)if(screen.Bounds.Contains(p))return p;return new Point(Screen.PrimaryScreen.Bounds.Left+30,Screen.PrimaryScreen.Bounds.Top+30);}
 void ResetLayout(){Rectangle b=placement!=null?placement.ScreenBounds:Screen.FromControl(this).Bounds;keyboard.Apply(edit.Checked);pad.Apply(edit.Checked);int gap=(int)(b.Width*.18);keyboard.Location=new Point(b.Left+b.Width/2-gap/2-keyboard.Width,b.Bottom-keyboard.Height-(int)(b.Height*.035));pad.Location=new Point(b.Left+b.Width/2+gap/2,b.Bottom-pad.Height-(int)(b.Height*.035));Remember();Apply();}
 void Tick(){try{var physical=new HashSet<Keys>();foreach(Keys visible in new[]{Keys.Q,Keys.W,Keys.E,Keys.A,Keys.S,Keys.D,Keys.F,Keys.Z,Keys.C,Keys.ShiftKey,Keys.Up,Keys.Down,Keys.Left,Keys.Right})if(Native.Down(visible))physical.Add(visible);foreach(var binding in config.Bindings)foreach(Keys key in Engine.Parse(binding.Key))if(Native.Down(key))physical.Add(key);Native.Pad? current=null;int found=-1;for(int i=0;i<4;i++){if(config.Device>0&&i!=config.Device-1)continue;Native.State state;if(Native.XInputGetState((uint)i,out state)==0){current=state.Gamepad;found=i;break;}}var snapshot=Engine.Translate(config,physical,current);snapshot.Status=current.HasValue?"XInput "+(found+1)+" 연결됨":"XInput 패드 없음 · 키보드 입력 사용 가능";status.Text=snapshot.Status+"  |  "+Screen.PrimaryScreen.Bounds.Width+"×"+Screen.PrimaryScreen.Bounds.Height+(hotkeys?"":"  | 단축키 충돌: 트레이 메뉴 사용");keyboard.State=pad.State=snapshot;keyboard.Invalidate();pad.Invalidate();}catch(Exception ex){status.Text="입력 오류: "+ex.Message;}}
 static Settings LoadSettings(string path){try{if(File.Exists(path))using(var f=File.OpenRead(path)){var s=(Settings)new XmlSerializer(typeof(Settings)).Deserialize(f);if(s.Bindings==null||s.Bindings.Count==0)throw new FormatException();foreach(var b in s.Bindings)Engine.Parse(b.Key);s.KeyboardScale=Math.Max(45,Math.Min(180,s.KeyboardScale));s.PadScale=Math.Max(45,Math.Min(180,s.PadScale));s.Opacity=Math.Max(25,Math.Min(100,s.Opacity));s.Deadzone=Math.Max(10,Math.Min(70,s.Deadzone));s.InputMode=Math.Max(0,Math.Min(2,s.InputMode));s.Device=Math.Max(0,Math.Min(4,s.Device));s.Skin=Math.Max(0,Math.Min(2,s.Skin));s.OutlineWidth=Math.Max(1,Math.Min(3,s.OutlineWidth));s.AccentArgb=Color.FromArgb(255,Color.FromArgb(s.AccentArgb)).ToArgb();return s;}}catch(Exception ex){MessageBox.Show("설정을 읽지 못해 기본값을 사용합니다.\n"+ex.Message);}return Settings.Defaults();}
 void Write(string path){Directory.CreateDirectory(Path.GetDirectoryName(path));string temp=path+".tmp";using(var f=File.Create(temp))new XmlSerializer(typeof(Settings)).Serialize(f,config);if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);}
 void Save(){if(imported||!Validate())return;Remember();try{Write(configPath);}catch(Exception ex){MessageBox.Show("저장 실패: "+ex.Message);}}
 void Export(){if(!Validate())return;Remember();using(var d=new SaveFileDialog{Filter="XML 설정|*.xml",FileName="FCInput-settings.xml"})if(d.ShowDialog()==DialogResult.OK)try{Write(d.FileName);}catch(Exception ex){MessageBox.Show(ex.Message);}}
 void Import(){using(var d=new OpenFileDialog{Filter="XML 설정|*.xml"})if(d.ShowDialog()==DialogResult.OK){Settings loaded=LoadSettings(d.FileName);try{Directory.CreateDirectory(Path.GetDirectoryName(configPath));using(var f=File.Create(configPath))new XmlSerializer(typeof(Settings)).Serialize(f,loaded);MessageBox.Show("설정을 가져왔습니다. 프로그램을 종료합니다. 다시 실행해주세요.");imported=true;Close();}catch(Exception ex){MessageBox.Show(ex.Message);} // Restart is explicit to avoid replacing live controls.
 }}
}
static class Program {
 [STAThread] static void Main(string[] args){Native.SetProcessDPIAware();if(args.Length>0&&args[0]=="--self-test"){SelfTest();DesignSamples();PlacementSmokeTest();Brand.Check();File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"test-results.txt"),"\r\nPASS: embedded original logo and executable icon loaded.");return;}bool created;using(var mutex=new System.Threading.Mutex(true,"Local\\JihyeongFCInputStudio",out created)){if(!created){MessageBox.Show("FC Input Studio가 이미 실행 중입니다. 알림 영역 아이콘에서 설정을 열어주세요.");return;}Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new ControlPanel());}}
 static void DesignSamples(){var s=Settings.Defaults();var state=Engine.Translate(s,new HashSet<Keys>{Keys.E,Keys.D,Keys.Up,Keys.Right},null);using(var bmp=new Bitmap(1500,620))using(var g=Graphics.FromImage(bmp)){g.Clear(Color.FromArgb(15,21,32));string[] names={"XBOX","PLAYSTATION","NINTENDO PRO"};for(int skin=0;skin<3;skin++){s.Skin=skin;var saved=g.Save();g.TranslateTransform(skin*500+10,30);Design.Draw(g,new Size(480,255),true,new Snapshot(),s,false);g.Restore(saved);Design.Text(g,names[skin],new RectangleF(skin*500+20,0,450,30),14,Color.FromArgb(178,198,220),true);saved=g.Save();g.TranslateTransform(skin*500+10,340);Design.Draw(g,new Size(480,255),true,state,s,false);g.Restore(saved);}Design.Text(g,"IDLE  /  ACTIVE INPUT",new RectangleF(20,300,1460,30),13,Color.FromArgb(121,151,178),true);bmp.Save(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"controller-designs.png"));}s.Skin=2;s.FollowGame=true;s.AccentArgb=Color.CornflowerBlue.ToArgb();s.OutlineWidth=3;using(var sw=new StringWriter()){new XmlSerializer(typeof(Settings)).Serialize(sw,s);using(var sr=new StringReader(sw.ToString())){var loaded=(Settings)new XmlSerializer(typeof(Settings)).Deserialize(sr);Assert(loaded.Skin==2&&loaded.FollowGame&&loaded.AccentArgb==s.AccentArgb&&loaded.OutlineWidth==3,"design settings roundtrip");}}using(var reader=new StringReader("<Settings><KeyboardScale>150</KeyboardScale></Settings>")){var old=(Settings)new XmlSerializer(typeof(Settings)).Deserialize(reader);Assert(old.Skin==0&&old.OutlineWidth==1&&old.AccentArgb==unchecked((int)0xFF39E1B7),"old settings design defaults");}File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"test-results.txt"),"\r\nPASS: 2 additional checks; design setting roundtrip and legacy XML defaults. Three styles rendered in idle and active states.");}
 static void PlacementSmokeTest(){string root=AppDomain.CurrentDomain.BaseDirectory;string sample=Path.Combine(root,"placement-background.png");using(var bmp=new Bitmap(1920,1080))using(var g=Graphics.FromImage(bmp)){PlacementCanvas.Pitch(g,new RectangleF(0,0,1920,1080));bmp.Save(sample);}var s=Settings.Defaults();using(var keyboard=new Overlay(false,s))using(var pad=new Overlay(true,s))using(var canvas=new PlacementCanvas()){keyboard.Size=pad.Size=new Size(720,382);keyboard.Location=new Point(850,1700);pad.Location=new Point(2270,1700);canvas.Config=s;canvas.Keyboard=keyboard;canvas.Pad=pad;canvas.ScreenBounds=new Rectangle(0,0,3840,2160);canvas.Size=new Size(1000,580);canvas.LoadBackground(sample);using(var exclusive=new FileStream(sample,FileMode.Open,FileAccess.ReadWrite,FileShare.None))Assert(exclusive.Length>0,"background file handle released");using(var preview=new Bitmap(1000,580)){canvas.DrawToBitmap(preview,new Rectangle(0,0,1000,580));Assert(preview.GetPixel(500,290).ToArgb()!=canvas.BackColor.ToArgb(),"placement renders loaded background");preview.Save(Path.Combine(root,"placement-preview.png"));}canvas.ClearBackground();}File.AppendAllText(Path.Combine(root,"test-results.txt"),"\r\nPASS: 2 placement checks; loaded background is not locked and stage renders the loaded image. Total 16 checks.");}
 static void Assert(bool value,string name){if(!value)throw new Exception("FAIL: "+name);}
 static void SelfTest(){var s=Settings.Defaults();var empty=new HashSet<Keys>();var p=new Native.Pad{Buttons=4096,LX=25000,LY=25000};var r=Engine.Translate(s,empty,p);Assert(r.Keys.Contains(Keys.S)&&r.Keys.Contains(Keys.Up)&&r.Keys.Contains(Keys.Right),"pad to keyboard diagonal");Assert(r.Dpad.Count==0,"analog stick does not light dpad");r=Engine.Translate(s,new HashSet<Keys>{Keys.D,Keys.Up},null);Assert(r.Buttons.Contains("B")&&r.LY==1,"keyboard to pad");Assert(r.Dpad.Count==0,"keyboard arrows do not light dpad");r=Engine.Translate(s,empty,new Native.Pad{Buttons=9});Assert(r.Dpad.Contains("UP")&&r.Dpad.Contains("RIGHT")&&r.LX==0&&r.LY==0&&!r.Keys.Contains(Keys.Up),"physical dpad stays independent");r=Engine.Translate(s,new HashSet<Keys>{Keys.ShiftKey,Keys.Up},null);Assert(r.Buttons.Contains("RS UP")&&!r.Buttons.Contains("UP"),"modified direction precedence");r=Engine.Translate(s,empty,new Native.Pad{LX=1000});Assert(!r.Buttons.Contains("RIGHT"),"deadzone");s.InputMode=2;r=Engine.Translate(s,new HashSet<Keys>{Keys.D},null);Assert(!r.Buttons.Contains("B"),"pad only");s.InputMode=1;r=Engine.Translate(s,empty,p);Assert(!r.Buttons.Contains("A"),"keyboard only");s.InputMode=0;r=Engine.Translate(s,empty,null);Assert(r.Buttons.Count==0&&r.Keys.Count==0,"disconnect clears");bool rejected=false;try{Engine.Parse("invalid-key");}catch(FormatException){rejected=true;}Assert(rejected,"invalid binding");using(var sw=new StringWriter()){new XmlSerializer(typeof(Settings)).Serialize(sw,s);using(var sr=new StringReader(sw.ToString()))Assert(((Settings)new XmlSerializer(typeof(Settings)).Deserialize(sr)).Bindings.Count==20,"settings roundtrip");}
 using(var bmp=new Bitmap(1000,300))using(var g=Graphics.FromImage(bmp)){g.Clear(Color.FromArgb(14,20,30));r=Engine.Translate(s,new HashSet<Keys>{Keys.E,Keys.D,Keys.Up,Keys.Right},null);var saved=g.Save();g.TranslateTransform(10,20);Overlay.Draw(g,new Size(480,255),false,r,s,false);g.Restore(saved);g.TranslateTransform(510,20);Overlay.Draw(g,new Size(480,255),true,r,s,false);bmp.Save(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"preview.png"));}File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"test-results.txt"),"PASS: 12 checks; dpad isolation for analog, keyboard and physical dpad; mapping in both directions, diagonals, modifier precedence, deadzone, input filters, disconnect, validation, XML roundtrip.\r\nPreview rendered. Real controller and FC Online fullscreen NOT tested.");}
}
}














