using System;
using System.Linq;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Runtime.InteropServices;
using Forms=System.Windows.Forms;

namespace Ritmo {
    partial class Desktop {
        static string[] ThemeNames {get{return new[]{L("Menta","Mint","Menta"),L("Oceano","Ocean","Océano"),L("Lavanda","Lavender","Lavanda"),L("Coral","Coral","Coral"),L("Mel","Honey","Miel"),L("Claro","Light","Claro")};}}
        static readonly string[] Bases={"#101A1A","#101922","#191624","#211717","#201D16","#F5F8FA"};
        static readonly string[] Accents={Green,"#65CEFF","#C4A5FF","#FF9D89","#FFCF69","#08755C"};
        static string[] Sizes {get{return new[]{L("Pequeno","Small","Pequeño"),L("Médio","Medium","Mediano"),L("Grande","Large","Grande")};}}
        static readonly double[] Scales={0.82,1,1.24};
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h,int index);
        [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h,int index,int value);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int w,int height,uint flags);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out NativeRect rect);
        [StructLayout(LayoutKind.Sequential)] struct NativeRect {public int X,Y,Right,Bottom;}
        Window MakeWidget() {
            var w=new Window { Title="Ritmo_",ShowInTaskbar=false,ShowActivated=false,
                WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,AllowsTransparency=true,Background=Brushes.Transparent,
                FontFamily=new FontFamily("Segoe UI"),UseLayoutRounding=true,SizeToContent=SizeToContent.Height };
            w.SourceInitialized+=delegate {
                var handle=new WindowInteropHelper(w).Handle;
                HwndSource.FromHwnd(handle).AddHook(KeepOnDesktop);
                SetWindowLong(handle,-20,GetWindowLong(handle,-20)|0x80|0x08000000);
            };
            w.Closing+=(s,e)=>{ if(!exiting) {e.Cancel=true; ToggleWidget();} };
            w.SizeChanged+=delegate {if(w.IsVisible) PlaceWidget();};
            w.StateChanged+=delegate {if(w.WindowState==WindowState.Minimized && data.Visible)
                w.Dispatcher.BeginInvoke(new Action(delegate{w.WindowState=WindowState.Normal;PlaceWidget();}));};
            return w;
        }
        void PlaceWidget() {
            if(!widget.IsVisible) return;
            var handle=new WindowInteropHelper(widget).Handle;
            NativeRect rect;
            if(!GetWindowRect(handle,out rect)) return;
            var w=rect.Right-rect.X; var h=rect.Bottom-rect.Y;
            var area=data.Left.HasValue?Forms.Screen.FromRectangle(new System.Drawing.Rectangle((int)data.Left.Value,(int)data.Top.Value,w,h)).WorkingArea:Forms.Screen.PrimaryScreen.WorkingArea;
            int x=Math.Max(area.Left,Math.Min(area.Right-w,(int)(data.Left??area.Right-w-24)));
            int y=Math.Max(area.Top,Math.Min(area.Bottom-h,(int)(data.Top??area.Top+36)));
            SetWindowPos(handle,new IntPtr(1),x,y,0,0,0x11);
        }
        ScrollViewer widgetRows;
        void RenderWidget() {
            if (!data.Visible) {widget.Hide();return;}
            double s=Scales[data.Size];
            double offset=widgetRows==null ? 0 : widgetRows.VerticalOffset;
            var face=WidgetFace(false);
            if(offset>0) widgetRows.ScrollToVerticalOffset(offset);
            face.LayoutTransform=new ScaleTransform(s,s);
            widget.Width=Math.Ceiling(face.Width*s);
            widget.Content=face;
            if(!testing) {
                widget.Show(); widget.UpdateLayout(); PlaceWidget();
            }
        }
        Border WidgetFace(bool preview) {
            int theme=data.Theme;
            bool light=theme==5;
            string fg=light?"#142B30":Text, muted=light?"#627278":"#9DAAB4", accent=Accents[theme];
            var active=data.Active.ToList();
            var due=active.Count(h=>h.Due(today)); var n=active.Count(h=>h.Has(today));
            string percent=due==0?"—":Dates.Percent(n,due)+"%";
            var header=Pair(H(I(Calendar,accent,18),M(T(L("Esta semana","This week","Esta semana"),17,fg,true),9)),
                H(T(n+L(" de "," of "," de ")+due+L(" hoje"," today"," hoy"),13,accent,true),M(T(percent,13,muted,true),10,0,6),
                  preview?null:Symbol(Arrow,L("Abrir Ritmo_","Open Ritmo_","Abrir Ritmo_"),OpenMain,muted)));
            header.Background=Brushes.Transparent;
            if(!preview) {
                header.Cursor=Cursors.SizeAll;
                header.MouseLeftButtonDown+=(o,e)=>{
                    if(e.ClickCount==2) {OpenMain();return;}
                    if(e.LeftButton!=MouseButtonState.Pressed) return;
                    widget.DragMove();
                    NativeRect r;
                    if(GetWindowRect(new WindowInteropHelper(widget).Handle,out r)) {
                        data.Left=r.X;data.Top=r.Y;Save(); PlaceWidget();
                    }
                };
            }
            var titles=active.Select(h=>h.Name).Distinct().ToDictionary(name=>name,name=>new TitleLayout(name,data.TitleSize));
            double column=Math.Max(DefaultColumn,Math.Ceiling(titles.Values.Select(t=>t.Width).DefaultIfEmpty(0).Max())+15);
            // Leave all seven targets accessible on narrow screens and at high DPI.
            double available=(SystemParameters.WorkArea.Width-16)/Scales[data.Size];
            column=Math.Min(column,Math.Max(DefaultColumn,available-426+DefaultColumn));
            var days=GridOf(column,-1,-1,-1,-1,-1,-1,-1);
            var start=Dates.Monday(today);
            for(int i=0;i<7;i++) Put(days,Center(T(data.ShowDates?start.AddDays(i).Day.ToString():Dates.Days[i],12,i==Dates.Index(today)?accent:muted,true)),i+1);
            var list=V();
            foreach(var habit in active) {
                var row=GridOf(column,-1,-1,-1,-1,-1,-1,-1);
                Put(row,titles[habit.Name].Label(habit.Name,data.TitleSize,fg));
                for(int i=0;i<7;i++) Put(row,Cell(habit,start.AddDays(i),accent,true,light,preview),i+1);
                list.Children.Add(row);
            }
            if(active.Count==0) list.Children.Add(M(preview?T(L("Seus hábitos aparecerão aqui.","Your habits will appear here.","Tus hábitos aparecerán aquí."),14,muted):
                (FrameworkElement)Btn(T(L("+  Criar primeiro hábito","+  Create first habit","+  Crear primer hábito"),14,accent,true),delegate{OpenMain();if(!editing) Editor(null);},L("Criar primeiro hábito","Create first habit","Crear primer hábito"),Tint(accent)),0,10));
            var rows=Scroll(list);
            if(!preview) widgetRows=rows;
            rows.MaxHeight=Math.Min(420,Math.Max(92,SystemParameters.WorkArea.Height/Scales[data.Size]-150));
            double width=426+column-DefaultColumn;
            list.Measure(new Size(width-34,double.PositiveInfinity));
            if(list.DesiredSize.Height>rows.MaxHeight) days.Margin=new Thickness(0,0,8,0);
            var bar=Box(null,Tint(accent,"25"),0,2);bar.Height=4;
            var fill=Box(null,accent,0,2);fill.Height=4;
            var progress=GridOf(-Math.Max(.001,n),-Math.Max(.001,due-n));
            if(n>0) Put(progress,fill);
            var track=new Grid();track.Children.Add(bar);track.Children.Add(progress);
            var face=Box(V(header,M(track,0,8,0,15),M(days,0,0,days.Margin.Right,6),rows),Bases[theme],16,18,Tint(accent,"44"));
            face.Width=width;
            return face;
        }
        Button Cell(Habit habit,DateTime date,string color,bool small=false,bool light=false,bool preview=false) {
            bool current=date==today, done=habit.Has(date), due=habit.Due(date), future=date>today;
            string baseColor=light?"#E6ECEF":small?"#13FFFFFF":"#242B34";
            string edge=current&&due?color:done?Tint(color,"60"):future||!due?Clear:light?"#CCD9DC":"#343E49";
            string label=habit.Name+" • "+date.ToString(Locale.DatePattern,Dates.Culture)+" • "+(done?L("Concluído","Completed","Completado"):!due?L("Sem meta","Not scheduled","Sin objetivo"):future?L("Dia futuro","Future date","Fecha futura"):L("Pendente","Pending","Pendiente"));
            UIElement mark=done?(UIElement)I(Check,color,small?18:21,2.7):!due?T("–",14,light?"#839397":"#606A76"):T("");
            var cell=Btn(mark,()=>Toggle(habit,date),label,done?Tint(color,light?"29":"30"):!due?Clear:future?Tint(color,"09"):baseColor,0,0,edge);
            cell.Height=small?36:35;
            if(!small)cell.Width=39;
            cell.IsEnabled=!preview && due && !future;
            cell.ToolTip=label; ToolTipService.SetShowOnDisabled(cell,true);
            return M(cell,small?2.5:0,3,small?2.5:0,3);
        }
        UIElement Option(string title,string detail,UIElement control) {
            var sub=T(detail,13,Muted); sub.TextWrapping=TextWrapping.Wrap;
            return M(Pair(M(V(T(title,15,Text,true),M(sub,0,4)),0,0,12),control),0,14,0,14);
        }
        Button Switch(bool value,string name,Action change) {
            var dot=Box(null,value?Dark:Text,0,10); dot.Width=dot.Height=16;
            dot.HorizontalAlignment=value?HorizontalAlignment.Right:HorizontalAlignment.Left;
            var shell=Box(dot,value?Green:"#48545F",4,12);shell.Width=44;
            return Btn(shell,change,name+(value?L(" ativado"," on"," activado"):L(" desativado"," off"," desactivado")),Clear,0,4);
        }
        FrameworkElement WidgetSettings() {
            var buttons=H(); var colors=H();
            for(int i=0;i<3;i++) {
                int k=i;bool on=k==data.Size;
                buttons.Children.Add(M(Btn(T(Sizes[i],13,on?Green:Muted,true),delegate{data.Size=k;Commit();},Sizes[i],on?Tint(Green):Bg,10,8,on?Green:Clear),0,0,5));
            }
            for(int i=0;i<6;i++) {
                int k=i;
                var swatch=Btn(k==data.Theme?I(Check,k==5?Text:Dark,18,3):(UIElement)T(""),
                    delegate{data.Theme=k;Commit();},ThemeNames[k],Accents[k],0,0);
                swatch.Width=swatch.Height=32;swatch.ToolTip=ThemeNames[i];colors.Children.Add(M(swatch,0,0,9));
            }
            var grid=GridOf(-1,18,-1);
            grid.ColumnDefinitions[0].MinWidth=309;
            var settings=V(Option(L("Exibir widget","Show widget","Mostrar widget"),L("Na área de trabalho","On the desktop","En el escritorio"),Switch(data.Visible,"Widget",ToggleWidget)),Rule(),
                M(T(L("Tamanho","Size","Tamaño"),15,Text,true),0,18),M(buttons,0,12,0,18),Rule(),
                M(T(L("Cor   ·   ","Color   ·   ","Color   ·   ")+ThemeNames[data.Theme],15,Text,true),0,18),M(colors,0,12,0,18),Rule(),
                Option(L("Mostrar datas","Show dates","Mostrar fechas"),L("Usar números no lugar dos dias da semana","Replace weekdays with day numbers","Cambiar los días de la semana por números"),Switch(data.ShowDates,L("Mostrar datas","Show dates","Mostrar fechas"),delegate{data.ShowDates=!data.ShowDates;Commit();})),
                Rule(),M(ActionButton(L("Redefinir posição","Reset position","Restablecer posición"),delegate{data.Left=data.Top=null;Commit();}),0,14));
            Put(grid,Box(settings,PanelBg,19,16,Line));
            var sample=WidgetFace(true);
            var view=new Viewbox{Child=sample,StretchDirection=StretchDirection.DownOnly};
            var centered=GridOf(-1,-1,-1);
            double side=(1.24/Scales[data.Size]-1)/2;
            centered.ColumnDefinitions[0].Width=centered.ColumnDefinitions[2].Width=new GridLength(side,GridUnitType.Star);
            Put(centered,view,1);
            Put(grid,Box(V(Center(T(L("PRÉVIA","PREVIEW","VISTA PREVIA"),12,Muted,true)),M(centered,0,20)),"#202A31",14),2);
            return V(Heading("Widget",L("Arraste o cabeçalho do widget para mudar sua posição.","Drag the widget header to reposition it.","Arrastra el encabezado del widget para cambiar su posición.")),grid,
                M(Box(StartupRow(),PanelBg,18,15,Line),0,16));
        }
    }
}
