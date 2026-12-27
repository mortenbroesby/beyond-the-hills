from contextlib import redirect_stdout
from io import StringIO
import json
from pathlib import Path
import subprocess
import tempfile
import unittest
from unittest.mock import patch

import unity_editor as editor


class EditorTests(unittest.TestCase):
    @patch.object(editor.shutil, "which", return_value="unity")
    @patch.object(Path, "is_dir", return_value=True)
    @patch.object(editor, "launch")
    def test_main_opens_existing_root(self, launch, is_dir, which):
        launch.return_value.wait.return_value = 0
        with redirect_stdout(StringIO()), self.assertRaises(SystemExit) as result:
            editor.main()
        self.assertEqual(result.exception.code, 0)
        self.assertEqual(launch.call_args.args[0], editor.ROOT)

    @staticmethod
    def ready(project, pid):
        instance = {"projectPath": str(project), "pid": pid, "state": "ready"}
        return subprocess.CompletedProcess([], 0, stdout=json.dumps({"data": {"instances": [instance]}}))

    @patch.object(subprocess, "run")
    @patch.object(subprocess, "Popen")
    def test_busy_worktree_is_untouched(self, start, run):
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)
            (root / "Temp").mkdir()
            (root / "Temp/UnityLockfile").touch()
            with self.assertRaises(RuntimeError):
                editor.launch(root, Path("/Unity.app"))
            start.assert_not_called()

    @patch.object(subprocess, "Popen")
    @patch.object(subprocess, "run")
    def test_wrong_project_or_process_stops_before_scene_command(self, run, start):
        root = Path("/test/worktree")
        start.return_value.poll.return_value = None
        start.return_value.pid = 42
        for path, pid in [(root, 43), (Path("/different"), 42)]:
            run.reset_mock()
            run.return_value = self.ready(path, pid)
            with self.assertRaises(RuntimeError):
                editor.launch(root, Path("/Unity.app"))
            self.assertEqual(run.call_count, 1)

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
    def test_scene_command_targets_the_worktree(self, run, start):
        project = Path("/test/this worktree/Game")
        start.return_value.poll.return_value = None
        start.return_value.pid = 42
        run.return_value = self.ready(project, 42)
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
        process.poll.return_value = None
        process.pid = 42
        process.wait.side_effect = [subprocess.TimeoutExpired("Unity", 15), -9]
        calls = [self.ready("/test/Game", 42), subprocess.CalledProcessError(1, "unity")]
        with patch.object(subprocess, "run", side_effect=calls):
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
