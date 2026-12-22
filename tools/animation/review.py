"""Validate the Unity round-trip and package its samples as a standalone review."""
import json
import math
from pathlib import Path

root = Path(".animation-lab")
out = root / "combo"
source = json.loads((out / "motion.json").read_text())
data = json.loads((root / "Pilot2/samples.json").read_text())
errors = []
for pose, sample in zip(source["frames"], data["frames"], strict=True):
    x,y,z = pose["Sword"][1]
    tip = sample[data["names"].index("Tip")]
    errors.append(math.dist((-x,z,-y), [tip[k] for k in "xyz"]))
worst = max(errors)
print("Max tip error (m)", worst, "frame", errors.index(worst)+1)
if len(errors)!=73 or not all(e < .04 for e in errors):
    raise ValueError("Review sword retargeting before delivery")
template = Path(__file__).with_name("preview.html").read_text(encoding="utf-8-sig")
(out/"review.html").write_text(template.replace("DATA_HERE",json.dumps(data)),encoding="utf-8")
