Career shift N uses the first N `ProtocolRule` values: AlienTech, ItemMatches (plus the report), ViolentCulture (plus outbound ships and messages), WeightMatches (plus incidents), HiddenContraband (plus the scanner), SealMatches, Embargo, PortMatches, DiplomaticPouch, BannedItem. The HUD shows a field only when its rule is active.

Carry-over: credits, trust and contamination; after a completed shift contamination is halved and trust raised to at least 45; a failed shift changes only `Attempt`, which changes the seed. The save stores the start of the next shift; everything else is regenerated.

Upgrades (prices; first shift; effect per level): Coffee 60, 110; 2; +20 s. Lawyer 90, 150; 2; -1 trust penalty. SmartScale 120; 4; marks weights. Battery 70, 120; 5; +25 energy. Lens 80, 130; 5; -5 scan cost. SealLamp 140; 6; marks seals. Total 1,070 credits, slightly above the income of a very good career.

Simulation (`SimulatedOfficer`, 400 shifts per cell, no upgrades, 60 trust, 15 contamination), completed weak / medium / strong: shift 1 100/100/100%, shift 5 94.5/99.8/100%, shift 6 85.3/99.5/100%, shift 7 79.8/97.3/100%, shift 8 67.3/97.8/100%, shift 9 60.0/93.0/99.8%, shift 10 29.0/90.3/99.5%. Misses grow 6% per extra rule. Whole careers take 13.8 / 10.1 / 10.0 shifts. `BalanceTests` guards the curve (going down, penalties never softer, skill visible from shift 6) and checks that approving everything fails by shift 5.

Endings: Exemplary (trust 80+, contamination 20 or less), Adequate (50+, 50 or less), Suspicious otherwise.

Gameplay videos of the progression: shift 1 `../media/videos/video-20261224-212504.mp4`, shift 2 `../media/videos/video-20261224-212546.mp4`, shift 4 `../media/videos/video-20261224-212904.mp4`.
