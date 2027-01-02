// WCE · GPL-3.0-only · 2026-12-31.
// Parent adapter for Token Monitor's MIT Windows DockBackdrop process.
// Its input consists solely of our HWND, shape, bounds and material opacity.
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace WceQuota {
  internal sealed class MonitorBackdrop : IDisposable {
    [StructLayout(LayoutKind.Sequential)] struct Box {public int left,top,right,bottom;}
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr hwnd,out Box rect);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint pid);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr hwnd);
    [DllImport("user32.dll")] static extern IntPtr BeginDeferWindowPos(int count);
    [DllImport("user32.dll")] static extern IntPtr DeferWindowPos(IntPtr batch,IntPtr hwnd,IntPtr after,int x,int y,int w,int h,uint flags);
    [DllImport("user32.dll")] static extern bool EndDeferWindowPos(IntPtr batch);
    [DllImport("dwmapi.dll")] static extern int DwmFlush();
    readonly GlassWindow owner;
    readonly JavaScriptSerializer json=new JavaScriptSerializer();
    readonly Process child;
    readonly DispatcherTimer safety=new DispatcherTimer();
    readonly IntPtr handle;
    readonly Action failed,present;
    IntPtr surface;
    int generation;
    string id;
    bool ready,closed,queued;
    string curveKey,lastSent;
    object[][] commands;
    internal bool Attached {get;private set;}
    internal MonitorBackdrop(GlassWindow window,Action fail,Action onReady){
      owner=window;failed=fail;present=onReady;
      handle=new WindowInteropHelper(owner).Handle;
      var helper=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"app","TokenMonitor.DockBackdrop.exe");
      if(handle==IntPtr.Zero||!File.Exists(helper))throw new InvalidOperationException("No backdrop helper");
      var info=new ProcessStartInfo(helper,Process.GetCurrentProcess().Id.ToString(CultureInfo.InvariantCulture)){
        UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden,
        RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,
        WorkingDirectory=Path.GetDirectoryName(helper)
      };
      info.EnvironmentVariables.Clear();
      foreach(var key in new[]{"SystemRoot","WINDIR","TEMP","TMP","LOCALAPPDATA","USERPROFILE","SystemDrive","COMSPEC"}){
        string value=Environment.GetEnvironmentVariable(key);
        if(!String.IsNullOrEmpty(value))info.EnvironmentVariables[key]=value;
      }
      child=new Process{StartInfo=info,EnableRaisingEvents=true};
      child.OutputDataReceived+=(s,e)=>{if(e.Data!=null)Dispatch(()=>Reply(e.Data));};
      child.ErrorDataReceived+=(s,e)=>{};
      child.Exited+=(s,e)=>Dispatch(Fail);
      try {
        child.Start();child.BeginOutputReadLine();child.BeginErrorReadLine();
        safety.Interval=TimeSpan.FromMilliseconds(1500);
        safety.Tick+=(s,e)=>{if(id!=null&&!Attached)Fail();};
      }catch{Dispose();throw;}
    }
    // Each opening has its own surface. A late acknowledgement or frame from
    // the previous opening must never put the popup back on screen.
    internal void Resume(){
      if(id==null){id="quota-"+(++generation).ToString(CultureInfo.InvariantCulture);safety.Start();}
      Update();
    }
    internal void Pause(){
      string previous=id;
      id=null;surface=IntPtr.Zero;lastSent=null;Attached=false;safety.Stop();
      if(closed||previous==null||!ready)return;
      try{child.StandardInput.WriteLine(json.Serialize(new {op="dispose",id=previous}));}
      catch{Fail();}
    }
    // Keep the foreground's Z-order and the helper directly below it.
    // Both top-level HWNDs move into (or out of) view in one Win32 batch.
    internal bool MovePair(int x,int y){
      uint pid;
      if(!Attached||surface==IntPtr.Zero||GetWindowThreadProcessId(surface,out pid)==0||
         pid!=child.Id||!IsWindowVisible(surface))return false;
      const uint noSize=1,noZOrder=4,noActivate=0x10,noOwnerZOrder=0x200;
      const uint flags=noSize|noActivate|noOwnerZOrder;
      var batch=BeginDeferWindowPos(2);
      if(batch!=IntPtr.Zero)batch=DeferWindowPos(batch,handle,IntPtr.Zero,x,y,0,0,flags|noZOrder);
      if(batch!=IntPtr.Zero)batch=DeferWindowPos(batch,surface,handle,x,y,0,0,flags);
      return batch!=IntPtr.Zero&&EndDeferWindowPos(batch);
    }
    void Dispatch(Action f,DispatcherPriority priority=DispatcherPriority.Normal){
      if(!owner.Dispatcher.HasShutdownStarted)
        owner.Dispatcher.BeginInvoke(priority,new Action(()=>{if(!closed)f();}));
    }
    class Answer {
      public string id{get;set;}
      public string hwnd{get;set;}
      public string type{get;set;}
      public int protocol{get;set;}
    }
    void Reply(string raw){
      try{
        var a=json.Deserialize<Answer>(raw);
        if(a.type=="ready"&&a.protocol==1){ready=true;Update();}
        else if(a.type=="attached"){
          if(id==null||a.id!=id)return;
          surface=new IntPtr(long.Parse(a.hwnd,CultureInfo.InvariantCulture));
          // "attached" means the helper created the surface. Wait for a
          // composition pass off the UI thread and let WPF finish layout.
          System.Threading.ThreadPool.QueueUserWorkItem(_=>{
            int hr;
            try{hr=DwmFlush();}catch{hr=-1;}
            Dispatch(()=>{
              if(id!=a.id||!owner.IsVisible)return;
              if(hr<0){Fail();return;}
              Attached=true;safety.Stop();present();
            },DispatcherPriority.Loaded);
          });
        }
        else Fail();
      }catch{Fail();}
    }
    void Fail(){if(!closed){Close(true);failed();}}
    internal void Update(){
      if(!ready||closed||queued||id==null)return;
      queued=true;
      owner.Dispatcher.BeginInvoke(DispatcherPriority.Render,new Action(()=>{
        queued=false;if(!closed&&id!=null)Sync();
      }));
    }
    static object[][] Outline(double w,double h,double r){
      r=Math.Min(r,Math.Min(w,h)/2);
      double c=r*(1-.552284749831);
      return new[]{
        new object[]{"M",r,0},new object[]{"L",w-r,0},new object[]{"C",w-c,0,w,c,w,r},
        new object[]{"L",w,h-r},new object[]{"C",w,h-c,w-c,h,w-r,h},
        new object[]{"L",r,h},new object[]{"C",c,h,0,h-c,0,h-r},
        new object[]{"L",0,r},new object[]{"C",0,c,c,0,r,0},new object[]{"Z"}
      };
    }
    void Sync(){
      try{
        Box bounds;
        if(!GetWindowRect(handle,out bounds))return;
        int w=bounds.right-bounds.left,h=bounds.bottom-bounds.top;
        if(w<10||h<10)return;
        double k=VisualTreeHelper.GetDpi(owner).DpiScaleX;
        double radius=(owner.Expanded?28:26)*k;
        string key=w+"-"+h+"-"+radius.ToString("F2",CultureInfo.InvariantCulture);
        if(key!=curveKey){commands=Outline(w,h,radius);curveKey=key;}
        double opacity=owner.IsVisible?owner.BackdropStrength:0;
        string sentKey=id+"|"+bounds.left+"|"+bounds.top+"|"+w+"|"+h+"|"+key+"|"+opacity.ToString("F3",CultureInfo.InvariantCulture);
        if(sentKey==lastSent)return;
        lastSent=sentKey;
        var update=new {op="update",id=id,hwnd=handle.ToInt64().ToString(CultureInfo.InvariantCulture),
          x=bounds.left,y=bounds.top,width=w,height=h,shapeKey=key,commands=commands,
          opacity=opacity};
        child.StandardInput.WriteLine(json.Serialize(update));child.StandardInput.Flush();
      }catch{Fail();}
    }
    public void Dispose(){Close(false);}
    void Close(bool failedStartup){
      if(closed)return;
      closed=true;Attached=false;safety.Stop();
      try{child.StandardInput.Close();}catch{}
      // A stalled helper must not delay presentation of the fallback.
      if(failedStartup)System.Threading.ThreadPool.QueueUserWorkItem(_=>Reap());
      else Reap();
    }
    void Reap(){
      try{if(!child.WaitForExit(700)&&!child.HasExited)child.Kill();}catch{}
      child.Dispose();
    }
  }
}
