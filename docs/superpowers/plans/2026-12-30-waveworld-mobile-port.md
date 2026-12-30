# WaveWorld Mobile Web Port Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Rebuild the shipped version of WaveWorld (a 2017 Unity 5.5 side-scroller) as a web game playable on a phone.

**Architecture:** A Python script turns the Windows build into JSON and WAV files; a converter slims that into the game's data. The TypeScript game simulates with planck.js (a Box2D port) at a fixed 60 Hz, with game rules kept free of rendering, and Phaser 3 draws, plays sound and reads touch.

**Tech Stack:** TypeScript, Vite, Phaser 3, planck, Vitest, Playwright (phone emulation), ffmpeg (audio), Python 3 (extraction only).

**Spec:** this file, sections "Source material" to "Original behaviour". There is no separate design doc.

## Start here

| What | Link |
|---|---|
| Original game repo (read only) | https://github.com/flpymonkey/WaveWorld |
| Shipped build: port **this** | https://github.com/flpymonkey/WaveWorld/tree/5cec35e44a6d361f852a6e801a437a45211158a2/gameV8_Data |
| Source art and sounds | https://github.com/flpymonkey/WaveWorld/tree/5cec35e44a6d361f852a6e801a437a45211158a2/Assets |
| Old source code (history only, **do not port**) | https://github.com/flpymonkey/WaveWorld/tree/5cec35e44a6d361f852a6e801a437a45211158a2/Assets/Scripts |
| Decompiled shipped code (authoritative) | https://github.com/flpymonkey/AdventurePygame/tree/claude/lucid-pascal-d1jy9n/docs/waveworld-port/shipped-src |
| Extraction script | https://github.com/flpymonkey/AdventurePygame/blob/claude/lucid-pascal-d1jy9n/docs/waveworld-port/extract.py |

```bash
git clone https://github.com/flpymonkey/WaveWorld ../WaveWorld
git -C ../WaveWorld checkout 5cec35e44a6d361f852a6e801a437a45211158a2
python3 -m venv .venv && .venv/bin/pip install UnityPy==1.26.2 TypeTreeGeneratorAPI==0.0.10
.venv/bin/python docs/waveworld-port/extract.py ../WaveWorld extracted
# Expected: objects 1622 errors 0 []
```

## Source material

- `extracted/level1.json`: list of objects `{id, name, tag, layer, active, world: {x, y, rotationDeg, scaleX, scaleY}, components: {<Type>: [ {pathId, ...fields} ]}}`. Components are **always lists** (the player has two box colliders). Object references are `{m_FileID, m_PathID}`; `m_PathID` matches a component's `pathId` or an object's `id`. `tag` 20000 is `hazard`, 6 is `Player`.
- Sprite renderers carry `spriteName`, `spriteSize` (world units before scale) and `spritePivot`. A null `spriteName` with no PNG is expected for Unity built-ins.
- Collider sizes, offsets, radii and points are local: multiply by `world.scaleX/Y`. `m_BodyType`: 0 dynamic, 1 kinematic, 2 static.
- `extracted/meta.json`: gravity -9.81, camera orthographic size 10.584 (half the view height, in units).
- Units are Unity units, y up. Use them directly as planck metres.
- **Art gap:** the build's texture data (`sharedassets0.assets.resS`, `sharedassets1.assets.resS`) is not in the repo. PNGs under `Assets/` match 1341 placed sprites by name; 264 have none (92 of those are Unity built-ins). Matching is by name only, so check each picture looks right. Scale each PNG to `spriteSize`, not to its own pixel size.
- **No art for:** chickens (`chicken-2 - Copy (9)`), `saw_*`, `shark_*`, `toxic cloud`, `anvil`, `house 2`, `barrel`, `crate`, `tree`, `rock 1 spikescloud platform`, `back (2)`, shop icons, `jump_stationary_*`, `animation_*`, text sprites. Use simple original placeholders, one file per sprite name so real art can be dropped in. If the owner finds the two `.resS` files, put them in `gameV8_Data/` and re-extract.

## Original behaviour

Read the C# for detail. The numbers that matter:

| Thing | Value |
|---|---|
| Player run speed | 5 units/s, set on position directly |
| Jump | only when grounded: upward impulse 10 (mass 1) **and** an instant +1 unit in y |
| Grounded | the foot **trigger** collider touching anything that is not a pickup |
| Player colliders | solid box 9.527×13.561, offset (0.785, 0); foot trigger 5.101×1.669, offset (-1.080, -6.619); scale 0.2 |
| Self-righting | `PhysicsTest.cs`: per frame, rotate 3° back when beyond ±10°; beyond ±86° lose 1 health per frame |
| Health | 100; a `hazard` hit takes 10; 3 s immunity; sprite alpha 0.3 while immune |
| Hazards (tag) | 14 spike rock, 12 saw, 9 shark, 5 assasin rock. Chickens are not hazards |
| Pickups | jump ×1.5, speed ×1.5, shield (invulnerable), each 5 s; coin +1 |
| Ground waves | 960 kinematic `wavebit`s, 1.36 units apart, moving only vertically |
| Wave formula | `goal = Σ h / (1 + (x - cx)² / w)` over 91 controllers; `vy = (goal - y + base) * k`; h=5, w=5, k=10, base=-4.52 |
| Wave controllers | move right at 10 units/s; past x=1500 they jump to x=-20 |
| Chasing wave | 3 `waveXmotion` sprites: vx=8, vy=0.5·sin(t); stop while the shop is open. Touching one (`GameOver`) opens the shop |
| Falling houses | `activateWhenRender`: become dynamic when first on screen, mass = `eventualMass` (100 to 99999999) |
| Kill zone | `killcollider` destroys whatever collides with it |
| Cloud platforms | one-way, solid from above |
| Camera | centred at (player.x + viewWidth/4, player.y + 2) |
| Parallax | `Parallaxing.cs`, smoothing 0.5 |
| Shop opens | health reaches 0, or the chasing wave touches the player |
| Shop items | `ShopOptionScript.type`: 0 exit, 1 jump, 2 max health, 3 speed |
| Shop price | 10 × 2^(times bought); max 5 purchases; each gives ×1.25, compounding |
| Shop exit | reloads the level; coins and purchases carry over |
| Controls in original | A/D move, W jump or buy, A/D select in shop, S to select exit |
| Music | `Wave song` loops from the start; `wilhelm-scream` once when the shop opens; `buy` / `nobuy` |

The chasing wave (8) is faster than the starting player (5). That is what the code says; upgrades are how you outrun it. Do not "fix" it without asking.

## Global Constraints

- The shipped build wins over `Assets/` wherever they differ.
- New code lives in `web/` in `flpymonkey/AdventurePygame`, branch `claude/lucid-pascal-d1jy9n`. Leave the pygame files alone.
- Landscape on a phone, touch first; keyboard A/D/W/S also works.
- Physics and rules run at a fixed 60 Hz so per-frame behaviour matches.
- `web/src/sim/` imports no Phaser and no DOM.
- Placeholder art is original. `snorlax_asleep` gets an original sleeping creature.
- Ask the owner before deploying anywhere public.

## Assumptions to confirm with the owner

1. planck.js + Phaser: recommended to the owner, who then asked for this plan without naming another option.
2. Coins and upgrades are saved in `localStorage`. The original loses them on quit.
3. Hosting (GitHub Pages or Vercel) is undecided.

## Review Focus

1. Two thumbs at once (run + jump): both register; lifting one does not cancel the other.
2. Phone locked or tab hidden: the game pauses and does not fast-forward on return.
3. Portrait or rotation mid-run: shows "rotate your phone", keeps state.
4. Slow phone: the sim caps catch-up at 5 steps per frame; nothing tunnels through the ground.
5. Corrupt or missing saved data: starts fresh with no crash.

## File Structure

```
web/
  tools/convert.ts        extracted/ -> public/data/level.json, public/art/, public/audio/
  src/data/types.ts       LevelData types
  src/sim/world.ts        planck world, fixed step, contacts
  src/sim/waves.ts        wave formula and controllers
  src/sim/player.ts       movement, jump, health, self-righting
  src/sim/entities.ts     hazards, props, pickups, chasing wave
  src/sim/shop.ts         prices, purchases, save/load
  src/view/GameScene.ts   sprites, camera, parallax, culling
  src/view/Hud.ts         health, coins, touch buttons, shop screen
  src/view/audio.ts
  test/*.test.ts
```

---

### Task 1: Scaffold and level data

**Files:** Create `web/` (Vite + TS + Vitest), `web/tools/convert.ts`, `web/src/data/types.ts`, `web/test/convert.test.ts`

**Interfaces — Produces:**
```ts
type Shape = { kind:'box'|'circle'|'polygon'|'edge'; sensor:boolean; oneWay:boolean; offset:[number,number];
  size?:[number,number]; radius?:number; points?:[number,number][] }   // world units, scale applied
type Entity = { id:number; kind:string; x:number; y:number; rotationDeg:number; body:'dynamic'|'kinematic'|'static'|'none';
  mass:number; hazard:boolean; shapes:Shape[]; sprite?:{name:string;w:number;h:number;pivot:[number,number];order:number;flipX:boolean};
  eventualMass?:number }
type LevelData = { gravity:number; viewHalfHeight:number; waveControllers:{x:number}[]; entities:Entity[] }
```
`kind` is the object name with any ` (n)` suffix removed.

- [ ] Write `convert.test.ts`: 960 entities of kind `wavebit`; `waveControllers.length === 91`; 69 `coin`; hazards total 40; the `char` entity has 2 shapes, one a sensor.
- [ ] Run it; it fails because there is no converter.
- [ ] Implement `convert(extractedDir, assetsDir): LevelData`; also copy matched PNGs (downscaled to at most 512 px on the long side), write placeholders, and encode the 8 WAVs to `.m4a`.
- [ ] Run tests; pass. Commit, including the generated `public/` files so a build needs no Python.

### Task 2: World and waves

**Files:** `src/sim/world.ts`, `src/sim/waves.ts`, `test/waves.test.ts`

**Interfaces — Produces:** `createSim(level: LevelData): Sim`; `sim.step(input: Input): SimEvent[]` (always 1/60 s); `Input = {left,right,jump,down: boolean}`; `waveGoal(x: number, controllers: number[]): number` (the sum only, without base).

- [ ] Tests: `waveGoal(0,[0]) === 5`; `waveGoal(Math.sqrt(5),[0])` is 2.5; a controller at x=1500.1 is at -20 after a step; with no controller nearby a wavebit settles within 0.05 of y=-4.52.
- [ ] Fail, implement, pass, commit.

### Task 3: Player

**Files:** `src/sim/player.ts`, `test/player.test.ts`

**Interfaces — Produces:** `sim.player: {x,y,health,maxHealth,speed,jumpForce,grounded,facingRight,invulnerable,coins}`

- [ ] Tests on a flat floor: holding right for 60 steps moves 5±0.2 units; jump from grounded rises more than 4 units; a second jump press mid-air does nothing; a hazard contact gives health 90, and 90 again 2 s later, 80 after 3 s; releasing left while right is held keeps moving right.
- [ ] Fail, implement, pass, commit.

### Task 4: First playable on a phone

**Files:** `src/view/GameScene.ts`, `src/view/Hud.ts`, `index.html`, `test/e2e/play.spec.ts`

**Interfaces — Consumes:** `createSim`, `sim.step`, `sim.player`.

- [ ] Playwright test, landscape phone: holding the right button for 2 s increases `window.__sim.player.x`; right + jump held together both take effect; portrait shows the rotate message; hiding the page for 10 s does not advance the sim.
- [ ] Implement: fixed-step loop (max 5 steps per frame), camera and parallax per the table, draw only entities near the view, three touch buttons with multi-touch.
- [ ] Pass, commit, screenshot. **Stop and have the owner play it** to judge jump and wave feel before going on.

### Task 5: Hazards, props and the chasing wave

**Files:** `src/sim/entities.ts`, `test/entities.test.ts`; modify `GameScene.ts`

- [ ] Tests: the chasing wave moves 8 units in 60 steps and emits `{type:'shop'}` on touching the player; a house stays put until within view, then falls with its `eventualMass`; landing on a cloud platform from above holds, jumping from below passes through; a body hitting `killcollider` is removed.
- [ ] Implement; play animations from `extracted/animations.json` (chicken, saw, shark, coin, pickups, run cycle) where frames exist. Pass, commit.

### Task 6: Pickups, HUD and sound

**Files:** `src/sim/entities.ts`, `src/view/Hud.ts`, `src/view/audio.ts`, `test/pickups.test.ts`

- [ ] Tests: coin increments once and is removed; speed pickup gives 7.5 then 5 after 5 s; jump gives 15 then 10; shield blocks damage for 5 s; touching a pickup mid-air does not ground the player; two speed pickups 1 s apart end back at 5 (the original can leave a boost stuck on; fix it).
- [ ] Implement, with audio unlocked on first tap. Pass, commit.

### Task 7: Shop, restart and save

**Files:** `src/sim/shop.ts`, `test/shop.test.ts`; modify `Hud.ts`

**Interfaces — Produces:** `price(timesBought:number):number`; `buy(state, item:'jump'|'health'|'speed'): boolean`; `load(storage): Save`; `save(storage, s: Save)`; `Save = {coins:number; bought:{jump:number;health:number;speed:number}}`

- [ ] Tests: prices 10, 20, 40, 80, 160; buying with too few coins returns false; a 6th purchase returns false; two speed purchases start the next run at 5×1.5625; `load` of `"{bad"` returns an empty save.
- [ ] Implement a tap-to-select shop with an exit button that restarts. Pass, commit.

### Task 8: Install and deploy

**Files:** `web/public/manifest.webmanifest`, service worker, `web/README.md`

- [ ] Test: after one load, reloading offline reaches the game.
- [ ] Add the manifest (landscape, fullscreen) and caching. Ask the owner which host, then deploy and give them the URL. Commit.
