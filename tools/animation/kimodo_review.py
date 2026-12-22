"""Judge a Kimodo clip retargeted onto the Fencer mannequin in Unity, and package a review.

Usage: python kimodo_review.py <generation.npz>
Reads .animation-lab/kimodo/frames.json (source, Blender metres) and
.animation-lab/Pilot2/kimodo-samples.json (Fencer in Unity). Contact windows come from the
generator's own heel flags (npz foot_contacts columns 0 = left heel, 3 = right heel).
"""
import itertools
import json
import math
import sys
from pathlib import Path

import numpy as np

PLANT_DRIFT, TRAVEL_RATIO_ERROR, STOP_SPEED = .02, .10, .05  # m, fraction, m/s

root = Path(".animation-lab")
out = root / "kimodo"
source = json.loads((out / "frames.json").read_text())
data = json.loads((root / "Pilot2/kimodo-samples.json").read_text())
contacts_raw = np.load(sys.argv[1])["foot_contacts"]
names, frames = data["names"], data["frames"]
n = len(frames)
assert n == len(source) == len(contacts_raw), f"frame count mismatch {n} {len(source)} {len(contacts_raw)}"


def runs(flags):
    found = []
    for flag, group in itertools.groupby(enumerate(flags), key=lambda x: x[1]):
        group = list(group)
        if flag:
            found.append([group[0][0]+1, group[-1][0]+1])
    return found


contacts = {"LeftFoot": runs(contacts_raw[:, 0]), "RightFoot": runs(contacts_raw[:, 3])}


def unity(f, name):
    p = frames[f][names.index(name)]
    return (p["x"], p["y"], p["z"])


def src(f, name):
    x, y, z = source[f][name]
    return (-x, z, -y)


failures, report = [], {}
for foot, windows in contacts.items():
    worst = max(math.dist(unity(f-1, foot)[::2], unity(a-1, foot)[::2])
                for a, b in windows for f in range(a, b+1))
    report[foot+" drift while planted (m)"] = round(worst, 4)
    if worst > PLANT_DRIFT:
        failures.append(f"{foot} slides {worst*100:.1f} cm while planted")

scale = data["humanScale"]["target"] / data["humanScale"]["source"]  # Unity scales root motion by this
s0, s1 = src(0, "Hips"), src(n-1, "Hips")
expected = math.dist(s0[::2], s1[::2]) * scale
r0, r1 = data["root"][0], data["root"][-1]
travel = math.hypot(r1["x"]-r0["x"], r1["z"]-r0["z"])
report["humanScale ratio Fencer/SOMA"] = round(scale, 3)
report["root travel (m)"] = round(travel, 3)
report["expected travel (m)"] = round(expected, 3)
if abs(travel-expected) > expected*TRAVEL_RATIO_ERROR:
    failures.append(f"root travel {travel:.2f} m differs from expected {expected:.2f} m")
tail = [math.hypot(data["root"][f]["x"]-data["root"][f-1]["x"], data["root"][f]["z"]-data["root"][f-1]["z"])*30
        for f in range(n-15, n)]
report["root speed last 0.5 s (m/s)"] = round(sum(tail)/len(tail), 3)
if sum(tail)/len(tail) > STOP_SPEED:
    failures.append("character does not come to a stop")

for key, value in report.items():
    print("KIMODO", key, value)
data.update(contacts=contacts, events={}, follow=True, noSword=True,  # unarmed clip: the prop would dangle
            title="Kimodo no manequim", subtitle="Texto: “A person takes two steps forward and stops.” · gerado pelo Kimodo, retargetado no Humanoid da Unity · 30 fps")
template = Path(__file__).with_name("step_preview.html").read_text(encoding="utf-8")
(out/"review.html").write_text(template.replace("DATA_HERE", json.dumps(data)), encoding="utf-8")
if failures:
    raise ValueError("Kimodo review failed: " + "; ".join(failures))
print("KIMODO PASS")
