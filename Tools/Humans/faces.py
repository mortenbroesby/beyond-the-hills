"""Build only heads, in decimetres relative to the midpoint between eye joints."""

import gzip
import json
import sys
from pathlib import Path

source, dest = map(Path, sys.argv[1:])
verts, faces, eyes = [], [], set()
group = None
for line in (source / "base.obj").read_text().splitlines():
    fields = line.split()
    if not fields:
        continue
    key, *args = fields
    if key == "v":
        verts.append(list(map(float, args)))
    if key == "g":
        group = args[0]
    if key == "f":
        ids = [int(a.split("/")[0]) - 1 for a in args]
        if group == "body":
            faces.append(ids)
        if group in ("joint-l-eye", "joint-r-eye"):
            eyes.update(ids)


def head(name, shapes):
    points = [v.copy() for v in verts]
    for shape, weight in shapes:
        with gzip.open(source / f"caucasian-{shape}.gz", "rt") as file:
            for row in file:
                idx, *offset = row.split()
                for i, n in enumerate(offset):
                    points[int(idx)][i] += float(n) * weight
    mid = [sum(points[k][i] for k in eyes) / len(eyes) for i in range(3)]
    vertices, triangles, lookup = [], [], {}
    for face in faces:
        if any(points[i][1] < mid[1] - 1.51 or abs(points[i][0]) > 1.01 for i in face):
            continue
        for i in face:
            if i not in lookup:
                lookup[i] = len(vertices)
                vertices.append([round(x - y, 5) for x, y in zip(points[i], mid)])
        for k in range(2, len(face)):
            triangles.extend(lookup[i] for i in (face[0], face[k - 1], face[k]))

    def expression(*names):
        delta = [[0.0, 0.0, 0.0] for _ in vertices]
        for unit in names:
            with gzip.open(source / f"{unit}.gz", "rt") as file:
                for line in file:
                    index, *amount = line.split()
                    if int(index) in lookup:
                        d = delta[lookup[int(index)]]
                        for axis, n in enumerate(amount):
                            d[axis] += float(n)
        assert any(any(row) for row in delta)
        return delta

    blink = expression("eye-left-closure", "eye-right-closure")
    smile = expression("mouth-corner-puller")
    assert len(triangles) > 3000
    (dest / f"{name}.json").write_text(
        json.dumps([vertices, triangles, blink, smile], separators=(",", ":"))
    )


head("Runa", [("female-young", 1)])
head("Marta", [("female-young", 0.59), ("female-old", 0.41)])
head("Erik", [("male-young", 1)])
