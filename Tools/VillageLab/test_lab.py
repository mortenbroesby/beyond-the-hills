import copy
from pathlib import Path
import tempfile
import unittest

import lab


class Experiments(unittest.TestCase):
    scenario = dict(opening="fixtureVillage", maps=["Meadow"], difficulties=["Normal"], seeds=[7, 17], days=3,
                    mayor=True, orders=[dict(day=2, mayor=False), dict(day=3, mayor=True)])

    @classmethod
    def setUpClass(cls):
        cls.report = lab.simulate(cls.scenario)

    def test_public_starts(self):
        for name, count, activity in [("village", 6, "busy"), ("runa", 0, "walk")]:
            case = dict(self.scenario, opening=name, mayor=count > 0, orders=[], seeds=[9], activity=activity)
            report = lab.simulate(case)
            row = report["runs"][0]["days"][0]
            self.assertEqual((row["residents"], row["startTick"], row["helpSamples"]), (count, 1200, 0))
            self.assertTrue(row["guiding"])
            if not count:
                self.assertEqual(lab.summary(report)["fullyFed"], 0)
                self.assertEqual(row["diners"], 0)
            lab.replay(report)

    def test_calendar_and_replay(self):
        for run in self.report["runs"]:
            rows = run["days"]
            self.assertEqual([row["day"] for row in rows], [1, 2, 3])
            self.assertEqual([row["planning"] for row in rows], [True, False, True])
            self.assertTrue(rows[0]["beforeSupper"]["packedSupper"])
            self.assertFalse(rows[1]["beforeSupper"]["packedSupper"])
            for row in rows:
                self.assertEqual(row["beforeSupper"]["tick"], 3399)
                self.assertLessEqual(row["beforeSupper"]["baked"], row["baked"])
            self.assertEqual(rows[0]["fed"], 8)  # Normal starts with a packed supper.
            self.assertEqual(rows[0]["dawn"]["villagers"], rows[1]["diners"])
            self.assertEqual(sum(rows[0]["jobSamples"].values()), 18 * 8)
            self.assertEqual(sum(rows[1]["jobSamples"].values()), 24 * 8)
        self.assertEqual(lab.replay(self.report)["verifiedCases"], 2)

    def test_detect_changed_history(self):
        changed = copy.deepcopy(self.report)
        changed["runs"][0]["days"][1]["dawn"]["state"] = "changed"
        with self.assertRaisesRegex(ValueError, "day 2"):
            lab.replay(changed)
        changed["source"] = "different"
        with self.assertRaisesRegex(ValueError, "source changed"):
            lab.replay(changed)

    def test_match_keys_not_position(self):
        other = copy.deepcopy(self.report)
        other["runs"].reverse()
        other["runs"][0]["days"][0]["fed"] -= 1
        diff = lab.compare(self.report, other)
        self.assertEqual(diff["afterMinusBefore"]["missed"], 1)
        self.assertEqual(diff["afterMinusBefore"]["shortDays"], 1)
        self.assertEqual([r["missed"] for r in diff["pairs"]], [0, 1])
        other["runs"].pop()
        with self.assertRaisesRegex(ValueError, "missing"):
            lab.compare(self.report, other)
        other["runs"] *= 2
        with self.assertRaisesRegex(ValueError, "duplicate"):
            lab.compare(self.report, other)
        shorter = copy.deepcopy(self.report)
        shorter["scenario"]["days"] -= 1
        shorter["scenario"]["orders"].pop()
        for run in shorter["runs"]:
            run["days"].pop()
        with self.assertRaisesRegex(ValueError, "duration"):
            lab.compare(self.report, shorter)

    def test_isolated_baking(self):
        original = lab.source_id()
        catalog = lab.production.SOURCE.read_bytes()
        scenario = dict(self.scenario, opening="fixtureRuna", days=4, seeds=[7], orders=[], bread=4,
                        recipes={"Bread": {"ticks": 40}})
        report = lab.simulate(scenario)
        self.assertEqual(report["runs"][0]["days"][0]["dawn"]["stock"]["Bread"], 4)
        self.assertEqual(sum(report["runs"][0]["days"][0]["jobSamples"].values()), 24 * 8)
        # Baking duration can be reduced by worker happiness. Count actual oven time per batch.
        totals = lab.summary(report)["totals"]
        self.assertGreater(totals["baked"], 0)
        self.assertLessEqual(totals["ovenTicks"]["Baking"], 40 * totals["baked"] // 2)
        self.assertEqual(lab.source_id(), original)
        self.assertEqual(lab.production.SOURCE.read_bytes(), catalog)

    def test_invalid_inputs(self):
        for invalid in [dict(seeds=[1, 1]), dict(opening="typo"), dict(days=0), dict(days=281), dict(seeds=[True]),
                        dict(mayor=1), dict(orders=[dict(day=4, mayor=False)]),
                        dict(orders=[dict(day=2, mayor=True)] * 2), dict(bread=-1),
                        dict(maps=[]), dict(unknown=1), dict(days=280, seeds=list(range(50)))]:
            with self.subTest(invalid=invalid), self.assertRaises(ValueError):
                lab.cases(dict(self.scenario, **invalid))
        for recipes in [{"Bread": {"ticks": 0}}, {"Bread": {"input": "Log"}}, {"Unknown": {"yield": 5}}]:
            with self.assertRaises(ValueError):
                lab.catalog(dict(recipes=recipes))
        with tempfile.TemporaryDirectory() as temp:
            path = Path(temp) / "malformed.json"
            path.write_text('{"days": 1, "days": 2}', encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "Duplicate"):
                lab.read(path)


if __name__ == "__main__":
    unittest.main()
