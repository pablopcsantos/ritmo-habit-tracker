# Ritmo_

*Outros idiomas: [English](README-en.md) · [Español](README-es.md)*

---

Rastreador de hábitos em português, inglês e espanhol para Windows x64. O painel e o widget usam o mesmo histórico local. A semana começa na segunda-feira e o dia segue o relógio do computador.

![Painel semanal com dados de exemplo](docs/painel.png)

## Primeiros passos

1. Execute **Ritmo.exe** de uma pasta onde pretende mantê-lo.
2. Escolha uma sugestão ou use **Novo hábito** (Ctrl+N). Selecione os dias, o ícone e a cor. Para preencher dias anteriores, informe a data em que começou.
3. Depois do primeiro hábito, confirme **Iniciar com o Windows** e **Criar atalho**. Na versão portátil, clicar em **Concluir** cria os atalhos selecionados para sua conta. Caso mova o executável, atualize os atalhos em **Configurações**.
4. Feche a janela para ver o widget na área de trabalho. Clique em uma caixa para marcar ou desfazer a conclusão. Traços indicam dias sem meta. Datas futuras ficam bloqueadas.
5. Arraste o cabeçalho para reposicionar o widget. A seta, o atalho e o clique no ícone da bandeja reabrem o painel. No menu **Widget**, escolha o tamanho, o tema e a exibição de datas.
6. Para fechar tudo, use o botão direito no ícone da bandeja e escolha **Sair do Ritmo_**. Para interromper a inicialização automática, desative a opção antes de remover o executável portátil.

![Widget com dados de exemplo](docs/widget.png)

O widget é uma janela independente, sem bordas, na área de trabalho. O widget permanece atrás dos programas abertos, inclusive quando o usuário marca uma caixa. Se o widget estiver oculto ao iniciar a sessão, o Ritmo_ abrirá somente na bandeja.

## Alarmes

Ao criar ou editar um hábito, escolha **Sem alarme** (padrão), **Uma vez** ou **Por intervalo**. Use o horário local de 24 horas. Por exemplo, das 08:00 às 12:00 a cada 90 minutos, o alarme toca às 08:00, 09:30 e 11:00. O intervalo deve caber no período do mesmo dia. Os avisos seguem os dias selecionados, mesmo após marcar a conclusão.

Mantenha o computador ativo e o Ritmo_ aberto ou na bandeja. O alarme funciona com o widget oculto. A janela aparece sobre os programas e o som se repete até clicar em **Desligar alarme**. Isso dispensa somente o aviso atual, sem registrar a conclusão. Avisos simultâneos aparecem em sequência. Arquivar pausa os alarmes. Para cancelar os próximos, selecione **Sem alarme** e salve.

## Idioma e aparência

Em **Configurações**, escolha Português (Brasil), English ou Español. A instalação usa o idioma do Windows quando disponível e inglês nos demais casos. Os nomes dos hábitos são mantidos como foram escritos.

As opções **Títulos no widget** e **Cabeçalho do widget** permitem escolher entre cinco tamanhos de texto e alternar dias da semana ou números do mês. O widget amplia a coluna conforme a largura das letras e distribui nomes de até 55 caracteres em no máximo duas linhas. Nomes mais longos da versão anterior são preservados.

## Hábitos e dados

- O gráfico mostra o percentual de metas cumpridas nos últimos sete dias. A maior sequência considera apenas dias programados e mantém a sequência de ontem enquanto a meta de hoje estiver pendente.
- Use o lápis para editar ou arquivar. A nova frequência vale a partir de hoje. A aba **Histórico** permite consultar e corrigir os registros mensais. **Configurações** permite restaurar hábitos arquivados ou excluí-los com confirmação.
- O aplicativo funciona offline, sem login, telemetria ou sincronização externa. O executável portátil salva em `%LOCALAPPDATA%\Ritmo\ritmo.json`. A gravação mantém a versão anterior em `ritmo.json.bak`. O pacote MSIX pode usar armazenamento redirecionado pelo Windows.
- Use **Configurações → Exportar** antes de trocar de computador, migrar para o MSIX ou desinstalar. A cópia JSON inclui os alarmes, o histórico e a aparência do widget em texto simples. A importação substitui os dados após confirmação. Atalhos do Windows não são importados.

## Compilação e testes

O projeto usa C#, WPF e .NET Framework 4.8. O alvo é Windows 10 a partir de 1903 ou Windows 11, x64. Execute no PowerShell a partir da raiz do repositório.

```powershell
.\build.ps1 -Test
.\bin\Tests.exe --smoke
.\bin\Ritmo.exe
```

O script usa o compilador do .NET Framework disponível no Windows. Os ícones já estão em `assets`. Para recriá-los, execute `assets\Generate.ps1` em PowerShell STA. Os testes geram capturas com dados fictícios em `bin`. O teste opcional `--smoke` mostra as janelas brevemente, testa a bandeja e o alarme sonoro e cria atalhos de teste apenas em `bin`.

A [política de privacidade](PRIVACY.md) está disponível nos três idiomas.

## Distribuição

O [guia de publicação](docs/Loja.md) descreve o MSIX, a identidade do produto e a validação que antecede o envio à Microsoft Store. A versão 1.2 usa o nome reservado **Ritmo_**. O executável interno continua se chamando `Ritmo.exe` para preservar atalhos da versão portátil.

## 👤 Autoria e desenvolvimento

O Ritmo_ é uma aplicação desktop desenvolvida de forma independente por Pablo Phillipe Cândido dos Santos para organizar hábitos pessoais no Windows. O usuário pode acompanhar a semana no painel ou no widget e programar alarmes por hábito.

Ferramentas de inteligência artificial generativa auxiliaram o desenvolvimento. A concepção, a implementação, a integração e a verificação do projeto são de responsabilidade do autor.

Currículo Lattes: [http://lattes.cnpq.br/9500873674712528](http://lattes.cnpq.br/9500873674712528)
