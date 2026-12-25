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

## Publicar uma versão

1. Mantenha iguais `<Version>` em `GalacticBorderControl.csproj` e `GameInfo.Version`.
2. Rode `./scripts/publish.ps1` (PowerShell 7). Ele roda os testes e grava um zip autocontido por
   sistema (padrão `win-x64` e `linux-x64`) em `artifacts/release/<versão>/`, com hashes SHA-256.
3. Crie a tag da versão e anexe os zips a um release do GitHub.

Zips feitos no Windows perdem a permissão de execução do Unix: jogadores de Linux e macOS rodam
`chmod +x GalacticBorderControl` uma vez.

Próximo: [4. A carreira](../04-career/README.pt-BR.md)
