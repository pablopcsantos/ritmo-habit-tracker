using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Markup;
using System.Windows.Input;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;

namespace Ritmo {
    partial class Desktop {
        const string Bg="#101318", PanelBg="#191E25", Line="#2A323B", Text="#F2F6FA", Muted="#A1ADBA", Green="#63E6B5", Dark="#0C2924", Clear="Transparent";
        static readonly string[] Colors={Green,"#7BB9FF","#BC9BFF","#FF9883","#FFD071","#ED90C3"};
        static string[] ColorNames {get{return new[]{L("Menta","Mint","Menta"),L("Azul","Blue","Azul"),L("Lavanda","Lavender","Lavanda"),L("Coral","Coral","Coral"),L("Mel","Honey","Miel"),L("Rosa","Pink","Rosa")};}}
        const string Plus="M5,12 H19 M12,5 V19", Check="M5,12 L10,17 19,7", Close="M6,6 L18,18 M6,18 L18,6",
            Next="M9,5 L16,12 9,19", Prev="M15,5 L8,12 15,19",
            Calendar="M4,5 H20 Q21,5 21,7 V20 Q21,21 20,21 H4 Q3,21 3,20 V7 Q3,5 4,5 M3,10 H21 M8,3 V7 M16,3 V7",
            Edit="M4,16 L16,4 Q18,2 20,4 Q22,6 20,8 L8,20 3,21 Z M14,6 L18,10",
            Widgets="M3,4 H21 V20 H3 Z M3,9 H21 M10,9 V20",
            Chart="M4,20 V13 M11,20 V4 M18,20 V9 M2,20 H21",
            Gear="M3,7 H8 M12,7 H21 M3,17 H13 M17,17 H21 M12,7 A2.5,2.5 0 1 0 7,7 A2.5,2.5 0 1 0 12,7 M18,17 A2.5,2.5 0 1 0 13,17 A2.5,2.5 0 1 0 18,17",
            Flame="M12,22 C3,22 2,12 8,8 C8,10 9,11 10,11 C13,8 12,5 11,2 C21,8 23,21 12,22 Z M12,21 C9,20 10,17 13,14 Q17,19 12,21 Z",
            Arrow="M5,19 L19,5 M7,5 H19 V17",
            Home="M3,3 H10 V10 H3 Z M14,3 H21 V10 H14 Z M3,14 H10 V21 H3 Z M14,14 H21 V21 H14 Z";
        static readonly string[] Icons={
            "M12,4 C10,2 5,2 2,4 V20 Q7,18 12,21 Q17,18 22,20 V4 Q17,1 12,4 V21",
            "M12,2 C10,6 5,10 5,15 A7,7 0 0 0 19,15 C19,10 14,6 12,2 M8,15 Q8,18 11,18",
            "M12,20 Q2,14 12,3 Q22,14 12,20 M8,12 L2,9 Q2,21 12,21 Q22,21 22,9 L16,12",
            "M20,3 C14,7 1,2 5,17 C18,23 21,11 20,3 Z M3,21 L14,10",
            "M3,5 H21 V18 H3 Z M8,21 H16 M12,18 V21 M10,9 L7,12 10,14 M14,9 L17,12 14,14",
            "M21,15 A9,9 0 1 1 9,3 A9,9 0 0 0 21,15 Z",
            "M9,18 V6 L20,3 V15 M9,18 A3.5,3 0 1 1 2,18 A3.5,3 0 1 1 9,18 M20,15 A3.5,3 0 1 1 13,15 A3.5,3 0 1 1 20,15",
            Edit,
            "M12,21 L4,13 C-2,5 7,0 12,7 C17,0 26,5 20,13 Z",
            "M21,12 A9,9 0 1 0 3,12 A9,9 0 1 0 21,12 M3,12 H21 M12,3 Q4,12 12,21 Q20,12 12,3",
            "M16,12 A4,4 0 1 0 8,12 A4,4 0 1 0 16,12 M12,2 V5 M12,19 V22 M2,12 H5 M19,12 H22 M5,5 L7,7 M17,17 L19,19 M5,19 L7,17 M17,7 L19,5",
            "M12,2 L15,9 22,10 17,15 18,22 12,18 6,22 7,15 2,10 9,9 Z"
        };
        static string[] IconNames {get{return new[]{L("Livro","Book","Libro"),L("Água","Water","Agua"),L("Meditação","Meditation","Meditación"),L("Folha","Leaf","Hoja"),L("Estudo","Study","Estudio"),L("Sono","Sleep","Sueño"),L("Música","Music","Música"),L("Escrita","Writing","Escritura"),L("Coração","Heart","Corazón"),L("Idiomas","Languages","Idiomas"),L("Sol","Sun","Sol"),L("Estrela","Star","Estrella")};}}
        static readonly Dictionary<string,Brush> brushes = new Dictionary<string,Brush>();
        static Brush B(string hex) {
            Brush brush;
            if (!brushes.TryGetValue(hex,out brush)) {
                brush=(Brush)new BrushConverter().ConvertFromString(hex);
                brush.Freeze(); brushes[hex]=brush;
            }
            return brush;
        }
        static string Tint(string c,string opacity="20") { return "#"+opacity+c.Substring(1); }
        static TextBlock T(string value, double size=14, string color=Text, bool bold=false) {
            return new TextBlock { Text=value, Foreground=B(color), FontSize=size,
                FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,
                TextTrimming=TextTrimming.CharacterEllipsis, VerticalAlignment=VerticalAlignment.Center };
        }
        static Viewbox I(string path,string color=Text,double size=19,double stroke=1.85) {
            var c=new Canvas { Width=24,Height=24 };
            c.Children.Add(new Path { Data=Geometry.Parse(path),Stroke=B(color),StrokeThickness=stroke,
                StrokeLineJoin=PenLineJoin.Round,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round });
            return new Viewbox { Child=c,Width=size,Height=size };
        }
        static Viewbox Logo(double size) {
            var c=new Canvas { Width=32,Height=32 };
            c.Children.Add(new Path{Fill=B(Green),Data=Geometry.Parse("M1,21 L6,8 Q7,6 9,6 H15 L8,24 Q7,26 5,26 H2 Q0,26 1,21 Z M12,26 L20,5 Q21,3 23,3 H29 L21,24 Q20,26 18,26 Z")});
            c.Children.Add(new Ellipse{Fill=B(Green),Width=6,Height=6,Margin=new Thickness(25,20,0,0)});
            return new Viewbox { Child=c,Width=size,Height=size };
        }
        static E M<E>(E item,double l=0,double t=0,double r=0,double b=0) where E:FrameworkElement {
            item.Margin=new Thickness(l,t,r,b); return item;
        }
        static E Center<E>(E e) where E:FrameworkElement { e.HorizontalAlignment=HorizontalAlignment.Center; return e; }
        static StackPanel V(params UIElement[] children) {
            var p=new StackPanel();
            foreach(var child in children) if(child!=null) p.Children.Add(child);
            return p;
        }
        static StackPanel H(params UIElement[] children) { var p=V(children); p.Orientation=Orientation.Horizontal; p.VerticalAlignment=VerticalAlignment.Center; return p; }
        static Grid GridOf(params double[] widths) {
            var grid=new Grid();
            foreach(double w in widths) grid.ColumnDefinitions.Add(new ColumnDefinition { Width=w==0?GridLength.Auto:w<0?new GridLength(-w,GridUnitType.Star):new GridLength(w) });
            return grid;
        }
        static E Put<E>(Grid grid,E child,int col=0) where E:UIElement {
            Grid.SetColumn(child,col); grid.Children.Add(child); return child;
        }
        static Grid Pair(UIElement left, UIElement right) {
            var g=GridOf(-1,0); Put(g,left); Put(g,right,1); return g;
        }
        static Border Box(UIElement child,string bg=PanelBg,double pad=0,double radius=15,string outline=null) {
            return new Border { Child=child,Background=B(bg),Padding=new Thickness(pad),CornerRadius=new CornerRadius(radius),
                BorderBrush=B(outline??Clear),BorderThickness=new Thickness(outline==null?0:1) };
        }
        static Border Rule() { return new Border { Background=B(Line), Height=1 }; }
        static Button Btn(UIElement element,Action action,string label,string bg=Clear,double px=10,double py=9,string outline=null) {
            var button=new Button { Content=element,Background=B(bg),BorderBrush=B(outline??Clear),
                BorderThickness=new Thickness(outline==null?0:1), Padding=new Thickness(px,py,px,py),
                HorizontalContentAlignment=HorizontalAlignment.Center, VerticalAlignment=VerticalAlignment.Center };
            AutomationProperties.SetName(button,label);
            button.Click+=delegate { action(); };
            return button;
        }
        static Button ActionButton(string label,Action action,bool primary=false,string icon=null) {
            var fg=primary?Dark:Text;
            return Btn(H(icon==null?null:M(I(icon,fg,18,2.2),0,0,8),T(label,14,fg,true)),action,label,primary?Green:"#26303A",15,10);
        }
        static Button Symbol(string icon,string label,Action action,string fg=Muted) {
            var b=Btn(I(icon,fg,17),action,label,Clear,8,8); b.ToolTip=label; return b;
        }
        static ScrollViewer Scroll(UIElement content) {
            return new ScrollViewer { Content=content,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled, VerticalScrollBarVisibility=ScrollBarVisibility.Auto, PanningMode=PanningMode.VerticalOnly };
        }
        static void LoadTheme(Application app) {
            using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Theme.xaml"))
                app.Resources=(ResourceDictionary)XamlReader.Load(stream);
        }
    }
}
