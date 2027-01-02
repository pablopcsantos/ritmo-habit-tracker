using System;
using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace Ritmo {
    partial class Desktop {
        sealed class AlarmEditor {
            public readonly StackPanel View=V();
            readonly TextBox start,end,interval;
            readonly StackPanel choices=V();
            readonly Grid fields=GridOf(-1,-1,-1);
            readonly TextBlock hint=T("",12,Muted);
            readonly HabitAlarm original;
            int mode;
            public AlarmEditor(HabitAlarm alarm) {
                original=alarm;
                mode=alarm==null?0:alarm.Interval==0?1:2;
                start=Input(0,L("Horário","Time","Hora"),alarm==null?"08:00":HabitAlarm.Clock(alarm.Start),5);
                end=Input(1,L("Até","Until","Hasta"),mode==2?HabitAlarm.Clock(alarm.End):"20:00",5);
                interval=Input(2,L("Intervalo (min)","Interval (min)","Intervalo (min)"),mode==2?alarm.Interval.ToString():"120",4);
                hint.TextWrapping=TextWrapping.Wrap;
                View.Children.Add(Label(L("Alarme nos dias selecionados","Alarm on selected days","Alarma en los días elegidos")));
                View.Children.Add(choices);
                View.Children.Add(fields);
                View.Children.Add(M(hint,0,7));
                Draw();
            }
            TextBox Input(int column,string label,string value,int max) {
                var field=new TextBox{Text=value,MaxLength=max};
                AutomationProperties.SetName(field,label);
                Put(fields,M(V(M(T(label,12,Muted),0,8,0,4),field),0,0,6),column);
                return field;
            }
            void Draw() {
                choices.Children.Clear();
                choices.Children.Add(Choices(new[]{
                    L("Sem alarme","Off","Sin alarma"),L("Uma vez","Once","Una vez"),
                    L("Por intervalo","Repeat","Por intervalo")},mode,i=>{mode=i;Draw();}));
                fields.Visibility=hint.Visibility=mode==0?Visibility.Collapsed:Visibility.Visible;
                for(int i=1;i<=2;i++) fields.Children[i].Visibility=mode==2?Visibility.Visible:Visibility.Collapsed;
                hint.Text=L("Use HH:mm (24 h). Mantenha o Ritmo_ aberto ou na bandeja.",
                    "Use HH:mm (24 h). Keep Ritmo_ open or in the tray.",
                    "Usa HH:mm (24 h). Mantén Ritmo_ abierto o en la bandeja.");
            }
            static bool Minutes(TextBox box,out int value) {
                DateTime t;
                bool ok=DateTime.TryParseExact(box.Text.Trim(),"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out t);
                value=t.Hour*60+t.Minute;
                return ok;
            }
            public bool Read(out HabitAlarm result,TextBlock error) {
                result=null;
                if(mode==0)return true;
                int first,last=0,step=0;
                if(!Minutes(start,out first) || (mode==2 && !Minutes(end,out last))) {
                    error.Text=L("Use horários de 00:00 a 23:59.","Enter times from 00:00 to 23:59.","Usa horas entre 00:00 y 23:59.");
                    return false;
                }
                var next=new HabitAlarm {Start=first,End=mode==1?first:last};
                if(mode==2) {
                    int.TryParse(interval.Text.Trim(),NumberStyles.None,CultureInfo.InvariantCulture,out step);
                    next.Interval=step;
                    if(step<1 || !next.Valid()) {
                        error.Text=L("Escolha um fim posterior e um intervalo em minutos que caiba nesse período.",
                            "Choose a later end time and an interval in minutes that fits this period.",
                            "Elige una hora final posterior y un intervalo en minutos que quepa en ese período.");
                        return false;
                    }
                }
                result=original!=null && original.Start==next.Start && original.End==next.End &&
                    original.Interval==next.Interval ? original : next;
                return true;
            }
        }
    }
}
