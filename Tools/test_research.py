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
        self.assertIn("Kind.Sauna => Study.Sauna", result)
        self.assertIn("Kind.Kiln => Study.Metalworking", result)
        self.assertIn("Kind.Blacksmith => Study.Metalworking", result)

    def test_invalid_definitions(self):
        for topic, field, value in [
            ("Handcarts", "points", True),
            ("Handcarts", "points", 0),
            ("Milling", "points", 12001),
            ("Smoking", "benefit", " "),
            ("Milling", "benefit", ""),
            ("Milling", "name", "fish smoking"),
            ("Milling", "caption", "Practice"),
            ("Nursery", "discipline", "Agriculture"),
            ("Hospitality", "unlocks", ["Unknown"]),
            ("Hospitality", "unlocks", ["Fishery"]),
            ("Hospitality", "unlocks", []),
            ("Milling", "unlocks", ["School"]),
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
        proposed["Joinery"]["points"] += 200
        report = research.compare(self.catalog, proposed)
        self.assertIn("Joinery", report)
        self.assertIn("Carpenter", report)
        self.assertNotIn("Hospitality", report)
        self.assertIn("80 -> 280", report)

    def test_report_rejects_bad_input(self):
        proposed = copy.deepcopy(self.catalog)
        proposed["Sawing"]["requires"] = "Joinery"
        with self.assertRaises(ValueError):
            research.compare(self.catalog, proposed)


if __name__ == "__main__":
    unittest.main()
