| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 4. The career

## One new rule per shift

| Shift | New rule | Also new |
|---|---|---|
| 1. First Day | Alien technology to Earth is confiscated | |
| 2. Creative Writing | The item must be the declared one | The report |
| 3. Cultural Exchange | Violent culture from Earth is confiscated | Ships leaving Earth, human messages |
| 4. Heavy Thoughts | The weight must match | Incidents |
| 5. False Bottom | Hidden contraband | The scanner |
| 6. Signed and Sealed | The seal must match | |
| 7. Diplomatic Incident | A port under embargo | |
| 8. Where Are You From? | The port must match | |
| 9. Very Important Cargo | Diplomats are forgiven | |
| 10. The Audit | A banned item | |

Shift N uses the first N values of `ProtocolRule`. The screen follows: the seal appears on the
manifest only in shift 6, when it starts to matter. A beginner never sees a field and wonders
whether it is important.

Watch three steps of that path:

- ▶ [Shift 1](../media/videos/video-20261224-212504.mp4): one rule and only the declared item to look at.
- ▶ [Shift 2](../media/videos/video-20261224-212546.mp4): the manifest may lie, and the report appears.
- ▶ [Shift 4](../media/videos/video-20261224-212904.mp4): the weight appears on the manifest and on the scale.

Shift 9 is the twist: after eight shifts of learning to say no, one rule says yes.

## What carries over

Credits, trust and contamination follow the player. Two things soften that:

- after each shift contamination is **halved**, and trust is raised to at least **45**;
- a failed shift changes **nothing**. The player tries again with the same meters.

Without them, one bad day would make the next one worse, and the career would be lost long
before the game says so.

A retry uses a new seed (`Attempt` is part of it), so it is a new day and not a memory test.

## The save is small

`career.json` stores the **start** of the next shift: seed, shift number, attempt, meters,
upgrades and grades. Everything else is generated again. Leaving in the middle of a shift simply
starts it over.

## Upgrades

| Upgrade | Prices | From shift | Effect per level |
|---|---|---|---|
| Stronger coffee | 60, 110 | 2 | +20 seconds |
| Cheap lawyer | 90, 150 | 2 | −1 trust lost per wrong stamp |
| Smart scale | 120 | 4 | Wrong weights in red |
| Bigger battery | 70, 120 | 5 | +25 energy |
| Clean lens | 80, 130 | 5 | −5 energy per scan |
| Seal lamp | 140 | 6 | Wrong seals in red |

Everything costs 1,070 credits, a little more than a very good career earns. The player has to
choose, and choosing is the fun part.

## Balance by simulation

`SimulatedOfficer` plays without a screen. It knows all the rules, but overlooks each problem
with some probability, which is how people fail at this job. A longer rulebook is harder to
remember, so it misses 6% more for each extra rule.

Shifts completed, out of 400 per cell, without upgrades, starting with 60 trust and 15
contamination:

| Shift | Weak | Medium | Strong |
|---|---|---|---|
| 1 | 100% | 100% | 100% |
| 4 | 99.8% | 100% | 100% |
| 5 | 94.5% | 99.8% | 100% |
| 6 | 85.3% | 99.5% | 100% |
| 7 | 79.8% | 97.3% | 100% |
| 8 | 67.3% | 97.8% | 100% |
| 9 | 60.0% | 93.0% | 99.8% |
| 10 | 29.0% | 90.3% | 99.5% |

In whole careers (200 per profile, buying upgrades), the weak officer plays 13.8 shifts to finish
the ten, and the others about 10. The ending separates them: the best one goes to 178 of 200
strong careers, 81 of 200 medium ones and none of the weak ones.

Shift 10 is a cliff for the weak officer on purpose: it is the final exam.

Simulated officers are not people. They say whether the curve has the right shape, not whether
the game is fun. `BalanceTests` keeps the shape with wide limits: the curve goes down, penalties
never get softer and, from shift 6 on, skill makes a visible difference. It also checks that a lazy
strategy, approving everything, stops working by shift 5.

## The endings

| Final trust | Final contamination | Ending |
|---|---|---|
| 80 or more | 20 or less | Officer of the Eon |
| 50 or more | 50 or less | Acceptable Statistics |
| anything else | | Human Sympathizer |

Next: [5. Audio](../05-audio/README.md)
