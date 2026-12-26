# Publicação de Ritmo na Microsoft Store

## Gerar o pacote

O script `package.ps1` recompila o aplicativo, prepara os ícones e inclui um inicializador que executa o Ritmo com `--widget`. Use o MakeAppx do Windows SDK x64. Se a ferramenta estiver fora da pasta padrão do SDK, passe o caminho completo em `-MakeAppx`.

```powershell
.\package.ps1
```

Por padrão, `bin\Ritmo-x64.msix` usa a identidade provisória `Ritmo.Local` e o editor `CN=RitmoLocal`. Esse arquivo sem assinatura serve para inspecionar o pacote. Para experimentar o app diretamente, abra `bin\Ritmo.exe`.

## Preparar uma submissão

1. Reserve o nome do produto no Partner Center. Confira a [identidade do pacote](https://learn.microsoft.com/windows/msix/desktop/desktop-to-uwp-manual-conversion) e o nome de exibição do editor.
2. Ajuste o nome no app se necessário. Gere o pacote com os dados da conta. Substitua os valores ilustrativos abaixo pelos do produto e incremente a versão a cada envio.

```powershell
.\package.ps1 -Identity 'NomeDoPacote' -Publisher 'CN=IdentidadeDoEditor' -PublisherName 'Nome do editor' -DisplayName 'Ritmo' -Version '1.0.0.0'
```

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

## Texto sugerido para a listagem

Acompanhe seus hábitos na área de trabalho do Windows. Escolha os dias da semana e marque cada hábito diretamente no widget. Veja seu progresso diário, consulte o histórico mensal e personalize tamanho, posição e cores. Seus dados ficam no computador e podem ser exportados a qualquer momento.
