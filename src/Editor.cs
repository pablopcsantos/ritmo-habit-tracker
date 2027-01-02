using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Globalization;
using System.IO;
using Microsoft.Win32;

namespace Ritmo {
    partial class Desktop {
        static TextBlock Label(string s) {return M(T(s,13,Muted,true),0,17,0,8);}
        static bool Ask(string s) { return MessageBox.Show(s,"Ritmo_",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes; }
        void Editor(Habit current,string suggestion="",int initialIcon=0,int initialColor=0) {
            if(editing) return;
            editing=true; widget.IsEnabled=false;root.Children[0].IsEnabled=false;
            bool create=current==null;
            int mask=create?127:current.Mask, color=create?initialColor:current.Color, icon=create?initialIcon:current.Icon;
            string heading=create?L("Novo hábito","New habit","Nuevo hábito"):L("Editar hábito","Edit habit","Editar hábito");
            var name=new TextBox{Text=create?suggestion:current.Name,MaxLength=55};
            var start=new TextBox{Text=today.ToString(Locale.DatePattern,Dates.Culture),MaxLength=10};
            var days=new UniformGrid{Columns=7};
            var symbols=new UniformGrid{Columns=6};
            var colors=new UniformGrid{Columns=6};
            var error=T("",13,"#FFA08B",true); error.TextWrapping=TextWrapping.Wrap;
            var alarm=new AlarmEditor(create?null:current.Alarm);
            Action update=null;
            update=delegate{
                days.Children.Clear();symbols.Children.Clear();colors.Children.Clear();
                for(int i=0;i<7;i++){
                    int bit=1<<i;bool on=(mask&bit)!=0;
                    days.Children.Add(M(Btn(T(Dates.Days[i],13,on?Green:Muted,true),delegate{mask^=bit;update();},Dates.Days[i],on?Tint(Green):Bg,0,9,on?Tint(Green,"66"):Line),2,0,2));
                }
                for(int i=0;i<Icons.Length;i++){
                    int k=i;
                    var symbol=Btn(I(Icons[i],k==icon?Colors[color]:Muted,21),delegate{icon=k;update();},IconNames[i],k==icon?Tint(Colors[color]):Bg,0,8,k==icon?Colors[color]:Line);
                    symbol.ToolTip=IconNames[i];symbols.Children.Add(M(symbol,3,3,3,3));
                }
                for(int i=0;i<6;i++){
                    int k=i;
                    var swatch=Btn(k==color?(UIElement)I(Check,Dark,19,3):T(""),delegate{color=k;update();},ColorNames[i],Colors[i],0,6);
                    swatch.ToolTip=ColorNames[i];colors.Children.Add(M(swatch,3,0,3));
                }
            };
            update();
            var shade=Box(null,"#B2080C10",0,0);
            cancelEditor=delegate{root.Children.Remove(shade);editing=false;widget.IsEnabled=true;root.Children[0].IsEnabled=true;cancelEditor=null;};
            Action save=delegate{
                var value=name.Text.Trim();
                DateTime from=today;
                if(value.Length==0 || value.Any(char.IsControl)){error.Text=L("Digite o nome do hábito.","Enter a habit name.","Escribe el nombre del hábito.");return;}
                if(value.Length>55 && (create || current.Name!=value)){error.Text=L("Use até 55 caracteres.","Use up to 55 characters.","Usa hasta 55 caracteres.");return;}
                if(mask==0){error.Text=L("Selecione pelo menos um dia.","Choose at least one day.","Selecciona al menos un día.");return;}
                if(create && (!DateTime.TryParseExact(start.Text,Locale.DatePattern,Dates.Culture,DateTimeStyles.None,out from) || from>today || from.Year<1900)) {
                    error.Text=L("Use uma data válida até hoje (dd/mm/aaaa).","Use today or an earlier date (mm/dd/yyyy).","Usa una fecha válida hasta hoy (dd/mm/aaaa).");return;
                }
                HabitAlarm schedule;
                if(!alarm.Read(out schedule,error)) return;
                var h=current??new Habit();
                h.Alarm=schedule;
                if(create) data.Habits.Add(h);
                h.Name=value;h.Color=color;h.Icon=icon;
                if(create || mask!=h.Mask) h.Schedule(from,mask);
                bool setup=!data.Configured && create;
                data.Configured=true; cancelEditor(); week=month=page=0;resetScroll=true;
                if(!Save())return;
                Refresh();
                if(setup && !testing) Setup();
            };
            var ok=ActionButton(create?L("Criar hábito","Create habit","Crear hábito"):L("Salvar","Save","Guardar"),save,true,Check);ok.IsDefault=true;
            var bottom=Pair(create?(UIElement)T(""):Btn(T(L("Arquivar","Archive","Archivar"),14,"#FFAC99",true),delegate{
                if(!Ask(L("Arquivar este hábito? Você poderá restaurá-lo nas configurações.","Archive this habit? You can restore it in Settings.","¿Archivar este hábito? Podrás restaurarlo en Configuración.")))return;
                current.Schedule(today,0);cancelEditor();Commit();
            },L("Arquivar","Archive","Archivar")),H(M(ActionButton(L("Cancelar","Cancel","Cancelar"),cancelEditor),0,0,8),ok));
            var card=Box(V(Pair(T(heading,23,Text,true),Symbol(Close,L("Fechar","Close","Cerrar"),cancelEditor)),Label(L("Nome   ·   até 55 caracteres","Name   ·   up to 55 characters","Nombre   ·   hasta 55 caracteres")),name,Label(L("Repetir em","Repeat on","Repetir los")),days,alarm.View,
                create?Label(L("Data de início   ·   dd/mm/aaaa","Start date   ·   mm/dd/yyyy","Fecha de inicio   ·   dd/mm/aaaa")):null,create?start:null,
                Label(L("Ícone","Icon","Icono")),symbols,Label(L("Cor","Color","Color")),colors,M(error,0,10,0,10),bottom),PanelBg,24,20,Line);
            shade.Child=ScrollCard(card);root.Children.Add(shade);
            name.Focus();name.SelectAll();
        }
        static ScrollViewer ScrollCard(Border card) {
            var scroll=Scroll(card);scroll.Width=470;scroll.VerticalAlignment=VerticalAlignment.Center;
            return M(scroll,0,24,0,24);
        }
        void Setup() {
            editing=true; widget.IsEnabled=false;root.Children[0].IsEnabled=false;
            bool startup=AppId==null && !File.Exists(Startup), shortcut=!File.Exists(Shortcut);
            var shade=Box(null,"#B2080C10",0,0);
            cancelEditor=delegate{root.Children.Remove(shade);editing=false;widget.IsEnabled=true;root.Children[0].IsEnabled=true;cancelEditor=null;};
            var choices=V();
            Action draw=null;
            draw=delegate {
                choices.Children.Clear();
                if(AppId==null)choices.Children.Add(Option(L("Iniciar com o Windows","Start with Windows","Iniciar con Windows"),L("Abrir só o widget ao entrar na sua conta.","Show just the widget when you sign in.","Mostrar solo el widget al iniciar sesión."),
                    Switch(startup,L("Iniciar com o Windows","Start with Windows","Iniciar con Windows"),delegate{startup=!startup;draw();})));
                else choices.Children.Add(StartupRow());
                choices.Children.Add(Option(L("Criar atalho","Create shortcut","Crear acceso directo"),L("Abrir o Ritmo_ pela área de trabalho.","Open Ritmo_ from your desktop.","Abrir Ritmo_ desde el escritorio."),
                    Switch(shortcut,L("Criar atalho","Create shortcut","Crear acceso directo"),delegate{shortcut=!shortcut;draw();})));
            };
            draw();
            var accept=ActionButton(L("Concluir","Finish","Finalizar"),delegate{
                cancelEditor();
                if(startup)ShellChange(()=>Link(Startup,true));
                if(shortcut)ShellChange(()=>Link(Shortcut,false));
            },true);
            shade.Child=ScrollCard(Box(V(T(L("Seu widget está pronto","Your widget is ready","Tu widget está listo"),22,Text,true),
                M(T(L("Ao fechar a janela, o Ritmo_ fica na bandeja.","When you close the window, Ritmo_ stays in the tray.","Al cerrar la ventana, Ritmo_ sigue en la bandeja."),14,Muted),0,10,0,12),choices,
                M(Pair(Btn(T(L("Agora não","Not now","Ahora no"),14,Muted),cancelEditor,L("Agora não","Not now","Ahora no")),accept),0,15)),PanelBg,24,18,Line));
            root.Children.Add(shade);accept.Focus();
        }
        bool packagedSettings=AppId!=null;
        UIElement StartupRow() {
            if(packagedSettings)return Option(L("Iniciar com o Windows","Start with Windows","Iniciar con Windows"),L("Gerencie o Ritmo_ nos aplicativos de inicialização do Windows.","Manage Ritmo_ in Windows Startup Apps.","Gestiona Ritmo_ en las aplicaciones de inicio de Windows."),ActionButton(L("Abrir ajustes","Open settings","Abrir ajustes"),StartupChange));
            bool enabled=File.Exists(Startup);
            return Option(L("Iniciar com o Windows","Start with Windows","Iniciar con Windows"),enabled?L("Atalho de inicialização criado. O Windows pode desativá-lo.","Startup shortcut created. Windows may disable it.","Acceso de inicio creado. Windows puede desactivarlo."):L("Abrir o widget e a bandeja ao entrar na conta.","Open the widget and tray icon at sign-in.","Abrir el widget y el icono de la bandeja al iniciar sesión."),
                Switch(enabled,L("Inicialização","Startup","Inicio"),StartupChange));
        }
        FrameworkElement Settings() {
            var body=V(Heading(L("Configurações","Settings","Configuración"),L("Idioma, widget, Windows e dados locais.","Language, widget, Windows and local data.","Idioma, widget, Windows y datos locales.")),Preferences(),T("Windows",19,Text,true),
                M(Box(V(StartupRow(),Rule(),Option(L("Atalho na área de trabalho","Desktop shortcut","Acceso en el escritorio"),L("Use o atalho para reabrir o painel do Ritmo_.","Use the shortcut to reopen the Ritmo_ dashboard.","Usa el acceso directo para volver a abrir el panel de Ritmo_."),ActionButton(L("Criar atalho","Create shortcut","Crear acceso directo"),()=>ShellChange(()=>Link(Shortcut,false)))),
                    Rule(),Option(L("Bandeja do sistema","System tray","Bandeja del sistema"),L("Fechar a janela mantém o widget em execução. Para encerrar, clique com o botão direito no ícone e escolha Sair do Ritmo_.","Closing the window keeps the widget running. To quit, right-click the tray icon and choose Quit Ritmo_.","El widget sigue activo al cerrar la ventana. Para salir, haz clic derecho en el icono y elige Salir de Ritmo_."),T(""))),PanelBg,18,15,Line),0,12,0,22),
                T(L("Seus dados","Your data","Tus datos"),19,Text,true),
                M(Box(Option(L("Cópia de segurança","Backup","Copia de seguridad"),L("Hábitos, alarmes, histórico e aparência em um arquivo JSON.","Habits, alarms, history and preferences in a JSON file.","Hábitos, alarmas, historial y preferencias en un archivo JSON."),H(M(ActionButton(L("Importar","Import","Importar"),Import),0,0,8),ActionButton(L("Exportar","Export","Exportar"),Export))),PanelBg,18,15,Line),0,12,0,22));
            if(data.Habits.Any(h=>h.Mask==0))body.Children.Add(T(L("Arquivados","Archived habits","Hábitos archivados"),19,Text,true));
            foreach(var h in data.Habits.Where(x=>x.Mask==0)){
                body.Children.Add(M(Box(Pair(Name(h,L("Arquivado","Archived","Archivado")),H(
                    Btn(T(L("Excluir","Delete","Eliminar"),14,"#FFAC99"),delegate{if(Ask(L("Excluir permanentemente este hábito e todo o histórico dele?","Permanently delete this habit and its entire history?","¿Eliminar definitivamente este hábito y todo su historial?"))){data.Habits.Remove(h);Commit();}},L("Excluir","Delete","Eliminar")),
                    ActionButton(L("Restaurar","Restore","Restaurar"),delegate{h.Schedule(today,h.ArchivedMask==0?127:h.ArchivedMask); Commit();}))),PanelBg,18,16,Line),0,12));
            }
            return body;
        }
        void Export() {
            var dialog=new SaveFileDialog {Filter="Ritmo_ (*.json)|*.json",FileName="Ritmo_-"+Dates.Key(today)+".json"};
            if(dialog.ShowDialog(main)==true)ShellChange(()=>File.WriteAllText(dialog.FileName,Store.Encode(data)));
        }
        void Import() {
            var dialog=new OpenFileDialog {Filter="Ritmo_ (*.json)|*.json"};
            if(dialog.ShowDialog(main)!=true)return;
            Data next;
            try { if(new FileInfo(dialog.FileName).Length>16777216)throw new InvalidDataException();next=Store.Decode(File.ReadAllText(dialog.FileName)); }
            catch {MessageBox.Show(L("Não foi possível ler a cópia de segurança. Seus dados foram mantidos.","Could not read the backup. Your data is unchanged.","No se pudo leer la copia de seguridad. Tus datos siguen intactos."),"Ritmo_");return;}
            if(!Ask(L("Substituir todos os hábitos, alarmes, o histórico e a aparência pelos dados desta cópia?","Replace all habits, alarms, history and preferences with this backup?","¿Reemplazar los hábitos, las alarmas, el historial y las preferencias por esta copia?")))return;
            next.Configured=true;data=next;Commit();
        }
    }
}
