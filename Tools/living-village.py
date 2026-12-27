"""Turn a complete --living-village CSV into a Markdown review dashboard."""
import csv
import sys
from itertools import product


def report(source):
    rows = {}
    starts = list(product(("Normal", "Easy"), (7, 9, 17)))
    minutes = (5, 15, 30, 60, 120)
    for row in csv.DictReader(source):
        key = (row["mode"], int(row["seed"])), int(row["minutes"])
        if key in rows:
            raise ValueError(f"duplicate observation {key}")
        rows[key] = row
    if set(rows) != set(product(starts, minutes)):
        raise ValueError("expected five milestones for each of the six starts")

    print("# River Meadow · unattended growth\n")
    print("Elapsed simulation minutes. Counts include the hall and exclude Runa from the population.\n")
    print("| Start | 5 min | 15 min | 30 min | 60 min | 120 min | Meals served | Beds | Suppers in reserve |")
    print("|---|---:|---:|---:|---:|---:|---:|---:|---:|")
    for start in starts:
        people = " | ".join(rows[start, m]["residents"] for m in minutes)
        r = rows[start, 120]
        print(f"| {start[0]} {start[1]} | {people} | {r['fed']}/{r['diners']} | {r['beds']} | {r['suppers']} |")

    print("\n## Work through minute 120\n")
    print("Labour overlap counts idle adults while a workplace reports waiting for labour. "
          "Some jobs require a specific worker. Treat overlap above 15% as a lead to investigate.\n")
    print("| Start | Idle | Labour overlap | Projects done | Longest order | Runa fish / logs | Grain / bread in hour two |")
    print("|---|---:|---:|---:|---:|---:|---:|")
    for start in starts:
        r, first = rows[start, 120], rows[start, 60]
        total = int(r["eligible_during_labour_s"])
        overlap = f"{100 * int(r['idle_during_labour_s']) / total:.1f}%" if total else "—"
        grain = int(r["grain"]) - int(first["grain"])
        bread = int(r["bread"]) - int(first["bread"])
        print(f"| {start[0]} {start[1]} | {r['idle_pct']}% | {overlap} | {r['projects_done']} | "
              f"{r['max_project_s']} s | {r['runa_fish']} / {r['runa_logs']} | {grain} / {bread} |")

    print("\n## Milestones met across six starts\n")
    checks = [
        (5, "At least one completed project and a served meal", lambda r: int(r["projects_done"]) and int(r["fed"])),
        (15, "Housing, timber chain and a full next supper", lambda r: int(r["beds"]) >= int(r["residents"])
         and r["timber_chain"] == "True" and int(r["planks"]) and int(r["suppers"])),
        (30, "More than two residents and harvested grain", lambda r: int(r["residents"]) > 2 and int(r["grain"])),
        (60, "At least twelve residents and a worked field at each farm", lambda r: int(r["residents"]) >= 12
         and int(r["farms"]) and r["usable"] == r["farms"]),
        (120, "Above 95% fed and at least one supper left", lambda r: 100*int(r["fed"]) > 95*int(r["diners"])
         and int(r["suppers"])),
        (120, "No pending order, no route warnings and no minute-long motion alert",
         lambda r: not int(r["projects"]) and not int(r["route_s"]) and int(r["max_still_s"]) < 60),
    ]
    for minute, label, passed in checks:
        count = sum(bool(passed(rows[s, minute])) for s in starts)
        print(f"- {minute} min · {label} · **{count}/6**")
    print(f"- Reachable gates at every milestone · **{sum(not int(r['unreachable']) for r in rows.values())}/30**")


if __name__ == "__main__":
    with open(sys.argv[1], newline="", encoding="utf-8") as source:
        report(source)
