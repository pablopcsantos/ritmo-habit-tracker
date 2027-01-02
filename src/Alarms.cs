using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace Ritmo {
    // Local minutes after midnight. Interval zero denotes a single occurrence.
    public sealed class HabitAlarm {
        public int Start { get; set; }
        public int End { get; set; }
        public int Interval { get; set; }
        public long LastSlot { get; set; }
        public bool Valid() {
            return Start>=0 && End<1440 && End>=Start &&
                (Interval==0 ? End==Start : Interval>0 && Interval<=End-Start) &&
                LastSlot>=0 && LastSlot<=DateTime.MaxValue.Ticks/TimeSpan.TicksPerMinute;
        }
        public static string Clock(int minute) {
            return (minute/60).ToString("00",CultureInfo.InvariantCulture)+":"+(minute%60).ToString("00",CultureInfo.InvariantCulture);
        }
        public string Summary() {
            return Clock(Start)+(Interval==0?"":"–"+Clock(End)+" / "+Interval+" min");
        }
        public bool Take(Habit habit,DateTime now,DateTime previous) {
            if(habit.Mask==0 || !habit.Scheduled(now))return false;
            int minute=now.Hour*60+now.Minute;
            if(minute<Start)return false;
            int due=Interval==0?Start:Start+(Math.Min(minute,End)-Start)/Interval*Interval;
            var slot=now.Date.AddMinutes(due);
            // A delayed tick can cover several slots. Only notify for the latest one.
            if(due!=minute && (previous>=slot || previous.Date!=now.Date))return false;
            long key=slot.Ticks/TimeSpan.TicksPerMinute;
            if(LastSlot==key || (LastSlot>key && LastSlot/1440==key/1440))return false;
            LastSlot=key;
            return true;
        }
    }

    partial class Desktop {
        readonly DispatcherTimer alarmTimer=new DispatcherTimer { Interval=TimeSpan.FromSeconds(2) };
        DateTime lastCheck=DateTime.Now;
        readonly List<Habit> ringing=new List<Habit>();
        Window popup;
        SoundPlayer tone;
        void CheckAlarms(DateTime now) {
            if(exiting)return;
            var previous=lastCheck;
            lastCheck=now;
            bool changed=false;
            foreach(var habit in data.Active) {
                if(habit.Alarm==null || !habit.Alarm.Take(habit,now,previous))continue;
                changed=true;
                if(!ringing.Contains(habit))ringing.Add(habit);
            }
            if(!changed)return;
            // A read-only data folder must not suppress a live reminder.
            try { store.Save(data); saved=Store.Encode(data); }
            catch(IOException) { }
            catch(UnauthorizedAccessException) { }
            if(!testing)ShowAlarm();
        }
        void ReconcileAlarms() {
            if(ringing.Count==0)return;
            ringing.RemoveAll(h=>!data.Habits.Contains(h) || h.Mask==0 || h.Alarm==null);
            if(ringing.Count==0)EndAlert();
            else if(popup!=null)popup.Content=AlarmCard();
        }
        void Dismiss() {
            ringing.RemoveAt(0);
            if(ringing.Count==0)EndAlert();
            else if(popup!=null)popup.Content=AlarmCard();
        }
        Border AlarmCard() {
            var h=ringing[0];
            var name=T(h.Name,25,Text,true);
            name.TextWrapping=TextWrapping.Wrap;
            var stop=ActionButton(L("Desligar alarme","Stop alarm","Apagar alarma"),Dismiss,true);
            var heading=Pair(H(Logo(24),M(T("Ritmo_",17,Green,true),8)),Badge(h.Icon,h.Color));
            var caption=L("Hora do seu hábito","Time for your habit","Es hora de tu hábito");
            if(ringing.Count>1)caption+="  ·  "+ringing.Count+L(" alarmes"," alarms"," alarmas");
            return Box(V(heading,M(T(caption,14,Muted),0,18,0,4),name,M(stop,0,24)),PanelBg,24,0,Green);
        }
        void ShowAlarm() {
            if(popup!=null) {popup.Content=AlarmCard();return;}
            popup=new Window {Title="Ritmo_ • "+L("Alarme","Alarm","Alarma"),Topmost=true,
                Width=Math.Min(400,SystemParameters.WorkArea.Width),SizeToContent=SizeToContent.Height,
                Background=B(PanelBg),FontFamily=new FontFamily("Segoe UI"),UseLayoutRounding=true,
                WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,ShowActivated=false,
                WindowStartupLocation=WindowStartupLocation.CenterScreen,Content=AlarmCard()};
            popup.Closing+=(s,e)=>{if(!exiting && ringing.Count!=0)e.Cancel=true;};
            popup.Show();
            tone=new SoundPlayer(AlarmWave());
            tone.Load();
            tone.PlayLooping();
        }
        void EndAlert() {
            if(tone!=null) {tone.Stop();tone.Dispose();tone=null;}
            if(popup!=null && popup.IsVisible)popup.Close();
            popup=null;
        }
        void StopAlarms() {
            alarmTimer.Stop();
            ringing.Clear();
            EndAlert();
        }
        // Two soft-edged pulses per second. Keep the PCM stream alive for PlayLooping.
        static MemoryStream AlarmWave() {
            const int rate=22050;
            var stream=new MemoryStream();
            using(var writer=new BinaryWriter(stream,Encoding.ASCII,true)) {
                writer.Write(Encoding.ASCII.GetBytes("RIFF"));writer.Write(36+rate*2);
                writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));writer.Write(16);
                writer.Write((short)1);writer.Write((short)1);writer.Write(rate);writer.Write(rate*2);
                writer.Write((short)2);writer.Write((short)16);
                writer.Write(Encoding.ASCII.GetBytes("data"));writer.Write(rate*2);
                for(int i=0;i<rate;i++) {
                    double t=(double)i/rate;
                    double pulse=t<.32?t:t-.32;
                    double gain=Math.Max(0,Math.Min(1,Math.Min(pulse,.22-pulse)*60));
                    writer.Write((short)(9500*gain*Math.Sin(2*Math.PI*880*pulse)));
                }
            }
            stream.Position=0;
            return stream;
        }
    }
}
