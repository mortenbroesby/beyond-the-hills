import json
from pathlib import Path
import subprocess
import tempfile
import unittest
from unittest.mock import patch

import unity_editor as editor


class EditorTests(unittest.TestCase):
    def test_isolated_working_files(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)
            for name in ("Assets", "ProjectSettings", "Packages"):
                (root / name).mkdir()
            (root / "Assets/Valley.unity").write_text("local edit")
            settings = Path("ProjectSettings/ProjectSettings.asset")
            manifest = Path("Packages/manifest.json")
            (root / settings).write_text("  productName: Beyond the Hills\n")
            (root / manifest).write_text('{"dependencies":{"existing":"1"}}')
            project = root / "unique session/Game"
            editor.snapshot(root, project)
            self.assertEqual((project / "Assets/Valley.unity").read_text(), "local edit")
            self.assertIn("unique session", (project / settings).read_text())
            self.assertIn("Beyond the Hills", (root / settings).read_text())
            self.assertEqual(json.loads((project / manifest).read_text())["dependencies"],
                             {"existing": "1", "com.unity.pipeline": "file:../../pipeline.tgz"})
            self.assertNotIn("pipeline", (root / manifest).read_text())

    def test_bad_download(self):
        with tempfile.TemporaryDirectory() as tmp:
            archive = Path(tmp) / "pipeline.tgz"
            archive.write_bytes(b"corrupt")
            with patch.object(subprocess, "run"), self.assertRaisesRegex(ValueError, "SHA-256"):
                editor.download(archive)

    def test_scene_command_targets_the_launched_copy(self):
        project = Path("/test/this worktree/Game")
        with patch.object(subprocess, "run") as run:
            editor.launch(project, Path("/Unity.app"))
        start, scene = run.call_args_list
        self.assertIn(project, start.args[0])
        self.assertIn("--until-ready", start.args[0])
        self.assertEqual(scene.args[0], ["unity", "command", "--project-path", project,
                                         "scene", "open", "--", "--path", "Assets/Valley.unity"])
        self.assertTrue(scene.kwargs["check"])

    def test_failed_open_stops_before_scene_command(self):
        with patch.object(subprocess, "run", side_effect=subprocess.CalledProcessError(1, "unity")) as run:
            with self.assertRaises(subprocess.CalledProcessError):
                editor.launch(Path("/test/Game"), Path("/Unity.app"))
            self.assertEqual(run.call_count, 1)
            self.assertTrue(run.call_args.kwargs["check"])


if __name__ == "__main__":
    unittest.main()
