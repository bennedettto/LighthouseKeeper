# LIGHTHOUSE KEEPER

## High Concept
Lighthouse Keeper is a 5–7 hour first-person systemic horror game in Unity. You are the relief keeper on Black Harbour Isle in November 1931. For seven storm nights you keep the light burning because it holds Them back. Slowly you learn the light is not a shield. It is an eye, and something under the sea is using it to look at the world.
**One-line pitch**: Keep the light on to survive tonight. Learn that every hour it burns brings the end closer. Decide what to do with it.

**Locked decisions**
These resolve the open items in the original notes. Each can be revisited, but the rest of this document assumes them.

|Topic|Decision|Why|
|---|---|---|
|Length|7 nights, 5–7 hours total|Gives room for a slow twist; each night ≈ 45–55 min real time|
|Perspective|First person, no HUD, diegetic UI|Physical gauges and the logbook carry information|
|Combat|None. Defensive tools only|Helpless is not the same as powerless|
|Death|None. Capture leaves you alive but changed|Keeps momentum; the island keeps going|
|Who are "They"?|The Drowned: islanders taken in the last Rising, 60 years ago|They fear the beam because it is Ydris's gaze. They are not hunting you; they are hiding you|
|Ydris|An ancient sleeper that sees through light on water|The lighthouse lens is its eye. Light feeds its waking|
|Player motivation after the twist|Escape vs. the mainland town of Saltmere vs. ending it|Darkness here may send Ydris's gaze to the town's lights|
|Escape|Relief boat Providence arrives on Night 7, or a repaired boat|Only the boat needs the light to find you|
|Radio|Yes. Mae Linton at Saltmere wireless station|A human voice, a motivation, and a source of doubt|

## Pillars
1.  The light keeps you safe, but using it brings a greater danger closer. The lighthouse is the centre of every system. Light is safety now and catastrophe later. Every system must reinforce that contradiction.
2.  The storm is a system, not decoration. Weather is predictable enough to exploit. Thunder means sprint; a falling barometer means get inside.
3.  You are never powerless, only choosing which problem to create. Every tool solves one danger by causing another.
4.  The job is the horror. Mundane keeper routines are the delivery channel for dread. The player masters the island while losing faith in what it is.
5.  Always leave doubt. Every supernatural reading has a plausible natural one. The player suspects the truth; the game never states it outright.

## Further documents

- [docs/story.md](docs/story.md): world, history, characters and the story arc
- [docs/campaign.md](docs/campaign.md): night-by-night plan, branching and endings
- [docs/art-and-audio.md](docs/art-and-audio.md): visual and audio direction
- [docs/production.md](docs/production.md): production priorities, content budget, risks and open questions
- [docs/terrain.md](docs/terrain.md): island layout and spatial reference

## Core Gameplay Loops
The game runs on three nested loops. The verbs stay the same all game; what changes is what the player believes they are doing.

Each night loops around one decision: how to set the light

```
Day: prepare → Dusk: start-up → Set the light → Expedition
  ↑                                |       ↑           |
  |                                ↓       |           ↓
Dawn: log         What the light costs     └-- Return, refuel
  ↑                                                    |
  └----------------------------------------------------┘
```

Light's cost: 
- beam on the sea: Regard rises
- Seaward dark: Saltmere Toll rises

The beam setting is the hub of every night. Each expedition returns the player to it, and every hour it stays set has a cost.

### Moment to moment (30 s – 2 min)

Read the environment, then move. Listen for the generator and the Drowned, watch the barometer and the beam's sweep, and choose a path, a tool and a pace.
- Wait for the beam to pass, then move in its wake.
- Sprint on the thunderclap; freeze in a Lull.
- Use a flare to break a chase, knowing it draws Lampwights.
- Bar a door, pull up a ladder, take the long route through the dark tunnel.

### The night (≈ 36 min)
1.  Dusk start-up: start the generator, clean the lens, light the lamp, test the foghorn, log the weather.
2.  Set the light: intensity, Sweep or Hold, which sectors to shutter. This decides where the player is safe, how much fuel burns and how much Regard or Toll accrues.
3.  Expedition: a planned trip for fuel, parts or story, timed against the tide and weather.
4.  Return and refuel: pump fuel, restart breakers, adjust the light.
5.  Watch duties: the 03:00 ship count, radio, barometer.
6.  Repeat 2–5 until dawn log at 09:00.

### Clock
- One clock speed for day and night: one in-game hour ≈ 2 real minutes. A full day–night cycle is ≈ 48 real minutes.
- Day phase: 09:00 to 15:00, ≈ 12 real minutes (a quarter of the cycle). Short, cold, dark and miserable, but clearly lighter than night. Drowned are dormant except in the tunnels; preparation and safe exploration.
- Night phase: 15:00 to 09:00, ≈ 36 real minutes (three quarters of the cycle). Dusk start-up at 15:00, dawn log at 09:00.
- Day 1 is shorter: the Providence lands Wren at the Landing at 12:00.

### The campaign (7 nights)
Each night adds a mechanic, a region and a story beat, and permanently changes the island (see [docs/campaign.md](docs/campaign.md)). Shortcuts reduce travel cost while new threats raise it, so the island stays tense but feels mastered.

### How the loop changes after the twist
| Phase | Why the player sets the light | Typical setting |
|---|---|---|
| Nights 1–3 | Survival: the beam keeps Them away | Full, Sweep, all open |
| Nights 4–5 | Doubt: is the light the danger? | Experiments: Low, shuttered seaward sectors, deliberate darkness |
| Nights 6–7 | Intent: the light as a tool for a plan | Hold on the Sounding, total darkness, or Full to call the boat | 

The player's reason to keep the light on at the start is mechanical, not narrative: it protects routes, powers the radio and lift, and the relief boat needs it. Those reasons stay true after the twist, which is why turning it off stays a hard choice.

## The Lighthouse
The lighthouse is the player's base, their weapon, and the thing they are slowly learning to fear. It is controlled through four physical systems: power, the lamp, the beam, and the lens.

### Layout

| Level | Room | Key interactions |
|---|---|---|
| 6 | Gallery (outside, around the lantern) | Clean storm glass, repair shutters, observe the sea, Marrow's sounding line (Night 4+) |
| 5 | Lantern room | Lamp, Harrow Lens, rotation carriage, sector shutters (manual) |
| 4 | Watch room | Light Console, barometer, logbook desk, telescope, clockwork weights |
| 3 | Store room | Spare mantles, flares, paraffin, tools |
| 2 | Wireless room | Radio (broken until Night 3), foghorn controls, breaker board B |
| 1 | Engine house (attached at base) | Diesel generator, day tank with physical gauge, hand pump, breaker board A |
| n/a | Keeper's cottage (attached) | Bed, stove, Marrow's belongings, Corwen portrait |
| n/a | Cellar hatch (locked until Night 4) | Trust tunnels to the cistern |

### Power: generator and fuel
Fuel is the first resource the player thinks is scarce. It should create decisions, not a stopwatch.
- The generator runs from a 40 L day tank with a large brass gauge readable from across the engine house.
- Burn rate (working theory, to be playtested), in L per in-game hour while the generator runs:
  - Lamp: 2 at Full, 1 at Low, 0 at Dark.
  - Rotation motor: 2 while it turns (Sweep). Hold stops the motor and saves its fuel.
  - Auxiliaries (radio, lift, cottage lights, tower lights): a flat 0.5 if at least one has power. Only two auxiliaries can be switched on at a time.
  - Idle: 0.5 when nothing draws power, for example with the generator-building breaker off.
- A full tank therefore covers about 9 in-game hours (≈ 18 real minutes) at Full, Sweep, with auxiliaries. A typical expedition takes 3–5 in-game hours. A fully prepared lighthouse affords roughly two expeditions before refuelling.
- Refuelling: carry 10 L jerrycans (2 slots each, so up to 4 per bag; heavy, noisy) from the oil house or the wreck, then hand-pump into the day tank. Pumping takes ~20 seconds per can and is loud.
- Audio telegraphs: the engine note drops at 50%, starts missing beats at 25%, and coughs below 10%. Players should learn to hear the fuel level from outside. Reduced output makes the note waver.

### Generator start-up and upkeep
The generator has three chambers, each with a gauge: green band in the middle, amber either side, red at the ends.
- **Start:** hold the ignite switch. The three needles climb one after another; each chamber is lit when its needle reaches the green band and its lamp glows. Let go once all three are lit. Letting go early, or holding until a needle hits the top and vents, fails the start, and the player tries again. A calm player has about 1.7 s to let go and the whole start fits in 5 s. After a clean start, all three needles settle in the middle of the green band.
- **Stop:** an off switch.
- **Upkeep:** while it runs, each needle creeps slowly in its own direction (about 4 in-game hours from the middle of the band to amber, so a tended generator lasts an expedition). Holding a chamber's valve brings its needle back to the middle, where it stops; the needle then creeps off in a fresh direction. Any needle in amber gives *reduced output*: the beam reaches only 60% of its range. A needle at either end shuts the generator down.

### Breakers
- **Generator-building breaker (main):** on or off. Off: the generator idles and nothing has power.
- **Lighthouse breaker board** (first draft: one board): lamp, rotation motor, radio, lift, cottage lights, tower lights. At most two of the four auxiliaries can be on at a time; the third switch will not latch.
- **Lightning:** damaging strikes are rare, two in the whole game. One on the lighthouse burns out the rotation motor, which must be repaired (hold for a few seconds; needs tools). Without the motor the beam stays where it stopped, in Sweep and in Hold. One on the generator building trips the main breaker.

### Backup light
Not in the first draft: undecided whether it ships. The idea, if it returns: if power fails, the paraffin vapour burner and clockwork rotation can be brought up by hand. It takes about 90 seconds of interaction under pressure. The backup beam reaches 60% of the range and the clockwork must be rewound every 80 in-game minutes. It is the "old light", and Marrow's journal hints it feeds Ydris less.

### The Light Console
The player has far more control than on/off. The console in the watch room exposes three settings, mirrored by manual levers in the lantern room. The console and the shutters are mechanical and need no power.

| Control | Options | Effect on safety | Effect on Regard | Fuel |
|---------|---------|------------------|------------------|------|
| Intensity | Dark / Low / Full | Beam range 0 / 300 m / 800 m | 0 / ×0.5 / ×1 | Lamp 0 / 1 / 2 L/h |
|  Rotation | Sweep / Hold | Sweep: moving safe zone covers the whole island every 30 s. Hold: one sector permanently safe, others dark | Hold ×1.5 on the held sector | Sweep runs the rotation motor: +2 L/h |
| Shutters | Each of 8 sectors open or closed | Closed sector gets no beam: it becomes dangerous | Seaward sectors feed Regard; landward ones barely do | None |

The island sits west of the lighthouse. Sectors NE, E, SE and S face open sea and feed most Regard. W, NW and SW face the island and protect the player's routes. N faces the Sounding. This makes the key tactical question concrete: protect the island cheaply by shuttering the sea, and accept that ships — and the relief boat — cannot see you.

### The beam as a world object
- The rotating beam is a moving safe zone. A player trapped outside can wait for it to pass, then move in its wake.
- The Drowned in the beam are Repelled; they freeze, shield themselves and retreat to the dark.
- Some objects exist only while lit: the 1871 village, the causeway to the Sounding, ships that answer the light.
- From Night 3, the beam starts catching enormous silhouettes at the horizon.
- Fog scatters the beam: wider protection near the tower, shorter range, and a dramatic visible shaft.

### The Harrow Lens
The lens gathers soot and salt. Cleaning it is a daily duty that restores range. From Night 3 the residue changes: fine black scales, then something like frost that does not melt. A dirty lens reduces range and Regard together, giving players an early, deniable way to experiment with "less light".

### Regard
Regard is the hidden measure of Ydris's attention (0–100). It never appears as a number. Players read it through the world (see Ydris and Regard).

## Them: the Drowned
The Drowned follow readable rules. After any capture the player should be able to say exactly which mistake they made. They are never omniscient and never cheat.

### States

The labels are never shown. Each state has a distinct animation set and sound so players learn them by ear.

| State | Behaviour | Player-readable cue | Exits to |
|---|---|---|---|
| Unaware | Wanders a route, stands at the shoreline facing the sea | Low murmuring, slow wet footsteps | Suspicious on noise, movement or hand-lamp light in range |
| Suspicious | Stops, turns head toward the stimulus, moves to its last known position | Murmuring stops; a single click of the jaw | Hunting if it confirms the player; Unaware after 20 s | 
| Hunting | Moves in fast jerks when unobserved, slower when watched; pursues the last seen position | Pressure-tone in the audio, rasping breath, glass-scrape | Capture on contact; Suspicious if contact is lost for 15 s | 
| Repelled | Shields its face and retreats from the beam or a flare to the nearest dark | A shriek like a kettle; steam from its skin | Unaware once out of the light for 10 s | 

### Senses and rules the player learns
1.  They avoid the lighthouse beam. Direct beam light always forces Repelled.
2.  They notice sudden movement. Sprinting within 25 m in clear weather triggers Suspicious.
3.  They hear metal. Jerrycans, tools and ladders carry 30 m in calm weather, 10 m in a gale.
4.  Heavy rain halves their sight range. They lose track of you more easily.
5.  Lightning reveals them for half a second up to 50 m away.
6.  The hand lamp attracts some of them rather than repelling them.
7.  They will not enter the keeper's cottage while the stove is lit.

### Variants

| Variant | Introduced | Rule | Light reaction |
|---|---|---|---|
| Drowned (common) | Night 1 | Patrol shorelines and the village; good hearing | Fear the beam and flares |
| Lampwights | Night 2 | Drawn to small artificial light: hand lamp, lit windows, flares after they burn out | Repelled by the beam; attracted to the hand lamp |
| Stillmen | Night 5 | Only move while no light of any kind is on them. Freeze when lit, even by a hand lamp | Any light freezes them; appear mostly when sectors are shuttered or the tower is dark |
| The Lantern Bearer | Night 4 (rare) | Never pursues. Appears at forks in darkness, faces the safe path. Possibly Marrow | Vanishes in the beam |

Stillmen exist so the dark-play style has its own threat. A player who shutters the island sectors trades Drowned pressure for Stillmen pressure.

### How their behaviour shifts with the story
- Nights 1–2: They patrol and hunt. The beam is clearly what keeps them away.
- Night 3: They avoid the beam frantically, scrambling and falling rather than walking away.
- Night 4+: At high Regard, some Hunting Drowned stop pursuing toward the tower and instead try to herd the player away from lit ground.
- Night 5+: In darkness, if the player stands still, a Drowned may approach, look at them, and leave. This is never explained.
- Night 6+: At very high Regard, Drowned try to climb the tower to break the lantern glass. Defending the light now means repelling people trying to save you.

### Encounter density targets
- Never more than 3 Hunting at once before Night 5, never more than 5 after.
- Every expedition route has at least two refuges: a lit building, a beam-swept patch, or a lockable door.
- A capture should be preventable by at least two different tools or routes.

## Ydris and Regard

Regard is the campaign-long consequence of using the light. It is the hidden counterweight to fuel: fuel limits how much light you can make tonight; Regard is what that light costs over seven nights.

### How Regard accumulates
Per in-game hour of beam:
```
  Delta_R = 0.44 * I * F * L * (sum over open seaward sectors s: W_s * H_s)
```

- I — intensity: Low 0.5, Full 1.0
- Seaward sectors: N, NE, E, SE and S. Landward sectors (W, NW, SW) do not count
- W_s — sector weight: 0.25 for NE, E, SE and S; 0.5 for N, which faces the Sounding and counts double. All five open gives a sum of 1.5
- H_s — Hold multiplier: 1.5 for the sector the beam is held on, else 1.0
- F — fog 1.2 (the beam spreads on the water), else 1.0
- L — lens clarity 0.6–1.0

The constant 0.44 is 1.2 (the original value for 10-hour nights) scaled to 18-hour nights (× 10/18) and divided by 1.5 for the five weighted seaward sectors. A Full, open, sweeping beam therefore still gains ≈ 0.67 Regard per in-game hour, and the tuning targets below are unchanged.

Tuning target: a player who runs Full, open, sweeping every night ends Night 7 near 95. A player who learns to shutter and dim from Night 4 lands around 55–65. A player who goes fully dark from Night 5 lands around 35–45. Story beats on Nights 1–4 are scripted and fire regardless of Regard, so every player sees the twist.

### Thresholds and phenomena

| Regard | Stage | What the player observes |
|---|---|---|
| 0–24 | Stirring | Dead fish where the beam touches water; the barometer rises during storms; gulls avoid the tower |
| 25–49 | Turning | Unregistered ship lights answer the beam at 03:17; frost-scales on the lens; foghorn tests are answered from the sea |
| 50–74 | Watching | Silhouettes on the horizon in the beam; the causeway surfaces under a held beam; radio static forms words; Drowned try to herd the player from the tower |
| 75–100 | Rising | The sea visibly bulges toward the island; impossible objects persist after the beam passes; Drowned climb the tower; Night 7 ends in a Rising unless the player intervenes |

### Reading Regard diegetically
- Marrow's sounding line (found Night 4): a weighted line on the gallery, lowered into a pipe that runs to the sea. Its brass tag sits at a depth that gets shallower as Ydris approaches.
- The barometer in the watch room drifts upward with Regard, against the weather.
- The fish count players write into the log each dawn.

### Where the gaze goes in darkness
When Black Harbour's seaward sectors are dark, Ydris's attention drifts to the next light on the water: Saltmere harbour. Regard does not rise, but Saltmere Toll does: a hidden count of people lost in the town.
- Every 2 in-game hours with all seaward sectors closed add 1 Toll, but only from Night 4 onward (earlier, the scripted story does not support it yet).
- Mae reports the Toll indirectly: a missing boat, a man found walking into the harbour, her neighbour's empty house.
- Natural explanations are always present in her reports: the storm, drink, bad luck.
This creates the central dilemma after the twist: light endangers the world, darkness endangers the town, and neither is proven.

### Ydris on screen
Ydris is never fully shown. The budget is in suggestion: a horizon-wide shape in the beam, water standing unnaturally, a pressure drop in the mix, the lens reflecting an eye that is not there. On Night 7 a single framed glimpse depends on the ending.

## The Storm
The storm is a tactical system with telegraphed states. Players who read the barometer, the tide table and the sky can plan around it; players who ignore them get caught.

### Weather states
A director cycles through states with 10–30 in-game minute durations. Each transition is telegraphed about 3–5 real minutes (≈ 1.5–2.5 in-game hours) ahead; the exact lead time needs tuning.

| State | Telegraph | Effect on the player | Effect on Them | Tactical use |
|---|---|---|---|---|
| Lull | Wind drops, rain eases | Full sight and hearing | Hear metal at 30 m; see movement at 25 m | Carry heavy loads only with a plan; listen for them |
| Squall | Barometer ticks down; distant rain wall | Rain halves sight | Sight halved; lose track faster | Break line of sight and hide |
| Gale | Barometer drops sharply; wind howls in the gallery | Slower movement upwind; footsteps masked; can't hear them | Hearing reduced to 10 m | Move loud, but blind to their approach |
| Thunderstorm | Flickering on the horizon; static on the radio | Lightning flashes reveal everything for 0.5 s | Revealed up to 50 m; Stillmen may move in the dark between flashes | Sprint on the thunderclap: the sound masks you |
| Fog bank | Foghorn duty triggers; sea goes flat | Sight 15 m; the beam becomes a visible shaft | Sight 15 m | Beam safety is wider near the tower but Regard ×1.2 | 

### World effects
- Tides: the shore route to the wreck and the lower cistern entrance flood at high tide. A printed tide table in the watch room is accurate; players can plan expeditions around it.
- Waves: in a Gale, waves wash over the Landing every 40–60 seconds. Timed crossings.
- Wind: unsecured doors and shutters blow open, creating noise and letting Them in. Securing them is a keeper duty.
- Lightning strikes: on the tower trip a random breaker. On the island they can set the oil house roof smouldering.
- Escalation: each night's base intensity rises. Night 7 has no Lulls.

### Prediction tools
- Barometer (watch room): the needle's rate of fall predicts Gale or Thunderstorm. From Regard 25+ it also drifts upward for unnatural reasons. Learning to tell the two apart is part of the doubt.
- Pocket aneroid (found Night 2): a portable, less precise barometer for expeditions.
- Mae's forecasts (Night 3+): accurate early, then unreliable once Scars distort the radio.

### Design rule

Weather never kills and never causes a capture on its own. It changes the odds. The player should always feel they could have read it coming.

## Tools and Interactions

The player has no weapons. Every tool solves one problem by creating another. The world uses about 20 interactive object types with consistent rules rather than hundreds of props.

### Defensive tools

| Tool | Use | Cost or side effect | Supply |
|---|---|---|---|
| Hand lamp | Portable light; reveals the path; freezes Stillmen | Burns paraffin (≈ 50 in-game min per fill); attracts Lampwights; makes you visible | Permanent item; paraffin is a resource | 
| Flare | Forces all Drowned within 15 m into Repelled for 45 s | Visible across the island; Lampwights converge once it dies; small Regard bump if fired seaward | 2–4 per night | 
| Signal horn | Draws Drowned toward where you throw it (wind-up, sounds after 5 s) | May draw others from further away; lost once used | Found, rare | 
| Beacon basket | Light one of the wreckers' fire baskets at the Beacon Ring (west cliffs): all Lampwights in the West block gather there for ≈ 1 in-game hour | Small Regard bump (a light on the sea); costs matches and a can of fuel; far from the tower and always dark | 3 baskets, each once per night (see [docs/terrain.md](docs/terrain.md)) |
| Shutter controls | Close a beam sector from the console or the lantern | That area of the island becomes dark and dangerous | At the tower | 
| Foghorn | Pulls all Drowned on the island toward the shoreline for 2 min | Reveals your position at the tower; answered from the sea at Regard 25+ | Tower, needs power | 
| Matches | Light a stove, lamp or fire | Limited; wet matches fail in rain | Common | 

### Field bag
- 8 slots. Jerrycans take 2 slots each. Permanent items (keys, logbook, crowbar, hand lamp, pocket aneroid) do not use slots.
- The bag is dropped on capture and stays where it fell until recovered.

### Interaction rules
If something looks usable, it is usable. These rules apply everywhere on the island:
| Object | Rule |
|---|---|
| Doors | Can be latched, barred with a plank, or wedged. Weak doors can be broken with the crowbar, kicked, or burned. Unsecured doors blow open in Gales |
| Windows and shutters | Close to block light and sight; open to let the beam in |
| Rope | Secures doors, lowers loads, creates a climbable route at marked anchor points |
| Breakers | Route power between lamp, rotation motor, radio, lift and cottage lights |
| Fuel (diesel, paraffin) | Burns in its device; can be poured and lit to create a fire barrier |
| Fires and stoves | Light and heat. The Drowned do not cross a lit stove's room |
| Valves and pumps | Move fuel or water; draining the cistern opens a route |
| Mirrors and glass | Reflect beam light into dark spaces (late-game puzzles) |
| Bells and metal | Make noise; can be used as lures |
| Planks | Bar doors, bridge gaps, prop hatches |
| Hatches and ladders | Can be pulled up behind you |
| Chalk | Mark your own routes; marks glow faintly in darkness like Marrow's |
| Logbook | Records observations; some entries unlock radio replies and story |


### Interaction feel
- Physical, slow and readable. Pumping, cranking and winding are held inputs with sound.
- Actions under pressure (restarting the generator, lighting the backup burner) take 5–90 s and are interruptible.
- No highlight outlines. Usable objects are shown by consistent design language: brass, rope, painted handles.

## The Island
Black Harbour is small enough to learn by heart: about 1.2 km across, eight regions, all reachable from the tower in under 4 real minutes once shortcuts are open. Players should master its geography while losing faith in its reality.

Coordinates, sizes, elevations, connectivity, tides and beam coverage are specified in [docs/terrain.md](docs/terrain.md). That document is the spatial reference; the table below is a summary.

### Regions
| Region | Distance from tower | Beam sectors covering it | Purpose | Opens |
|---|---|---|---|---|
| Lighthouse headland | 0 m | All | Base, cottage, engine house | Day 1 |
| The Landing and boathouse | 250 m, down the cliff stair | SW | Jetty, derelict boat Kittiwake, relief boat arrival | Day 1 |
| Oil house | 400 m along the clifftop tramway | W | Main fuel store; tramway trolley | Day 1 |
| Cairn Hill and the wireless mast | 600 m inland | NW | Aerial, radio parts, best view of the island | Day 2 |
| The village | 800 m, the far west, at the head of the harbour inlet | W (edge of range) | Roofless cottages, harbour, chapel, Trust records, the well | Day 2 |
| Wreck of the Aurelia | 500 m along the south shore, low tide only | S (seaward) | Diesel cargo, ship's log, radio valves | Night 3 |
| The cistern and Trust tunnels | Under the island | None | Links tower and village; ends at a flooded gate toward the Sounding; Marrow's hidden room | Night 4 |
| The Sounding | 300 m offshore, north | N | The causeway, the lens quarry, the final location | Night 6 (night only) |


### Permanent shortcuts
Each is earned by an expedition and changes every later night.
1.  Tramway trolley (Night 1–2): repair the brake; ride from tower to oil house in 40 s. Noisy on the rails.
2.  Cargo lift (Night 2): restore power to lift fuel straight from the Landing to the headland. Uses generator power.
3.  Rope on the Gull Cliffs (Night 3): a fast climb between the south shore and the village path.
4.  Storm drain (Night 4): break open the grate to link the village well to the cistern.
5.  Maintenance tunnel (Night 4): cellar hatch under the tower to the cistern. The only route that is always dark.
6.  The causeway (Night 6): exists only under a held N beam. Walking it means feeding Regard.

### Change on every revisit
Whenever the player returns to a region, at least one of these has changed: weather, geometry, Drowned population, corruption, story information, access, or tactical options.
Examples:
- The cliff stair collapses on Night 4, forcing the cargo lift or the rope.
- The chapel's pews have been turned to face the sea.
- The Aurelia has shifted on the reef; a new hold is open, and the ship's bell now rings without wind.
- Under the beam, the village briefly has roofs and lit windows. In darkness, it has Marrow's chalk arrows.
- A Drowned that stood at the well every night is gone; the well's rope is now wet to the top.

### Light and dark exploration
The same region holds different content depending on light:
- Lit-only: the causeway, the 1871 village façade, ships, a staircase in the chapel that leads nowhere in darkness.
- Dark-only: luminous chalk routes, footprints of the taken, scratched warnings, the Lantern Bearer.
Players who never go dark miss the evidence for the Drowned's side. Players who never use the beam miss Ydris's side. Both are needed for the full truth.

## Keeper Duties and the Logbook
The mundane job is a pillar, not filler. Each duty has a practical payoff early and becomes a horror channel later. Duties are optional but rewarded, so players adopt them as routine before the game turns them.

### Duties
| Duty | When | Practical payoff | How it turns |
| --- | --- | --- | --- |
| Read the barometer | Every 4 in-game hours | Predicts Gales and Thunderstorms | Rises against the weather as Regard climbs |
| Log weather observations | Dusk, midnight, dawn | Mae trades forecasts for reports; unlocks radio content | Pages fill with entries in another hand: Marrow's, then Wren's own handwriting he does not remember writing |
| Clean the lens | Once per day | Restores beam range | Soot becomes black scales, then frost that does not melt |
| Wind the clockwork | When on backup light | Keeps the beam rotating | The weights are heavier some nights; something is holding them |
| Restart breakers | After lightning | Restores power sections | A breaker labelled in Marrow's hand: "DO NOT" |
| Listen to marine broadcasts | Every 2 in-game hours, after Night 3 | Weather, shipping, news from Saltmere | Lists of names; a shipping forecast for areas that do not exist |
| Test the foghorn | Daily at dusk | Keeps it working for fog nights | Something answers, closer each night |
| Secure doors and shutters | Before a Gale | Stops doors blowing open and letting Them in | Shutters found open from the inside |
| Record passing ships | Every 6 in-game hours on watch | Small radio reward; satisfaction | 03:17 — LIGHT OBSERVED EAST. NO REGISTERED VESSEL. Next rotation: three |
| Inspect the generator | Daily | Prevents a breakdown | Seawater in the fuel; barnacles inside the housing |
| Count dead fish | Dawn | A diegetic Regard reading | Counts grow; then fish with eyes on the wrong side |


### The logbook
The logbook is the game's main diegetic interface. It lives in the watch room and can be carried.
- Writing: the player fills fields by choosing observed values (barometer reading, wind force, ships seen). The game records what the player actually observed, so lies and mistakes are possible.
- Reading: the back half holds Marrow's last year of entries, unlocked a few pages per night.
- Objectives without a quest log: the Commission's standing orders are pasted inside the cover. Later, Marrow's annotations cross them out and add his own.
- Map: a hand-drawn island map on the endpaper. Wren adds shortcuts and notes as he finds them; Scars sometimes add notes he did not write.
- Consequence: the Commission inspects the log when the Providence arrives. Its contents feed the epilogue.

### Daily rhythm
A normal night should feel like a shift: dusk start-up, first log, a planned expedition, return and refuel, midnight log, a second expedition or watch duty, the 03:00 ship count, dawn log. Disruptions are what make each night distinct.

## Capture and Scars
There is no game over. Being caught costs time, gear and a piece of the player's grip on reality, and the island keeps going.

### What happens
1.  Contact. A Hunting Drowned reaches the player. The screen floods black-green; sound goes underwater.
2.  The encounter. A 10–15 s first-person sequence in darkness: hands, cold water, whispered names, a glimpse of the 1871 village. Each capture plays a different fragment, so repeat captures also deliver story.
3.  Time passes: 1–2 in-game hours. The generator kept burning. If fuel was low, the tower may now be dark.
4.  Displacement. The player wakes at one of several disturbing locations near where they were taken, never inside the lighthouse.
5.  The bag stays behind where they were caught. Permanent items stay with the player; fuel, flares and materials must be recovered.
6.  A Scar is applied.

### Wake locations
- Lying in the chapel, in the front pew, facing the sea window
- In the hull of the derelict Kittiwake, water to the chest
- At the bottom of the dry cistern, under the drain grate
- Beside the village well, the rope tied around the player's wrist
- On the Landing jetty, in the wash zone, at low tide
Wake locations are always dark and always outside the beam. This is one of the strongest hints that the Drowned are hiding the player rather than harming him.

### Scars
Scars are supernatural consequences, not stat penalties. Each changes perception or the world. None makes the game harder to finish.

| Scar | Effect |
| --- | --- |
| Echoes | Occasional false Drowned at the edge of vision. They have no sound cues, so attentive players can tell them apart |
| Static | Mae's broadcasts gain extra voices; some forecasts become unreliable |
| The Deep Eye | Every few minutes the player sees something vast beneath the sea surface |
| Named | The Drowned whisper "Thomas" when Suspicious. Helpful as a warning, unsettling as a fact |
| Reflection | Mirrors and the lens show the player a second late, or facing the wrong way |
| Tidemark | The player's own wet footprints appear on paths he has not walked |
| Keeper's Hand | New logbook entries appear in Wren's handwriting that he did not write. Some contain useful hints |
| Salt Path | One previously safe route gains a supernatural complication (a door that leads elsewhere in darkness) |

### Rules against a death spiral
- Maximum one Scar per night, and at most four in total. Captures after four still cost time and the bag.
- Every Scar has a small upside or is cosmetic in difficulty terms.
- Bags are never lost permanently. A dropped bag shows as a faint glow in darkness.
- After two captures in one night, the next capture skips the time loss.
- Four Scars unlock an extra ending choice on Night 7 (Join the Drowned). It is offered, never forced.

## UI and Unity notes

### UI
- No HUD. Information lives in the world: the fuel gauge, the barometer, the hand lamp's glass reservoir, Wren's wristwatch, the logbook.
- Wristwatch: raise the wrist to read the time. It drifts at high Regard.
- Inventory: open the field bag in first person; items laid out physically.
- Map: the logbook endpaper; no player marker. Players orient by the tower and the beam.
- Prompts: minimal, contextual, fade after first use. Optional accessibility mode adds subtitles for all audio cues, including Drowned states.

### Unity notes
- Target URP (Unity 6, URP 17). URP has no built-in volumetric fog or volumetric lights, so the beam shaft, fog and rain catching the beam are custom: a beam-shaft shader on a cone mesh plus a lightweight volumetric fog renderer feature. Validate their cost early on the minimum spec.
- The beam's safe zone is a gameplay cone sampled by AI and the player, separate from its rendering.
- Lit/dark layers as a light-query system: each tagged object checks beam and lamp coverage each frame budget tick.
- Weather and Regard as global ScriptableObject-driven state read by AI, audio and VFX.
