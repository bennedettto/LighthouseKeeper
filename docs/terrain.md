# Black Harbour Isle — Terrain and Layout

This is the spatial reference for the island. The [readme](../readme.md) says *what* each place is for. This document says *where* it is, *how big* it is, *when* it can be reached and *how it connects*. When the two disagree, fix one of them; don't silently pick.

The previous terrain was an early draft and is discarded: `Assets/Scenes/Black Harbor Isle 1.asset`, its exported heightmap and the two tide NavMeshes. Everything below describes the replacement.

## 1. Conventions

| Item | Value |
|---|---|
| Unit | 1 Unity unit = 1 m |
| World origin | Centre of the lighthouse tower base, at mean sea level (MSL) |
| Axes | +X = east, +Z = north, +Y = up. Y = 0 is MSL |
| Bearings | Degrees clockwise from north, measured from the tower (as the beam sectors are) |
| Distances | Straight-line from the tower unless marked "path" |
| Player speed | Walk 5 m/s, sprint 9 m/s (current `PlayerController`). Travel times use walking speed |

## 2. Days and nights

The campaign alternates **Day N** and **Night N**. Every "opens" value in this document names the phase: D2 is Day 2, N2 is Night 2.

It is November, near 60° N. Days are a quarter of the cycle, nights three quarters. The clock runs at **one speed day and night: 1 in-game hour ≈ 2 real minutes.**

| Phase | In-game clock | Length | Real time | What it is |
|---|---|---|---|---|
| Day N | 09:00 → 15:00 | 6 h | ≈ 12 min | Preparation and safe exploration. The Drowned are dormant everywhere **except in the tunnels and cistern** |
| Night N | 15:00 → 09:00 (Day N+1) | 18 h | ≈ 36 min | Dusk start-up at 15:00, dawn log at 09:00. The beam runs, the Drowned are active, expeditions |

- **Day 1 is shorter.** The Providence lands Wren at the Landing at 12:00. Three hours teach the stair, the tower and the walk to the oil house before dusk.
- **Night N runs past midnight.** Anything from 15:00 on Day N to 09:00 on Day N+1 belongs to Night N.
- **The light runs dusk to dawn only.** By day the beam has no gameplay effect, so anything that needs the beam (the causeway, lit-layer objects) exists only at night.

### What a day looks like

Short, cold, dark and miserable, but always clearly lighter than night.
- **Sun:** it never climbs more than a few degrees above the southern horizon and is almost always behind cloud. The light is flat and blue-grey, with no hard shadows.
- **Weather:** sleet, hail showers and wind-driven drizzle. There is rime frost on the gallery rails and the tramway at dawn, and ice in the puddles on the Moss.
- **Visibility:** a few hundred metres in showers. The whole island and the Sounding are visible between them. The day is for reading the land, not for enjoying it.
- **Twilight:** the hour after 15:00 and the hour before 09:00 are long blue twilight. The beam is already on; dusk start-up happens in fading light.
- **Brightness target:** midday should be roughly a dim overcast winter afternoon, never brighter. Night under no beam is close to black.

## 3. The island at a glance

| Feature | Description |
|---|---|
| Landmass | About 1.15 km east–west × 1.25 km north–south; about 1.5 km across including the Teeth and the Sounding |
| Shape | A granite plateau tilting up to the north-west (Cairn Hill) and down to the south. A narrow headland pushes east, with the tower on it. A bight on the north side holds the Sounding |
| The Gill | A **dry, always-dark** cleft that cuts the island in two |
| Highest point | Cairn Hill summit, 92 m |
| Saltmere | 9 km away on bearing 250° (WSW), behind the island as seen from the tower. Its harbour lights show from the gallery, Cairn Hill and the west cliffs on clear nights. The player can watch them, and later watch them go out |
| Ydris's trench | North and north-east, beyond the Sounding |

### Schematic map

Each character is 50 m east–west by 100 m north–south, so the map is roughly square on screen. The left column gives Z (north).

```
   z (m)   x: -1100      -800        -500        -200   0
  +700 |              #H#
  +600 |          ::#####:
  +500 |      ::::########
  +400 |   :::::::####C####    S
  +300 |  :::::::::#######:
  +200 | :::::::::::#####:/
  +100 | :::.....::::::::/:::.B
    +0 |       V..::::::/:.X.::T:
  -100 |  ::.....::::::/O:.M::::
  -200 |  F:::::::::::/:::::.L
  -300 |   ::::::::::/:::::..
  -400 |     :::::::/::::::..
  -500 |        R../:::::... W
  -600 |                ...
```

**Terrain:** `.` low ground, 0–25 m (beaches, the Undercliff, the village slopes around the harbour inlet, the Moss) · `:` medium, 25–60 m (the plateau, the headland, the west and south cliffs) · `#` very high, over 60 m (Cairn Hill massif, Gannet Head)

**Features:** `T` tower · `L` Landing · `B` North Strand · `S` the Sounding (offshore stack) · `O` oil house · `X` cistern (under the Moss) · `/` the Gill · `C` Cairn Hill · `H` Gannet Head · `V` village at the head of the harbour inlet (the gap in the west coast) · `R` Gull Cliffs rope · `W` wreck of the Aurelia · `M` Surge Memorial · `F` Beacon Ring

The cliffs fall far short of a 50 m cell, so the map shows each cliff's top, not its foot. The shore strips at the cliff foot (the Undercliff, the South Strand) appear as the `.` cells on the coast.

## 4. Regions

The readme's eight regions, with coordinates, size and elevation. "Opens" is the first phase the player can reach the region on foot.

| # | Region | Centre (x, z) | Dist. / bearing | Sector | Footprint | Elevation (MSL) | Opens |
|---|---|---|---|---|---|---|---|
| 1 | Lighthouse headland | (0, 0) | 0 m | all | 250 × 200 m | 38 m plateau; tower base 38 m; focal plane ≈ 66 m | D1 |
| 2 | The Landing and boathouse | (-110, -130) | 170 m / 220° | SW | 80 × 60 m cove | Jetty deck +2.5 m; boathouse +3 m | D1 |
| 3 | Oil house | (-360, -80) | 370 m / 257° | W | 40 × 30 m yard | 32 m | D1 |
| 4 | Cairn Hill and wireless mast | (-425, 425) | 600 m / 315° | NW | 350 × 300 m hill | Summit 92 m; mast 25 m tall | D2 |
| 5 | The village | (-780, 40) | 780 m / 273° | W (edge) | 250 × 250 m around the head of the harbour inlet | Quay +2 m; houses step up the slopes to 25 m | D2 |
| 6 | Wreck of the Aurelia | (-90, -480) | 490 m / 191° | S | 75 m hull on the Teeth | Hull −2 to +9 m | N3 |
| 7 | Cistern and Trust tunnels | (-250, -10) | 250 m / 268° | none | ≈ 1.1 km of tunnel | Cistern floor −4 m; tunnels −6 to +20 m | N4 |
| 8 | The Sounding | (-20, 440) | 440 m / 357° | N | Stack 70 × 50 m, 45 m high | Lens quarry at +1 m | N6 (night only) |

### Sub-areas

| Sub-area | Region | Position | Notes |
|---|---|---|---|
| North Strand | 1 | (-40, 140), 150 m / 344° | Shingle beach at the north foot of the headland, down the Strand Path (200 m path). Opens D1. The causeway starts here; dead fish wash up here first |
| Cliff stair | 1 → 2 | Headland south face | 250 m path, 38 m descent in switchbacks. Collapses during Night 4 |
| Cargo lift | 1 → 2 | Top at (-90, -95), foot at the jetty | Vertical, 38 m, 40 s ride; needs generator power |
| The Moss | 1 | Around (-250, -10) | Peat bog in a shallow hollow at 18–22 m. It drains into the cistern below |
| Platelayer's hut | 1 → 3 | Halfway along the tramway, (-180, -50) | Lockable refuge |
| The Undercliff | 2 → 6 | Landing to the Reef Walk along the cliff foot | Storm-beach shingle, 230 m path. Floods only near high water (above +1.0 m) |
| Reef Walk | 6 | From the Undercliff's south end across the Teeth to the Aurelia | 150 m of weed-covered reef. The strictly tidal part: needs low water (§7) |
| Skerry Point | 6 | (-260, -590) | Low southern spur; the shore turns west here |
| South Strand | 6 → 5 | Skerry Point to the Gull Cliffs foot (-730, -470) | Shingle and boulders under the south cliffs; floods above +1.0 m; passes the Gill mouth |
| Gill bridge | 3 → 4/5 | (-390, -30), beside the oil house | 12 m footbridge; planks missing until D2 |
| Gull Cliffs | 5 | Rope at (-730, -440) | ≈ 28 m sea cliff with rope anchor points top and bottom. The top is 850 m from the tower |
| Wireless hut | 4 | Below the summit, east side | Lockable refuge; radio parts |
| Chapel | 5 | On the north slope above the quay; sea window facing west down the inlet | Lockable refuge; Trust records |
| Village well | 5 | (-760, 60), at the top of the village | Storm drain to the cistern (N4) |
| Black Harbour (the inlet) | 5 | From the west coast (-1100, 10) to the quay (-800, 30) | The harbour the island is named for. A 300 m inlet, 60–100 m wide, between 30 m cliffs, with the Teeth outside its mouth. Stone quay, slipway and boat nousts at its head. The wreckers' harbour |
| West cliffs | 5 | x ≈ −1050 to −1100, either side of the inlet mouth | 40–60 m high. The Beacon Ring stands on the southern cliffs (see Landmarks) |
| Gannet Head | 4 | (-380, 690) | North point, 70 m; in Cairn Hill's lee, so always out of the beam |

### Landmarks

Places for discovery: each one holds story, changes between day, night and the two light layers, and connects to a system.

#### The Surge Memorial

| Item | Value |
|---|---|
| Position | (-200, -120), 230 m / 239° (SW), on the clifftop path above the Landing cove |
| Block / opens | East block, D1 |
| Beam | Inside Low range, so lit at almost every setting |
| What it is | A 5 m granite obelisk on a stepped base inside an iron railing, raised by the Trust in 1872. Inscription: *"To those taken by the Great Surge, November 1871 … The sea gives back."* About 140 names, grouped by family. *"Erected by Josiah Corwen"* is carved small at the base |
| By day | The names can be read. Players later meet the same surnames in Marrow's logs, in Mae's broadcasts and in the whispers of the "Named" Scar |
| In darkness (dark layer) | New names are scratched into the base below the old ones. First the six Saltmere fishermen who vanished in October 1931. Then one more for each rise in Saltmere Toll. Marrow's chalk marks circle some names |
| Under the beam (lit layer) | Fresh, wet 1871 funeral wreaths lie on the steps. They are gone when the beam passes |
| Systems | Makes the hidden **Saltmere Toll** visible on the island. Gives the name lists of the Named Scar and Mae's broadcasts a source |
| Doubt | Who scratches the names is never shown: Marrow before he vanished, the Drowned, or Wren in a fugue (the Keeper's Hand Scar) |

#### The Beacon Ring

| Item | Value |
|---|---|
| Position | (-1050, -200), 1070 m / 259° (W), on the west cliffs south of the harbour inlet's mouth, 50 m above the Teeth |
| Block / opens | West block, D2. Reached by a sheep track from the village (≈ 300 m) |
| Beam | Beyond Full range: **always dark** at night |
| What it is | Where the islanders lit their false fires from the 1700s on. Seven fire-blackened standing stones in a ring 15 m across, open to the sea. Three rusted iron fire baskets on poles, angled seaward. Stone seats around the inside, their tops cut with tally marks: about two centuries of wrecks, some with ship names. A hollow cairn holds wreck salvage: a ship's bell, a broken figurehead, brass fittings |
| The sightline | From the ring, Saltmere's harbour lights sit just above the Teeth on clear nights. The false fires were placed to **imitate Saltmere's harbour**, so ships steering for the town ran onto the reef. This mirrors the core mechanic: a light on this island is mistaken for the town's |
| By day | Carvings and tallies readable. The cairn's salvage can be searched. The best daytime view of Saltmere |
| At night | On some nights one basket is burning when the player arrives, with no one tending it. It draws **Lampwights**, like any small light |
| Basket rule | The player can light a basket with matches plus one can of paraffin or diesel. Each basket burns ≈ 1 in-game hour (≈ 2 real minutes). There are three baskets, and each can be lit once per night. While a basket burns, every Lampwight in the West block walks to the Ring and stays there. But it is a light on the sea, so each lit basket adds a small Regard bump, like a flare fired seaward. The trade fits the "every tool creates another problem" pillar, and makes the player do exactly what the wreckers did |
| Dark layer | Marrow's chalk tallies continue the old ones, adding marks for 1928–1931, the years after electrification |
| Systems | Lampwight lure, Regard, the Saltmere connection, wrecking lore (the Trust's origin) |

### The Gill

| Item | Value |
|---|---|
| Course | From a dead end above the bight at (-240, 290) to the South Strand at (-600, -480) |
| Size | 850 m long, 15–30 m wide, 12–18 m deep below the plateau. The floor falls from ≈ 25 m at the north end to sea level at the mouth |
| Character | Dry. There is no stream; the cleft follows an old fault. The walls are sheer, wet granite and cannot be climbed. The north end is a sheer drop to the bight, not an exit |
| Light | **Always dark.** The beam passes over it at every setting, so it is a dark corridor through lit ground |
| Entry | From the south only, at the mouth on the South Strand (tidal). It is not a shortcut between blocks, but it is a dark route from the shore up into the middle of the island |

## 5. Connectivity

The island is **not one open field**. The Gill, the cliffs and the tide split it into blocks, joined by a few crossings. Each crossing has a cost. This keeps the island tense after the player has learned it.

### Blocks

| Block | Contains |
|---|---|
| **East block** | Headland, North Strand, the Moss, tramway, oil house |
| **Shore** | The Landing, the Undercliff, the Reef Walk, Skerry Point, the South Strand, the Gill floor. Below the cliffs; tidal |
| **West block** | Cairn Hill, Gannet Head, the village and harbour inlet, the Gull Cliffs top, the west cliffs |
| **Underground** | Cistern and Trust tunnels |
| **Offshore** | The Aurelia, the Sounding |

### Crossings

"Day / Night" says whether the crossing works in each phase once it is open.

| Link | Route | Path length | Condition | Opens | Day / Night | Cost |
|---|---|---|---|---|---|---|
| Headland ↔ Landing | Cliff stair | 250 m | Until it collapses | D1 (gone during N4) | Both | Exposed; waves wash the jetty in a Gale |
| Headland ↔ Landing | Cargo lift | 38 m vertical | Generator power | D2 | Both | Burns fuel; loud; one load at a time |
| Headland ↔ North Strand | Strand Path | 200 m | — | D1 | Both | Seaward (N); dark at night when N is shuttered |
| Headland ↔ oil house | Clifftop path | 400 m | — | D1 | Both | 80 s walk |
| Headland ↔ oil house | Tramway trolley | 400 m | Brake repaired | D2 | Both | 40 s; noisy on the rails, heard at 30 m |
| East ↔ West block | Gill bridge | 12 m | Planks laid | D2 | Both | The only dry crossing; the Drowned know it |
| East ↔ West block | Gull Cliffs rope, via the shore | Landing → rope foot ≈ 1 km | Rope rigged from the top; shore below +1.0 m | D3 | Both | Long; cut by high water from N3; dark at both ends |
| East ↔ West block | Trust tunnels (cistern ↔ well) | 520 m | Cellar hatch or storm drain open | N4 | Both | Always dark; no beam refuge. Drowned active **even by day** |
| Landing ↔ Undercliff ↔ South Strand | Shore path to Skerry Point and on to the Gull Cliffs foot | 230 + 680 m | Tide below +1.0 m | D1 | Both | Neap tides never flood it on Nights 1–2. From N3, each high water cuts it for 3–4 in-game hours |
| Undercliff ↔ Aurelia | Reef Walk | 150 m | Tide below −1.0 m (§7) | N3 | Mostly night: the only daytime low waters fall on Days 6–7 | Cut off when the tide turns |
| Tower ↔ cistern | Maintenance tunnel (cellar hatch) | 260 m | Hatch opened in the Night 4 set piece | N4 | Both | The only route that is always dark |
| Cistern ↔ sea | Sea outfall at (-150, -300) on the Undercliff | 300 m | Tide below +1.0 m | N4 | Both | Tidal, like the shore it opens onto |
| North Strand ↔ Sounding | The causeway | 300 m | Beam **held** on N | N6 | Night only | Feeds Regard (Hold ×1.5; N counts double) |

### What is not connected

These are deliberate. Do not add routes that bypass them.

1. **The Sounding is cut off.** The only way there is the lit-only causeway, so only at night. The Teeth stop any boat from landing, including the Kittiwake. The Trust tunnels' north branch ends at the **Sounding Door**, a flooded sea gate below the North Strand that can never be passed.
2. **The Aurelia is a tidal island.** The Reef Walk needs low water, and the neap tides of Nights 1–2 never uncover it. The player can see the wreck from the Undercliff from Day 1 but cannot reach it. No boat route.
3. **The Gill splits the island.** It cannot be crossed except at the bridge. Before Day 2 the West block cannot be reached at all.
4. **From Night 4 the Landing has no stair.** It is reachable only by the lift (needs power) or along the shore from the Gull rope, when the tide is below +1.0 m.
5. **The sea is the player's boundary, not the Drowned's.** The player cannot swim. Water deeper than 1.2 m pushes the player back to the last safe shore point, with a stumble and a cold-water audio cue; this is not a capture. The only exception is the *Join the Drowned* ending.
6. **Saltmere is never reachable in play.** It is a skyline impostor only. Endings that reach it are cutscenes or epilogues.

### The Drowned and water

**Decision: the Drowned walk through water.** Deep water, rising tide and the seabed do not stop them. This has consequences for layout and AI:
- **Tidal strips are one-way barriers.** A flooded Undercliff stops the player but not the Drowned. Being cut off by the tide is a real threat, not a safe wait.
- **The sea is a spawn edge.** The Drowned can walk out of the sea onto any shore, so shore routes can be flanked from the water side. Refuges on shore routes must be on dry land: the boathouse, the Aurelia's deckhouse, the platelayer's hut.
- **Water does not shelter the player.** No route may rely on water to block pursuit.
- **The Sounding is not out of their reach.** They walk the seabed there, which is why the causeway is never safe ground.
- **NavMesh:** the Drowned need their own agent type whose NavMesh includes the seabed down to −10 m around the island. Off-mesh links join shore and water.

### Connectivity graph (end state, Night 6)

```
                    [Sounding]
                        | causeway (held N beam, night only)
   [Gannet Head]   [North Strand]
        |               | Strand Path
   [Cairn Hill]     [HEADLAND / tower] --cellar hatch-- [cistern] --sea outfall (tide)-- [Undercliff]
        |               |  tramway / clifftop              |                                 |
        |           [oil house]                            | storm drain                     |
        |               | Gill bridge                      |                                 |
   [village] -----------+-------------------------- [village well]                           |
        |                                                                                    |
   [Gull Cliffs top] --rope-- [South Strand] --(high water cuts)-- [Undercliff] ----------- [Landing]
                                    |                                   | Reef Walk (low water)  | lift (power)
                               [Gill floor] (dead end)             [Aurelia]               [HEADLAND]
```

### Travel times (walking, 5 m/s)

| From tower to | Best route, Nights 1–3 | Best route, all shortcuts |
|---|---|---|
| Landing | Stair, 50 s | Lift, ≈ 1 min (stair gone from N4) |
| Oil house | Clifftop, 80 s | Tramway, 40 s |
| Cairn Hill | Not reachable D1/N1; clifftop + bridge, 3.2 min | Tramway + bridge, 2.6 min |
| Village | Not reachable D1/N1; clifftop + bridge, 3 min | Tramway + bridge, 2.3 min |
| Aurelia | Stair + Undercliff + Reef Walk, 2.1 min (low water, from N3) | Lift + Undercliff + Reef Walk, 2.1 min |
| Sounding | — | Strand Path + causeway, 1.7 min (N6, night only) |

Everything is under 4 real minutes once shortcuts are open, which matches the readme's target.

## 6. The beam on the ground (night only)

The beam's safe zone is a **gameplay shape, not an optical one** (see readme, Unity notes). It is a 45° sector around the tower out to the current range, minus hand-authored **beam shadow** volumes. Shadows are authored by hand, not raycast, so designers control exactly where the dark is.

| Range | Intensity |
|---|---|
| 300 m | Low |
| 800 m | Full |
| ≈ 60% of the setting | Backup paraffin light |

| Sector | Bearing | Seaward? | Inside 300 m (Low) | 300–800 m (Full only) |
|---|---|---|---|---|
| N | 337.5–22.5° | Yes, counts double | North Strand, start of the causeway | Causeway, the Sounding |
| NE | 22.5–67.5° | Yes | Headland north rim | Open sea |
| E | 67.5–112.5° | Yes | Headland tip | Open sea, horizon silhouettes |
| SE | 112.5–157.5° | Yes | Headland south rim | The Teeth (SE) |
| S | 157.5–202.5° | Yes | Undercliff (north half) | Undercliff (south half), Aurelia |
| SW | 202.5–247.5° | No | Landing, cliff stair, sea outfall | Skerry Point, South Strand east of the Gill mouth |
| W | 247.5–292.5° | No | Tramway, the Moss | Oil house, Gill bridge, village |
| NW | 292.5–337.5° | No | Moor north of the tower | Cairn Hill, mast |

### Design consequences to keep

- **Low beam does not reach the oil house** (370 m). Dimming the light to save fuel or Regard leaves the main fuel run dark.
- **Shuttering S to cut Regard darkens the Aurelia run.** The wreck is the best diesel source.
- **The N sector is both the causeway and the biggest Regard feed.** The Sounding route can never be cheap.
- **The village is at the edge of Full range.** Under the beam, only the roofs and chapel tower are lit. The lanes, the quay and the inlet are in beam shadow.
- **The Gull Cliffs top is 850 m from the tower, beyond the beam's 800 m Full range.** It is dark at every setting. This is deliberate: the rope is a fast shortcut, and its price is arriving at the top in darkness.

### Beam shadows (dark at every setting)

- The Gill, along its whole length.
- Gannet Head, in Cairn Hill's lee.
- The harbour inlet and its quay, in the lee of the slopes around them.
- The inlet mouth, the west cliffs with the Beacon Ring, and the Gull Cliffs top, all beyond 800 m.
- The South Strand west of the Gill mouth.
- The insides of buildings, the tunnels and the cistern.

## 7. Tides

The tide runs **continuously through days and nights**. It is semi-diurnal: a low water every 12 h 25 min, so about 50 minutes later each day. With 6-hour days and 18-hour nights, most low waters fall at night. Each night has one or two; a day has at most one, and only Days 6 and 7 get one at all.

Across the campaign the range grows from neap tides (Nights 1–2) to an exceptional spring tide on Night 7. That spring tide is the conjunction that comes every 60 years (see [story](story.md#ydris-the-watcher-below-the-waves)).

### Thresholds

| Area | Passable when the tide is | Notes |
|---|---|---|
| Undercliff, South Strand | Below +1.0 m | Shingle above the low-water line. Only high water cuts it. Never flooded on Nights 1–2 |
| Sea outfall to the cistern | Below +1.0 m | Opens onto the Undercliff |
| Reef Walk to the Aurelia | Below −1.4 m: **dry**, normal movement | |
| | −1.4 to −1.0 m: **wading**, at half speed and loud (heard at 30 m in any weather) | |
| | Above −1.0 m: **flooded**; the deep-water rule applies (§5) | |

### Tide table

The heights are for the low waters. The time columns are in-game time below −1.4 m (dry) and below −1.0 m (dry or wading), with real time in brackets.

| Phase | Low water | Height | Reef Walk dry | Reef Walk passable | High water cuts the shore for |
|---|---|---|---|---|---|
| Night 1 | 17:35, 06:00 | −0.9 m (neap) | — | — | never |
| Night 2 | 18:25, 06:50 | −1.0 m | — | — | never |
| Night 3 | 19:15, 07:40 | −1.5 m | 1.5 h (3 min) | 3.3 h (7 min) | 3.3 h per high water |
| Night 4 | 20:05, 08:30 | −1.6 m | 2.0 h (4 min) | 3.5 h (7 min) | 3.5 h |
| Night 5 | 20:55 | −1.8 m | 2.7 h (5 min) | 3.9 h (8 min) | 3.9 h |
| Day 6 | 09:20 | −1.9 m | 2.9 h (6 min) | 4.0 h (8 min) | 4.0 h |
| Night 6 | 21:45 | −1.9 m | 2.9 h (6 min) | 4.0 h (8 min) | 4.0 h |
| Day 7 | 10:10 | −2.1 m (exceptional spring) | 3.3 h (7 min) | 4.2 h (8 min) | 4.2 h |
| Night 7 | 22:35 | −2.1 m | 3.3 h (7 min) | 4.2 h (8 min) | 4.2 h |

No other daytime low waters fall between 09:00 and 15:00.

### What follows for play

- **The Aurelia is a night location until the last two days.** On Night 3 the Reef Walk is passable for about 7 real minutes at 19:15, just after dusk, and again at 07:40, before dawn. The player chooses which.
- **The Night 3 round trip fits, but only just.** From the tower, the stair and Undercliff take about 2 minutes each way. The Reef Walk is 30 s each way dry, or 60 s wading. That leaves 2–3 minutes on the wreck. This is deliberate for the vertical slice.
- **From Night 3, high water cuts the shore.** For 3–4 in-game hours around each high water, the Undercliff, the South Strand and the outfall are closed. After Night 4 that cuts off the shore route to the Landing.
- **Days 1–5 never offer a safe daytime low water.** The Aurelia can be seen from the Undercliff by day, never reached. Days 6–7 finally allow a daylight salvage, which helps players preparing an ending.
- **The tide table in the watch room is printed and always accurate.**
- **The gameplay tide is one water plane** (URP water shader) moved by the tide system. It is not baked into the terrain. Waves wash the jetty every 40–60 s in a Gale, whatever the tide.

## 8. Flora

It is November in the North Atlantic, with constant salt wind and no grazing animals since 1871. **There are no trees.** Everything is low, wind-combed and wet. Art-direction rule from [art-and-audio](art-and-audio.md#visual-direction): the beam and the lamps are the only warm saturated colour. November's dead heather and bracken, naturally rust-brown, must therefore be graded **desaturated**: olive, umber and grey-brown, never orange.

| Zone | Where | Plants | Look |
|---|---|---|---|
| Sea-cliff turf | Headland, cliff tops everywhere | Short salt-burned grass, the stubs of sea thrift, scurvy grass | Thin, close-cropped by wind, bare granite showing through |
| Salt-spray rock | Cliff faces, the Teeth, the Landing | Grey crustose lichen; yellow-orange *Xanthoria* in a band above high water | Lichen is the one colour accent; keep it dull ochre, not orange |
| Moor | The plateau between the headland and the West block | Heather (brown-black, long past flowering), bleached moor-grass, bracken collapsed flat in sheltered dips, crowberry | Knee-high, wind-combed in one direction (from the west); rimed white on the coldest mornings |
| Bog | The Moss, the peat cuttings near the village | Sphagnum (dull red-green), cotton grass (white tufts, the only pale accent), soft rush | Wet, reflective, black peat cuts with stacked turves |
| Hill top | Cairn Hill above 70 m | Woolly fringe-moss, short heather, bare rock and the cairn | Grey-green, the most barren ground on the island |
| Gill | The Gill floor and walls | Ferns, mosses, liverworts. No flowers, no grass | Dark green-black, dripping; the only lush place, and it is never lit |
| Shore | Undercliff, Reef Walk, South Strand, North Strand, the harbour inlet | Bladderwrack and knotted wrack, kelp drifts above the tideline; no land plants below the storm line | Black-brown weed, bone-white shell and foam |
| Village | Ruins, lanes, churchyard, quay | Dead nettle and dock stalks where the houses stood; ivy on the chapel; one wind-bent dead sycamore in the churchyard; weed and barnacles on the quay steps | Rank and overgrown: the only place vegetation is taller than knee height |
| Keeper's garden | Walled plot beside the cottage | Marrow's kale (the only green thing still standing) and dug-over potato beds | The only cultivated ground; tells us Marrow lived here a long time |
| The Sounding | The sea stack | **Nothing.** No lichen, no weed, no birds | Bare black glassy rock; the absence is the point |

### Flora as a signal (optional, ties to Regard)

These are suggestions, not commitments:
- Where the beam has swept the shore night after night, the wrack is bleached and dead.
- Dead-fish tidelines form on the North Strand first.
- In the dark layer, Marrow's chalk routes follow lines where nothing grows: paths the Drowned have walked for 60 years.

### Building flora in Unity

- **Terrain details:** grass, heather clumps, rushes, cotton grass, bracken.
- **Placed meshes:** sea thrift tufts, the village ruins' nettles, the sycamore.
- **No terrain trees.**
- **Wind:** all detail meshes bend with a single global wind direction and strength, driven by the weather state (Lull to Gale).
- **Density:** highest in the village and the Gill, sparse on the cliff tops, none on the Sounding.

## 9. Building it in Unity

### Implementation

The island is generated, not hand-sculpted. Change the layout here first, then in code, then rebuild.

| Part | Location |
|---|---|
| Layout data (coastline, Gill, paths, named places, pads, ramps) | `Assets/Scripts/Editor/Island/IslandLayout.cs` |
| Height function (plateau, Cairn Hill, Gill, cliffs, beaches, seabed, the Teeth, Reef Walk) | `Assets/Scripts/Editor/Island/IslandHeightField.cs` |
| Builder (terrain tiles, splat painting, blockout shapes, markers, moving the legacy buildings) | `Assets/Scripts/Editor/Island/IslandBuilder.cs` |
| Scene gizmos: named place labels, beam sectors and range rings | `Assets/Scripts/Environment/Island/LayoutMarker.cs`, `BeamSectorGizmo.cs` |
| Generated assets (terrain data, blockout materials) | `Assets/Scenes/BlackHarborIsle/Island/` |

- **Rebuild:** menu **Lighthouse Keeper > Island > Rebuild Island**, with `BlackHarborIsle.unity` open. It takes ≈ 8 s and replaces everything under `===== TERRAIN ===== / Island (generated)`. The terrain data assets keep their GUIDs.
- **Hand edits:** never hand-edit objects under the generated root; a rebuild deletes them. Hand-placed content belongs in the other scene groups.
- **Legacy buildings:** the rebuild also moves the hand-built objects of the old draft. The lighthouse, engine house and cottage move to the headland (tower base at (0, 38, 0)). The dock moves to the Landing, pointing out of the cove, and the player start rides with it. The storage shed moves to the oil house. The water drops to MSL. This step is idempotent, and is also available alone as **Lighthouse Keeper > Island > Move Legacy Buildings To Layout**.
- **Batch mode:** `unity run <project> -- -executeMethod LighthouseKeeper.EditorTools.Island.IslandBuilder.BuildFromCommandLine [-islandPreview <png>]`. It opens the scene, rebuilds, saves, and optionally writes a top-down preview.

### Blockout status

| Built | Still a blockout primitive | Not built yet |
|---|---|---|
| Terrain: all regions, cliffs, the Gill, the Moss, the village bowl and harbour inlet, beaches, the Undercliff, the Strand Path ramp, the seabed, the Teeth, the Reef Walk, the causeway bed. Splat: moor, turf, granite, wet granite, shingle, peat, paths | Cargo lift, cliff stair, boathouse, platelayer's hut, tramway, Gill bridge, wireless hut and mast, chapel, cottages, quay, slipway, well, the Surge Memorial, the Beacon Ring, the Gull rope, the Aurelia, the Sounding, the lens quarry, the causeway (Lit layer), the cistern and tunnels | Cliff rock meshes, flora (details), terrain holes at tunnel mouths, the collapsed stair variant, the Saltmere skyline, NavMesh bakes (player and Drowned), the tide system's thresholds, a heightmap re-export for the two VFX that used the old one |


### Terrain

| Setting | Value |
|---|---|
| Tiles | 2 × 2 Unity Terrain tiles, each 1024 × 1024 m. World extent x −1536…+512, z −1024…+1024, leaving ≈ 430–450 m of sea around the island |
| Heightmap | 1025² per tile, ≈ 1 m per sample |
| Height | Terrain Y position −40, terrain height 160, covering seabed −40 m to +120 m MSL |
| Seabed | −35 m beyond ≈ 300 m offshore. The Teeth rise to −1…+1 m, so they break the surface at low tide. The seabed is walkable for the Drowned down to −10 m |
| Holes | Terrain holes only at tunnel mouths: village well, sea outfall, Gill-side vents |
| Material | URP Terrain Lit, at most 8 layers (two passes): granite, wet granite, heather moor, peat, turf, shingle, wet sand/wrack, path |
| Heightmap export | Re-add the `ExportHeightmap` component to the new terrain and re-export. The two VFX in `BlackHarborIsle.unity` that used the old export lost their texture when it was deleted |

### Not terrain

These are separate meshes, because a heightmap cannot make overhangs or geometry that switches on and off:
- **Cliff faces:** rock meshes over the terrain slope, for the headland, Gull Cliffs, the Gill walls and the west cliffs.
- **The Sounding:** a single sea-stack mesh plus the lens quarry interior.
- **The causeway:** a mesh in the Lit layer, shown only under a held N beam at night.
- **The Trust tunnels and cistern:** an interior kit below the terrain.
- **The cliff stair:** an intact version and a collapsed version, swapped during Night 4.
- **Distant views:** the mainland and Saltmere as a skyline impostor at 9 km.

### NavMesh

- **Player:** one bake. Put the tidal areas in their own NavMesh areas, enabled or disabled by tide height: the shore (Undercliff, South Strand, outfall; above +1.0 m) and the Reef Walk (above −1.0 m). This replaces the old pair of high-tide and low-tide bakes.
- **Drowned:** their own agent type, whose bake includes the seabed down to −10 m. The tide never disables it.

### Blockout order

1. Sculpt the plateau, headland, the Gill and the cliffs to the coordinates above. Place markers for every point in §4.
2. Walk the routes. Check the travel times in §5 with the real controller.
3. Add the beam-sector gizmo and the shadow volumes. Check the sector table in §6.
4. Add the tide plane. Check that the tidal routes open and close as in §7.
5. Then add the cliff meshes, the Sounding, flora and set dressing.

Night 3 (the vertical slice) needs the headland, the Landing, the oil house, the Undercliff and the Aurelia. Blockout should get these right first.

## 10. Decisions log

| Decision | Choice |
|---|---|
| Season | November 1931 |
| Clock | One speed day and night, 1 in-game hour ≈ 2 real minutes. Day 09:00–15:00 (a quarter of the cycle), night 15:00–09:00 (three quarters) (§2) |
| Arrival | The Providence lands Wren at the Landing at 12:00 on Day 1 |
| The village | A fishing village at the head of a harbour inlet on the west coast, the "Black Harbour" itself (§4) |
| The Drowned in water | They walk through water and on the seabed (§5) |
| The Gill | Dry and always dark (§4) |
| North Strand | Open from Day 1 |
| Landmarks | The Surge Memorial (East block, D1) and the Beacon Ring (west cliffs, D2) (§4) |
| Beacon basket rule | Lighting a basket lures West-block Lampwights for ≈ 1 in-game hour at the cost of a small Regard bump. Three baskets, each once per night (§4) |
| Gull Cliffs top | Dark at every setting, at 850 m (§6) |
| Light by day | The beam has no gameplay effect by day; the causeway is night only (§2) |
| Tides | Continuous through day and night, neap to spring across the campaign, peaking on Night 7. Only the Reef Walk needs low water; the shore only closes at high water (§7) |

## 11. Open questions

- **Weather timing.** The readme's weather states last 10–30 in-game minutes, which is only 20–60 real seconds. Is that intended, or should states last several real minutes?
