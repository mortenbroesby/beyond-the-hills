import copy
import unittest

import production


class CatalogTests(unittest.TestCase):
    def test_duplicates(self):
        with self.assertRaises(ValueError):
            production.parse('{"Grain": {}, "Grain": {}}')

    def test_invalid_entries(self):
        source = production.read()
        for table, key, field, value in [
            ("goods", "Grain", "stack", True),
            ("goods", "Bread", "sell", 10),
            ("buildings", "Cottage", "stone", 1),
            ("buildings", "Cottage", "planks", 2),
            ("buildings", "FamilyCottage", "planks", 1),
            ("buildings", "FamilyCottage", "stone", 0),
            ("buildings", "Longhouse", "planks", 2),
            ("buildings", "Longhouse", "stone", 0),
            ("buildings", "LoftHouse", "planks", 3),
            ("buildings", "LoftHouse", "stone", 1),
            ("buildings", "Hall", "stone", 1),
            ("buildings", "Hall", "planks", 2),
            ("buildings", "Sawmill", "planks", 4),
            ("buildings", "Sawmill", "stone", 4),
            ("buildings", "Warehouse", "planks", 0),
            ("buildings", "Warehouse", "planks", 5),
            ("buildings", "Bakery", "product", "Stone"),
            ("buildings", "School", "name", ""),
            ("recipes", "Biscuit", "input", "Flour"),
            ("recipes", "Bread", "ticks", 0),
            ("recipes", "Stone", "amount", 1),
            ("recipes", "Copper", "yield", 2),
            ("recipes", "Flour", "yield", -1),
            ("recipes", "Plank", "unexpected", 1),
        ]:
            with self.subTest(key=key, field=field), self.assertRaises(ValueError):
                data = copy.deepcopy(source)
                data[table][key][field] = value
                production.generate(data)

    def test_missing_and_unknown_ids(self):
        for table in ("goods", "buildings", "recipes"):
            data = production.read()
            data[table]["Other"] = data[table].pop(next(iter(data[table])))
            with self.assertRaises(ValueError):
                production.generate(data)

    def test_tuning_changes_output(self):
        data = production.read()
        before = production.generate(data)
        data["recipes"]["Flour"]["ticks"] += 1
        self.assertNotEqual(before, production.generate(data))


if __name__ == "__main__":
    unittest.main()
