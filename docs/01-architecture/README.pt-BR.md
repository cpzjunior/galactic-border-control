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
| `Input/` | Teclado, mouse, gamepad e o oficial humano | Infraestrutura (entrada) |
| `Audio/`, `Audio/Music/` | Sons e música sintetizados no código | Infraestrutura |
| `Localization/` | Traduções de `Content/Lang/*.json` | Infraestrutura |
| `Settings/` | Preferências e saves em JSON | Infraestrutura (persistência) |
| `GalacticBorderControlGame.cs` | Cria e conecta tudo | Raiz de composição |

Existe um único projeto de jogo: as camadas são pastas e namespaces, não assemblies. Para um jogo
deste tamanho isso basta e mantém o build simples.

## Um quadro, da tecla à tela

1. `InputState` tira uma foto de teclado, mouse e gamepad.
2. `DeskController` a transforma em um `OfficerCommand` ("botão 2", "escanear", "confirmar").
3. `Shift.Update` aplica o comando, muda de fase e **publica eventos**.
4. `ShiftScene` ouve os eventos e toca sons ou mostra um aviso curto.
5. `ShiftHud` lê o turno e o desenha. Ele nunca altera nada.

O oficial simulado substitui só o passo 2. Esse é todo o truque por trás dos testes de
balanceamento.

## O layout em um só lugar

`UI/DeskLayout.cs` guarda os retângulos da mesa. O HUD desenha com eles e o mouse clica neles.
Assim, um botão não pode ser desenhado em um lugar e pressionado em outro.

## Três saves, um armazenamento

`Settings/JsonFileStore<T>` salva qualquer objeto como JSON na pasta de dados do usuário e o corrige
ao carregar: um arquivo quebrado vira um objeto novo, nunca um travamento.

| Arquivo | Classe | Conteúdo |
|---|---|---|
| `settings.json` | `GameSettings` | Preferências e últimas escolhas do plantão livre |
| `career.json` | `CareerProgress` | Seed, próximo turno, medidores, melhorias, conceitos |
| `records.json` | `DutyRecords` | Melhor pontuação para cada número de regras |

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
