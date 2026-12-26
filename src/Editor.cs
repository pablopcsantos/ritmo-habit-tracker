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
        static bool Ask(string s) { return MessageBox.Show(s,"Ritmo",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes; }
        void Editor(Habit current,string suggestion="",int initialIcon=0,int initialColor=0) {
            if(editing) return;
            editing=true; widget.IsEnabled=false;root.Children[0].IsEnabled=false;
            bool create=current==null;
            int mask=create?127:current.Mask, color=create?initialColor:current.Color, icon=create?initialIcon:current.Icon;
            string heading=create?"Novo hábito":"Editar hábito";
            var name=new TextBox{Text=create?suggestion:current.Name,MaxLength=60};
            var start=new TextBox{Text=today.ToString("dd/MM/yyyy",Dates.Pt),MaxLength=10};
            var days=new UniformGrid{Columns=7};
            var symbols=new UniformGrid{Columns=6};
            var colors=new UniformGrid{Columns=6};
            var error=T("",13,"#FFA08B",true);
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
                if(value.Length==0 || value.Any(char.IsControl)){error.Text="Digite o nome do hábito.";return;}
                if(mask==0){error.Text="Selecione pelo menos um dia.";return;}
                if(create && (!DateTime.TryParseExact(start.Text,"dd/MM/yyyy",Dates.Pt,DateTimeStyles.None,out from) || from>today || from.Year<1900)) {
                    error.Text="Use uma data válida até hoje (dd/mm/aaaa).";return;
                }
                var h=current??new Habit();
                if(create) data.Habits.Add(h);
                h.Name=value;h.Color=color;h.Icon=icon;
                if(create || mask!=h.Mask) h.Schedule(from,mask);
                bool setup=!data.Configured && create;
                data.Configured=true; cancelEditor(); week=month=page=0;resetScroll=true;
                if(!Save())return;
                Refresh();
                if(setup && !testing) Setup();
            };
            var ok=ActionButton(create?"Criar hábito":"Salvar",save,true,Check);ok.IsDefault=true;
            var bottom=Pair(create?(UIElement)T(""):Btn(T("Arquivar",14,"#FFAC99",true),delegate{
                if(!Ask("Arquivar este hábito? Você poderá restaurá-lo nas configurações."))return;
                current.Schedule(today,0);cancelEditor();Commit();
            },"Arquivar"),H(M(ActionButton("Cancelar",cancelEditor),0,0,8),ok));
            var card=Box(V(Pair(T(heading,23,Text,true),Symbol(Close,"Fechar",cancelEditor)),Label("Nome"),name,Label("Repetir em"),days,
                create?Label("Data de início   ·   dd/mm/aaaa"):null,create?start:null,
                Label("Ícone"),symbols,Label("Cor"),colors,M(error,0,10,0,10),bottom),PanelBg,24,20,Line);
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
                if(AppId==null)choices.Children.Add(Option("Iniciar com o Windows","Abrir só o widget ao entrar na sua conta.",
                    Switch(startup,"Iniciar com o Windows",delegate{startup=!startup;draw();})));
                else choices.Children.Add(StartupRow());
                choices.Children.Add(Option("Criar atalho","Abrir o Ritmo pela área de trabalho.",
                    Switch(shortcut,"Criar atalho",delegate{shortcut=!shortcut;draw();})));
            };
            draw();
            var accept=ActionButton("Concluir",delegate{
                cancelEditor();
                if(startup)ShellChange(()=>Link(Startup,true));
                if(shortcut)ShellChange(()=>Link(Shortcut,false));
            },true);
            shade.Child=ScrollCard(Box(V(T("Seu widget está pronto",22,Text,true),
                M(T("Ao fechar a janela, o Ritmo fica na bandeja.",14,Muted),0,10,0,12),choices,
                M(Pair(Btn(T("Agora não",14,Muted),cancelEditor,"Agora não"),accept),0,15)),PanelBg,24,18,Line));
            root.Children.Add(shade);accept.Focus();
        }
        UIElement StartupRow() {
            if(AppId!=null)return Option("Iniciar com o Windows","Gerencie o Ritmo nos aplicativos de inicialização do Windows.",ActionButton("Abrir ajustes",StartupChange));
            bool enabled=File.Exists(Startup);
            return Option("Iniciar com o Windows",enabled?"Atalho de inicialização criado. O Windows pode desativá-lo.":"Abrir o widget e a bandeja ao entrar na conta.",
                Switch(enabled,"Inicialização",StartupChange));
        }
        FrameworkElement Settings() {
            var body=V(Heading("Configurações","Preferências do Windows e dados locais."),T("Windows",19,Text,true),
                M(Box(V(StartupRow(),Rule(),Option("Atalho na área de trabalho","Use o atalho para reabrir o painel do Ritmo.",ActionButton("Criar atalho",()=>ShellChange(()=>Link(Shortcut,false)))),
                    Rule(),Option("Bandeja do sistema","Fechar a janela mantém o widget em execução. Para encerrar, clique com o botão direito no ícone e escolha Sair do Ritmo.",T(""))),PanelBg,18,15,Line),0,12,0,22),
                T("Seus dados",19,Text,true),
                M(Box(Option("Cópia de segurança","Hábitos, histórico e aparência em um arquivo JSON.",H(M(ActionButton("Importar",Import),0,0,8),ActionButton("Exportar",Export))),PanelBg,18,15,Line),0,12,0,22));
            if(data.Habits.Any(h=>h.Mask==0))body.Children.Add(T("Arquivados",19,Text,true));
            foreach(var h in data.Habits.Where(x=>x.Mask==0)){
                body.Children.Add(M(Box(Pair(Name(h,"Arquivado"),H(
                    Btn(T("Excluir",14,"#FFAC99"),delegate{if(Ask("Excluir permanentemente este hábito e todo o histórico dele?")){data.Habits.Remove(h);Commit();}},"Excluir"),
                    ActionButton("Restaurar",delegate{h.Schedule(today,h.ArchivedMask==0?127:h.ArchivedMask); Commit();}))),PanelBg,18,16,Line),0,12));
            }
            return body;
        }
        void Export() {
            var dialog=new SaveFileDialog {Filter="Ritmo (*.json)|*.json",FileName="Ritmo-"+Dates.Key(today)+".json"};
            if(dialog.ShowDialog(main)==true)ShellChange(()=>File.WriteAllText(dialog.FileName,Store.Encode(data)));
        }
        void Import() {
            var dialog=new OpenFileDialog {Filter="Ritmo (*.json)|*.json"};
            if(dialog.ShowDialog(main)!=true)return;
            Data next;
            try { if(new FileInfo(dialog.FileName).Length>16777216)throw new InvalidDataException();next=Store.Decode(File.ReadAllText(dialog.FileName)); }
            catch {MessageBox.Show("Não foi possível ler a cópia de segurança. Seus dados foram mantidos.","Ritmo");return;}
            if(!Ask("Substituir todos os hábitos, o histórico e a aparência pelos dados desta cópia?"))return;
            next.Configured=true;data=next;Commit();
        }
    }
}
