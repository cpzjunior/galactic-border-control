| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 1. Arquitetura

Este capítulo explica **como o código está organizado e por quê**.

## A regra principal: o Core não conhece o MonoGame

```mermaid
flowchart TD
    Program --> Game[GalacticBorderControlGame]
    Game -->|cria| Services[GameServices]
    Game --> Scenes
    Scenes --> UI
    Scenes --> Rendering
    Scenes --> Input
    Scenes --> Audio
    Scenes --> Localization
    Scenes --> Settings
    Scenes --> Core
    Rendering --> Core
    UI --> Core
    Input --> Core
    Settings --> Core
    subgraph Core [Core: C# puro, sem MonoGame]
        Shift
        Inspector
        CargoGenerator
        SimulatedOfficer
        Career
        EventBus
    end
```

Tudo em `Core/` é C# puro. As setas só apontam **para dentro** do Core, nunca para fora.

- **Testável.** Um turno inteiro roda em um teste unitário, em milissegundos, sem janela.
- **Reutilizável.** Carreira e plantão livre usam o mesmo `Shift`; só o `ShiftRules` muda.
- **Simulável.** A dificuldade foi ajustada com milhares de turnos simulados
  ([capítulo 4](../04-career/README.pt-BR.md#balanceamento-por-simulação)).

## Pasta por pasta

| Pasta | O que fica lá | Equivalente em um sistema de negócio |
|---|---|---|
| `Core/` | Itens, cargas, protocolo, inspetor, gerador, turno, incidentes, relatórios | Domínio |
| `Core/Controllers/` | O comando do oficial, a interface de controle, o oficial simulado | Serviços de domínio |
| `Core/Career/` | Catálogo de turnos, melhorias, progresso e finais da carreira | Domínio (outro agregado) |
| `Core/Events/` | O barramento de eventos e os eventos do turno | Eventos de domínio |
| `Scenes/` | Uma classe por tela, a máquina de estados das cenas, o HUD | Aplicação / controllers |
| `UI/` | O widget `Menu` e o `DeskLayout` | Componentes de interface |
| `Rendering/` | Primitivas, texto, temas, arte dos itens e da estação, capturas | Infraestrutura (saída) |
| `Input/` | Teclado, mouse, gamepad, toque e o oficial humano | Infraestrutura (entrada) |
| `Platform/` | O que muda entre desktop, navegador e celular | Adaptadores |
| `Audio/`, `Audio/Music/` | Sons e música sintetizados no código | Infraestrutura |
| `Localization/` | Traduções de `Content/Lang/*.json` | Infraestrutura |
| `Settings/` | Preferências e saves em JSON | Infraestrutura (persistência) |
| `GalacticBorderControlGame.cs` | Cria e conecta tudo | Raiz de composição |

Existe um único projeto de jogo: as camadas são pastas e namespaces, não assemblies. Para um jogo
deste tamanho isso basta e mantém o build simples.

## Um quadro, da tecla à tela

1. `InputState` tira uma foto de teclado, mouse, gamepad e dedos.
2. `DeskController` a transforma em um `OfficerCommand` ("botão 2", "escanear", "confirmar").
3. `Shift.Update` aplica o comando, muda de fase e **publica eventos**.
4. `ShiftScene` ouve os eventos e toca sons ou mostra um aviso curto.
5. `ShiftHud` lê o turno e o desenha. Ele nunca altera nada.

O oficial simulado substitui só o passo 2. Esse é todo o truque por trás dos testes de
balanceamento.

## O layout em um só lugar

`UI/DeskLayout.cs` guarda os retângulos da mesa. O HUD desenha com eles e o mouse clica neles.
Assim, um botão não pode ser desenhado em um lugar e pressionado em outro.

`UI/TextLayout.cs` faz o mesmo com os textos: cada `TextBox` diz a fonte, a largura, a altura e o
tamanho de um texto. As cenas desenham com essas caixas, e `TextFitTests` mede os cinco idiomas
nelas com as fontes reais. A primeira execução achou linhas de menu em espanhol e italiano em que
rótulo e valor se sobrepunham: ninguém tinha visto isso nas capturas de tela.

## Um jogo, várias plataformas

`Platform/IGamePlatform.cs` lista tudo o que muda entre os sistemas: onde ficam os saves, se o
jogo pode fechar, como se digita um número em um celular. As cenas fazem perguntas
("posso sair?") e nunca verificam em que sistema estão.

| Projeto | Classe de plataforma | Saves | Fica de fora |
|---|---|---|---|
| `src/GalacticBorderControl` | `DesktopPlatform` | Arquivos | — |
| `src/GalacticBorderControl.Web` | `WebPlatform` | `localStorage` do navegador | Capturas, "Sair" |
| `src/GalacticBorderControl.Android` | `AndroidPlatform` | Arquivos do aplicativo | Capturas, opções de janela |

Os projetos web e Android incluem os arquivos do projeto de desktop, em vez de referenciar uma
biblioteca, porque cada um compila com um pacote diferente do MonoGame.

### Documentos pequenos em uma tela pequena

Os botões da mesa já eram grandes o bastante para um dedo. Os papéis não: em um celular, as letras são
minúsculas. `Input/PanelLens.cs` amplia um painel enquanto um dedo o segura. Três decisões importam:

- **Os papéis são diagramados de novo, mais largos.** Uma folha alta cresce pouco em uma tela larga, então
  o manifesto ganha duas colunas e o protocolo, linhas mais longas. `ShiftHud` usa os mesmos métodos nos
  dois tamanhos.
- **O relógio continua correndo**, ou a lupa seria tempo de inspeção de graça.
- **Os carimbos ficam bloqueados enquanto isso**, porque o painel ampliado os cobre e um carimbo não pode
  ser desfeito.

## Três saves, um armazenamento

`Settings/JsonFileStore<T>` salva qualquer objeto como JSON e o corrige ao carregar: um arquivo quebrado vira um objeto novo, nunca um travamento.

| Arquivo | Classe | Conteúdo |
|---|---|---|
| `settings.json` | `GameSettings` | Preferências e últimas escolhas do plantão livre |
| `career.json` | `CareerProgress` | Seed, próximo turno, medidores, melhorias, conceitos |
| `records.json` | `DutyRecords` | Melhor pontuação para cada número de regras |

`Settings/SaveFolder.cs` procura uma pasta que realmente aceite arquivos, nesta ordem:

1. a pasta de dados de aplicativos do sistema, criada se não existir;
2. a pasta do usuário;
3. a pasta temporária, com um aviso na tela, porque o sistema pode apagá-la.

O primeiro passo não basta. Em uma pasta de usuário do Linux sem `~/.config`, o .NET devolve um
**texto vazio** em vez de um erro, e texto vazio mais nome de arquivo significa "de onde o jogo foi
aberto".

## Padrões, e onde encontrá-los

| Padrão | Onde | Em uma frase |
|---|---|---|
| Máquina de estados | `SceneManager`, `Shift` (`ShiftPhase`) | Um estado por vez; transições explícitas |
| Observer / barramento de eventos | `Core/Events/` | Quem publica não conhece quem ouve |
| Strategy | `IOfficerController`: humano, simulado | Mesma interface, cérebros trocáveis |
| Command | `OfficerCommand` | O controle diz o que quer; o turno decide o que é permitido |
| Função pura | `Inspector.Judge` | O regulamento fica em um só lugar, sem estado |
| Records e `with` | `Cargo`, `ShiftRules`, `Verdict` | Dados imutáveis, alterados por cópia |
| Regras como dados | `ItemCatalog`, `ShiftCatalog`, `UpgradeCatalog`, `IncidentCatalog` | Uma variação nova é uma linha nova, não um `if` novo |
| Aleatoriedade com seed | `Shift`, `CargoGenerator` | Mesma seed, mesmo turno |
| Raiz de composição | `GalacticBorderControlGame.LoadContent` | Todos os serviços são criados em um lugar |

## Regras de qualidade garantidas pelo build

- **Avisos são erros** (`TreatWarningsAsErrors`).
- **Sem usings implícitos**: cada arquivo lista o que usa.
- **Tipos de referência anuláveis**: o compilador aponta possíveis `null`s.
- **Documentação XML obrigatória**: um membro público sem `/// <summary>` quebra o build
  (aviso `CS1591`).

Próximo: [2. O turno e suas regras](../02-shift-and-rules/README.pt-BR.md)
