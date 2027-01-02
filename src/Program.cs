/*
 * Ritmo_ · Pablo Phillipe Cândido dos Santos
 * PT — Aplicação desktop desenvolvida de forma independente por Pablo Phillipe Cândido dos Santos
 * para acompanhar hábitos e programar alarmes. A IA generativa auxiliou o desenvolvimento.
 * O autor responde pela concepção, implementação, integração e verificação.
 * EN — Desktop application independently developed by Pablo Phillipe Cândido dos Santos
 * to track habits and schedule alarms. Generative AI assisted development.
 * The author is responsible for design, implementation, integration and verification.
 * ES — Aplicación de escritorio desarrollada de forma independiente por Pablo Phillipe Cândido dos Santos
 * para registrar hábitos y programar alarmas. La IA generativa ayudó en el desarrollo.
 * El autor es responsable del diseño, la implementación, la integración y la verificación.
 * Currículo Lattes: http://lattes.cnpq.br/9500873674712528
 */
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows.Input;
using System.Windows.Shell;
using System.Runtime.InteropServices;
using System.Text;
using Forms=System.Windows.Forms;

[assembly:AssemblyTitle("Ritmo_")]
[assembly:AssemblyProduct("Ritmo_")]
[assembly:AssemblyVersion("1.2.0.0")]
namespace Ritmo {
    partial class Desktop {
        [DllImport("kernel32.dll",CharSet=CharSet.Unicode)]
        static extern int GetCurrentApplicationUserModelId(ref uint length, StringBuilder name);
        static string PackageId() {
            uint n=256; var name=new StringBuilder((int)n);
            return GetCurrentApplicationUserModelId(ref n,name)==0?name.ToString():null;
        }
        static readonly string AppId=PackageId();
        static readonly string Exe=Assembly.GetExecutingAssembly().Location;
        static readonly string Shortcut=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"Ritmo_.lnk");
        static readonly string Startup=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup),"Ritmo - Widget.lnk");
        readonly Store store;
        readonly Window main,widget;
        readonly Grid root=GridOf();
        readonly ScrollViewer scroll=Scroll(null);
        readonly Forms.NotifyIcon tray;
        Data data;
        DateTime today=DateTime.Today;
        int week,month,page;
        bool exiting,editing,resetScroll;
        Action cancelEditor;
        string saved;
        readonly bool testing;
        [STAThread] public static void Main(string[] args) {
            bool background=args.Contains("--widget");
            string key=@"Local\Ritmo.9A1A6271."+(AppId??"Portable");
            bool first;
            using(var signal=new EventWaitHandle(false,EventResetMode.AutoReset,key,out first)) {
                if (!first) { if (!background) signal.Set(); return; }
                var app=new Application {ShutdownMode=ShutdownMode.OnExplicitShutdown};
                try {
                    LoadTheme(app);
                    var store=new Store(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Ritmo"));
                    Data state;
                    try { state=store.Read(); }
                    catch(Exception e) {
                        if(!File.Exists(store.FileName+".bak") || MessageBox.Show(L("Erro ao ler os hábitos. Restaurar a cópia de segurança anterior?\n\n","Could not read your habits. Restore the previous backup?\n\n","No se pudieron leer los hábitos. ¿Restaurar la copia anterior?\n\n")+e.Message,"Ritmo_",MessageBoxButton.YesNo)!=MessageBoxResult.Yes) throw;
                        state=Store.Decode(File.ReadAllText(store.FileName+".bak"));
                        File.Copy(store.FileName,store.FileName+"."+DateTime.UtcNow.Ticks+".invalid");
                        store.Save(state);
                    }
                    var desktop=new Desktop(store,state,false);
                    var wait=ThreadPool.RegisterWaitForSingleObject(signal,delegate(object o,bool timeout) {
                        app.Dispatcher.BeginInvoke(new Action(desktop.OpenMain));
                    },null,-1,false);
                    app.Exit+=delegate {wait.Unregister(null); desktop.StopAlarms(); desktop.tray.Dispose();};
                    app.SessionEnding+=delegate {desktop.exiting=true;};
                    desktop.Refresh();
                    if (!background) desktop.OpenMain();
                    app.Run();
                } catch(Exception e) { MessageBox.Show(L("Não foi possível continuar.\n\n","Unable to continue.\n\n","No se pudo continuar.\n\n")+e.Message,"Ritmo_"); }
            }
        }
        Desktop(Store storage,Data initial,bool test) {
            Locale.Code=initial.Language; root.Background=B(Bg); store=storage; data=initial; saved=Store.Encode(data); testing=test;
            main=new Window { Title="Ritmo_",Width=Math.Min(1140,SystemParameters.WorkArea.Width),Height=Math.Min(790,SystemParameters.WorkArea.Height),
                MinWidth=810,MinHeight=530,Background=B(Bg),WindowStartupLocation=WindowStartupLocation.CenterScreen,Content=root,UseLayoutRounding=true,
                FontFamily=new FontFamily("Segoe UI"),WindowStyle=WindowStyle.None };
            WindowChrome.SetWindowChrome(main,new WindowChrome {CaptionHeight=35,ResizeBorderThickness=new Thickness(6),GlassFrameThickness=new Thickness(0),CornerRadius=new CornerRadius(0),UseAeroCaptionButtons=false});
            main.Closing+=(s,e)=> {if(!exiting){e.Cancel=true;if(editing)cancelEditor();main.Hide();}};
            main.PreviewKeyDown+=(s,e)=> {
                if(e.Key==Key.Escape && editing) {cancelEditor();e.Handled=true;}
                else if(e.Key==Key.N && Keyboard.Modifiers==ModifierKeys.Control && !editing) {Editor(null);e.Handled=true;}
            };
            widget=MakeWidget();
            if(test) return;
            tray=new Forms.NotifyIcon {Icon=System.Drawing.Icon.ExtractAssociatedIcon(Exe), Text="Ritmo_",Visible=true};
            var menu=new Forms.ContextMenuStrip();
            menu.Items.Add("",null,delegate{ OpenMain(); });
            menu.Items.Add("Widget",null,delegate{ ToggleWidget(); });
            menu.Items.Add("",null,delegate{OpenMain(); if(!editing) Navigate(2);});
            menu.Items.Add(new Forms.ToolStripSeparator());
            menu.Items.Add("",null,delegate{exiting=true; Application.Current.Shutdown();});
            tray.ContextMenuStrip=menu;
            tray.MouseClick+=(s,e)=>{if(e.Button==Forms.MouseButtons.Left) OpenMain();};
            alarmTimer.Tick+=delegate { NewDay(); CheckAlarms(DateTime.Now); };
            alarmTimer.Start();
            Microsoft.Win32.SystemEvents.DisplaySettingsChanged+=delegate {widget.Dispatcher.BeginInvoke(new Action(RenderWidget));};
        }
        bool NewDay() {
            if(today==DateTime.Today || testing) return false;
            today=DateTime.Today; week=month=0; Refresh(); return true;
        }
        void OpenMain() {
            NewDay(); main.Show(); if(main.WindowState==WindowState.Minimized) main.WindowState=WindowState.Normal;
            main.Activate();
        }
        bool Save() {
            try {
                store.Save(data); saved=Store.Encode(data); ReconcileAlarms(); return true;
            } catch(Exception e) {
                data=Store.Decode(saved); ReconcileAlarms();
                if(editing) cancelEditor();
                MessageBox.Show(L("A alteração foi desfeita. Não foi possível salvar.\n","Could not save. The change was undone.\n","No se pudo guardar. Se deshizo el cambio.\n")+e.Message,"Ritmo_");
                Refresh(); return false;
            }
        }
        void Commit() { if(Save()) Refresh(); }
        void Toggle(Habit h,DateTime d) {
            if(!NewDay() && !editing && h.Toggle(d,today)) Commit();
        }
        void ToggleWidget() {data.Visible=!data.Visible; Commit();}
        void Navigate(int target) {
            page=target; week=month=0; resetScroll=true; Refresh();
        }
        static void Link(string path,bool startup) {
            dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
            dynamic link=shell.CreateShortcut(path);
            bool packaged=AppId!=null;
            string target=packaged?Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe"):Exe;
            string args=packaged?@"shell:AppsFolder\"+AppId:startup?"--widget":"";
            if (File.Exists(path) && link.Description!="Ritmo • Hábitos" && link.Description!="Ritmo_") throw new IOException(L("Já existe outro atalho com esse nome.","A shortcut with this name already exists.","Ya existe otro acceso directo con ese nombre."));
            link.TargetPath=target; link.Arguments=args; link.Description="Ritmo_";
            link.IconLocation=Exe+",0"; link.Save();
        }
        void ShellChange(Action change) {
            try {change();}
            catch(Exception e){MessageBox.Show(L("Confira as permissões do Windows.\n","Check your Windows permissions.\n","Revisa los permisos de Windows.\n")+e.Message,"Ritmo_");}
            Refresh();
        }
        void StartupChange() {
            ShellChange(delegate {
                if(AppId!=null) {System.Diagnostics.Process.Start("ms-settings:startupapps");return;}
                if(!File.Exists(Startup)) {Link(Startup,true);return;}
                dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
                dynamic link=shell.CreateShortcut(Startup);
                if(link.Description!="Ritmo • Hábitos" && link.Description!="Ritmo_") throw new IOException(L("O atalho existente pertence a outro aplicativo.","The existing shortcut belongs to another app.","El acceso directo existente pertenece a otra aplicación."));
                File.Delete(Startup);
            });
        }
        Button Nav(string label,string glyph,int index) {
            string color=page==index?Green:Muted;
            var b=Btn(H(M(I(glyph,color,19),0,0,13),T(label,14,color,true)),()=>Navigate(index),label,page==index?"#1C3532":Clear,15,13);
            b.HorizontalContentAlignment=HorizontalAlignment.Left;
            return M(b,0,0,0,5);
        }
        void Refresh() {
            ApplyLanguage();
            var shell=GridOf(195,-1);
            var side=new DockPanel();
            var footer=V(M(Rule(),8,0,8,15),Nav(L("Configurações","Settings","Configuración"),Gear,3));
            DockPanel.SetDock(footer,Dock.Bottom); side.Children.Add(footer);
            side.Children.Add(V(M(H(Logo(32),M(T("Ritmo_",24,Text,true),10)),10,23,0,43),
                Nav(L("Meus hábitos","My habits","Mis hábitos"),Home,0),Nav(L("Histórico","History","Historial"),Chart,1),Nav("Widget",Widgets,2)));
            Put(shell,Box(M(side,15,0,15,14),"#15191F",0,0));
            var area=new DockPanel();
            var controls=H(Symbol("M4,12 H20",L("Minimizar","Minimize","Minimizar"),()=>main.WindowState=WindowState.Minimized),
                M(Symbol("M5,5 H19 V19 H5 Z",L("Maximizar ou restaurar","Maximize or restore","Maximizar o restaurar"),()=>main.WindowState=main.WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized),8,0,8),
                Symbol(Close,L("Minimizar para a bandeja","Minimize to tray","Minimizar a la bandeja"),()=>main.Hide()));
            WindowChrome.SetIsHitTestVisibleInChrome(controls,true);
            var title=M(Pair(T(""),controls),0,4,8,0);
            DockPanel.SetDock(title,Dock.Top); area.Children.Add(title);
            double offset=scroll.VerticalOffset;
            scroll.Content=M(page==0?Overview():page==1?History():page==2?WidgetSettings():Settings(),32,8,32,32);
            scroll.ScrollToVerticalOffset(resetScroll?0:offset);
            resetScroll=false;
            if(scroll.Parent!=null) ((DockPanel)scroll.Parent).Children.Remove(scroll);
            area.Children.Add(scroll); Put(shell,area,1);
            if(root.Children.Count>0) root.Children.RemoveAt(0);
            shell.IsEnabled=!editing;
            root.Children.Insert(0,shell);
            RenderWidget();
        }
    }
}
