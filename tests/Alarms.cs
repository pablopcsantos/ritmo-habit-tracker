using System;
using System.IO;
using System.Linq;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;

namespace Ritmo {
    partial class Desktop {
        void TestAlarms() {
            data=Store.Decode("{\"Version\":1,\"Language\":\"pt-BR\",\"Habits\":[{\"Name\":\"Água\",\"Plans\":[{\"From\":\"2026-12-20\",\"Mask\":127}]}]}");
            var h=data.Habits.Single();
            Verify(h.Alarm==null,"legacy habits stay silent");
            Navigate(0);Editor(h);Render(root,1140,900,"alarm-off");
            Click(root,"Por intervalo");Render(root,1140,950,"alarm-editor");
            var boxes=Find<TextBox>(root).ToList();
            boxes[1].Text="25:10";Click(root,"Salvar");
            Verify(editing && h.Alarm==null,"reject invalid time");
            boxes[1].Text="08:15";boxes[2].Text="09:45";boxes[3].Text="0";Click(root,"Salvar");
            Verify(editing && h.Alarm==null,"reject zero interval");
            boxes[3].Text="45";Click(root,"Salvar");
            Verify(!editing && store.Read().Habits.Single().Alarm.Summary()=="08:15–09:45 / 45 min","repeat settings persisted");
            var other=new Habit{Name="Leitura"};
            other.Schedule(today,96);data.Habits.Add(other);Refresh();Editor(other);
            Render(root,1140,860,"alarm-once");Click(root,"Uma vez");root.UpdateLayout();
            Find<TextBox>(root).Skip(1).First().Text="08:15";Click(root,"Salvar");
            Verify(other.Alarm.Interval==0 && other.Alarm.Start==495,"daily editor");
            var first=today.AddMinutes(495);
            lastCheck=first.AddSeconds(-10);
            CheckAlarms(first.AddSeconds(-2));
            Verify(ringing.Count==0,"no early alarms");
            CheckAlarms(first);
            Verify(ringing.Count==2 && ringing.First()==h,"simultaneous alarms queued");
            var card=AlarmCard();Render(card,400,double.PositiveInfinity,"alarm-popup");
            Verify(Find<TextBlock>(card).Any(t=>t.Text==h.Name),"popup identifies habit");
            Click(card,"Desligar alarme");
            Verify(ringing.Single()==other && !h.Has(today),"stop one without check-in");
            Click(AlarmCard(),"Desligar alarme");CheckAlarms(first.AddSeconds(30));
            Verify(!ringing.Any(),"no duplicate in same minute");
            var copy=store.Read().Habits[0];
            Verify(!copy.Alarm.Take(copy,first.AddSeconds(55),first),"no duplicate after restart");
            CheckAlarms(first.AddMinutes(45));CheckAlarms(first.AddMinutes(90));
            Verify(ringing.Single()==h && h.Alarm.LastSlot==first.AddMinutes(90).Ticks/TimeSpan.TicksPerMinute,"inclusive end and single outstanding alert per habit");
            Dismiss();CheckAlarms(first.AddMinutes(135));
            Verify(!ringing.Any(),"end respected");
            CheckAlarms(first.AddDays(1));
            Verify(ringing.Count==2,"next scheduled day");
            other.Schedule(today,0);ReconcileAlarms();
            Verify(ringing.Single()==h,"archiving cancels alert");
            h.Alarm=null;ReconcileAlarms();
            Verify(!ringing.Any(),"disabling cancels alert");
            other.Schedule(today,96);
            Verify(!other.Alarm.Take(other,first.AddDays(2),first.AddDays(2).AddSeconds(-2)),"no weekday alarm for weekend habit");
            var late=new Habit{Name="Pausa",Alarm=new HabitAlarm {Start=495,End=600,Interval=30}};
            late.Schedule(today,127);
            Verify(late.Alarm.Take(late,first.AddMinutes(63),first.AddMinutes(-1)) &&
                late.Alarm.LastSlot==first.AddMinutes(60).Ticks/TimeSpan.TicksPerMinute,"resume coalesces delayed reminders");
            Verify(!late.Alarm.Take(late,first.AddMinutes(30),first.AddMinutes(29)),"clock rollback does not replay reminders");
            bool rejected=false;
            try {Store.Decode(Store.Encode(data).Replace("\"Interval\":0","\"Interval\":-1"));}catch(InvalidDataException){rejected=true;}
            Verify(rejected,"invalid imported alarm rejected");
            using(var player=new SoundPlayer(AlarmWave())) {player.Load();Verify(player.IsLoadCompleted,"load PCM alert");}
        }
    }
}
