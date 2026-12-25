| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 2. The shift and its rules

An inspection game has no gravity and no collisions. Its "physics" are **rules**: they must
be clear, complete and always give the same answer.

## A cargo is claims next to facts

```csharp
public sealed record Manifest(ItemKind Item, string Port, int WeightKg, string Seal, bool Diplomatic);

public sealed record Cargo(
    string Ship, CargoDirection Direction, Manifest Declared,   // the claims
    ItemKind VisibleItem, string CratePort, int ScaleKg,        // the facts
    string CrateSeal, ItemKind? HiddenItem, ...);
```

The player compares both. So does the code.

## One rulebook, one pure function

`Inspector.Judge(cargo, protocol)` returns the right stamp and the rule that explains it:

1. **Contraband** (visible, then hidden): confiscate. Nothing beats it.
2. **Diplomatic cargo** with a paperwork problem: approve anyway.
3. **Any paperwork problem**: return.
4. Otherwise: approve.

The shift, the citations, the simulated officers and the tests all ask this function. If the
rule lived in two places, sooner or later the citation would disagree with the stamp.

Three stamps are more interesting than two because there are two ways to be wrong. Sending
contraband back is a mistake, but a harmless one. Letting it through is a **leak**: it also
raises contamination.

![A citation: the reason and the expected stamp](../media/images/citation.png)

A citation shows both parts of the verdict: the reason and the expected stamp.

## Generate the answer first

A random cargo could be ambiguous. The generator works the other way around:

1. plan the faults of the whole shift (`PlanFaults`), before any ship exists;
2. create a perfectly clean cargo;
3. apply the one planned fault.

So the right answer is known from the start. The test
`The_planned_fault_is_always_the_one_the_inspector_finds` generates 60,000 ships (10 levels,
300 seeds, 20 ships each) and checks that `Inspector` finds exactly the planned rule.

The plan also teaches: the first ship is always clean, and the newest rule appears at least
twice, once among the first three ships.

Fairness details worth copying:

- wrong weights differ by 20% to 45%, and never by less than 3 kg;
- seals avoid characters that look alike (0 and O, 1 and I, 5 and S, 8 and B);
- hidden contraband always makes the crate **overweight**: there is always a clue.

## The scanner is a decision, not a formality

A scan costs 25 of 100 energy and each ship gives 8 back. In a 12-ship shift that is
100 + 12 × 8 = 196 energy, or 7 scans. Scanning everything is impossible, so the player needs
the clue: only overweight crates are worth it.

![The scale shows 19 kg, the manifest 16 kg, and the scanner finds a toaster](../media/images/false-bottom.png)

Here the manifest says 16 kg and the scale says 19 kg. The scan explains the difference.

## The phases of a shift

```mermaid
stateDiagram-v2
    [*] --> Arriving
    Arriving --> Inspecting
    Inspecting --> Approved: right stamp
    Inspecting --> Citation: wrong stamp
    Approved --> Next
    Citation --> Next: confirm
    Transmission --> Next: classified
    Incident --> Next: solved
    state Next <<choice>>
    Next --> Arriving: ship
    Next --> Transmission: message
    Next --> Incident: incident
    Next --> Report: nothing left, or time is up
    Report --> [*]
```

The clock runs only while the player is thinking (`Inspecting`, `Transmission`, `Incident`).
Reading a citation is learning, and learning should not cost time.

Every phase uses the same three buttons. `OfficerCommand` carries only a number; the phase
decides whether "2" means *confiscate*, *suspicious* or the second answer.

▶ [Video of shift 2](../media/videos/video-20261224-212546.mp4): right and wrong stamps, a citation and the final report.

## Consequences

| Event | Effect |
|---|---|
| Right stamp | +8 credits, +2 trust; a right confiscation also removes 2 contamination |
| Wrong stamp | −5 to −20 trust, depending on the shift |
| Leak | also +12 to +48 contamination |
| Ship left waiting when the clock ends | half of the wrong-stamp penalty |
| Right message or report answer | +6 credits, +1 trust |

The shift fails when contamination reaches 100 or trust reaches 0.

Incidents show their price **before** the choice. A hidden effect would be a lottery; a visible
one is management. Without a clock, prices in seconds become credits, one for one; otherwise
the slow choice would be free.

![An incident: each button shows its price](../media/images/incident.png)

## Seeds

`new Random(seed)` is created once per shift and feeds everything. The same seed gives the same
ships, messages, incidents and questions. That is why free duty can offer a seed field to repeat
a shift or challenge a friend, and why tests can replay an exact situation.

Next: [3. How-to recipes](../03-how-to/README.md)
