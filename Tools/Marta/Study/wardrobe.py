"""Extract only the clothed study inputs from the two CC0 Standard ZIPs."""

from pathlib import Path
import hashlib
import json
import sys
import zipfile

out = Path(sys.argv[3])
out.mkdir(parents=True, exist_ok=True)
expected = [
    "fdbf1804c90dfc1ea03e992bff7da2dfd1a79318e13270a660180f9308455f40",
    "d7d1196601ddeadedfb7288f8e5624c35ad1a7287fc68de97c223b6e8ce2b926",
]
for path, digest in zip(sys.argv[1:3], expected):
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
            if name not in {
                "Superhero_Female_FullBody",
                "Superhero_Male_FullBody",
                "Female_Peasant",
                "Female_Ranger",
                "Male_Peasant",
                "Male_Ranger",
            }:
                continue
            # The Standard bodies use the Legacy outfits. Check offsets in the viewer.
            if name.endswith(("Peasant", "Ranger")) and "/Legacy/" not in n:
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
