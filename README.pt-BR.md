| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# Galactic Border Control: Human Quarantine

Um jogo satírico de inspeção feito com MonoGame (C#/.NET). A Terra está em quarentena, e você é o
oficial na janela: compare papéis com caixas, mantenha a tecnologia alienígena longe dos humanos,
mantenha a cultura humana longe de todos os outros e preencha o relatório.

Este é um **jogo didático**, feito com a skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame):
o código é totalmente documentado, e a [documentação](#aprenda-com-o-código) explica como e por que
ele foi feito assim.

<table>
<tr>
<td align="center" colspan="2"><img src="docs/media/images/main-menu.png" alt="O menu principal, com a Terra dentro da cerca da quarentena"><br><sub>Menu principal</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/desk.png" alt="A mesa: uma nave, a caixa, o manifesto e o protocolo"><br><sub>A mesa</sub></td>
<td align="center"><img src="docs/media/images/false-bottom.png" alt="O scanner acha uma torradeira telepática debaixo do chá"><br><sub>Um fundo falso</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/transmission.png" alt="Uma mensagem humana interceptada para classificar"><br><sub>Escuta sem autorização</sub></td>
<td align="center"><img src="docs/media/images/incident.png" alt="Um incidente com duas escolhas e seus preços"><br><sub>Um incidente</sub></td>
</tr>
</table>

## Recursos

- **Inspeção:** compare o manifesto com o item, o peso, o lacre e o porto da caixa e carimbe
  *aprovar*, *confiscar* ou *devolver*.
- **Dois sentidos:** a tecnologia não pode chegar à Terra, e a cultura violenta não pode sair dela.
- **Scanner:** o contrabando se esconde em fundos falsos, e a bateria nunca dá para tudo.
- **Monitoramento:** classifique mensagens humanas interceptadas.
- **Incidentes:** oito situações absurdas, cada uma com duas escolhas e um preço visível.
- **Relatórios:** no fim do turno, a burocracia pergunta o que você fez.
- **Carreira:** dez turnos em cinco capítulos, uma regra nova por turno, seis melhorias e três finais.
- **Plantão livre:** escolha regras, naves, relógio e seed, e supere o próprio recorde.
- **Opções:** 5 idiomas (English, Português, Español, Italiano, Deutsch), três volumes, carreira sem
  relógio, tela cheia, 4 temas de cores e um interruptor para efeitos de movimento.
- **Sem arquivos de arte ou som:** tudo é desenhado com formas e sintetizado no código.

## Vídeos

> **Nota:** os vídeos não têm som. O MonoGame não expõe o áudio mixado, então o gravador do jogo (F3)
> captura só a imagem.

Clique em uma imagem para abrir o vídeo. Nas imagens e nos vídeos, o jogo está em inglês.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261224-212504.mp4"><img src="docs/media/images/citation.png" alt="Uma notificação por um carimbo errado"></a><br><sub>▶ Turno 1: o primeiro dia</sub></td>
<td align="center"><a href="docs/media/videos/video-20261224-212546.mp4"><img src="docs/media/images/report.png" alt="Uma pergunta do relatório de fim de turno"></a><br><sub>▶ Turno 2: manifestos que mentem e o relatório</sub></td>
<td align="center"><a href="docs/media/videos/video-20261224-212904.mp4"><img src="docs/media/images/shift-4-memo.png" alt="O memorando do turno 4"></a><br><sub>▶ Turno 4: a balança e as mensagens humanas</sub></td>
</tr>
</table>

## Requisitos

O jogo de desktop só precisa do [.NET 10 SDK](https://dotnet.microsoft.com/download). As outras
versões são opcionais:

| Versão | Projeto | MonoGame | O que instalar além do .NET |
|---|---|---|---|
| Desktop (Windows, Linux, macOS) | `src/GalacticBorderControl` | DesktopGL 3.8.6.1 | Nada |
| Navegador | `src/GalacticBorderControl.Web` | WebGL2 3.8.7-preview.1 (uma prévia) | Workload `wasm-tools` |
| Android 9 ou mais novo | `src/GalacticBorderControl.Android` | Android 3.8.6.1 | Workload `android`, Android SDK e um JDK |

Os comandos estão em [Gerar as versões de navegador e Android](docs/03-how-to/README.pt-BR.md#gerar-as-versões-de-navegador-e-android).

## Executar

```bash
dotnet run --project src/GalacticBorderControl
dotnet test
```

O primeiro build restaura as ferramentas de conteúdo do MonoGame e compila as fontes.

## Como jogar

| | Teclado | Mouse | Gamepad | Toque |
|---|---|---|---|---|
| Botões 1, 2, 3 | 1, 2, 3 | Clique | A, X, B | Toque |
| Escanear | Espaço ou 4 | Clique | Y | Toque |
| Guardar uma notificação | Enter ou Espaço | Clique | A | Toque em qualquer lugar |
| Ampliar a caixa, o manifesto ou o protocolo | | | | Segure o dedo sobre ele |
| Menus | Setas, Enter, Esc | Passar, clicar, roda | Direcional, A, B | Direcional, **OK** e **X** na tela |
| Pausa | Esc | | Start | Botão no canto superior direito |
| Tela cheia | F11 ou Alt+Enter | | | |
| Captura de tela | F2 | | | |
| Gravar vídeo (precisa do ffmpeg) | F3 | | | |

Todos os dispositivos funcionam ao mesmo tempo. O relógio não para enquanto um painel está ampliado;
deslize o dedo para descobrir o texto e levante-o para fechar o painel.

1. **Contrabando?** Confisque. Nada vence esta regra.
2. **Qualquer outro problema?** Devolva a nave.
3. **Tudo em ordem?** Aprove.

As regras do dia ficam sempre no lado direito da tela. Você perde se a contaminação chegar a 100 ou
se a confiança do Comando chegar a 0.

Em builds Debug, **F9** conclui e **F10** faz fracassar o turno atual.

## Aprenda com o código

| Capítulo | O que você vai aprender |
|---|---|
| [1. Arquitetura](docs/01-architecture/README.pt-BR.md) | Camadas, a regra "o Core não conhece o MonoGame", padrões, saves |
| [2. O turno e suas regras](docs/02-shift-and-rules/README.pt-BR.md) | Um regulamento como função pura, geração de desafios justos, uma máquina de estados |
| [3. Receitas](docs/03-how-to/README.pt-BR.md) | Adicionar item, regra, incidente, melhoria, idioma; capturas; versões |
| [4. A carreira](docs/04-career/README.pt-BR.md) | Ensinar uma regra por vez, economia, balanceamento por simulação |
| [5. Áudio](docs/05-audio/README.pt-BR.md) | Sons e música sem arquivos |

## Contribuições e licença

Contribuições são bem-vindas: veja [CONTRIBUTING](CONTRIBUTING.pt-BR.md). O código está sob a
[Licença MIT](LICENSE).

## Créditos

Conceito original:
[Galactic Border Control: Human Quarantine](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/galactic-border-control-human-quarantine),
do repositório [project-ideas](https://github.com/cpzjunior/project-ideas).

Fontes: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) e Anonymous Pro (Mark
Simonson), ambas sob a SIL Open Font License (veja `src/GalacticBorderControl/Content/Fonts`).
Música e efeitos sonoros: originais, gerados pelo código do jogo.
