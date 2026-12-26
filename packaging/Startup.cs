using System;
using System.Diagnostics;
using System.IO;

static class WidgetStartup {
    [STAThread] static void Main() {
        var path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Ritmo.exe");
        Process.Start(new ProcessStartInfo(path,"--widget") { UseShellExecute=false });
    }
}
