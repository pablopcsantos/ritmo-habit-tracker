using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Ritmo {
    partial class Desktop {
        // Opt-in interactive test. The .lnk files stay under bin, outside both shell folders.
        public static void Smoke() {
            var app=new Application {ShutdownMode=ShutdownMode.OnExplicitShutdown};
            LoadTheme(app);
            var storage=new Store(Path.GetFullPath("bin/smoke-"+Guid.NewGuid().ToString("N")));
            var d=new Desktop(storage,new Data{Language="pt-BR"},false);
            try {
                var h=new Habit {Name="Teste temporário"};
                h.Schedule(d.today,127);
                d.data.Habits.Add(h);
                d.Refresh();
                app.Dispatcher.Invoke(DispatcherPriority.ApplicationIdle,new Action(delegate{}));
                Verify(d.widget.IsVisible && !d.main.IsVisible && d.tray.Visible,"startup mode");
                Click((UIElement)d.widget.Content,h.Name+" • "+d.today.ToString("dd/MM",Dates.Culture));
                Verify(storage.Read().Habits.Single().Has(d.today),"native widget and file");
                d.tray.ContextMenuStrip.Items[0].PerformClick();
                d.main.UpdateLayout();
                Verify(d.main.IsVisible,"tray opens panel");
                var handle=new System.Windows.Interop.WindowInteropHelper(d.widget).Handle;
                var panel=new System.Windows.Interop.WindowInteropHelper(d.main).Handle;
                SetWindowPos(handle,IntPtr.Zero,0,0,0,0,0x13);
                bool behind=false;
                for(var w=GetWindow(handle,3); w!=IntPtr.Zero;w=GetWindow(w,3)) {
                    if(w==panel){behind=true;break;}
                }
                Verify(behind && (GetWindowLong(handle,-20)&8)==0,"widget stays behind the panel even on a raise request");
                d.data.Language="es-ES";d.Refresh();
                Verify(d.tray.ContextMenuStrip.Items[4].Text=="Salir de Ritmo_","tray language");
                d.main.Close();
                Verify(!d.main.IsVisible && d.widget.IsVisible,"close to tray");
                d.ToggleWidget();Verify(!d.widget.IsVisible,"hide widget");
                d.ToggleWidget();Verify(d.widget.IsVisible,"show widget");
                d.TestPopup();
                string path=Path.GetDirectoryName(storage.FileName);
                Link(Path.Combine(path,"desktop.lnk"),false);
                Link(Path.Combine(path,"startup.lnk"),true);
                dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
                dynamic startup=shell.CreateShortcut(Path.Combine(path,"startup.lnk"));
                Verify((string)startup.Arguments=="--widget" && (string)startup.TargetPath==Exe,"temporary startup link");
                Verify(File.Exists(Path.Combine(path,"desktop.lnk")),"temporary desktop link");
            } finally {
                d.tray.Dispose();
                d.exiting=true;
                d.main.Close();d.widget.Close();
                app.Shutdown();
            }
        }
        void TestPopup() {
            ringing.Add(data.Habits[0]);
            ShowAlarm();
            try {
                popup.UpdateLayout();
                Verify(popup.IsVisible && popup.Topmost && tone!=null,"native topmost alarm with looping player");
                Click((UIElement)popup.Content,"Apagar alarma");
                Verify(popup==null && tone==null,"dismiss closes window and releases sound");
            } finally {StopAlarms();}
        }
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern IntPtr GetWindow(IntPtr window, int direction);
    }
}
