using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
namespace FCInput {
static class Brand {
 public static readonly Bitmap Logo=LoadLogo();
 public static readonly Icon Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 static Bitmap LoadLogo(){using(Stream s=Assembly.GetExecutingAssembly().GetManifestResourceStream("FCInput.Logo.jpg")){if(s==null)throw new InvalidOperationException("로고 리소스가 없습니다.");using(var image=Image.FromStream(s))return new Bitmap(image);}}
 public static void Check(){if(Logo.Width<1||Logo.Height<1||Icon==null)throw new InvalidOperationException("로고 검증 실패");}
}
}
