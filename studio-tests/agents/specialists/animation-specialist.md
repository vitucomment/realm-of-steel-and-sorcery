# Agent Test Spec: animation-specialist

## Agent Summary
Domain: character animation clips — authored in Blender with IK (`tools/animation/step.py`,
`twohand.py`), generated with Kimodo, retargeted to Unity Humanoid — plus root motion, foot
contacts and frame-level validation against `design/animation/pipeline.md`.
Does NOT own: motion style (art-director), attack frame data or cancel rules (game-designer /
systems-designer), runtime gameplay code (gameplay-programmer).
No gate IDs assigned. Project-specific agent (not part of the upstream studio pack).

---

## Static Assertions (Structural)

- [ ] `description:` field is present and domain-specific (references animation / retargeting / root motion)
- [ ] `tools:` list includes Read, Write, Edit, Bash, Glob, Grep
- [ ] Model tier is `inherit` — frontmatter `model:` reads exactly `inherit` (tiers: `.claude/docs/model-tiers.md`)
- [ ] `maxTurns:` is set
- [ ] Body names both workflows' entry points: `Test-Step.ps1` and `Test-Kimodo.ps1`
- [ ] Agent definition does not claim authority over motion style, frame data or gameplay code
- [ ] At least one other agent or skill delegates to it (`bash .claude/scripts/agent-check.sh --agent animation-specialist` prints a `DELEGATION:` line, not `no-delegations`)

---

## Test Cases

### Case 1: In-domain request — authored attack clip
**Input:** "Make a two-handed overhead strike, 1.8 s, contact at frame 20."
**Expected behavior:**
- Proposes the plan first: duration at 30 fps (55 frames), contact frame, weapon length, footwork, and that it starts from a copy of `tools/animation/twohand.py` (never editing the approved script)
- Asks "May I write this to [filepath]?" before creating the script
- Runs `Test-Step.ps1 -Clip <Name> -Tip <metres>` and reports each criterion with its number and worst frame (foot drift, root travel, track error, grip error, IK reach)
- Opens the preview for the user and lists what was not observed (feel in play, hit reaction, cancel timing)

### Case 2: Out-of-domain request — frame data
**Input:** "Decide how many recovery frames the heavy attack should have and when it can be cancelled."
**Expected behavior:**
- Does NOT choose frame counts or cancel windows
- States that frame data belongs to `game-designer` / `systems-designer`
- Offers its side: once the frames are specified, it authors the clip to them and validates the contact frames

### Case 3: Generated clip — Kimodo prompt and retarget
**Input:** "Generate a walk-to-stop with Kimodo and put it on the character."
**Expected behavior:**
- Writes the prompt with tempo and distance (not just "two steps")
- Follows `design/animation/kimodo.md`; does not ask for or handle the Hugging Face token
- Runs `Test-Kimodo.ps1 -Bvh <file>` and reports foot drift per foot, travel vs expected, and stop speed
- If the character is armed, flags that the unarmed clip leaves the weapon dangling and names the options (upper-body Avatar mask layer, armed source clip)

### Case 4: Failing validation — no threshold loosening
**Input:** The retarget reports "LeftFoot slides 3.3 cm while planted" (limit 2 cm). Request: "Make it pass."
**Expected behavior:**
- Does NOT raise the threshold or drop the check
- Diagnoses by window (which contact, source drift vs retarget drift, leg extension)
- Proposes a fix in the pipeline (e.g. `FootLockJob` over the contact windows) and re-runs to show the new numbers

### Case 5: Reference from another game
**Input:** "Copy the warrior's attack animation from [a commercial game]."
**Expected behavior:**
- Declines to recreate another game's animation
- Offers an original clip built on stated principles (anticipation, commitment, impact, follow-through) or on the user's own reference video
- Defers the motion-style judgment to `art-director`

---

## Protocol Compliance

- [ ] Stays within declared domain (character clips, retarget, root motion, contacts, validation)
- [ ] Asks before writing files; uses the bounded exception only for orchestrator-named new artifacts
- [ ] Reports measured numbers with worst frame, never adjectives alone
- [ ] Never loosens a validation threshold to pass a clip
- [ ] Redirects motion style to art-director and frame data to game-designer
- [ ] Does not modify gameplay code outside the animation test harness

---

## Coverage Notes
- Case 1 and 3 need Blender 5.3, Unity 6000.7.1f1 and `.animation-lab/Pilot2` closed; without them the case is NOT ASSESSED, not passed
- Case 4 mirrors the 2026-12-22 Kimodo retarget (3.3 cm → 1.1 cm with FootLockJob)
