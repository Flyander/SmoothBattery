using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using System.Runtime.InteropServices;
using System.Linq;
using System.Collections.Generic;

[assembly: System.Reflection.AssemblyVersion("1.1.0.0")]
class SmoothBattery : ApplicationContext {
    public class Device {
        public string name,kind,state;
        public int? percent;
        public bool charging,asleep,connected;
    }
    public class Snapshot { public Device[] devices; }
    // Keep a fixed numeric ID for each slot so Smooth can persist its pins.
    [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)]
    struct TrayData {
        public int size;
        public IntPtr window;
        public int id, flags, callback;
        public IntPtr icon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst=128)] public string tip;
        public int state, mask;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst=256)] public string info;
        public int timeout;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst=64)] public string title;
        public int infoFlags;
        public Guid guid;
        public IntPtr balloon;
    }
    [DllImport("shell32.dll",CharSet=CharSet.Unicode)]
    static extern bool Shell_NotifyIcon(int op, ref TrayData data);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]
    static extern IntPtr FindWindow(string cls,string title);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]
    static extern int RegisterWindowMessage(string name);
    [DllImport("user32.dll")]
    static extern int GetWindowThreadProcessId(IntPtr h,out int pid);
    class Receiver : NativeWindow {
        public Action left,right,reset;
        readonly int created=RegisterWindowMessage("TaskbarCreated");
        public Receiver(){CreateHandle(new CreateParams());}
        protected override void WndProc(ref Message msg){
            if(msg.Msg==created && reset!=null) reset();
            if(msg.Msg==0x8050) {
                if(msg.LParam.ToInt32()==0x202) left();
                if(msg.LParam.ToInt32()==0x205) right();
            }
            base.WndProc(ref msg);
        }
    }
    readonly Receiver receiver=new Receiver();
    readonly List<Icon> icons=new List<Icon>();
    IntPtr host;
    bool reset=true;
    int ticks;
    TrayData Entry(int i){
        return new TrayData{size=Marshal.SizeOf(typeof(TrayData)),window=receiver.Handle,id=i+1,flags=7,callback=0x8050};
    }
    void RemoveLast(){
        int i=icons.Count-1;
        var entry=Entry(i);
        Shell_NotifyIcon(2,ref entry);
        icons[i].Dispose();
        icons.RemoveAt(i);
    }
    void Publish(bool repaint){
        while(icons.Count>devices.Length*2) RemoveLast();
        int registered=0;
        for(int i=0;i<devices.Length*2;i++){
            Device d=devices[i/2];
            bool added=i==icons.Count;
            Icon old=added?null:icons[i];
            if(added) icons.Add(Draw(d,i%2==0));
            else if(repaint) icons[i]=Draw(d,i%2==0);
            var entry=Entry(i);
            entry.icon=icons[i].Handle;
            string tip=d.name+" · "+Value(d)+" · "+Status(d);
            entry.tip=tip.Substring(0,Math.Min(127,tip.Length));
            int op=added||reset?0:1;
            if(Shell_NotifyIcon(op,ref entry)||Shell_NotifyIcon(1-op,ref entry)) registered++;
            if(old!=null && repaint) old.Dispose();
        }
        reset=registered!=icons.Count;
        int pid;
        GetWindowThreadProcessId(host,out pid);
        try {
            var dir=Path.Combine(local,"SmoothBattery");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir,"status.txt"),DateTime.Now.ToString("s")+" hostPID="+pid+" icons="+registered+"/"+icons.Count);
        } catch(IOException) {} catch(UnauthorizedAccessException) {}
    }

    readonly Timer timer=new Timer { Interval=3000 };
    readonly ContextMenuStrip menu=new ContextMenuStrip();
    readonly string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    readonly Form panel=new Form { FormBorderStyle=FormBorderStyle.None, ShowInTaskbar=false, TopMost=true, BackColor=Color.FromArgb(26,29,36), Width=400 };
    Device[] devices=new Device[0];
    string previous;
    [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr h);
    static string Value(Device d) { return d.percent>=0 && d.percent<=100 ? d.percent+"%" : "—"; }
    static string language="auto";
    static string TextFor(string fr,string en) {
        return language=="fr" || (language=="auto" && System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="fr") ? fr : en;
    }
    string Preference { get {return Path.Combine(local,"SmoothBattery","language.txt");} }
    void ConfigureMenu() {
        menu.Items.Clear();
        menu.Items.Add(TextFor("Voir les batteries","Show batteries"),null,(o,e)=>ShowPanel());
        var languages=new ToolStripMenuItem(TextFor("Langue","Language"));
        foreach(string code in new[]{"auto","fr","en"}) {
            var option=new ToolStripMenuItem(code=="auto"?TextFor("Langue de Windows","Windows language"):code=="fr"?"Français":"English");
            option.Checked=language==code;
            string selected=code;
            option.Click+=(o,e)=>{
                language=selected;
                try {
                    Directory.CreateDirectory(Path.GetDirectoryName(Preference));
                    File.WriteAllText(Preference,language);
                } catch(IOException) {} catch(UnauthorizedAccessException) {}
                panel.Invalidate();
                Publish(false);
            };
            languages.DropDownItems.Add(option);
        }
        menu.Items.Add(languages);
        menu.Items.Add(TextFor("Quitter le widget","Exit widget"),null,(o,e)=>ExitThread());
    }
    static string Status(Device d) {
        return !d.connected ? TextFor("Déconnecté","Disconnected") : d.asleep ? TextFor("En veille","Asleep") :
            d.charging ? TextFor("En charge","Charging") : d.state!="current" ? TextFor("Dernière mesure","Last reading") : TextFor("Connecté","Connected");
    }

    static Color Accent(Device d) {
        return !d.connected || d.asleep || d.state!="current" ? Color.Silver : d.charging ? Color.LightGreen : d.percent<=20 ? Color.Salmon : d.kind=="headset" ? Color.Plum : Color.Turquoise;
    }
    static void Symbol(Graphics g, Device d, float x, float y, float size) {
        var save=g.Save();
        g.TranslateTransform(x,y);
        g.ScaleTransform(size/64f,size/64f);
        g.SmoothingMode=SmoothingMode.AntiAlias;
        using(var p=new Pen(Accent(d),6)) {
            p.StartCap=p.EndCap=LineCap.Round;
            if(d.kind=="mouse") {
                g.DrawArc(p,13,5,38,38,180,180);
                g.DrawArc(p,13,21,38,38,0,180);
                g.DrawLine(p,13,24,13,40);
                g.DrawLine(p,51,24,51,40);
                g.DrawLine(p,32,17,32,26);
            } else if(d.kind=="headset" || d.kind=="headphones") {
                g.DrawArc(p,6,7,52,52,180,180);
                g.DrawLine(p,6,33,6,46);
                g.DrawLine(p,58,33,58,46);
                p.Width=13;
                g.DrawLine(p,13,37,13,51);
                g.DrawLine(p,51,37,51,51);
            } else {
                g.DrawRectangle(p,6,17,46,30);
                g.DrawLine(p,59,28,59,36);
            }
        }
        g.Restore(save);
    }
    static Icon Draw(Device d,bool symbol) {

        using(var b=new Bitmap(64,64)) using(var g=Graphics.FromImage(b)) using(var path=new GraphicsPath()) {
            g.SmoothingMode=SmoothingMode.AntiAlias;
            if(symbol) Symbol(g,d,0,0,64); else {
            string s=Value(d).TrimEnd('%');
            path.AddString(s,new FontFamily("Segoe UI"),1,60,Point.Empty,StringFormat.GenericTypographic);
            var r=path.GetBounds();
            float k=Math.Min(58/r.Width,43/r.Height);
            using(var m=new Matrix(k,0,0,k,32-k*(r.X+r.Width/2),25-k*(r.Y+r.Height/2))) path.Transform(m);
            using(var p=new Pen(Color.FromArgb(210,15,18,24),5)) g.DrawPath(p,path);
            using(var a=new SolidBrush(Accent(d))) {
                g.FillPath(a,path);
                g.FillRectangle(Brushes.DimGray,3,54,58,8);
                g.FillRectangle(a,3,54,Math.Max(0,Math.Min(100,d.percent??0))*58/100,8);
            }
            }
            IntPtr h=b.GetHicon();
            try { using(var icon=Icon.FromHandle(h)) return (Icon)icon.Clone(); } finally { DestroyIcon(h); }
        }
    }
    void RefreshData() {
        try {
            string sub=@"WirelessBattery\status.json";
            var files=new List<string>{Path.Combine(local,sub)};
            foreach(string dir in Directory.GetDirectories(Path.Combine(local,"Packages"),"KrisgfxDevelopment.BatteryHub*"))
                files.Add(Path.Combine(dir,@"LocalCache\Local",sub));
            string file=files.Where(File.Exists).OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault();
            string json=file==null || DateTime.UtcNow-File.GetLastWriteTimeUtc(file)>TimeSpan.FromMinutes(15) ? "" : File.ReadAllText(file);
            IntPtr current=FindWindow("Shell_TrayWnd",null);
            if(current!=host){host=current;reset=true;}
            ticks++;
            if(json==previous){
                if(reset || ticks==3 || ticks%10==0) Publish(false);
                return;
            }
            var data=json=="" ? new Device[0] : new JavaScriptSerializer().Deserialize<Snapshot>(json).devices;
            if(data==null) return;
            devices=data;
            Publish(true);
            previous=json;
            if(panel.Visible) panel.Invalidate();
        } catch(IOException) {} catch(ArgumentException) {} catch(InvalidOperationException) {}
    }
    void PaintPanel(Graphics g) {
            using(var title=new Font("Segoe UI",12,FontStyle.Bold))
            using(var label=new Font("Segoe UI",10))
            using(var small=new Font("Segoe UI",9))
            using(var fmt=new StringFormat{Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap}) {
                g.DrawString("Batteries",title,Brushes.White,18,13);
                for(int i=0;i<devices.Length;i++){
                    var d=devices[i]; int y=49+i*70;
                    using(var brush=new SolidBrush(Accent(d))) {
                        Symbol(g,d,18,y+4,28);
                        g.DrawString(d.name,label,Brushes.White,new RectangleF(56,y,265,24),fmt);
                        g.DrawString(Value(d),title,brush,330,y);
                        g.DrawString(Status(d),small,Brushes.Silver,56,y+21);
                        g.FillRectangle(Brushes.DimGray,20,y+45,360,4);
                        g.FillRectangle(brush,20,y+45,Math.Max(0,Math.Min(100,d.percent??0))*3.6f,4);
                    }
                }
            }
    }
    void ShowPanel() {
        var p=Cursor.Position;
        var a=Screen.FromPoint(p).WorkingArea;
        panel.Height=54+devices.Length*70;
        panel.Location=new Point(Math.Max(a.Left,Math.Min(a.Right-panel.Width,p.X-panel.Width/2)),p.Y-panel.Height-30<a.Top?p.Y+30:p.Y-panel.Height-30);
        using(var path=new GraphicsPath()) {
            int w=panel.Width-32,h=panel.Height-32;
            path.AddArc(0,0,32,32,180,90); path.AddArc(w,0,32,32,270,90);
            path.AddArc(w,h,32,32,0,90); path.AddArc(0,h,32,32,90,90);
            panel.Region=new Region(path);
        }
        panel.Show();panel.Activate();panel.Invalidate();
    }
    SmoothBattery() {
        try {
            if(File.Exists(Preference)) {
                string saved=File.ReadAllText(Preference).Trim();
                if(saved=="fr" || saved=="en") language=saved;
            }
        } catch(IOException) {} catch(UnauthorizedAccessException) {}
        panel.Deactivate+=(o,e)=>panel.Hide();
        panel.KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Escape) panel.Hide();};
        panel.Click+=(o,e)=>panel.Hide();
        panel.Paint+=(o,e)=>PaintPanel(e.Graphics);
        receiver.left=ShowPanel;
        receiver.right=()=>{ConfigureMenu();menu.Show(Cursor.Position);};
        receiver.reset=()=>reset=true;
        timer.Tick+=(o,e)=>RefreshData(); RefreshData();timer.Start();
    }
    protected override void ExitThreadCore() {
        timer.Dispose();
        while(icons.Count>0) RemoveLast();
        receiver.DestroyHandle();
        panel.Dispose();menu.Dispose();base.ExitThreadCore();
    }
    [STAThread] static void Main(){
        bool first;
        using(var mutex=new System.Threading.Mutex(true,"Local\\SmoothBatteryWidget",out first)){
            if(!first)return;
            Application.EnableVisualStyles();
            Application.Run(new SmoothBattery());
        }
    }
}
