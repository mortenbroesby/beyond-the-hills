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
            lock = Path("Packages/packages-lock.json")
            (root / lock).write_text('{"dependencies":{}}')
            project = root / "unique session/Game"
            editor.snapshot(root, project)
            self.assertEqual((project / "Assets/Valley.unity").read_text(), "local edit")
            self.assertIn("unique session", (project / settings).read_text())
            self.assertIn("Beyond the Hills", (root / settings).read_text())
            self.assertEqual((project / manifest).read_bytes(), (root / manifest).read_bytes())
            self.assertEqual((project / lock).read_bytes(), (root / lock).read_bytes())

    def test_project_owns_registry_package(self):
        packages = editor.ROOT / "Packages"
        dependencies = json.loads((packages / "manifest.json").read_text())["dependencies"]
        lock = json.loads((packages / "packages-lock.json").read_text())["dependencies"]
        pipeline = lock["com.unity.pipeline"]
        self.assertEqual(pipeline["source"], "registry")
        self.assertEqual(pipeline["version"], dependencies["com.unity.pipeline"])
        self.assertEqual(pipeline["url"], "https://packages.unity.com")

    def test_player_settings_leave_pipeline_disabled(self):
        settings = (editor.ROOT / "ProjectSettings/ProjectSettings.asset").read_text()
        self.assertNotRegex(settings, r"\bENABLE_RUNTIME_PIPELINE(?:_DEV)?\b")

    @patch.object(subprocess, "Popen")
    @patch.object(subprocess, "run")
    def test_scene_command_targets_the_launched_copy(self, run, start):
        project = Path("/test/this worktree/Game")
        editor.launch(project, Path("/Unity.app"))
        self.assertIn(project, start.call_args.args[0])
        self.assertIn(Path("/Unity.app/Contents/MacOS/Unity"), start.call_args.args[0])
        status, scene = run.call_args_list
        self.assertIn("--until-ready", status.args[0])
        self.assertIn(project, status.args[0])
        self.assertEqual(scene.args[0], ["unity", "command", "--project-path", project,
                                         "scene", "open", "--", "--path", "Assets/Valley.unity"])
        self.assertTrue(scene.kwargs["check"])

    @patch.object(subprocess, "Popen")
    def test_failed_scene_open_reaps_unresponsive_editor(self, start):
        process = start.return_value
        process.wait.side_effect = [subprocess.TimeoutExpired("Unity", 15), -9]
        with patch.object(subprocess, "run", side_effect=[None, subprocess.CalledProcessError(1, "unity")]):
            with self.assertRaises(subprocess.CalledProcessError):
                editor.launch(Path("/test/Game"), Path("/Unity.app"))
        process.terminate.assert_called_once()
        process.kill.assert_called_once()
        self.assertEqual(process.wait.call_count, 2)

    @patch.object(subprocess, "Popen")
    def test_failed_open_stops_before_scene_command(self, start):
        with patch.object(subprocess, "run", side_effect=subprocess.CalledProcessError(1, "unity")) as run:
            with self.assertRaises(subprocess.CalledProcessError):
                editor.launch(Path("/test/Game"), Path("/Unity.app"))
            self.assertEqual(run.call_count, 1)
            self.assertTrue(run.call_args.kwargs["check"])
            start.return_value.terminate.assert_called_once()


if __name__ == "__main__":
    unittest.main()
