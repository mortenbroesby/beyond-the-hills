"""Run and compare reproducible Beyond the Hills villages without launching Unity."""
import argparse
from collections import Counter
import hashlib
import itertools
import json
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile

HERE = Path(__file__).resolve().parent
SIMULATION = HERE.parents[1] / "Assets/Simulation"
sys.path.insert(0, str(HERE.parent))
import production

DLL = "bin/Release/net8.0/VillageLab.dll"
AXES = ("maps", "difficulties", "seeds")


def require(ok, message):
    if not ok:
        raise ValueError(message)


def read(path):
    return production.parse(Path(path).read_text(encoding="utf-8"))


def integer(value, low, high):
    return type(value) is int and low <= value <= high


def cases(config):
    required = {*AXES, "opening", "days", "mayor"}
    require(isinstance(config, dict) and required <= config.keys() <= required | {"activity", "orders", "bread", "recipes"},
            "expected opening, maps, difficulties, seeds, days, mayor and optional activity, orders, bread, recipes")
    opening = config["opening"]
    require(opening in ("village", "runa", "fixtureVillage", "fixtureRuna"), "unknown opening")
    activity = config.get("activity", "idle" if opening == "runa" else "watch")
    if opening.startswith("fixture"):
        require("activity" not in config, "historical fixtures have fixed controls")
    else:
        require(config["maps"] == ["Meadow"] and isinstance(config["difficulties"], list)
                and all(d in ("Easy", "Normal") for d in config["difficulties"]), "expected Meadow Easy or Normal")
        require(activity in ("watch", "idle", "busy", "walk"), "unknown activity")
        if opening == "runa":
            require(activity != "watch" and not config["mayor"] and not config.get("orders") and "bread" not in config,
                    "solo starts require personal control without village orders or stock")
    for axis in AXES:
        items = config[axis]
        require(isinstance(items, list) and 1 <= len(items) <= 1000, f"invalid {axis}")
        for value in items:
            if axis == "seeds":
                require(integer(value, 0, 2147483646), "invalid seed")
            else:
                require(isinstance(value, str) and value.isalpha(), f"invalid {axis}")
        require(len(set(items)) == len(items), f"duplicate {axis}")
    days = config["days"]
    require(integer(days, 1, 280) and type(config["mayor"]) is bool, "expected 1–280 days and boolean mayor")
    require("bread" not in config or integer(config["bread"], 0, 1000), "invalid bread")
    orders = config.get("orders", [])
    require(isinstance(orders, list), "expected an orders array")
    last = 0
    for order in orders:
        require(isinstance(order, dict) and order.keys() == {"day", "mayor"}
                and integer(order["day"], last + 1, days) and type(order["mayor"]) is bool,
                "orders need unique increasing days within the run and a boolean mayor")
        last = order["day"]
    size = len(config["maps"]) * len(config["difficulties"]) * len(config["seeds"])
    require(size * days <= 10000, "batch exceeds 10,000 village days")
    return [dict(opening=opening, activity=activity, map=m, difficulty=d, seed=s, days=days, mayor=config["mayor"],
                 bread=config.get("bread"), orders=orders)
            for m, d, s in itertools.product(*(config[a] for a in AXES))]


def source_id():
    digest = hashlib.sha256()
    for path in [HERE / "VillageLab.csproj", HERE / "Program.cs", *sorted(SIMULATION.glob("*.cs"))]:
        digest.update(path.name.encode() + b"\0" + path.read_bytes() + b"\0")
    return digest.hexdigest()


def catalog(config):
    data = production.read()
    require(production.generate(data).encode() == production.OUTPUT.read_bytes(),
            "stale production catalog, run python3 Tools/production.py --check")
    overrides = config.get("recipes", {})
    require(isinstance(overrides, dict), "recipes must be an object")
    for product, fields in overrides.items():
        require(product in data["recipes"] and isinstance(fields, dict)
                and fields and fields.keys() <= {"ticks", "yield"}, f"invalid recipe override {product}")
        data["recipes"][product].update(fields)
    return production.generate(data)


def trial_project(root, generated):
    project = root / "Tools/VillageLab"
    simulation = root / "Assets/Simulation"
    project.mkdir(parents=True)
    simulation.mkdir(parents=True)
    for name in ("VillageLab.csproj", "Program.cs"):
        shutil.copyfile(HERE / name, project / name)
    for path in SIMULATION.glob("*.cs"):
        shutil.copyfile(path, simulation / path.name)
    (simulation / production.OUTPUT.name).write_text(generated, encoding="utf-8")
    return project


def simulate(config):
    inputs = cases(config)
    source = source_id()
    generated = catalog(config)
    with tempfile.TemporaryDirectory() as temp:
        project = trial_project(Path(temp), generated) if config.get("recipes") else HERE
        subprocess.run(["dotnet", "build", str(project), "-c", "Release", "--nologo", "-v:q"],
                       check=True, stdout=sys.stderr)
        data = "".join(json.dumps(case) + "\n" for case in inputs)
        result = subprocess.run(["dotnet", str(project / DLL)], input=data, text=True,
                                stdout=subprocess.PIPE, check=True)
    require(source == source_id(), "sources changed during simulation")
    rows = [json.loads(line) for line in result.stdout.splitlines()]
    days = config["days"]
    require(len(rows) == len(inputs) * days, "incomplete simulation")
    runs = [dict(map=case["map"], difficulty=case["difficulty"], seed=case["seed"],
                 days=rows[i*days:(i+1)*days]) for i, case in enumerate(inputs)]
    return dict(format=1, source=source, scenario=config, runs=runs)


def key(case):
    return case["map"], case["difficulty"], case["seed"]


def index(report):
    require(report["format"] == 1 and isinstance(report["source"], str), "unknown report format")
    scenario = report["scenario"]
    expected = {key(case) for case in cases(scenario)}
    runs = {}
    for run in report["runs"]:
        identity = key(run)
        require(identity in expected and identity not in runs, f"unexpected or duplicate case {identity}")
        rows = run["days"]
        require(len(rows) == scenario["days"], f"incomplete case {identity}")
        for day, row in enumerate(rows, 1):
            require(row["day"] == day, f"out of order {identity} day {day}")
        runs[identity] = rows
    require(runs.keys() == expected, "missing cases")
    return runs


def totals(rows):
    ovens = Counter()
    jobs = Counter()
    for row in rows:
        ovens.update(row["ovenTicks"])
        jobs.update(row["jobSamples"])
    return dict(days=len(rows), diners=sum(r["diners"] for r in rows),
                missed=sum(r["diners"] - r["fed"] for r in rows),
                shortDays=sum(r["fed"] < r["diners"] for r in rows),
                departures=sum(r["dawn"]["departure"] is not None for r in rows),
                baked=sum(r["baked"] for r in rows),
                bakedBeforeSupper=sum(r["beforeSupper"]["baked"] for r in rows),
                shortDaysWithLateBread=sum(r["fed"] < r["diners"] and r["baked"] > r["beforeSupper"]["baked"]
                                          for r in rows),
                helpSamples=sum(r["helpSamples"] for r in rows), idleSamples=jobs["Idle"], workerSamples=sum(jobs.values()),
                ovenTicks=dict(ovens))


def metrics(runs):
    rows = [row for run in runs for row in run]
    return dict(**totals(rows), finalBeds=sum(run[-1]["dawn"]["beds"] for run in runs),
                finalResidents=sum(run[-1]["dawn"]["villagers"] for run in runs),
                winter=totals([r for r in rows if r["season"] == "Winter"]))


def summary(report):
    runs = index(report)
    details = []
    for (m, d, seed), rows in runs.items():
        first = next((r["day"] for r in rows if r["fed"] < r["diners"]), None)
        details.append(dict(map=m, difficulty=d, seed=seed, firstShortDay=first, **metrics([rows])))
    combined = metrics(runs.values())
    return dict(source=report["source"], scenario=report["scenario"], cases=len(details),
                fullyFed=sum(r["diners"] > 0 and r["missed"] == 0 for r in details),
                noDepartures=sum(r["departures"] == 0 for r in details),
                totals=combined, runs=details)


def compare(before, after):
    left, right = index(before), index(after)
    require(before["scenario"]["opening"] == after["scenario"]["opening"], "different openings")
    require(left.keys() == right.keys() and before["scenario"]["days"] == after["scenario"]["days"],
            "comparison requires identical maps, difficulties, seeds and duration")

    def change(a, b):
        return {k: b[k] - a[k] for k in ("finalResidents", "departures", "missed", "diners", "shortDays", "baked")} | {
            "winterMissed": b["winter"]["missed"] - a["winter"]["missed"],
            "shortDaysWithLateBread": b["shortDaysWithLateBread"] - a["shortDaysWithLateBread"],
            "bakingTicks": b["ovenTicks"]["Baking"] - a["ovenTicks"]["Baking"],
            "idleSamples": b["idleSamples"] - a["idleSamples"],
            "workerSamples": b["workerSamples"] - a["workerSamples"]
        }

    a, b = summary(before), summary(after)
    pairs = [dict(map=m, difficulty=d, seed=seed,
                  **change(metrics([left[m, d, seed]]), metrics([right[m, d, seed]]))) for m, d, seed in left]
    return dict(before={k: v for k, v in a.items() if k != "runs"},
                after={k: v for k, v in b.items() if k != "runs"},
                afterMinusBefore=change(a["totals"], b["totals"]), pairs=pairs)


def replay(report):
    original = index(report)
    require(report["source"] == source_id(), "simulation source changed, rerun and compare instead")
    repeated = index(simulate(report["scenario"]))
    for identity, rows in original.items():
        for day, (a, b) in enumerate(zip(rows, repeated[identity]), 1):
            if a != b:
                fields = sorted(k for k in a.keys() | b.keys() if k not in a or k not in b or a[k] != b[k])
                raise ValueError(f"replay mismatch {identity} day {day}, fields {fields}")
    return dict(verifiedCases=len(original), daysPerCase=report["scenario"]["days"])


def main():
    parser = argparse.ArgumentParser(description=__doc__, allow_abbrev=False)
    commands = parser.add_subparsers(dest="command", required=True)
    run = commands.add_parser("run", help="simulate a scenario and save a new JSON report", allow_abbrev=False)
    run.add_argument("scenario")
    run.add_argument("--bread", type=int, help="override initial loaves for this experiment only")
    run.add_argument("-o", "--output", required=True, type=Path)
    for name in ("summary", "replay"):
        commands.add_parser(name).add_argument("report")
    diff = commands.add_parser("compare", help="match by map, difficulty and seed")
    diff.add_argument("before")
    diff.add_argument("after")
    args = parser.parse_args()
    if args.command == "run":
        config = read(args.scenario)
        require(not args.output.exists(), f"{args.output} already exists")
        if args.bread is not None:
            config["bread"] = args.bread
        report = simulate(config)
        result = summary(report)
        with args.output.open("x", encoding="utf-8") as file:
            json.dump(report, file, ensure_ascii=False)
    elif args.command == "compare":
        result = compare(read(args.before), read(args.after))
    elif args.command == "summary":
        result = summary(read(args.report))
    else:
        result = replay(read(args.report))
    print(json.dumps(result, indent=2, ensure_ascii=False))


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, KeyError, TypeError, subprocess.CalledProcessError) as error:
        sys.exit(f"VillageLab failed: {error}")
