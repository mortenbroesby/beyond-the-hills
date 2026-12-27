"""Extract only the clothed study inputs from the Quaternius CC0 Standard outfit ZIP."""

import hashlib
import json
import sys
import zipfile
from pathlib import Path

path, out = map(Path, sys.argv[1:])
out.mkdir(parents=True, exist_ok=True)
digest = "d7d1196601ddeadedfb7288f8e5624c35ad1a7287fc68de97c223b6e8ce2b926"
sha = hashlib.sha256()
with open(path, "rb") as source:
    for chunk in iter(lambda: source.read(1024 * 1024), b""):
        sha.update(chunk)
if sha.hexdigest() != digest:
    raise ValueError(f"Archive changed. Check kit edition and license for {path}")
with zipfile.ZipFile(path) as archive:
    names = archive.namelist()
    (license_file,) = [n for n in names if n.endswith("/License_Standard.txt")]
    if b"CC0 1.0" not in archive.read(license_file):
        raise ValueError("Expected the Quaternius CC0 Standard archive")
    for n in names:
        if not n.endswith(".gltf") or "Origin at" in n:
            continue
        name = Path(n).stem
        if (
            name not in {"Female_Peasant", "Female_Ranger", "Male_Peasant"}
            or "/Legacy/" not in n
        ):
            continue
        doc = json.loads(archive.read(n))
        # Some legacy forearms point at unavailable Regular-body textures.
        for material in doc.get("materials", []):
            if material["name"].startswith("MI_Regular"):
                material.clear()
                material.update(
                    name="Hands",
                    pbrMetallicRoughness={
                        "baseColorFactor": [0.43, 0.205, 0.117, 1],
                        "roughnessFactor": 0.93,
                        "metallicFactor": 0,
                    },
                )
        for item in doc["buffers"] + doc.get("images", []):
            filename = item["uri"]
            if (
                Path(filename).name != filename
                or filename in ("", ".", "..")
                or not filename.endswith((".png", ".bin"))
            ):
                raise ValueError(filename)
            member = str(Path(n).parent / filename)
            if member not in names:
                member = member.replace("/Legacy/", "/").replace(
                    "_Normal_png.png", "_Normal.png"
                )
            if member not in names and filename.startswith("T_Regular_"):
                # No longer referenced by the replacement hand material.
                continue
            (out / filename).write_bytes(archive.read(member))
        (out / Path(n).name).write_text(json.dumps(doc))
