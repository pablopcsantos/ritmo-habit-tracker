using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Ritmo {
    static class Locale {
        public static readonly string[] Codes={"pt-BR","en-US","es-ES"};
        public static readonly string[] Names={"Português (Brasil)","English","Español"};
        public static readonly string Default=Detect(CultureInfo.CurrentUICulture);
        public static string Code=Default;
        public static string Detect(CultureInfo culture) {
            switch(culture.TwoLetterISOLanguageName) {
                case "pt":return Codes[0];
                case "es":return Codes[2];
                default:return Codes[1];
            }
        }
        public static string Pick(string pt,string en,string es) {
            return Code=="es-ES"?es:Code=="en-US"?en:pt;
        }
        public static CultureInfo Culture {get{return CultureInfo.GetCultureInfo(Code);}}
        public static string DatePattern {get{return Pick("dd/MM/yyyy","MM/dd/yyyy","dd/MM/yyyy");}}
    }
    partial class Desktop {
        static string L(string pt,string en,string es) { return Locale.Pick(pt,en,es); }
        static StackPanel Choices(string[] values,int index,Action<int> choose) {
            var panel=H();
            for(int i=0;i<values.Length;i++) {
                int k=i;
                bool selected=k==index;
                panel.Children.Add(M(Btn(T(values[k],13,selected?Green:Muted,true),()=>choose(k),values[k],
                    selected?Tint(Green):Bg,10,8,selected?Green:Line),0,0,5));
            }
            return panel;
        }
        FrameworkElement Preferences() {
            var languages=Choices(Locale.Names,Array.IndexOf(Locale.Codes,data.Language),
                i=>{data.Language=Locale.Codes[i];Commit();});
            var sizes=Choices(new[]{"12","14","16","18","20"},(data.TitleSize-12)/2,
                i=>{data.TitleSize=12+i*2;Commit();});
            var dates=Choices(new[]{L("Dias","Days","Días"),L("Datas","Dates","Fechas")},data.ShowDates?1:0,
                i=>{data.ShowDates=i==1;Commit();});
            var settings=V(
                T(L("Idioma","Language","Idioma"),15,Text,true),M(languages,0,10,0,16),Rule(),
                Option(L("Títulos no widget","Widget titles","Títulos del widget"),
                    L("Tamanho do texto","Text size","Tamaño del texto"),sizes),Rule(),
                Option(L("Cabeçalho do widget","Widget header","Encabezado del widget"),
                    L("Dia da semana ou número do dia","Weekday or day of the month","Día de la semana o del mes"),dates));
            return M(Box(settings,PanelBg,18,15,Line),0,0,0,22);
        }
        void ApplyLanguage() {
            Locale.Code=data.Language;
            widget.Title=L("Ritmo_ • Esta semana","Ritmo_ • This week","Ritmo_ • Esta semana");
            if(tray==null)return;
            tray.Text=L("Ritmo_ • Hábitos","Ritmo_ • Habits","Ritmo_ • Hábitos");
            var items=tray.ContextMenuStrip.Items;
            items[0].Text=L("Abrir Ritmo_","Open Ritmo_","Abrir Ritmo_");
            items[1].Text=data.Visible?L("Ocultar widget","Hide widget","Ocultar widget"):L("Mostrar widget","Show widget","Mostrar widget");
            items[2].Text=L("Personalizar widget","Customize widget","Personalizar widget");
            items[4].Text=L("Sair do Ritmo_","Quit Ritmo_","Salir de Ritmo_");
        }
    }
}
