# Publicação de Ritmo_ na Microsoft Store

## Gerar o pacote

O script `package.ps1` recompila o aplicativo, prepara os ícones e inclui um inicializador que executa o Ritmo_ com `--widget`. Use o MakeAppx do Windows SDK x64. Se a ferramenta estiver fora da pasta padrão do SDK, passe o caminho completo em `-MakeAppx`.

```powershell
.\package.ps1
```

O pacote usa a identidade do produto **Ritmo_** (9NF6FVXX007N), a arquitetura x64 e a versão 1.2.0.0. O script usa MakePri e MakeAppx da mesma pasta do SDK para incluir os recursos pt-BR, en-US e es-ES. A saída em `bin\Ritmo-x64.msix` é destinada à submissão na Store. Para experimentar a versão portátil, execute `bin\Ritmo.exe`.

## Preparar uma submissão

1. Confirme os dados do produto no Partner Center e a versão do pacote. Aumente a versão nas atualizações.
2. Execute `.\build.ps1 -Test` e depois `.\bin\Tests.exe --store` em ambiente gráfico. O gerador usa dados fictícios, renderiza seis capturas em cada idioma e cria quatro imagens de marca em `bin\store`. Use a [política de privacidade](../PRIVACY.md) na listagem.
3. Faça a validação em um computador de teste. Para instalação local do MSIX, use uma cópia com assinatura confiável e editor correspondente. Para distribuição pela Store, consulte o [guia de assinatura](https://learn.microsoft.com/windows/msix/package/sign-msix-package-guide).
4. Execute o Windows App Certification Kit na instalação de teste. Confira os resultados antes da submissão.
5. Preencha a listagem em pt-BR, classificação etária, suporte, informações de privacidade, preços e disponibilidade. Use capturas da versão final. Confira as [políticas da Microsoft Store](https://learn.microsoft.com/windows/apps/publish/store-policies).
6. Descreva a necessidade de `runFullTrust` para o aplicativo desktop WPF, o ícone da bandeja, o atalho solicitado pelo usuário e a janela independente do widget. A extensão [StartupTask](https://learn.microsoft.com/uwp/api/windows.applicationmodel.startuptask) inicia o widget depois do primeiro uso, conforme as permissões do Windows. A versão MSIX encaminha o usuário para os ajustes de inicialização do Windows.

## Roteiro de validação do pacote instalado

- Abrir o app pelo menu Iniciar e criar um hábito. Confirmar a criação opcional do atalho da área de trabalho e reabrir o painel por ele.
- Fechar o painel e marcar pelo widget. Confirmar o registro pelo ícone da bandeja e desfazer no painel.
- Testar as três escalas e os seis temas. Arrastar entre monitores, desconectar um monitor, verificar a posição após reabrir e usar **Redefinir posição**.
- Sair e entrar na conta do Windows com a inicialização habilitada. Conferir que apenas o widget e a bandeja aparecem. Repetir após desabilitá-la.
- Testar a virada de domingo para segunda, suspensão, mudança de escala, janelas maximizadas e **Mostrar área de trabalho**.
- Exportar e importar dados, atualizar o pacote e validar a preservação do histórico. Desinstalar e verificar os atalhos.

- Alternar entre os três idiomas, tamanhos de título e modos do cabeçalho. Confirmar que o widget permanece atrás dos demais aplicativos.

## Novidades da versão 1.2

- **pt-BR** — Programe um alarme por hábito nos dias escolhidos, uma vez ou em intervalos personalizados. O aviso aparece sobre outras janelas e toca até você desligá-lo. Mantenha o Ritmo_ aberto ou na bandeja.
- **en-US** — Set an alarm for each habit on selected days, once or at custom intervals. A reminder appears over other windows and sounds until dismissed. Keep Ritmo_ open or in the system tray.
- **es-ES** — Programa una alarma por hábito en los días elegidos, una vez o a intervalos personalizados. El aviso aparece sobre otras ventanas y suena hasta que lo apagues. Mantén Ritmo_ abierto o en la bandeja.

## Notas para certificação

No account or network connection is required. This WPF desktop app uses runFullTrust for the system tray, desktop widget, optional shortcut and local Windows alarm window. Create a habit for today, select Once and enter the next local minute in 24-hour format. Close the dashboard to the tray and open another window. The topmost reminder should sound repeatedly until Stop alarm is selected. The habit stays unchecked. Edit it, choose Repeat and set a one-minute interval for the next three minutes. Check that stopping one occurrence leaves later ones enabled. Select Off to cancel future alarms. Quit Ritmo_ from the system tray to end the process.

- [Privacidade](https://github.com/pablopcsantos/ritmo-habit-tracker/blob/main/PRIVACY.md)
- [Suporte](https://github.com/pablopcsantos/ritmo-habit-tracker/issues)
