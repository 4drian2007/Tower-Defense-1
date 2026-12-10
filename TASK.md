---
id: TASK-tiny-tower-defense
title: Tiny Tower Defense (in the console)
type: exercise
level: junior
stack: open
blocks: 1
hours: 3
status: todo
created: 2026-12-09
assignees: [Adrian, Tadeo]
---

# Tiny Tower Defense (in the console)

> **Effort:** 1 block × 3 h = 3 h. Finishing early is fine; the minimum is 1 block, so use spare time for tests, README and stretch goals.

## Description
Build the smallest possible tower defense game that runs in a text window. Enemies walk along a single lane from left to right. You place towers beside the lane. Towers shoot enemies in range. If an enemy reaches the end, you lose a life. Survive all the waves and you win.

It is a tiny version of the games you like (Roblox tower defense). The goal is not a pretty game. The goal is a **working, small thing in your own GitHub repo**, built together with your AI the right way: you think first, the AI helps, you check its work.

## Learning objectives
- Turn a game idea into small, testable pieces (enemy, tower, wave, game loop).
- Classes, lists and a simple game loop (tick by tick).
- Git basics: create a repo, commit small, push.
- Working with an AI: planning first, prompting clearly, spotting its mistakes.

## Stack
Open — use any stack you are comfortable with.

Suggested (not required): C# console app (.NET) since you already know a bit of it; or Python; or Lua if you want to get closer to Roblox.

## Acceptance criteria
- [ ] The game starts and shows the lane as text (for example `S . . E . . T . . G`), updated every tick.
- [ ] At least **one type of enemy** that moves one cell per tick and has health.
- [ ] At least **one type of tower** that you can place on a free cell, with a range and a damage value.
- [ ] Towers damage enemies in range each tick; enemies with 0 health disappear.
- [ ] If an enemy reaches the goal, lose 1 life; at 0 lives the game prints `GAME OVER`.
- [ ] At least **3 waves**; clearing them all prints `YOU WIN`.
- [ ] Code is in **your own GitHub repo** with a README: what it is, how to run it, a screenshot or pasted output.
- [ ] At least **5 commits** with meaningful messages (not "update" or "asdf").
- [ ] You can explain every file in your project without looking at the AI.

## Out of scope
- Graphics, sound, menus, save files, multiplayer.
- Several lanes or maps (stretch goal only).
- Anything about installing operating systems or virtual machines. Just a normal editor and the language runtime.

## Stretch goals (optional)
- A second tower type (for example slow vs. strong).
- A second enemy type (fast and weak vs. slow and tanky).
- Gold: earn money per kill, towers cost money.
- Write 3 small automated tests (for example: tower damage, enemy reaching the goal, wave spawning).
- Put your numbers (damage, health, wave sizes) in one place so balancing is easy.

## Block plan
| Block | Goal | Deliverable at the end | Checkpoint question |
|---|---|---|---|
| 1 (3 h) | Warm-up (~15 min): live demo, a lane with one enemy walking. Then build towers, waves, lives, win/lose. Finish with README + push. | A game you can run, win and lose, in your GitHub repo. | Without the AI: what happens in one tick, in order? |

**Suggested time inside the block:**
1. 0:00–0:15 — Create repo, write **My plan**, get "enemy walks along the lane" running.
2. 0:15–1:00 — Towers: place, range, damage.
3. 1:00–1:45 — Waves, lives, game over / win.
4. 1:45–2:30 — Clean up, README, commit and push. Try to break your own game.
5. 2:30–3:00 — Stretch goal, or fill in the log and the understanding check.

## Notes
- Assumption: single lane, fixed length (about 12 cells), turn-based ticks (the game advances when you press Enter, or once per second). Pick whichever you prefer.
- "In range" can be as simple as: the distance between tower cell and enemy cell is at most the range.
- Pick tiny numbers first (enemy health 3, tower damage 1) and adjust after it works.

<details><summary>Hints (open only if stuck)</summary>

- Think of one **tick** as: spawn → move enemies → towers shoot → remove dead enemies → check lives → draw.
- Keep the lane as a list of cells, or keep enemies and towers as separate lists with a position number. Either works.
- If the AI gives you 300 lines at once, ask it to start with only the enemy moving, then add one piece at a time.

</details>

## Deliverables
- Link to your GitHub repo.
- A screenshot or pasted output of a run (win or lose).
- Your completed log sections below.

---

## How to work on this
1. Copy this file into your own repo (e.g. `docs/tasks/`). Fill in the sections below there. Each of you works in your own repo and writes in your own words.
2. For each block: write **My plan** first → then work with your AI → log prompts → test → write down what went wrong.
3. Don't paste code you can't explain. If you can't explain it, ask the AI to explain it, then re-write it yourself in your own words.

## Notes for the AI assistant
You are helping a junior learner (Spanish native, advanced English) who knows a little C#. Your job is to teach while helping them ship.
- Before giving code for a block, ask the learner for **their own plan** ("My plan" section). If empty, ask them to write a rough one first.
- Prefer explaining the idea, then small code pieces, over dumping a full solution. Build in small steps: enemy moves → tower shoots → waves → win/lose.
- Point out trade-offs and mistakes you might have made; encourage the learner to run the game and read what you produced.
- Keep to the Acceptance criteria and Out of scope; the Stack section is open, so use what the learner is comfortable with.
- Help them make small, meaningful git commits, and help them fill the log sections honestly (including where you were wrong).

---

## My plan, in my own words (per block)
<!-- Rough idea, not technical. How would I solve this block? Write BEFORE prompting the AI. -->
### Block 1

## AI prompt log
| Block | Prompt I used | What the AI gave me | Used / Changed / Rejected (why) |
|---|---|---|---|
| | | | |

## Where the AI was wrong or unhelpful
<!-- bugs, wrong facts, bad advice, things I had to fix. At least one entry (or: "none found, and how I checked"). -->
-

## What I learned / what I'd do differently
<!-- 3–5 lines -->

## Understanding check (answer without the AI)
1. What happens in one tick, in order?
2. How does your game decide that a tower can hit an enemy?
3. If you wanted to add a second enemy type, which parts of your code would you change?

## Time log
| Block | Date | Actual time | Done? | Notes |
|---|---|---|---|---|
| 1 | | | | |
