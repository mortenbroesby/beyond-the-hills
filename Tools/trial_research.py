"""One-off headless comparison. No generated source enters Assets."""
from pathlib import Path
import re
import shutil
import subprocess
import tempfile
import unittest

import production

TRIAL = Path(__file__).with_name("ResearchTrial")
SIM = production.ROOT / "Assets/Simulation"
DATA = production.parse((TRIAL / "studies.json").read_text())
# Use the actual enum order for both the generated switches and the probe inputs.
ENUM = re.search(r"enum Study\s*\{([^}]+)\}", (SIM / "Knowledge.cs").read_text())
TOPICS = [name.strip() for name in ENUM[1].split(",")]


def generate(data):
    production.fields(data, TOPICS, "studies")
    for topic, row in data.items():
        production.fields(row, ["ticks", "requires"], topic)
        production.value(row, topic, "ticks", 1, (2**31 - 1) // len(TOPICS))
        if row["requires"] is not None and row["requires"] not in TOPICS:
            raise ValueError(f"Unknown prerequisite for {topic}")
    for topic in TOPICS:
        seen = set()
        while topic is not None:
            if topic in seen:
                raise ValueError(f"Cycle at {topic}")
            seen.add(topic)
            topic = data[topic]["requires"]

    rules = (SIM / "StudyRules.cs").read_text()
    for method, field in [("Cost", "ticks"), ("Prerequisite", "requires")]:
        cases = []
        for topic in TOPICS:
            value = data[topic][field]
            if field == "requires":
                value = f"Study.{value}" if value else "null"
            cases.append(f"Study.{topic} => {value},")
        cases.append("_ => throw new System.ArgumentOutOfRangeException(nameof(topic))")
        marker = f"{method}(Study topic) => "
        start = rules.index(marker) + len(marker)
        end = rules.index(";", start)
        rules = rules[:start] + "topic switch {\n" + "\n".join(cases) + "\n}" + rules[end:]
    return rules


def probe(candidate=None):
    with tempfile.TemporaryDirectory() as folder:
        root = Path(folder)
        for source in SIM.glob("*.cs"):
            shutil.copyfile(source, root / source.name)
        if candidate is not None:
            (root / "StudyRules.cs").write_text(candidate)
        shutil.copyfile(TRIAL / "Probe.cs", root / "Probe.cs")
        (root / "Probe.csproj").write_text(
            '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType>'
            '<TargetFramework>net8.0</TargetFramework></PropertyGroup></Project>')
        subprocess.run(["dotnet", "build", "-c", "Release", "-v:q"], cwd=root, check=True)
        costs = [str(DATA[name]["ticks"]) for name in TOPICS]
        return subprocess.check_output(["dotnet", "bin/Release/net8.0/Probe.dll", *costs],
                                       cwd=root, text=True).splitlines()


class ResearchTrial(unittest.TestCase):
    def test_graph(self):
        for bad in [
            {k: v for k, v in DATA.items() if k != "Smoking"},
            dict(DATA, Unknown=DATA["Practice"]),
            dict(DATA, Practice=dict(ticks=400, requires="Unknown")),
            dict(DATA, Practice=dict(ticks=400, requires="Hospitality")),
            dict(DATA, Practice=dict(ticks=400, requires="Practice")),
            dict(DATA, Practice=dict(ticks=True, requires=None)),
            dict(DATA, Practice=dict(ticks=0, requires=None)),
        ]:
            with self.subTest(data=bad), self.assertRaises(ValueError):
                generate(bad)

    def test_parity(self):
        rules = generate(DATA)
        self.assertEqual(rules, generate(dict(reversed(DATA.items()))))
        baseline = probe()
        candidate = probe(rules)
        self.assertEqual(len(baseline), len(candidate))
        for expected, actual in zip(baseline, candidate):
            self.assertEqual(expected, actual)
        changed = probe(generate(dict(DATA, Practice=dict(ticks=401, requires=None))))
        # Only Practice is complete at the original 400 ticks. A one-tick increase
        # must block both the Fishery and the next study, even with no other changes.
        def practice_only(lines):
            start = next(i for i, line in enumerate(lines)
                         if line.startswith("river=-1 partial=0 mask=1 "))
            return lines[start], lines[start + 1 + TOPICS.index("Milling")]

        before, milling = practice_only(baseline)
        after, blocked = practice_only(changed)
        self.assertIn("Fishery", before)
        self.assertNotIn("Fishery", after)
        self.assertIn("available=True", milling)
        self.assertIn("available=False", blocked)
        print(f"{len(baseline)} matching lines. Practice at 401 changed runtime results.")


if __name__ == "__main__":
    unittest.main()
