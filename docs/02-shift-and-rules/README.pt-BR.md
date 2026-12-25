| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 2. O turno e suas regras

Um jogo de inspeção não tem gravidade nem colisões. A "física" dele são as **regras**: elas precisam
ser claras, completas e dar sempre a mesma resposta.

## Uma carga são alegações ao lado de fatos

```csharp
public sealed record Manifest(ItemKind Item, string Port, int WeightKg, string Seal, bool Diplomatic);

public sealed record Cargo(
    string Ship, CargoDirection Direction, Manifest Declared,   // as alegações
    ItemKind VisibleItem, string CratePort, int ScaleKg,        // os fatos
    string CrateSeal, ItemKind? HiddenItem, ...);
```

O jogador compara os dois. O código também.

## Um regulamento, uma função pura

`Inspector.Judge(cargo, protocol)` devolve o carimbo certo e a regra que o explica:

1. **Contrabando** (visível, depois escondido): confiscar. Nada vence esta regra.
2. **Carga diplomática** com problema de papelada: aprovar mesmo assim.
3. **Qualquer problema de papelada**: devolver.
4. Nos outros casos: aprovar.

O turno, as notificações, os oficiais simulados e os testes perguntam a esta função. Se a regra
morasse em dois lugares, cedo ou tarde a notificação discordaria do carimbo.

Três carimbos são mais interessantes que dois porque há duas formas de errar. Devolver contrabando é
um erro, mas inofensivo. Deixá-lo passar é um **vazamento**: também aumenta a contaminação.

![Uma notificação: o motivo e o carimbo esperado](../media/images/citation.png)

Uma notificação mostra as duas partes do veredito: o motivo e o carimbo esperado.

## Gere a resposta primeiro

Uma carga aleatória poderia ser ambígua. O gerador trabalha ao contrário:

1. planeja os defeitos do turno inteiro (`PlanFaults`), antes de existir qualquer nave;
2. cria uma carga perfeitamente limpa;
3. aplica o único defeito planejado.

Assim, a resposta certa é conhecida desde o início. O teste
`The_planned_fault_is_always_the_one_the_inspector_finds` gera 60.000 naves (10 níveis, 300 seeds,
20 naves cada) e confere se o `Inspector` encontra exatamente a regra planejada.

O plano também ensina: a primeira nave é sempre limpa, e a regra mais nova aparece pelo menos duas
vezes, uma delas entre as três primeiras naves.

Detalhes de justiça que vale copiar:

- pesos errados diferem de 20% a 45%, e nunca menos de 3 kg;
- os lacres evitam caracteres parecidos (0 e O, 1 e I, 5 e S, 8 e B);
- contrabando escondido sempre deixa a caixa **mais pesada**: sempre existe uma pista.

## O scanner é uma decisão, não uma formalidade

Um escaneamento custa 25 de 100 de energia, e cada nave devolve 8. Em um turno de 12 naves são
100 + 12 × 8 = 196 de energia, ou 7 escaneamentos. Escanear tudo é impossível, então o jogador
precisa da pista: só vale a pena nas caixas com peso a mais.

![A balança mostra 19 kg, o manifesto 16 kg, e o scanner acha uma torradeira](../media/images/false-bottom.png)

Aqui o manifesto diz 16 kg e a balança diz 19 kg. O escaneamento explica a diferença.

## As fases de um turno

```mermaid
stateDiagram-v2
    [*] --> Arriving
    Arriving --> Inspecting
    Inspecting --> Approved: carimbo certo
    Inspecting --> Citation: carimbo errado
    Approved --> Next
    Citation --> Next: confirmar
    Transmission --> Next: classificada
    Incident --> Next: resolvido
    state Next <<choice>>
    Next --> Arriving: nave
    Next --> Transmission: mensagem
    Next --> Incident: incidente
    Next --> Report: acabou a fila ou o tempo
    Report --> [*]
```

O relógio só corre enquanto o jogador pensa (`Inspecting`, `Transmission`, `Incident`). Ler uma
notificação é aprender, e aprender não deveria custar tempo.

Todas as fases usam os mesmos três botões. O `OfficerCommand` leva só um número; a fase decide se
"2" significa *confiscar*, *suspeita* ou a segunda resposta.

▶ [Vídeo do turno 2](../media/videos/video-20261224-212546.mp4): carimbos certos e errados, uma notificação e o relatório final.

## Consequências

| Evento | Efeito |
|---|---|
| Carimbo certo | +8 créditos, +2 confiança; um confisco certo também tira 2 de contaminação |
| Carimbo errado | −5 a −20 de confiança, conforme o turno |
| Vazamento | também +12 a +48 de contaminação |
| Nave sem atendimento quando o tempo acaba | metade da punição do carimbo errado |
| Mensagem ou resposta do relatório certa | +6 créditos, +1 confiança |

O turno fracassa quando a contaminação chega a 100 ou a confiança chega a 0.

Os incidentes mostram o preço **antes** da escolha. Um efeito escondido seria loteria; um efeito
visível é gerenciamento. Sem relógio, preços em segundos viram créditos, um por um; senão, a escolha
lenta seria de graça.

![Um incidente: cada botão mostra o preço](../media/images/incident.png)

## Seeds

`new Random(seed)` é criado uma vez por turno e alimenta tudo. A mesma seed gera as mesmas naves,
mensagens, incidentes e perguntas. Por isso o plantão livre oferece um campo de seed ("Semente" no
jogo) para repetir um turno ou desafiar um amigo, e os testes conseguem repetir uma situação exata.

Próximo: [3. Receitas](../03-how-to/README.pt-BR.md)
