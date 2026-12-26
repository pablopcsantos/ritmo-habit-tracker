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
            var d=new Desktop(storage,new Data(),false);
            try {
                var h=new Habit {Name="Teste temporário"};
                h.Schedule(d.today,127);
                d.data.Habits.Add(h);
                d.Refresh();
                app.Dispatcher.Invoke(DispatcherPriority.ApplicationIdle,new Action(delegate{}));
                Verify(d.widget.IsVisible && !d.main.IsVisible && d.tray.Visible,"startup mode");
                Click((UIElement)d.widget.Content,h.Name+" • "+d.today.ToString("dd/MM"));
                Verify(storage.Read().Habits.Single().Has(d.today),"native widget and file");
                d.tray.ContextMenuStrip.Items[0].PerformClick();
                d.main.UpdateLayout();
                Verify(d.main.IsVisible,"tray opens panel");
                d.main.Close();
                Verify(!d.main.IsVisible && d.widget.IsVisible,"close to tray");
                d.ToggleWidget();Verify(!d.widget.IsVisible,"hide widget");
                d.ToggleWidget();Verify(d.widget.IsVisible,"show widget");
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
    }
}
