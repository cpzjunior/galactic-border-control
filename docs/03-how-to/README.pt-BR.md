| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 3. Receitas

## Adicionar um item

1. Adicione um valor a `ItemKind` em `Core/Items.cs`.
2. Adicione a linha dele (classe e faixa de peso) ao `ItemCatalog`.
3. Desenhe-o em `Rendering/ItemArt.cs`, dentro de uma área de cerca de 120 x 100.
4. Adicione `item.{Nome}` aos cinco arquivos de `Content/Lang/`.

Gerador, regras e relatórios não mudam: eles perguntam pela classe, nunca pelo item.

## Adicionar uma regra do protocolo

1. Adicione um valor **no fim** de `ProtocolRule`. A posição é o turno da carreira que a ensina.
2. Ensine-a ao `Inspector`: `Breaks` para uma regra de "devolver", `Judge` para as demais.
3. Ensine o `CargoGenerator` a criar uma carga que quebre só essa regra.
4. Adicione uma linha ao `ShiftCatalog`.
5. Mostre o campo novo em `Scenes/ShiftHud.cs`, só quando a regra estiver ativa.
6. Traduza `rule.*`, `briefing.*`, `citation.*`, `shift.{N}.title` e `shift.{N}.memo`.

Rode os testes: se gerador e inspetor discordarem, eles dizem o nível e a seed.

## Adicionar um incidente

Adicione um valor a `IncidentKind`, uma linha ao `IncidentCatalog` com os efeitos das duas escolhas e
os textos `incident.{Nome}`, `incident.{Nome}.0` e `incident.{Nome}.1`.

## Adicionar uma mensagem humana

Aumente `Transmission.PerLevel` e escreva mais um `transmission.{Nível}.{Índice}` **para cada
nível**. Mantenha a mensagem claramente dentro de um nível: as três definições na tela precisam
bastar.

## Adicionar uma melhoria

Adicione um valor a `UpgradeKind`, uma linha a `UpgradeCatalog.All` (preços e primeiro turno), o
efeito em `UpgradeCatalog.Apply` e os textos `upgrade.{Nome}` e `upgrade.{Nome}.help`.

## Adicionar um texto ou um idioma

- **Texto:** adicione a chave a todos os arquivos de `Content/Lang/` e leia com `Text.Get(chave)` ou
  `Text.Format(chave, valores)`. Desenhe-o com uma caixa de `UI/TextLayout.cs` e diga qual é em
  `TextFitTests.Boxes`. Os testes falham com chaves ausentes, marcadores diferentes, caracteres fora
  do Latin-1, chaves sem caixa e textos que não cabem.
- **Idioma:** copie `en.json`, traduza e registre em `Localization/LanguageCatalog.cs`. Escritas
  além do Latin-1 precisam de novas entradas `CharacterRegion` e de uma fonte que as cubra.

`TextFitTests` abre uma janela pequena por um instante, porque fontes precisam de um dispositivo
gráfico. Se uma máquina Linux sem tela recusar, rode `xvfb-run -a dotnet test`. No macOS ele é
ignorado: lá, janelas só funcionam na thread principal.

## Adicionar uma tela

Crie em `Scenes/` uma classe que herde de `Scene`, monte um `Menu` no construtor, implemente `Update`
e `Draw` e abra-a com `Services.Scenes.Switch(new MyScene(Services))`.

## Adicionar uma opção

Adicione uma propriedade a `Settings/GameSettings.cs` (e corrija-a em `Sanitize`), um método em
`Scenes/GameServices.cs` que a aplique e salve, uma linha em `Scenes/OptionsScene.cs` e o texto.

## Ajustar a dificuldade

Cada turno da carreira é uma linha de `Core/Career/ShiftCatalog.cs`: naves, chance de defeito,
mensagens, incidentes, perguntas, perda de confiança e contaminação por vazamento. Altere e rode
`BalanceTests`: as punições nunca podem ficar mais leves de um turno para o outro. Para ver números, jogue muitos turnos:

```csharp
var result = SimulatedOfficer.Play(ShiftCatalog.Get(10), OfficerState.Rookie, seed: 7, OfficerProfile.Medium);
```

## Teclas de depuração

Só em builds Debug: **F9** conclui o turno atual e **F10** o faz fracassar, pelos eventos normais.
Builds Release não as contêm.

## Capturar telas e vídeo

As duas funções existem em builds Debug e Release.

- **F2** salva um PNG de 1280x720 em `Imagens/Galactic Border Control/`.
- **F3** inicia e para um MP4 (H.264, 60 fps) em `Vídeos/Galactic Border Control/`. Um ponto vermelho
  pisca na janela durante a gravação; ele não aparece no vídeo.

A gravação precisa do [ffmpeg](https://ffmpeg.org) no `PATH` (no Windows:
`winget install Gyan.FFmpeg`, depois reabra o terminal). Sem ele, uma mensagem avisa.

Como funciona (`Rendering/FrameCapture.cs`): o jogo desenha em um `RenderTarget2D`. A captura de tela
o salva com `SaveAsPng`; o gravador o copia com `GetData` e escreve os pixels crus em um processo
`ffmpeg`.

- O vídeo não tem som: o MonoGame não expõe o áudio mixado. Use o OBS Studio quando um trailer
  precisar de som.
- Se o ffmpeg atrasar, o jogo espera: fica mais lento, mas nenhum quadro se perde.
- Fechar o jogo finaliza o arquivo. Matar o processo (o botão Stop do depurador) pode corrompê-lo.

## Gerar as versões de navegador e Android

As duas compilam os mesmos arquivos do jogo de desktop; cada projeto só acrescenta um ponto de
entrada e uma classe de plataforma. Elas não estão na solution, porque precisam de ferramentas
extras e o jogo de desktop não.

### Navegador

**Usa:** o projeto `src/GalacticBorderControl.Web`, o .NET compilado para WebAssembly e uma prévia do
MonoGame, a primeira com suporte à web.

**Instale**, só uma vez (o `dotnet-serve` é um pequeno servidor web para testar):

```bash
dotnet workload restore src/GalacticBorderControl.Web/GalacticBorderControl.Web.csproj
dotnet tool install -g dotnet-serve
```

**Gere e teste:**

```bash
dotnet publish src/GalacticBorderControl.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Abra `http://localhost:8080`. Abrir o `index.html` direto do disco não funciona. Para publicar,
envie o conteúdo de `artifacts/web/wwwroot` para o itch.io ou o GitHub Pages como está. Os saves
ficam no navegador do jogador.

### Android

**Usa:** o projeto `src/GalacticBorderControl.Android`, o MonoGame estável, o Android SDK e um JDK. O Visual
Studio não é necessário.

**Instale**, só uma vez. O segundo comando baixa o Android SDK e o JDK para `C:\android` e aceita
as licenças do Android; os dois últimos dizem ao build onde eles estão. No Linux e no macOS, troque
as pastas e defina as duas variáveis no seu shell.

```powershell
dotnet workload install android
dotnet build src/GalacticBorderControl.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Depois, abra um novo terminal. Se você usa o Visual Studio, a carga de trabalho "Desenvolvimento de
interface do usuário de aplicativo multiplataforma do .NET" substitui este passo.

**Gere e teste**, com um celular conectado (depuração USB ligada) ou um emulador aberto:

```bash
dotnet build src/GalacticBorderControl.Android -t:Run
```

Para ter um `.apk` e copiar para o celular, use `./scripts/publish.ps1 -Android`
([Publicar uma versão](#publicar-uma-versão)).

Para atender outro sistema, implemente `Platform/IGamePlatform.cs` em um projeto como esses.

## Publicar uma versão

`scripts/publish.ps1` gera os pacotes que os jogadores baixam. Ele roda no PowerShell 7.4+
(Windows, Linux ou macOS):

1. Mude a versão em **dois** lugares: `<Version>` no `GalacticBorderControl.csproj` e
   `GameInfo.Version` (mostrada no menu). O script para se os dois não baterem.
2. Rode `./scripts/publish.ps1` na raiz do repositório. Ele roda os testes, publica um build
   Release autocontido por sistema (o jogador não precisa do .NET) e empacota cada um em
   `artifacts/release/<versão>/`.
3. Crie a tag `v<versão>` (por exemplo `v1.1.0`) no GitHub e anexe os pacotes na release.

O padrão são todos os sistemas desktop que o MonoGame suporta: Windows, Linux e macOS, cada um
em x64 e ARM64. Escolha menos com `-Runtimes win-x64, linux-x64`. Builds Release não têm as
teclas de debug (F9/F10). Os pacotes de Windows são `.zip`; os de Linux e macOS são `.tar.gz`,
que guarda a permissão de executar o jogo. O build de macOS não é notarizado pela Apple, então
na primeira abertura o jogador precisa autorizá-lo nos ajustes de privacidade e segurança do
sistema.

O script vem da skill e encontra sozinho o projeto, o nome e a versão. `-Web` acrescenta a
versão de navegador em `.zip` e `-Android` acrescenta um `.apk`, assinado com a chave de debug
do computador que o gera: o celular só atualiza o jogo se o `.apk` novo tiver a mesma chave.

Próximo: [4. A carreira](../04-career/README.pt-BR.md)
