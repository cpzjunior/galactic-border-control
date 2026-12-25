A `Cargo` holds claims (`Declared`, a `Manifest`) and facts (`VisibleItem`, `CratePort`, `ScaleKg`, `CrateSeal`, `HiddenItem`). `Inspector.Judge` returns a `Verdict(Decision, Reason)`: contraband first (alien technology to Earth, violent culture from Earth, hidden items), then diplomatic forgiveness, then paperwork problems in the order BannedItem, Embargo, ItemMatches, PortMatches, WeightMatches, SealMatches, otherwise Approve. Rules not in force are never broken.

`CargoGenerator.PlanFaults` decides one fault or none per ship before ships exist; the first ship is clean and the newest rule appears at least twice, once among the first three ships. `Create` breaks a clean cargo with exactly that fault. Weight gaps are 20% to 45% and at least 3 kg; seals avoid look-alike characters; hidden contraband always makes the crate overweight. Before `ItemMatches` is active, contraband is declared honestly.

Scanner: 100 energy, 25 per scan, 8 back per ship, one scan per ship. Phases: Arriving, Inspecting, Approved or Citation, Transmission, Incident, Report, Finished. The clock runs only in Inspecting, Transmission and Incident. When it expires, waiting ships cost half of the wrong-stamp penalty each and the report starts.

Effects: right stamp +8 credits and +2 trust (right confiscation also -2 contamination); wrong stamp -5 to -20 trust by shift; approved contraband also +12 to +48 contamination; right message or report answer +6 credits and +1 trust. Failure at contamination 100 (checked first) or trust 0. Incident effects are shown before choosing; without a clock, seconds become credits one for one; if neither choice is affordable, both are allowed.

One `Random(seed)` per shift feeds protocol, ships, messages, incidents and report, so a seed replays everything.

Media: citation `../media/images/citation.png`, false bottom (16 kg declared, 19 kg measured) `../media/images/false-bottom.png`, incident `../media/images/incident.png`, shift 2 gameplay `../media/videos/video-20261224-212546.mp4`.
