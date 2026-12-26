using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;

namespace Ritmo {
    partial class Desktop {
        void TestLanguages() {
            var legacy=Store.Decode("{\"Version\":1,\"Habits\":[],\"OnTop\":true}");
            Verify(legacy.TitleSize==14 && !legacy.ShowDates && legacy.Language==Locale.Default,"upgrade old preferences");
            var habit=new Habit {Name=new string('W',55)};
            habit.Schedule(today.AddDays(-20),127);
            data.Habits.Clear();data.Habits.Add(habit);
            data.Size=1;data.Theme=0;data.Language="pt-BR";
            Navigate(3);
            Render(root,1024,790,"lang");
            Click(root,"English");root.UpdateLayout();
            Click(root,"Dates");root.UpdateLayout();
            Click(root,"20");root.UpdateLayout();
            var disk=store.Read();
            Verify(disk.Language=="en-US" && disk.ShowDates && disk.TitleSize==20,"persist settings from UI");
            Verify(Find<TextBlock>(root).Any(t=>t.Text=="Settings") && widget.Width>426,"English UI and adaptive width");
            Render((FrameworkElement)widget.Content,widget.Width,double.PositiveInfinity,"long");
            Verify(Find<TextBlock>((FrameworkElement)widget.Content).Any(t=>t.Text=="26"),"date replaces day name");
            Click(root,"Español");root.UpdateLayout();
            Click(root,"Días");root.UpdateLayout();
            Verify(data.Language=="es-ES" && !data.ShowDates && Dates.Days[5]=="Sáb","Spanish weekday header");
            foreach(string name in new[]{new string('W',55),new string('i',55),"Ler um capítulo de um livro antes de dormir toda noite",new string('Á',60)}) {
                habit.Name=name;
                for(int size=12;size<=20;size+=2) {
                    data.TitleSize=size; data.Size=size%3;Refresh();
                    var layout=new TitleLayout(name,size);
                    if(layout.Lines.Replace("\n","")!=name || layout.Lines.Split('\n').Length>2)throw new Exception("title loss");
                    var element=(FrameworkElement)widget.Content;
                    element.Measure(new Size(widget.Width,double.PositiveInfinity));
                    element.Arrange(new Rect(new Point(),element.DesiredSize));element.UpdateLayout();
                    var label=Find<TextBlock>(element).Single(t=>t.Text==layout.Lines);
                    if(label.TextTrimming!=TextTrimming.None || label.ActualWidth==0 || label.FontSize!=size || label.ActualHeight>3*size)
                        throw new Exception("title layout failed");
                }
            }
            Verify(true,"two lines without truncation for long words, sentences and legacy names at all font sizes");
            data.TitleSize=14;data.Size=1;habit.Name="Beber água";Refresh();
            Verify(widget.Width==426 && habit.Name=="Beber água","compact width and user content preserved");
        }
    }
}
