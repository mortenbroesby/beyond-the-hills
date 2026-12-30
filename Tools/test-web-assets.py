"""Rehearse current packaging without a Unity seat or release credentials."""
from pathlib import Path
import os, runpy, subprocess, sys, tempfile, zipfile

tools = Path(__file__).resolve().parent
# Keep synthetic measurements out of the trusted export summary.
os.environ.pop("GITHUB_STEP_SUMMARY", None)
check_startup = runpy.run_path(str(tools/'web-assets.py'))['check_startup']
check_startup(56_043_962, 14, {})
check_startup(80_116_710, 31, {})
check_startup(80_901_202, 32, {})
check_startup(200_000_000, 32, {})
try:
    check_startup(200_000_001, 14, {})
except SystemExit as error:
    assert '200,000,001 / 200,000,000' in str(error)
else:
    raise AssertionError('Accepted startup one byte over budget')

template = Path('Assets/WebGLTemplates/Valley/index.html').read_text()
with tempfile.TemporaryDirectory() as tmp:
    root = Path(tmp)
    web = root / 'Builds/Web'
    art = web / 'Build/Art'
    art.mkdir(parents=True)
    for name in ['manifest.webmanifest','troll.png']:
        (web / name).write_bytes(b'preview')
    for name in ['Dusk.jpg','DuskWide.jpg']:
        (web/'Build'/name).write_bytes((Path('Assets/Editor')/name).read_bytes())
    (web/'Build/FjordLights.ogg').write_bytes(Path('Assets/Resources/FjordLights.ogg').read_bytes())
    for key, ext in [('DATA','data'),('CODE','wasm'),('LOADER','loader.js'),('FRAMEWORK','framework.js')]:
        (web / ('Build/Web.'+ext)).write_bytes(b'window.createUnityInstance=async()=>{}')
        template = template.replace('{{{ '+key+'_FILENAME }}}','Web.'+ext)
    title = "Build/Art/LanternTitle-"+"d"*32+".png"
    sheet = 'Build/Art/New_2-'+'a'*32+'.png'
    unused = 'Build/Art/Unused-'+'c'*32+'.png'
    (web/unused).write_bytes(b'deferred')
    (art/'stale.png').write_bytes(b'old')
    html = template.replace('{{{ PRODUCT_VERSION }}}','1.0.99').replace('/*VALLEY_ART*/',"LanternTitle:'"+title+"',New_2:'"+sheet+"',Unused:'"+unused+"'")
    (web/'index.html').write_text(html)

    def pack():
        return subprocess.run(['bash',tools/'package-web.sh','99','a'*40], cwd=root,
                              capture_output=True, text=True)

    aa = web / 'StreamingAssets/aa'
    (aa/'WebGL').mkdir(parents=True)
    bundle = 'residentdetail_assets_all_' + '1'*32 + '.bundle'
    (web/'addressables.txt').write_text(bundle+'\n')
    (aa/'WebGL'/bundle).write_bytes(b'resident')
    (aa/'WebGL/stale.bundle').write_bytes(b'old')
    (aa/'settings.json').write_text('{}')
    (aa/'catalog.hash').write_text('2'*32)
    (aa/'catalog.bin').write_bytes(b'catalog')
    (web/'index.html').write_text(html.replace("LanternTitle:'"+title+"',",''))
    (web/sheet).write_bytes(b'art')
    assert 'Missing opening title' in pack().stderr
    (web/'index.html').write_text(html)
    assert pack().returncode, 'Accepted a missing title'
    (web/sheet).unlink()
    (web/title).write_bytes(Path("Assets/Resources/LanternTitle.png").read_bytes())
    assert pack().returncode, 'Accepted a missing sheet'
    (web/sheet).write_bytes(b'art')
    (aa/'catalog.bin').unlink()
    assert pack().returncode, 'Accepted a missing catalog'
    (aa/'catalog.bin').write_bytes(b'catalog')
    (aa/'WebGL'/bundle).unlink()
    assert pack().returncode, 'Accepted a missing bundle'
    (aa/'WebGL'/bundle).write_bytes(b'resident')
    song = web/'Build/FjordLights.ogg'
    song.rename(song.with_suffix('.missing'))
    assert pack().returncode, 'Accepted a missing opening score'
    song.with_suffix('.missing').rename(song)
    (web/'Build/Web.data').write_bytes(os.urandom(200_000_001))
    oversized = pack()
    assert oversized.returncode and 'budget' in oversized.stderr, oversized.stderr
    (web/'Build/Web.data').write_bytes(b'data')
    result = pack()
    assert result.returncode == 0, result.stderr
    with zipfile.ZipFile(root/'valley.zip') as archive:
        assert sheet in archive.namelist() and 'Build/Art/stale.png' not in archive.namelist()
        assert any(p.endswith('/FjordLights.ogg') for p in archive.namelist())
        worker = archive.read('valley-cache.js')
        assert bundle.encode() in worker and b'stale.bundle' not in worker
        assert any(path.endswith('/aa/WebGL/'+bundle) for path in archive.namelist())
        assert not any('stale.bundle' in path for path in archive.namelist())
        assert b'streamingAssetsUrl:"StreamingAssets/' in archive.read('index.html')
        assert b'workbox' in worker and b'VALLEY_FILES' not in worker
        assert b'Build/Web.data"' not in archive.read('index.html')
        assert b'Build/Web.data?' not in archive.read('index.html')
        assert b'?v=' + b'a'*40 in archive.read('index.html')
        if '--browser' in sys.argv:
            archive.extractall(root/'site')
            subprocess.run(['node',tools/'cache-web.cjs',root/'site'], check=True)
print('Modern export rehearsal passed')
