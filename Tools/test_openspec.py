"""Exercise the same cumulative Git diff as Tools/check-openspec.py."""
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest

CHECK = Path(__file__).with_name("check-openspec.py").resolve()


class Coverage(unittest.TestCase):
    def git(self, *args):
        return subprocess.check_output(["git", *args], cwd=self.root, text=True).strip()

    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        self.git("init", "-q")
        self.git("config", "user.name", "Coverage test")
        self.git("config", "user.email", "test@example.invalid")
        self.git("config", "commit.gpgsign", "false")
        self.changes = self.root / "openspec/changes"
        self.archive = self.changes / "archive"
        self.archive.mkdir(parents=True)
        for name in ("alpha", "beta", "archive/2026-01-01-alpha"):
            folder = self.changes / name
            (folder / "specs/check").mkdir(parents=True)
            (folder / ".openspec.yaml").write_text("schema: spec-driven\n")
            (folder / "specs/check/spec.md").write_text("#### Scenario: Check\n")
            for doc in ("proposal", "design", "tasks"):
                (folder / (doc + ".md")).write_text("Initial\n")
        self.git("add", ".")
        self.git("commit", "-qm", "base")
        self.base = self.git("rev-parse", "HEAD")

    def move(self, name="alpha", target="2026-12-27-alpha"):
        folder = self.archive / target
        (self.changes / name).rename(folder)
        return folder / ".openspec.yaml"

    def check(self, allowed):
        self.git("add", "-A")
        result = subprocess.run([sys.executable, CHECK, self.base], cwd=self.root,
                                capture_output=True, text=True)
        self.assertEqual(result.returncode, 0 if allowed else 1, result.stderr)
        if not allowed:
            self.assertIn("Implementation requires updated OpenSpec tasks", result.stderr)

    def test_batch_with_identical_metadata(self):
        self.move()
        self.move("beta", "2026-12-27-beta")
        self.check(True)
        self.git("commit", "-qm", "archive")
        self.check(True)

    def test_changed_metadata(self):
        self.move().write_text("schema: different\n")
        self.check(False)

    def test_copy(self):
        destination = self.archive / "2026-12-27-alpha"
        destination.mkdir()
        (destination / ".openspec.yaml").write_text("schema: spec-driven\n")
        self.check(False)

    def test_duplicate_destination(self):
        manifest = self.move()
        duplicate = self.archive / "2026-12-28-alpha"
        duplicate.mkdir()
        (duplicate / manifest.name).write_bytes(manifest.read_bytes())
        self.check(False)

    def test_unrelated_archive_file(self):
        (self.move().parent / "other.yaml").write_text("extra: true\n")
        self.check(False)

    def test_wrong_change(self):
        self.move(target="2026-12-27-other")
        self.check(False)

    def test_invalid_date(self):
        self.move(target="2026-02-30-alpha")
        self.check(False)

    def test_existing_archive_edit(self):
        self.move()
        (self.archive / "2026-01-01-alpha/.openspec.yaml").write_text("changed\n")
        self.check(False)

    def test_archive_cannot_cover_code(self):
        archived = self.move().parent
        (archived / "tasks.md").write_text("- [x] Archived evidence\n")
        (self.root / "unrelated.cs").write_text("class Unrelated {}\n")
        self.check(False)
        (self.changes / "beta/tasks.md").write_text("Initial   \n")
        self.check(False)
        (self.changes / "beta/tasks.md").write_text("- [x] Active evidence\n")
        self.check(True)


if __name__ == "__main__":
    unittest.main()
