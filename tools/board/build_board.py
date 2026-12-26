"""Gera production/board/index.html, o quadro visual de sprints e stories.

Lê as stories (production/epics/*/story-*.md), os status de sprint (production/sprints/sprint-NNN-status.yaml e
production/sprint-status.yaml), o marco M1, as aprovações de QA e os commits com "Story: <id>". Só observa: não
julga nem muda nada. Uso: python tools/board/build_board.py
"""
import glob
import io
import json
import os
import re
import subprocess
from datetime import date

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))


def read(path):
    with io.open(os.path.join(ROOT, path), encoding="utf-8") as f:
        return f.read()


def field(text, name):
    m = re.search(r"^> \*\*" + re.escape(name) + r"\*\*: (.+)$", text, re.M)
    return m.group(1).strip() if m else ""


def stories():
    result = []
    for path in sorted(glob.glob(os.path.join(ROOT, "production/epics/*/story-*.md"))):
        text = read(path)
        epic = os.path.basename(os.path.dirname(path))
        num = re.match(r"story-(\d+)", os.path.basename(path)).group(1)
        title = text.split("\n", 1)[0]
        title = title.split(": ", 1)[1] if ": " in title else title
        result.append({
            "id": f"{epic}-{num}",
            "epic": epic,
            "title": title.strip(),
            "status": field(text, "Status") or "?",
            "type": field(text, "Type"),
            "estimate": field(text, "Estimate"),
            "updated": field(text, "Last Updated"),
            "file": os.path.relpath(path, ROOT).replace("\\", "/"),
        })
    return result


def parse_status(text):
    head = {}
    for key in ("sprint", "goal", "start", "end"):
        m = re.search(r"^" + key + r":\s*\"?(.*?)\"?\s*$", text, re.M)
        head[key] = m.group(1) if m else ""
    items = []
    for block in re.split(r"\n  - id: ", text)[1:]:
        sid = block.split("\n", 1)[0].strip().strip('"')
        get = lambda k: (re.search(r"^\s+" + k + r":\s*\"?(.*?)\"?\s*$", block, re.M) or [None, ""])[1]
        items.append({"id": sid, "status": get("status"), "completed": get("completed"),
                      "days": get("estimate_days")})
    return head, items


def sprints():
    found = {}
    for path in sorted(glob.glob(os.path.join(ROOT, "production/sprints/sprint-*-status.yaml"))):
        head, items = parse_status(read(path))
        found[int(head["sprint"])] = {"head": head, "items": items}
    head, items = parse_status(read("production/sprint-status.yaml"))
    found[int(head["sprint"])] = {"head": head, "items": items}
    result = []
    for n in sorted(found):
        head = found[n]["head"]
        qa = glob.glob(os.path.join(ROOT, f"production/qa/qa-signoff-sprint-{n:03d}-*.md"))
        verdict = ""
        if qa:
            m = re.search(r"### Verdict: (.+)", read(os.path.relpath(qa[0], ROOT)))
            verdict = m.group(1).strip() if m else ""
        result.append({"n": n, "goal": head["goal"], "start": head["start"], "end": head["end"],
                       "verdict": verdict, "items": found[n]["items"]})
    return result


def commits():
    log = subprocess.run(["git", "log", "--format=%h%x1f%ad%x1f%s%x1f%b%x1e", "--date=short"], cwd=ROOT,
                         capture_output=True, text=True, encoding="utf-8").stdout
    by_story = {}
    for entry in log.split("\x1e"):
        parts = entry.strip("\n").split("\x1f")
        if len(parts) < 4:
            continue
        sha, day, subject, body = parts
        m = re.search(r"^Story:\s*(.+)$", body, re.M)
        if not m:
            continue
        for sid in re.split(r",\s*", m.group(1).strip()):
            key = sid.strip()
            known = by_story.get(key)
            # O log vem do mais novo ao mais velho: o commit de código vence o de docs que só fecha a story.
            if known is None or (known["subject"].startswith("docs") and not subject.startswith("docs")):
                by_story[key] = {"sha": sha, "date": day, "subject": subject}
    return by_story


def milestone():
    text = read("production/milestones/m1-primeiro-golpe.md")
    goal = re.search(r"## Success Criteria\n(.*?)\n## ", text, re.S).group(1)
    criteria = [{"done": l.startswith("- [x]"), "text": l[6:].strip()} for l in goal.splitlines() if l.startswith("- [")]
    return {"name": "M1 · Primeiro golpe", "criteria": criteria}


def main():
    data = {
        "generated": date.today().isoformat(),
        "stories": stories(),
        "sprints": sprints(),
        "commits": commits(),
        "milestone": milestone(),
    }
    template = read("tools/board/template.html")
    payload = json.dumps(data, ensure_ascii=False).replace("</", "<\\/")
    out = template.replace("/*DATA*/null", payload)
    os.makedirs(os.path.join(ROOT, "production/board"), exist_ok=True)
    with io.open(os.path.join(ROOT, "production/board/index.html"), "w", encoding="utf-8") as f:
        f.write(out)
    done = sum(1 for s in data["stories"] if s["status"] == "Complete")
    print(f"board: {len(data['stories'])} stories, {done} completas, {len(data['sprints'])} sprints")


if __name__ == "__main__":
    main()
