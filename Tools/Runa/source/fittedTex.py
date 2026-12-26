# /// script
# dependencies = ["numpy==2.5.5", "pillow==13.0.0"]
# ///
from PIL import Image
import io, struct, json, numpy as np
from pathlib import Path

palette = json.loads(Path("../wardrobe.json").read_text())


def colour(key):
    return list(bytes.fromhex(palette[key].removeprefix("#")))


src = Path("cloth.glb").read_bytes()
l = struct.unpack_from("<I", src, 12)[0]
d = json.loads(src[20 : 20 + l])
buf = bytearray(src[28 + l :])
d.update(
    images=[],
    textures=[],
    samplers=[dict(wrapS=10497, wrapT=10497, minFilter=9987, magFilter=9729)],
)


def add(name, img):
    stream = io.BytesIO()
    Image.fromarray(np.uint8(np.clip(img, 0, 255))).save(stream, format="PNG")
    a = stream.getvalue()
    d["images"].append(
        dict(name=name, mimeType="image/png", bufferView=len(d["bufferViews"]))
    )
    d["bufferViews"].append(dict(buffer=0, byteOffset=len(buf), byteLength=len(a)))
    buf.extend(a)
    buf.extend(bytes(-len(buf) % 4))
    d["textures"].append(dict(sampler=0, source=len(d["images"]) - 1))
    return dict(index=len(d["textures"]) - 1)


def paint(name, base, N):
    rng = np.random.default_rng(721)
    v, u = np.mgrid[:N, :N] / N

    def noise(k):
        a = rng.standard_normal((k, k)).astype("float32")
        return np.asarray(Image.fromarray(a).resize((N, N), Image.Resampling.BICUBIC))

    pi = np.pi
    raw = noise(N)
    grain = noise(N // 5)
    soft = noise(12)
    warp = np.sin(2 * pi * u * (N // 5) + grain * 0.23)
    weft = np.cos(2 * pi * v * (N // 6))
    twill = np.cos(2 * pi * (u + v) * (N // 10) + grain * 0.35)
    h = 0.20 * warp + 0.16 * weft + 0.19 * twill + 0.09 * raw + 0.11 * grain
    albedo = np.ones((N, N, 3)) * base
    weight = (
        1.0
        + soft * 0.034
        + grain * 0.035
        + raw * 0.034
        + 0.045 * twill
        + 0.045 * (warp + weft)
    )

    def band(mask, col, relief):
        albedo[mask] = col
        h[mask] += relief

    if name in ["mantle", "skirt", "bodice"]:
        folds = np.sin(2 * pi * (u * 12 + 0.15 * np.sin(9 * v))) + 0.48 * np.cos(
            2 * pi * u * 22 + v * 5
        )
        weight += 0.054 * folds
        h += 0.51 * folds
    if name == "linen":
        skin = (v > 0.309) | (v < 0.075)
        albedo[skin] = [206, 173, 134]
        weight[skin] = 1
        h[skin] = 0
        band((v > 0.708) & (v <= 0.757), [212, 177, 128], 0.45)
        band((v > 0.718) & (v < 0.75), [253, 232, 192], 0.85)
        band(
            (v > 0.727) & (v < 0.738) & (np.cos(2 * pi * u * 30) > 0),
            [166, 96, 44],
            0.5,
        )
    if name == "skirt":
        band((v > 0.395) & (v < 0.471), [32, 61, 83], 0.09)
        band((abs(v - 0.403) < 0.004) | (abs(v - 0.463) < 0.004), [224, 161, 67], 0.55)
        band(
            abs(
                abs(v - 0.433)
                - 0.021 * abs(np.arcsin(np.sin(2 * pi * u * 16)) * 2 / pi)
            )
            < 0.004,
            [148, 188, 187],
            0.46,
        )
    if name in ["legging", "hide"]:
        mask = (v < 0.345) if name == "legging" else (v >= 0)
        albedo[mask] = np.array(colour("boots")) * (
            [108 / 92, 58 / 47, 33 / 28] if name == "legging" else 1
        )
        weight[mask] = 1 + 0.076 * soft[mask] + 0.049 * grain[mask] + 0.044 * raw[mask]
        h[mask] = 0.19 * grain[mask] + 0.10 * raw[mask]
        if name == "legging":
            band((v > 0.303) & (v < 0.346), [142, 81, 44], 0.42)
            band(
                (v > 0.33) & (v < 0.337) & (np.sin(pi * 32 * u) > 0),
                [228, 171, 93],
                0.72,
            )

    def grad(axis):
        return (np.roll(h, 1, axis) - np.roll(h, -1, axis)) * 0.29

    n = np.stack([grad(1), -grad(0), np.ones_like(h)], -1)
    return add(name + " colour", albedo * weight[:, :, None]), add(
        name + " relief", 127.5 + 127.5 * n / np.linalg.norm(n, axis=2, keepdims=True)
    )


config = {
    "linen": ([250, 231, 197], 512),
    "bodice": (colour("bodice"), 256),
    "skirt": (colour("skirt"), 512),
    "mantle": (colour("cape"), 512),
    "legging": (colour("leggings"), 256),
    "hide": ([100, 57, 38], 128),
}
maps = {}
for m in d["materials"]:
    k = m.get("name")
    if k not in config:
        continue
    if k not in maps:
        maps[k] = paint(k, *config[k])
    a, n = maps[k]
    m["pbrMetallicRoughness"]["baseColorTexture"] = a
    m["normalTexture"] = n
print(maps.keys())
d["buffers"][0]["byteLength"] = len(buf)
j = json.dumps(d, separators=(",", ":")).encode()
j += b" " * (-len(j) % 4)
Path("../Runa.glb").write_bytes(
    struct.pack("<4s4I", b"glTF", 2, 28 + len(buf) + len(j), len(j), 0x4E4F534A)
    + j
    + struct.pack("<II", len(buf), 0x004E4942)
    + buf
)
