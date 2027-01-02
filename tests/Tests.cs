using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Collections.Generic;
using System.Windows.Threading;

namespace Ritmo {
    class DesktopTests {
        [STAThread] public static int Main(string[] args) {
            try { if(args.Contains("--smoke")) Desktop.Smoke(); else if(args.Contains("--store")) Desktop.StoreImages(); else Desktop.Test(); return 0; }
            catch(Exception ex) {Console.Error.WriteLine(ex);return 1;}
        }
    }
    partial class Desktop {
        static int count;
        static void Verify(bool ok,string label) {
            if(!ok)throw new Exception("FAIL "+label);
            count++;Console.WriteLine("PASS "+label);
        }
        static IEnumerable<E> Find<E>(DependencyObject element) where E:DependencyObject {
            if(element is E)yield return (E)element;
            for(int i=0;i<VisualTreeHelper.GetChildrenCount(element);i++)
                foreach(var child in Find<E>(VisualTreeHelper.GetChild(element,i)))yield return child;
        }
        static void Click(UIElement element,string label) {
            Console.WriteLine("Click "+label);
            var button=Find<Button>(element).First(b=>AutomationProperties.GetName(b).StartsWith(label) && b.IsEnabled);
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }
        static void Render(FrameworkElement element,double width,double height,string name) {
            var size=new Size(width,height);
            element.Measure(size);
            if(double.IsInfinity(height))height=element.DesiredSize.Height;
            element.Arrange(new Rect(0,0,width,height));element.UpdateLayout();
            var bitmap=new RenderTargetBitmap((int)Math.Ceiling(width),(int)Math.Ceiling(height),96,96,PixelFormats.Pbgra32);
            bitmap.Render(element);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using(var file=File.Create("bin/"+name+".png"))encoder.Save(file);
        }
        public static void Test() {
            var app=new Application();
            LoadTheme(app);
            DateTime d=new DateTime(2026,12,26);
            Verify(Dates.Monday(d)==new DateTime(2026,12,21) && Dates.Monday(d.AddDays(1))==Dates.Monday(d),"week starts on Monday");
            var h=new Habit {Name="Café"};
            h.Schedule(d.AddDays(-14),31);
            Verify(!h.Toggle(d,d)&&!h.Toggle(d.AddDays(2),d),"unscheduled and future locked");
            for(int i=1;i<=5;i++)h.Toggle(d.AddDays(-i),d);
            Verify(h.Streak(d)==5,"skip rest days");
            h.Schedule(d,96);
            Verify(h.Due(d.AddDays(-1))&&h.Due(d)&&!h.Due(d.AddDays(2)),"preserve previous schedule");
            Verify(!h.Toggle(d.AddDays(-15),d),"before creation locked");
            var archived=new Habit {Name="Fim de semana"};
            archived.Schedule(d,96); archived.Schedule(d,0);
            Verify(archived.Mask==0 && archived.ArchivedMask==96,"same-day archive remembers schedule");
            archived.Schedule(d.AddDays(7),archived.ArchivedMask);
            Verify(!archived.Due(d) && archived.Due(d.AddDays(7)),"restoration skips archived dates");
            var storage=new Store("bin/test-"+Guid.NewGuid().ToString("N"));
            var state=new Data {Language="pt-BR"};
            var a=new Desktop(storage,state,true);
            a.today=d;
            a.Refresh();
            Render(a.root,1140,790,"empty");
            Click(a.root,"Novo hábito");
            Render(a.root,1140,790,"editor");
            Find<TextBox>(a.root).First().Text="Ler 20 minutos";
            Click(a.root,"Criar hábito");
            Verify(a.data.Habits.Count==1 && storage.Read().Habits.Single().Name=="Ler 20 minutos","create via editor and reload");
            Render((FrameworkElement)a.widget.Content,426,double.PositiveInfinity,"first");
            Click((UIElement)a.widget.Content,"Ler 20 minutos • 26/12");
            Verify(storage.Read().Habits.Single().Has(d),"widget writes today");
            Render(a.root,1140,790,"today");
            Verify(Find<Button>(a.root).Any(b=>AutomationProperties.GetName(b).EndsWith("26/12/2026 • Concluído")),"updated main state");
            Click(a.root,"Ler 20 minutos • 26/12");
            Verify(!storage.Read().Habits.Single().Has(d),"undo from main");
            Verify(File.Exists(storage.FileName+".bak") && Store.Decode(File.ReadAllText(storage.FileName+".bak")).Habits.Single().Has(d),"recoverable backup");
            bool bad=false;
            try{Store.Decode("{}");}catch(InvalidDataException){bad=true;}
            Verify(bad,"reject invalid backup");
            a.Setup(); Render(a.root,1140,790,"setup");
            Click(a.root,"Agora não");
            Verify(!a.editing && a.widget.IsEnabled,"dismiss setup without changes");
            a.Editor(a.data.Habits.Single());
            Render(a.root,1140,790,"editorExisting");
            Find<TextBox>(a.root).First().Text="Ler um livro";
            Click(a.root,"Salvar");
            Verify(storage.Read().Habits.Single().Name=="Ler um livro","save edit");
            var names=new[]{"Ler 20 minutos","Beber água","Meditar","Estudar inglês","Escrever no diário","Dormir mais cedo"};
            int[] colors={0,1,2,4,3,5},icons={0,1,2,9,7,5},bits={63,45,31,55,42,13};
            a.data.Habits.Clear();
            for(int i=0;i<names.Length;i++) {
                var row=new Habit{Name=names[i],Color=colors[i],Icon=icons[i]};
                row.Schedule(d.AddDays(-48),127);
                for(int k=-48;k<=0;k++)if(k< -5?(i+k)%4!=0:(bits[i]&(1<<(k+5)))!=0)row.Toggle(d.AddDays(k),d);
                a.data.Habits.Add(row);
            }
            a.Refresh();
            Render(a.root,1140,900,"main");
            Render(a.root,810,640,"small");
            Render((FrameworkElement)a.widget.Content,a.widget.Width,double.PositiveInfinity,"widget");
            a.Navigate(1);Render(a.root,1140,810,"history");
            a.Navigate(2);Render(a.root,1140,810,"settings");
            Render(a.root,810,640,"compact");
            Click(a.root,"Grande");a.root.UpdateLayout();Click(a.root,"Lavanda");
            Verify(storage.Read().Size==2 && storage.Read().Theme==2 && a.widget.Width>500,"resize and color");
            a.Navigate(3);Render(a.root,900,700,"config");
            a.Navigate(0);a.Editor(a.data.Habits[0]); Render(a.root,1140,810,"edit");
            a.cancelEditor();
            a.data.Habits.AddRange(Enumerable.Repeat(h,18));
            for(int i=0;i<6;i++) {
                a.data.Theme=i;a.data.Size=i%3;a.Refresh();
                Render((FrameworkElement)a.widget.Content,a.widget.Width,double.PositiveInfinity,"theme"+i);
            }
            Verify(a.widget.Content!=null,"all themes with overflow");
            a.widgetRows.ScrollToVerticalOffset(120);
            ((FrameworkElement)a.widget.Content).UpdateLayout();
            a.Refresh();
            Render((FrameworkElement)a.widget.Content,a.widget.Width,double.PositiveInfinity,"overflow");
            Verify(a.widgetRows.VerticalOffset>0,"keep widget scroll after refresh");
            a.TestLanguages();
            a.TestAlarms();
            Console.WriteLine(count+" tests passed");
        }
    }
}
