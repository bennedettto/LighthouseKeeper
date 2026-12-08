## 1. Make the lighthouse one coherent simulation

Avoid having separate arbitrary meters for everything. I'd make three systemic forces interact:

1. Generator fuel controls how long the beacon operates.
2. The storm controls navigation, noise and visibility.
3. Beacon resonance represents how much attention the lighthouse has attracted from the greater entity.

Resonance should initially be hidden. Don't put "ELDRITCH SUMMONING: 42%" on the HUD. Let the player discover it through the world.

At first:
> More light = more safety.

Later:
> More light = more safety now, but something is noticing.

Eventually:
> Turning the light off may be the only way to save the world—but you're surrounded by shades.

That's an excellent horror dilemma because there is no safe state.


## 2. Do not turn fuel into a constant stopwatch

This is the most important lesson from Amnesia: The Bunker.

Its generator system is excellent, but one detailed negative review describes constantly racing the fuel timer and therefore being unable to stop and enjoy the atmosphere. 

For your game, fuel should cause planning, not constant sprinting.

A good structure would be enough fuel for roughly two normal expeditions from a fully prepared lighthouse. The player therefore thinks:
> "I have enough light for this trip and probably one more. Do I search the wreck for extra diesel, or repair the radio first?"

That's much stronger than:
> "Timer timer timer timer timer."

Give the lighthouse a large physical fuel gauge that players learn to read from across the generator room. Have the engine audibly change at 50%, 25%, and near-empty.
The player should develop an instinct for its condition without consulting UI.


## 3. The storm should be gameplay, not decoration

You have a superb opportunity here. Don't implement rain + wind + screen effects and call it a storm.

Make weather produce tactical decisions. Heavy wind could conceal footsteps from shades but also drown out their sounds. Lightning can reveal a shade fifty metres away for half a second. Waves can temporarily make a shoreline route impassable. Wind can blow open unsecured doors. Electrical strikes can knock sections of the lighthouse grid offline. Fog can reduce sight while making the lighthouse beam dramatically visible.

Most importantly, weather should be predictable enough to exploit. If players understand:
> "When thunder hits, I can sprint."
you've turned atmosphere into a mechanic.


## 4. Shades need readable rules

Don't make them omniscient supernatural AI.

That creates frustration, not fear.

A shade should have understandable states—unaware, suspicious, hunting and repelled—even if you never expose those labels.

The player learns things such as:
- Shades dislike direct beacon light.
- They notice sudden movement.
- They can hear metal objects during quiet weather.
- They lose track of you more easily during heavy rain.
- Lightning briefly reveals them.
- Some react to artificial light differently from lighthouse light.

Crucially: never secretly teleport a shade behind the player because you want a scare.

If a monster catches the player, they should eventually be able to say:
> "I know exactly what mistake I made."

That's where systemic horror becomes compelling.


## 5. Don't give the player conventional combat

This concept becomes weaker if the player eventually finds a shotgun and starts farming shades.
Several of these games demonstrate the problem: repeated combat rapidly converts horror creatures into routine obstacles. Silent Hill 2 negative reviews specifically complain about increased enemy quantity causing precisely this effect. 

But helplessness is not the same as having no agency.

Give the player defensive tools instead:
- Tool	Immediate benefit	Cost
- Flare	Forces shades away	Extremely visible; raises beacon resonance
- Hand lamp	Creates portable safety	Limited charge/fuel
- Signal horn	Draws shades away	May attract others
- Shutter controls	Blocks lighthouse beam from one sector	That area of the island becomes dangerous
- Emergency generator boost	Greatly intensifies beacon	Burns fuel quickly + increases summoning
- Fuse / breaker	Re-routes power	Makes another location dark
- Lightning rod equipment	Protects generator	Requires dangerous exterior repair

Now the player isn't powerless. They're constantly choosing which problem to create.


## 6. Make the lighthouse beam physically matter

This could be your signature mechanic. Don't treat the beacon as merely "generator = ON".

Let the rotating beam interact with the world. You might have a visible rotating safe zone sweeping across the island. A player trapped outside could wait for the beam:

```
darkness
darkness
shade approaching
darkness
LIGHT
shade recoils
player runs
darkness again.
```

That alone could produce incredible moments. Later, this becomes horrifying when the player realizes that every sweep of the beam is also doing something else.

Perhaps impossible objects only exist while illuminated. Perhaps the beam starts catching enormous silhouettes beyond the horizon.
Perhaps ships that cannot possibly exist answer it. Eventually the player notices that the lighthouse doesn't seem to be guiding ships away from the rocks.

It is guiding something toward the island.


## 7. Make exploration permanently change the island

Avoid the CONSCRIPT problem where backtracking through familiar territory becomes dead time. Whenever the player revisits an area, at least one of these should have changed:

the weather, geometry, shade population, corruption, story information, accessibility or tactical possibilities.

Also let exploration create permanent shortcuts:
- Repair a cargo lift.
- Lower a rope.
- Unlock a maintenance tunnel.
- Restore an island tram.
- Break open a storm drain.

Players should gradually master the physical island while losing confidence in its metaphysical reality. That's an excellent horror progression.


## 8. Your narrative twist should leak into the mechanics early

Do not save:
> "SURPRISE! THE LIGHT WAS EVIL!"
for the final cutscene.

That would turn an excellent premise into a plot twist. Instead, make players slowly suspect it themselves.

Night one: the lighthouse protects you.

Night two: dead fish appear wherever the beam touches the ocean.

Night three: shades start desperately trying to avoid the beam rather than simply fearing it.

Then you find records from the previous keeper: He wasn't struggling to keep the lighthouse running. - He was trying to shut it down.

That changes the player's understanding of everything they've been doing.

The strongest psychological horror gives the player retroactive guilt.

Every fuel can they proudly collected earlier now means something different.


## 9. Let the horror escalate by changing rules, not adding enemy HP

A good campaign might roughly behave like this:
1. Night 1 — Learn. Maintain the beacon. Encounter shades. Learn fuel, weather and routes.
2. Night 2 — Master. Wider exploration, shortcuts, equipment repairs. Player feels increasingly competent.
3. Night 3 — Doubt. Evidence appears that the light is harmful. Strange events synchronize with the beacon.
4. Night 4 — Conflict. Strong light is still your best protection from shades, but operating it visibly changes the island and the sea.
5. Final night — Choice through play. Instead of selecting Ending A/B from dialogue, the player's strategy determines the conclusion: fully feed the beacon, partially disable it, extinguish it, redirect it, or perhaps attempt something discovered through optional exploration.
Notice that you don't need "Shade Level 1 → Shade Level 5".

The player's understanding changes.

That's much scarier.


## 10. Reward curiosity; never punish it arbitrarily

Amnesia: The Bunker gets praise for open-ended problem solving, but some critical reviews argue that experimenting often consumes precious resources without producing results despite the game implying that creativity is supported.

So establish a design rule:

> If something looks usable, it should probably be usable.

If a player sees a rope, perhaps it can secure something. If they see fuel, it can burn. If they see a breaker, power can be routed. If a door looks physically weak, several physical solutions should work.

You don't need hundreds of immersive-sim interactions. You need consistency.

Better 20 objects with meaningful rules than 500 decorative props.


## 11. Preserve mundane lighthouse work

This is something I would take directly from what works about Ironbark Lookout.

Players enjoy inhabiting believable lonely jobs. They actually wanted more time doing the job before the conventional horror took over. 

So let me:
- check barometric pressure.
- Log weather observations.
- Clean soot from the lens.
- Restart breakers.
- Listen to marine radio broadcasts.
- Check the foghorn.
- Repair window shutters.
- Record ships passing offshore.
- Inspect the generator.

These aren't filler if they later become horror mechanisms. 

Imagine routinely logging ships every night. Then one night:

03:17 — LIGHT OBSERVED EAST. NO REGISTERED VESSEL.

Next rotation:

there are three.


## 12. Sound may be more important than graphics

Several successful titles above receive disproportionately strong praise for atmosphere and sound. Still Wakes the Deep and Silent Hill 2 especially demonstrate how much audio contributes to dread. 

Your location gives you extraordinary material:

- generator rhythm
- lens machinery grinding overhead
- rain against glass
- loose cables hitting the tower
- waves against cliffs
- distant foghorns
- radio interference
- wind through masonry
- footsteps below
- something knocking during thunder
- the generator briefly misfiring

Use the generator as a subconscious heartbeat. After two hours, players should recognize its normal sound.

Then you don't need a jumpscare. Simply change one beat.
chug-chug-chug-chug…

chug-chug…

Silence.

That can be terrifying.


## 13. Keep the campaign concentrated

The reviews repeatedly punish horror games that stretch a great idea past its ability to generate new situations: CONSCRIPT, Silent Hill 2, No, I'm not a Human, Still Wakes the Deep and others all receive some version of this criticism. 

For this concept I would much rather build an exceptional 5–7 hour game than a 12–15 hour one.

Every hour should materially change the situation.

Don't turn:
> collect fuel → return → collect fuel → return

into your whole game.

Instead:
- collect fuel
- repair fuel depot
- choose between radio parts and fuel
- storm destroys old route
- discover underground cistern
- learn lighthouse history
- realize beam is changing things
- decide whether fuel is even desirable anymore.

The verb stays similar, but its meaning changes.