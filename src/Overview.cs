using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Ritmo {
    partial class Desktop {
        UIElement Heading(string title,string caption,UIElement control=null) {
            var subtitle=T(caption,14,Muted); subtitle.TextWrapping=TextWrapping.Wrap;
            return M(Pair(V(T(title,31,Text,true),M(subtitle,0,6)),control??T("")),0,0,0,26);
        }
        static Grid Ring(int done,int total) {
            double ratio=total==0?0:(double)done/total;
            var ring=new Grid { Width=91,Height=91 };
            ring.Children.Add(new Ellipse{Stroke=B("#344A46"),StrokeThickness=8});
            if(ratio>0) {
                double angle=Math.PI*2*Math.Min(.99999,ratio);
                var shape=new PathFigure{StartPoint=new Point(45.5,4)};
                shape.Segments.Add(new ArcSegment(new Point(45.5+41.5*Math.Sin(angle),45.5-41.5*Math.Cos(angle)),new Size(41.5,41.5),0,ratio>.5,SweepDirection.Clockwise,true));
                ring.Children.Add(new Path{Data=new PathGeometry(new[]{shape}),Stroke=B(Green),StrokeThickness=8,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round});
            }
            ring.Children.Add(Center(T(total==0?"—":Dates.Percent(done,total)+"%",22,Text,true)));
            return ring;
        }
        UIElement Summary() {
            var active=data.Active.ToList();
            int total=active.Count(h=>h.Due(today)), done=active.Count(h=>h.Has(today));
            var g=GridOf(-1.2,1,-1,1,-.85);
            var words=V(T(L("Hoje","Today","Hoy"),14,"#B8D7CD",true),M(T(done+L(" de "," of "," de ")+total,25,Text,true),0,1),T(total==0?L("Dia livre","Rest day","Día libre"):total==done?L("Tudo feito!","All done!","¡Todo listo!"):L("Concluídos","Completed","Completados"),13,Muted));
            words.VerticalAlignment=VerticalAlignment.Center;
            var left=GridOf(0,-1);
            Put(left,new Viewbox{Child=Ring(done,total),MaxWidth=91,MaxHeight=91});
            Put(left,M(words,16),1);
            Put(g,left);
            foreach(int idx in new[]{1,3}) Put(g,Box(null,"#34423F",0,0),idx);
            var bars=new UniformGrid { Rows=1,Columns=7 };
            for(int i=-6;i<=0;i++) {
                DateTime d=today.AddDays(i);
                int count=data.Habits.Count(h=>h.Due(d)), complete=data.Habits.Count(h=>h.Has(d));
                int percent=Dates.Percent(complete,count);
                var track=Box(null,"#33413F",0,4);track.Width=11;track.Height=42;
                if(percent>0) {
                    var bar=Box(null,i==0?Green:"#53AB91",0,4); bar.Height=.42*percent;bar.VerticalAlignment=VerticalAlignment.Bottom;track.Child=bar;
                }
                var day=V(Center(track),Center(M(T(Dates.Days[Dates.Index(d)].Substring(0,1),11,i==0?Green:Muted,true),0,5)));
                day.ToolTip=d.ToString(Locale.DatePattern.Substring(0,5),Dates.Culture)+" • "+complete+L(" de "," of "," de ")+count;
                bars.Children.Add(day);
            }
            Put(g,M(V(Center(T(L("Últimos 7 dias","Last 7 days","Últimos 7 días"),13,Muted,true)),M(bars,0,10)),15,0,15),2);
            var best=active.OrderByDescending(h=>h.Streak(today)).First();
            int length=best.Streak(today);
            var streak=V(H(I(Flame,"#FFB872",18),M(T(L("Maior sequência","Best streak","Mejor racha"),12,Muted,true),6)),
                M(T(length+(length==1?L(" dia"," day"," día"):L(" dias"," days"," días")),23,Text,true),0,8),M(T(length>0?best.Name:L("Em andamento","In progress","En curso"),13,Muted),0,4));
            streak.ToolTip=L("Maior sequência atual entre os hábitos ativos","Longest current streak among active habits","Mejor racha actual entre los hábitos activos"); Put(g,M(streak,10),4);
            var panel=Box(g,PanelBg,22,18,"#2C413E");
            panel.Background=new LinearGradientBrush((Color)ColorConverter.ConvertFromString("#1B3431"),(Color)ColorConverter.ConvertFromString("#191F26"),18);
            return panel;
        }
        Grid RowGrid() {return GridOf(-3.45,-1,-1,-1,-1,-1,-1,-1,40);}
        static Border Badge(int icon,int color) {
            var badge=Box(I(Icons[icon],Colors[color],20),Tint(Colors[color]),0,11);badge.Width=badge.Height=39;return badge;
        }
        UIElement Name(Habit h,string caption) {
            var g=GridOf(0,-1);
            Put(g,Badge(h.Icon,h.Color));
            var text=V(T(h.Name,15,Text,true),M(T(caption,12,Muted),0,3)); text.VerticalAlignment=VerticalAlignment.Center;
            Put(g,M(text,12,0,6),1);g.ToolTip=h.Name+" • "+caption;
            return g;
        }
        UIElement Period(string caption,int offset,Action<int> change,int min) {
            var prev=Symbol(Prev,L("Voltar","Previous","Anterior"),()=>change(offset-1)); prev.IsEnabled=offset>min;
            var next=Symbol(Next,L("Avançar","Next","Siguiente"),()=>change(offset+1)); next.IsEnabled=offset<0; next.Opacity=next.IsEnabled?1:.35;
            return H(offset==0?null:M(Btn(T(L("Hoje","Today","Hoy"),13,Green,true),()=>change(0),L("Voltar para hoje","Back to today","Volver a hoy"),Tint(Green),12,6),0,0,10),
                Box(H(prev,M(T(caption,13,Text,true),6,0,6),next),PanelBg,1,10,Line));
        }
        FrameworkElement Overview() {
            var active=data.Active.ToList();
            var pageBody=V(Heading(L("Meus hábitos","My habits","Mis hábitos"),Dates.Capital(today.ToString("D",Dates.Culture)),ActionButton(L("Novo hábito","New habit","Nuevo hábito"),()=>Editor(null),true,Plus)));
            if(active.Count==0) {pageBody.Children.Add(Suggestions());return pageBody;}
            pageBody.Children.Add(Summary());
            DateTime start=Dates.Monday(today).AddDays(week*7), end=start.AddDays(6);
            string caption=Locale.Code=="en-US"?start.ToString("MMM d",Dates.Culture)+" – "+end.ToString(start.Month==end.Month?"d, yyyy":"MMM d, yyyy",Dates.Culture):(start.ToString(start.Month==end.Month?"dd":"dd MMM",Dates.Culture)+" – "+end.ToString("dd MMM yyyy",Dates.Culture)).Replace(".","");
            pageBody.Children.Add(M(Pair(T(week==0?L("Esta semana","This week","Esta semana"):L("Semana anterior","Earlier week","Semana anterior"),20,Text,true),Period(caption,week,x=>{week=x;Refresh();},-1000)),0,26,0,14));
            var labels=RowGrid();
            Put(labels,M(T(active.Count+(active.Count==1?L(" hábito"," habit"," hábito"):L(" hábitos"," habits"," hábitos")),13,Muted,true),4));
            for(int i=0;i<7;i++) {
                var d=start.AddDays(i);
                Put(labels,Center(V(Center(T(Dates.Days[i],12,d==today?Green:Muted,true)),Center(M(T(d.Day.ToString(),15,d==today?Green:Text,true),0,2)))),i+1);
            }
            var table=V(M(labels,18,13,12,12));
            foreach(var h in active) {
                var row=RowGrid();
                Put(row,Name(h,(h.Alarm==null?"":"⏰ "+h.Alarm.Summary()+"  ·  ")+Dates.Frequency(h.Mask)));
                for(int i=0;i<7;i++) Put(row,Cell(h,start.AddDays(i),Colors[h.Color]),i+1);
                Put(row,Symbol(Edit,L("Editar ","Edit ","Editar ")+h.Name,()=>Editor(h)),8);
                table.Children.Add(Rule());table.Children.Add(M(row,18,10,12,10));
            }
            pageBody.Children.Add(Box(table,PanelBg,0,16,Line));
            pageBody.Children.Add(M(H(T(L("–   Sem meta","–   Not scheduled","–   Sin objetivo"),12,Muted),M(T(L("Clique em uma caixa para marcar ou desmarcar.","Click a box to check or uncheck it.","Haz clic en una casilla para marcarla o desmarcarla."),12,Muted),22)),4,14));
            return pageBody;
        }
        UIElement Suggestions() {
            var welcome=Box(V(M(H(Logo(40),M(T(L("Qual hábito você quer criar?","What habit would you like to build?","¿Qué hábito quieres crear?"),23,Text,true),14)),0,0,0,12),
                T(L("Escolha uma ideia abaixo ou crie um hábito do seu jeito.","Choose a suggestion or add a habit of your own.","Elige una sugerencia o crea tu propio hábito."),14,"#BDCDC9")),"#1B3431",28,18,"#315049");
            var items=new UniformGrid {Columns=2};
            var names=new[]{L("Ler 20 minutos","Read for 20 minutes","Leer 20 minutos"),L("Beber água","Drink water","Beber agua"),L("Meditar","Meditate","Meditar"),L("Cuidar das plantas","Water plants","Regar las plantas"),L("Estudar","Study","Estudiar"),L("Dormir mais cedo","Go to bed earlier","Acostarme antes")};
            int[] colors={0,1,2,4,3,5};
            for(int i=0;i<6;i++){
                int k=i;
                var item=Btn(Pair(H(Badge(i,colors[i]),M(T(names[i],15,Text,true),12)),I(Plus,Muted)) ,
                    ()=>Editor(null,names[k],k,colors[k]),names[k],PanelBg,17,17,Line);
                item.HorizontalContentAlignment=HorizontalAlignment.Stretch;
                items.Children.Add(M(item,5,5,5,5));
            }
            return V(welcome,M(T(L("Sugestões","Suggestions","Sugerencias"),19,Text,true),0,26,0,10),M(items,-5,0,-5));
        }
        FrameworkElement History() {
            var start=new DateTime(today.Year,today.Month,1).AddMonths(month);
            var end=start.AddMonths(1).AddDays(-1);
            var dates=Enumerable.Range(0,end.Day).Select(n=>start.AddDays(n)).ToList();
            var body=V(Heading(L("Histórico","History","Historial"),L("Consulte o mês e ajuste marcações anteriores.","Review the month and edit past check-ins.","Consulta el mes y ajusta tus registros anteriores."),
                Period(Dates.Capital(start.ToString("MMMM yyyy",Dates.Culture)),month,x=>{month=x;Refresh();},-240)));
            if(data.Habits.Count==0){body.Children.Add(Suggestions());return body;}
            var cards=new UniformGrid {Columns=2};
            foreach(var h in data.Habits) {
                var grid=new UniformGrid {Columns=7,Rows=7};
                foreach(string d in Dates.Days)grid.Children.Add(Center(T(d,12,Muted,true)));
                for(int i=0;i<Dates.Index(start);i++)grid.Children.Add(T(""));
                foreach(DateTime d in dates) {
                    var cell=Cell(h,d,Colors[h.Color],true);
                    cell.Content=T(d.Day.ToString(),13,h.Has(d)?Colors[h.Color]:h.Due(d)&&d<=today?Text:"#78838F",h.Has(d));
                    cell.Height=30;grid.Children.Add(cell);
                }
                int done=dates.Count(h.Has), due=dates.Count(d=>d<=today&&h.Due(d));
                var head=Pair(Name(h,h.Mask==0?L("Arquivado","Archived","Archivado"):done+L(" de "," of "," de ")+due+L(" concluídos"," completed"," completados")),T(due==0?"—":Dates.Percent(done,due)+"%",19,Colors[h.Color],true));
                cards.Children.Add(M(Box(V(head,M(grid,0,12)),PanelBg,16,16,Line),6,6,6,6));
            }
            body.Children.Add(M(cards,-6,0,-6));return body;
        }
    }
}
