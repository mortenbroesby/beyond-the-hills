import copy
import unittest

import research


class ResearchTests(unittest.TestCase):
    def setUp(self):
        self.catalog = research.read()

    def test_stable_generation(self):
        result = research.generate(self.catalog)
        self.assertEqual(result, research.generate(dict(reversed(self.catalog.items()))))
        self.assertIn("Kind.Tavern => Study.Hospitality", result)
        self.assertIn("Kind.Kiln => Study.Metalworking", result)
        self.assertIn("Kind.Blacksmith => Study.Metalworking", result)

    def test_invalid_definitions(self):
        for topic, field, value in [
            ("Practice", "requires", "Hospitality"),
            ("Milling", "requires", None),
            ("Milling", "requires", "Unknown"),
            ("Joinery", "requires", "Hospitality"),
            ("Joinery", "requires", "Joinery"),
            ("Handcarts", "ticks", True),
            ("Handcarts", "ticks", 0),
            ("Milling", "ticks", 12001),
            ("Smoking", "benefit", " "),
            ("Milling", "benefit", ""),
            ("Milling", "name", "fish smoking"),
            ("Milling", "caption", "Practice"),
            ("Joinery", "requires", "Handcarts"),
            ("TimberFraming", "row", 7),
            ("Nursery", "discipline", "Agriculture"),
            ("Hospitality", "unlocks", ["Unknown"]),
            ("Hospitality", "unlocks", ["Fishery"]),
            ("Hospitality", "unlocks", []),
            ("Milling", "unlocks", ["School"]),
            ("Practice", "column", 1),
            ("Metalworking", "column", 1),
            ("Milling", "column", 0),
            ("Milling", "discipline", "Alchemy"),
        ]:
            with self.subTest(topic=topic, field=field, value=value):
                invalid = copy.deepcopy(self.catalog)
                invalid[topic][field] = value
                with self.assertRaises(ValueError):
                    research.generate(invalid)

    def test_misplaced_reward(self):
        self.catalog["Metalworking"]["unlocks"] = ["Blacksmith"]
        self.catalog["Smoking"]["unlocks"] = ["Kiln"]
        with self.assertRaises(ValueError):
            research.generate(self.catalog)

    def test_missing_study(self):
        del self.catalog["Nursery"]
        with self.assertRaises(ValueError):
            research.generate(self.catalog)

    def test_cost_impact(self):
        proposed = copy.deepcopy(self.catalog)
        proposed["Joinery"]["ticks"] += 200
        report = research.compare(self.catalog, proposed)
        self.assertIn("Joinery", report)
        self.assertIn("Carpenter", report)
        self.assertIn("Hospitality", report)
        self.assertIn("Tavern", report)
        self.assertIn("168s -> 180s", report)
        self.assertNotIn("Rivercraft", report)

    def test_equal_cost_different_path(self):
        proposed = copy.deepcopy(self.catalog)
        proposed["Joinery"]["requires"] = "Milling"
        report = research.compare(self.catalog, proposed)
        self.assertIn("Practice > Sawing > Joinery > Hospitality", report)
        self.assertIn("Practice > Milling > Joinery > Hospitality", report)

    def test_round_once(self):
        proposed = copy.deepcopy(self.catalog)
        proposed["Practice"]["ticks"] = 401
        proposed["Milling"]["ticks"] = 801
        self.assertIn("72s -> 73s", research.compare(self.catalog, proposed))

    def test_report_rejects_bad_input(self):
        proposed = copy.deepcopy(self.catalog)
        proposed["Sawing"]["requires"] = "Joinery"
        with self.assertRaises(ValueError):
            research.compare(self.catalog, proposed)


if __name__ == "__main__":
    unittest.main()
