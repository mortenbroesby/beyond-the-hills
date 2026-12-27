"""Rehearse current packaging without a Unity seat or release credentials."""
from pathlib import Path
import os, subprocess, sys, tempfile, zipfile

tools = Path(__file__).resolve().parent
template = Path('Assets/WebGLTemplates/Valley/index.html').read_text()
with tempfile.TemporaryDirectory() as tmp:
    root = Path(tmp)
    web = root / 'Builds/Web'
    art = web / 'Build/Art'
    art.mkdir(parents=True)
    for name in ['manifest.webmanifest','troll.png','Build/Dusk.jpg','Build/DuskWide.jpg']:
        (web / name).write_bytes(b'preview')
    for key, ext in [('DATA','data'),('CODE','wasm'),('LOADER','loader.js'),('FRAMEWORK','framework.js')]:
        (web / ('Build/Web.'+ext)).write_bytes(b'window.createUnityInstance=async()=>{}')
        template = template.replace('{{{ '+key+'_FILENAME }}}','Web.'+ext)
    sheet = 'Build/Art/New_2-'+'a'*32+'.png'
    unused = 'Build/Art/Unused-'+'c'*32+'.png'
    (web/unused).write_bytes(b'deferred')
    (art/'stale.png').write_bytes(b'old')
    html = template.replace('{{{ PRODUCT_VERSION }}}','1.0.99').replace('/*VALLEY_ART*/',"New_2:'"+sheet+"',Unused:'"+unused+"'")
    (web/'index.html').write_text(html)

    def pack():
        return subprocess.run(['bash',tools/'package-web.sh','99','a'*40], cwd=root,
                              capture_output=True, text=True)

    assert pack().returncode, 'Accepted a missing sheet'
    (web/sheet).write_bytes(b'art')
    (web/'Build/Web.data').write_bytes(os.urandom(55_000_001))
    oversized = pack()
    assert oversized.returncode and 'budget' in oversized.stderr, oversized.stderr
    (web/'Build/Web.data').write_bytes(b'data')
    result = pack()
    assert result.returncode == 0, result.stderr
    with zipfile.ZipFile(root/'valley.zip') as archive:
        assert sheet in archive.namelist() and 'Build/Art/stale.png' not in archive.namelist()
        worker = archive.read('valley-cache.js')
        assert b'workbox' in worker and b'VALLEY_FILES' not in worker
        assert b'Build/Web.data"' not in archive.read('index.html')
        assert b'Build/Web.data?' not in archive.read('index.html')
        assert b'?v=' + b'a'*40 in archive.read('index.html')
        if '--browser' in sys.argv:
            archive.extractall(root/'site')
            subprocess.run(['node',tools/'cache-web.cjs',root/'site'], check=True)
print('Modern export rehearsal passed')
