"""Validate a pair of Unity player logs before comparing them. Times in logs are µs."""
from pathlib import Path
import sys

RESIDENTS, START_SITES = 32, 30
BUILDING_RUSH = ["BuildingRush", str(RESIDENTS), str(START_SITES), "12"]


def require(condition, message):
    if not condition:
        raise ValueError(message)


def frame_windows(text, platform):
    rows = [line.split()[1:] for line in text.splitlines() if line.startswith("PROFILE ")]
    require("Exception:" not in text and rows and rows[0][:4] == ["begin", platform, "1280", "720"]
            and rows[-1] == ["done"], "wrong player, viewport or incomplete run")
    require(["scene", *BUILDING_RUSH] in rows, "unexpected settlement")
    names = ["normal", "noMSAA", "empty", "repeat"]
    require([row[1] for row in rows if row[0] == "phase"] == names, "unexpected windows")

    def read(kind, name):
        matches = [row[2:] for row in rows if row[:2] == [kind, name]]
        require(len(matches) == 1, f"expected one {kind} {name}")
        return matches[0]

    mask, msaa, samples = read("camera", "normal")
    require(mask != "mask=0" and msaa == "allowMSAA=True", "camera already restricted")
    for name in names:
        expected = ["mask=0" if name == "empty" else mask,
                    "allowMSAA=False" if name == "noMSAA" else msaa, samples]
        require(read("camera", name) == expected, "unexpected camera settings in "+name)
        require(read("phase", name)[1:] == ["299", "32", "30"], "progress changed")
        decisions = read("decisions", name)
        require(decisions[:3] == ["passes=299", "pickups=2", "claims=2"], "dispatch changed")
        slow = int(decisions[3].removeprefix("over33ms="))
        counts = list(map(int, read("paired", name)))
        require(len(counts) == 3 and min(counts) >= 0 and sum(counts) == slow <= 300,
                "invalid slow frame attribution")
        for group in ("frame", "tick", "refresh", "gc"):
            count, median, p95, worst = map(int, read("metric", name+"."+group))
            require(count == (299 if group == "tick" else 300) and 0 <= median <= p95 <= worst,
                    f"invalid {name}.{group}")


def parse(text, platform):
    require("Exception:" not in text, "player exception")
    rows = [line.split()[1:] for line in text.splitlines() if line.startswith("PROFILE ")]
    require(rows and rows[0][:4] == ["begin", platform, "1280", "720"], "wrong player or viewport")
    require(rows[-1] == ["done"], "incomplete run")
    metrics, phases, memory, snapshots = {}, {}, {}, {}
    scene = None
    for kind, *args in rows[1:-1]:
        name = args[0]
        if kind == "scene":
            require(scene is None and args == BUILDING_RUSH, "unexpected settlement")
            scene = args
        elif kind == "phase":
            ms, steps, people, sites = map(int, args[1:])
            require(name not in phases and ms >= {"idle": 300000, "travel": 60000}[name]
                    and steps > 0 and people == RESIDENTS and sites >= START_SITES, "invalid phase " + name)
            phases[name] = (ms, steps, people, sites)
        elif kind == "memory":
            index, managed, used, reserved = map(int, args)
            require(index == len(memory)-1, "missing or repeated restart")
            memory[index] = (managed, used, reserved)
        elif kind == "snapshot":
            require(name not in snapshots, "duplicate snapshot")
            snapshots[name] = args[1]
        elif kind in ("missing", "metric"):
            require(name not in metrics, "duplicate metric " + name)
            if kind == "missing":
                require(name.endswith(".gc"), "missing " + name)
                metrics[name] = None
            else:
                count, median, p95, worst = map(int, args[1:])
                require(count > 0 and 0 <= median <= p95 <= worst, "invalid metric " + name)
                metrics[name] = (count, median, p95, worst)
        else:
            raise ValueError("unexpected record " + kind)
    require(scene and len(phases) == 2 and len(memory) == 12, "missing phase or restart")
    for phase in phases:
        count = metrics[phase+".frame"][0]
        gc = metrics[phase+".gc"]
        require(count == metrics[phase+".refresh"][0] and (gc is None or gc[0] == count)
                and metrics[phase+".tick"][0] <= count, "inconsistent frame counts")
    require(metrics["travel.stream"][0] == metrics["travel.discovery"][0] ==
            metrics["travel.woodland"][0] == metrics["travel.fog"][0] ==
            metrics["travel.crossing"][0] == 20,
            "expected two return trips across five boundaries")
    require(metrics["setup"][0] == 1, "expected initial scene setup")
    require(metrics["save"][0] == 20, "expected 20 saves")
    if platform == "OSXPlayer":
        for key in ("frozen", "hud", "advance", "save"):
            control = metrics[key+".gc"]
            require(control is None or control[0] == (20 if key == "save" else 180),
                    "wrong control length " + key)
        require(snapshots == {"0": "True", "10": "True"}, "native snapshot failure")
    return phases, metrics, memory


def report(platform, result):
    phases, metrics, memory = result
    print(platform, "phase ms / steps / residents / sites", phases)
    print("sample       count   median      p95    worst  (ms except .gc in bytes)")
    for name, stats in metrics.items():
        if stats is None:
            print(name, "unavailable")
            continue
        count, *values = stats
        scale = 1 if name.endswith(".gc") else 1000
        print(f"{name:16}{count:5}", *(f"{v/scale:9.3f}" for v in values))
    print("MiB after collection (restart 0 through 10)")
    for i, label in enumerate(["managed", "Unity used", "Unity reserved"]):
        values = [memory[j][i] for j in range(11)]
        print(label, "unavailable" if min(values) <= 0 else
              " ".join(f"{n / 2**20:.2f}" for n in values))


if __name__ == "__main__":
    if len(sys.argv) == 4 and sys.argv[1] == "--frames":
        for platform, path in zip(("OSXPlayer", "WebGLPlayer"), sys.argv[2:]):
            frame_windows(Path(path).read_text(), platform)
            print(platform, "matched four 300-frame windows")
        sys.exit(0)
    if len(sys.argv) != 3:
        sys.exit("Usage: python3 Tools/profile-report.py [--frames] mac.log web.log")
    try:
        results = {platform: parse(Path(path).read_text(), platform)
                   for platform, path in zip(("OSXPlayer", "WebGLPlayer"), sys.argv[1:])}
        groups = (".residents", ".buildings", ".gardens", ".other")
        attributed = any(key.endswith(groups)
                         for _, metrics, _ in results.values() for key in metrics)
        for name in ("idle", "travel"):
            if attributed:
                for platform, (_, metrics, _) in results.items():
                    count = metrics[name+".frame"][0]
                    for group in groups:
                        key = name+group
                        require(key in metrics and metrics[key][0] == count, f"{platform} incomplete {key}")
            require(results["OSXPlayer"][0][name][2:] == results["WebGLPlayer"][0][name][2:],
                    "settlements diverged in " + name)
    except (ValueError, KeyError, IndexError) as error:
        sys.exit(f"Invalid profile: {error}")
    for platform, result in results.items():
        report(platform, result)
