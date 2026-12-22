"""Judge the step-in combo round trip (Blender -> Unity) and package a standalone review.

Checks, all from world-space samples:
  * planted feet do not slide in Unity (only inside the contact windows);
  * the GameObject travels as far as the Blender hips did (root motion);
  * hips, feet and sword tip match Blender frame by frame once aligned;
  * the hand leaves the guard at both contacts and returns to it at the end;
  * two-handed clips (motion.json has "grip"): both hands stay on the handle.
Usage: python step_review.py [step|twohand]
"""
import json
import math
import sys
from pathlib import Path

PLANT_DRIFT, TRAVEL_ERROR, TRACK_ERROR, GRIP_ERROR = .01, .03, .04, .02  # metres
MIN_TRAVEL, MIN_REACH, MAX_RETURN = .5, .15, .02

root = Path(".animation-lab")
clip = sys.argv[1] if len(sys.argv) > 1 else "step"
out = root / clip
source = json.loads((out / "motion.json").read_text())
data = json.loads((root / f"Pilot2/{clip}-samples.json").read_text())
names, frames = data["names"], data["frames"]
assert len(frames) == len(source["frames"]) == len(data["root"]) == 73, "frame count mismatch"


def unity(frame, name):
    p = frames[frame][names.index(name)]
    return (p["x"], p["y"], p["z"])


def blender(frame, name, end=0):
    x, y, z = source["frames"][frame][name][end]
    return (-x, z, -y)  # Blender -Y forward -> Unity +Z forward


def sub(a, b):
    return tuple(i-j for i, j in zip(a, b))


failures = []
report = {}

# 1. Feet stay put while planted.
for foot, windows in source["contacts"].items():
    worst = max(math.dist(unity(f-1, foot), unity(a-1, foot))
                for a, b in windows for f in range(a, b+1))
    report[foot+" plant drift"] = worst
    if worst > PLANT_DRIFT:
        failures.append(f"{foot} slides {worst*100:.1f} cm while planted")

# 2. Root motion carries the GameObject as far as the hips travelled.
r0, r1 = data["root"][0], data["root"][-1]
travel = (r1["x"]-r0["x"], r1["z"]-r0["z"])
h = sub(blender(72, "Hips"), blender(0, "Hips"))
expected = (h[0], h[2])
report["root travel (x,z)"] = travel
report["hips travel in Blender (x,z)"] = expected
if math.dist(travel, expected) > TRAVEL_ERROR or travel[1] < MIN_TRAVEL:
    failures.append(f"root travel {travel} differs from Blender {expected}")

# 3. Same motion on both sides once the start offset is removed.
offset = sub(unity(0, "Hips"), blender(0, "Hips"))
for name, end in [("Hips", 0), ("LeftFoot", 0), ("RightFoot", 0), ("LeftHand", 0), ("RightHand", 0), ("Tip", 1)]:
    bname = "Sword" if name == "Tip" else name
    errors = [math.dist(sub(unity(f, name), offset), blender(f, bname, end)) for f in range(73)]
    worst = max(errors)
    report[name+" track error"] = (worst, errors.index(worst)+1)
    if worst > TRACK_ERROR:
        failures.append(f"{name} off by {worst*100:.1f} cm at frame {errors.index(worst)+1}")

# 4. The hand strikes away from the guard and comes back to it.
def hand(frame):
    return sub(unity(frame, "RightHand"), unity(frame, "Hips"))


for event, frame in source["events"].items():
    reach = math.dist(hand(frame-1), hand(0))
    report[event+" reach"] = reach
    if reach < MIN_REACH:
        failures.append(f"{event} barely leaves the guard ({reach*100:.1f} cm)")
back = math.dist(hand(72), hand(0))
report["return to guard"] = back
if back > MAX_RETURN:
    failures.append(f"hand ends {back*100:.1f} cm from the guard")

# 5. Two-handed grip survives Humanoid retargeting (Unity side only).
if "grip" in source:
    g = source["grip"]
    expected = {"RightHand": 0, "LeftHand": -g["gap"]}
    worst = (0, "", 0)
    for f in range(73):
        base, tip = unity(f, "Sword"), unity(f, "Tip")
        axis = sub(tip, base)
        length = math.dist(tip, base)
        axis = tuple(a/length for a in axis)
        for hand_name, along in expected.items():
            rel = sub(unity(f, hand_name), base)
            t = sum(r*a for r, a in zip(rel, axis))
            radial = math.dist(rel, tuple(t*a for a in axis))
            err = math.hypot(t-along, radial-g["offset"])
            if err > worst[0]:
                worst = (err, hand_name, f+1)
    report["grip error (m, hand, frame)"] = worst
    if worst[0] > GRIP_ERROR:
        failures.append(f"{worst[1]} leaves the handle by {worst[0]*100:.1f} cm at frame {worst[2]}")

for key, value in report.items():
    print("STEP", key, value)
if failures:
    raise ValueError("Step review failed: " + "; ".join(failures))
data["contacts"], data["events"] = source["contacts"], source["events"]
data["grip"] = source.get("grip")
data["title"] = "Montante, duas mãos, com passo" if "grip" in source else "Espada de uma mão, com passo"
template = Path(__file__).with_name("step_preview.html").read_text(encoding="utf-8")
(out/"review.html").write_text(template.replace("DATA_HERE", json.dumps(data)), encoding="utf-8")
print("STEP PASS")
