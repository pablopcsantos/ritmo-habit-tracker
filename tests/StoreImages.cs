using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Ritmo {
    partial class Desktop {
        const string ExportRoot="bin/store/";
        static void Png(Visual visual,string file,int width,int height,double dpi=96) {
            var bitmap=new RenderTargetBitmap(width,height,dpi,dpi,PixelFormats.Pbgra32);
            bitmap.Render(visual);
            var writer=new PngBitmapEncoder();
            writer.Frames.Add(BitmapFrame.Create(bitmap));
            using(var stream=File.Create(ExportRoot+file+".png"))writer.Save(stream);
        }
        static void Layout(FrameworkElement el,double width,double height) {
            el.Measure(new Size(width,height));
            if(double.IsInfinity(height))height=el.DesiredSize.Height;
            el.Arrange(new Rect(0,0,width,height));el.UpdateLayout();
        }
        void ScreenImage(string file,int pageId,int height=840) {
            Navigate(pageId);
            Layout(root,1280,height);
            Png(root,file,1920,(int)(height*1.5),144);
        }
        public static void StoreImages() {
            var app=new Application();
            LoadTheme(app);
            Directory.CreateDirectory(ExportRoot+"art");
            Art(300,300,"tile",false);
            Art(1920,1080,"hero",false);
            Art(1440,2160,"poster",true);
            Art(2160,2160,"box",true);
            foreach(string lang in Locale.Codes) {
                Directory.CreateDirectory(ExportRoot+lang);
                var a=new Desktop(new Store("bin/example"),new Data{Language=lang,Configured=true},true);
                a.packagedSettings=true;
                a.today=new DateTime(2026,12,26);
                var names=new[]{L("Ler 20 minutos","Read for 20 minutes","Leer 20 minutos"),L("Beber água","Drink water","Beber agua"),
                    L("Meditar","Meditate","Meditar"),L("Praticar violão depois do almoço","Practice guitar after lunch","Practicar guitarra después de comer"),
                    L("Escrever no diário","Write in my journal","Escribir en mi diario"),L("Dormir mais cedo","Go to bed earlier","Acostarme antes")};
                int[] colors={0,1,2,4,3,5},icons={0,1,2,6,7,5}, bits={63,45,31,55,42,13};
                for(int i=0;i<names.Length;i++) {
                    var row=new Habit{Name=names[i],Color=colors[i],Icon=icons[i]};
                    row.Schedule(a.today.AddDays(-48),127);
                    for(int k=-48;k<=0;k++)
                        if(k< -5?(i+k)%4!=0:(bits[i]&(1<<(k+5)))!=0)row.Toggle(a.today.AddDays(k),a.today);
                    a.data.Habits.Add(row);
                }
                a.data.Habits[1].Alarm=new HabitAlarm {Start=480,End=1200,Interval=120};
                string prefix=lang+"/";
                a.ScreenImage(prefix+"01",0,860);
                a.data.TitleSize=16;a.data.Size=2;
                a.Refresh();
                var face=(FrameworkElement)a.widget.Content;
                Layout(face,a.widget.Width,double.PositiveInfinity);
                var scene=new DrawingVisual();
                using(var c=scene.RenderOpen()) {
                    Background(c,1920,1080);
                    double w=face.ActualWidth*Scales[2]*1.85, h=face.ActualHeight*Scales[2]*1.85;
                    var bounds=new Rect((1920-w)/2,(1080-h)/2,w,h);
                    var fill=new VisualBrush(face) {Stretch=Stretch.Fill};
                    for(int i=30;i>=1;i--) {
                        var r=bounds;r.Inflate(i*1.2,i*1.2);r.Offset(0,16);
                        c.DrawRoundedRectangle(B("#05000000"),null,r,45+i,45+i);
                    }
                    c.DrawRectangle(fill,null,bounds);
                }
                Png(scene,prefix+"02",1920,1080);
                a.data.ShowDates=true; a.data.Theme=2;
                a.ScreenImage(prefix+"03",2,780);
                a.Navigate(0);a.Editor(a.data.Habits[1]); Layout(a.root,1280,960);
                Png(a.root,prefix+"04",1920,1440,144);a.cancelEditor();
                a.data.Habits.RemoveRange(4,2);
                a.ScreenImage(prefix+"05",1,880);
                a.ScreenImage(prefix+"06",3,960);
                Console.WriteLine(lang+" 6 screenshots");
            }
        }

        static Color C(string value){return (Color)ColorConverter.ConvertFromString(value);}
        static LinearGradientBrush Gradient(string from,string to,double angle) { return new LinearGradientBrush(C(from),C(to),angle); }
        // Native vector artwork uses the geometry of the application's two strokes and dot.
        static void Background(DrawingContext c,double w,double h) {
            c.DrawRectangle(Gradient("#091626","#115653",85),null,new Rect(0,0,w,h));
            c.PushTransform(new ScaleTransform(w/1920,h/1080));
            var glow=new RadialGradientBrush(C("#834AFFC8"),C("#0016283F"));
            c.DrawEllipse(glow,null,new Point(1220,240),1100,600);
            for(int i=0;i<9;i++){
                var g=new StreamGeometry();
                using(var path=g.Open()) {
                    path.BeginFigure(new Point(-10,245+i*61),true,true);
                    path.BezierTo(new Point(580,1270+i*13),new Point(1300,50+i*136),new Point(1930,180+i*97),true,true);
                    path.LineTo(new Point(1930,1120),true,true);
                    path.LineTo(new Point(-10,1120),true,true);
                }
                c.DrawGeometry(Gradient(i%2==0?"#22264D":"#16283E",i%2==0?"#156564":"#104555",15),new Pen(B("#5054D4C3"),2),g);
                c.DrawGeometry(Gradient("#05092404","#B3081629",93),null,g);
            }
            c.Pop();
        }
        static void Art(int w,int h,string name,bool branded) {
            var visual=new DrawingVisual();
            using(var c=visual.RenderOpen()) {
                if(name=="tile") {
                    c.DrawRoundedRectangle(B("#102C28"),null,new Rect(0,0,w,h),75,75);
                } else Background(c,w,h);
                double scale=name=="tile"?7.5:Math.Min(w,h)*(branded?.39:.488)/32;
                c.PushTransform(new TranslateTransform(w*.5-16*scale,(name=="tile"?.52:branded?.33:.42)*h-15*scale));
                c.PushTransform(new ScaleTransform(scale,scale));
                var strokes=Geometry.Parse("M1,21 L6,8 Q7,6 9,6 H15 L8,24 Q7,26 5,26 H2 Q0,26 1,21 Z M12,26 L20,5 Q21,3 23,3 H29 L21,24 Q20,26 18,26 Z");
                if(name!="tile")for(int i=35;i>0;i--){
                    c.PushTransform(new TranslateTransform(.018*i,.045*i));
                    c.DrawGeometry(Gradient("#1B696D","#0D363C",65),null,strokes);
                    c.DrawEllipse(B("#105252"),null,new Point(28,23),3,3);
                    c.Pop();
                }
                c.DrawGeometry(name=="tile"?B(Green):Gradient("#CEFFF4","#37DEAD",63),null,strokes);
                c.DrawEllipse(name=="tile"?B(Green):Gradient("#ADFFF7","#4DE1C7",65),null,new Point(28,23),3,3);
                c.Pop();c.Pop();
                if(branded) {
                    var title=new FormattedText("Ritmo_",Locale.Culture,FlowDirection.LeftToRight,new Typeface("Segoe UI Semibold"),Math.Min(w,h)*.115,Brushes.White,1);
                    c.DrawText(title,new Point((w-title.Width)/2,h*.565-title.Height/2));
                }
            }
            Png(visual,"art/"+name+"-"+w+"x"+h,w,h);
        }
    }
}
