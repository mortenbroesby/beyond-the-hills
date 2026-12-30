"""Package a streamed WebGL export. Run from Builds/Web after shell preflight."""
import gzip
import hashlib
import json
import os
from pathlib import Path
import re
import sys
import zipfile

BUDGET = 200_000_000  # Temporary until the Web asset consolidation review.


def check_startup(size, deferred, sizes):
    report = f'Web startup estimate (gzip 6 plus shell): {size:,} / {BUDGET:,} bytes. {deferred} deferred images.'
    print(report, sizes)
    if os.getenv('GITHUB_STEP_SUMMARY'):
        with open(os.environ['GITHUB_STEP_SUMMARY'], 'a') as summary:
            print(report, file=summary)
    if size > BUDGET:
        sys.exit('Web startup exceeds budget: ' + report)


def addressables(files):
    # Use the builder's exact bundle list. An incremental export may also
    # contain superseded bundles that no current catalog references.
    root = Path('StreamingAssets/aa')
    names = Path('addressables.txt').read_text(encoding='utf-8-sig').splitlines()
    if not names or len(set(names)) != len(names):
        sys.exit('Expected a nonempty Addressables bundle list')
    paths = [root/name for name in ('settings.json', 'catalog.bin', 'catalog.hash')]
    for name in names:
        if not re.fullmatch(r'[A-Za-z0-9_.-]+[.]bundle', name):
            sys.exit('Invalid bundle name: ' + name)
        paths.append(root / 'WebGL' / name)
    # Addressables resolves relative paths inside this tree. Give the complete
    # tree one immutable URL prefix and preserve Unity's directory layout.
    digest = hashlib.sha256()
    for path in sorted(paths):
        if not path.is_file() or path.is_symlink() or not path.stat().st_size:
            sys.exit('Missing Addressables file: ' + str(path))
        digest.update(str(path).encode() + b'\0')
        digest.update(hashlib.sha256(path.read_bytes()).digest())
    prefix = 'StreamingAssets/' + digest.hexdigest()
    for path in paths:
        files[prefix + '/' + str(path.relative_to('StreamingAssets'))] = path
    return prefix


def package(number, sha, output):
    html = Path('index.html').read_text()
    manifest = re.search(r'surface\.valleyArt=\{([^}]*)\}', html)
    if not manifest or '/*VALLEY_CACHE*/false' not in html:
        sys.exit('Missing web manifest or cache marker')
    entry = re.compile(r"([A-Za-z_][A-Za-z_0-9]*):'(Build/Art/\1-[a-f0-9]{32}\.(?:jpg|png))'")
    sheets = {}
    for item in manifest[1].split(','):
        match = entry.fullmatch(item.strip())
        if not match or match[1] in sheets:
            sys.exit('Invalid web art entry: ' + item)
        path = Path(match[2])
        if path.is_symlink() or not path.is_file() or not path.stat().st_size:
            sys.exit('Missing web art: ' + str(path))
        sheets[match[1]] = str(path)

    if 'LanternTitle' not in sheets:
        sys.exit('Missing opening title')
    files = {}
    sizes = {'LanternTitle.png': Path(sheets['LanternTitle']).stat().st_size}
    for name in ['Web.data','Web.wasm','Web.loader.js','Web.framework.js','Dusk.jpg','DuskWide.jpg','FjordLights.ogg']:
        path = Path('Build') / name
        if path.is_symlink() or not path.is_file() or not path.stat().st_size:
            sys.exit('Missing web input: '+name)
        raw = path.read_bytes()
        dest = 'Build/' + hashlib.sha256(raw).hexdigest() + '/' + name
        if str(path) + '"' not in html:
            sys.exit('Missing asset reference: ' + name)
        query = '?v=' + sha if name.startswith('Web.') else ''
        html = html.replace(str(path) + '"', dest + query + '"')
        files[dest] = path
        sizes[name] = len(gzip.compress(raw, 6)) if name.startswith('Web.') else len(raw)
    if 'streamingAssetsUrl:"StreamingAssets"' not in html:
        sys.exit('Missing Addressables URL')
    html = html.replace('streamingAssetsUrl:"StreamingAssets"', 'streamingAssetsUrl:"'+addressables(files)+'"')
    worker = Path(__file__).with_name('valley-cache.js').read_text().replace(
        'VALLEY_FILES', json.dumps(sorted([*files, *sheets.values()])))
    html = html.replace('/*VALLEY_CACHE*/false', 'true')
    if 'register("valley-cache.js")' not in html:
        sys.exit('Missing cache registration')
    shell = (len(gzip.compress(html.encode(), 6)) + len(gzip.compress(worker.encode(), 6))
             + sum(Path(name).stat().st_size for name in ['manifest.webmanifest','troll.png']))
    size = shell + max(sizes.pop('Dusk.jpg'), sizes.pop('DuskWide.jpg')) + sum(sizes.values())
    check_startup(size, len(sheets)-1, sizes)
    with zipfile.ZipFile(output, 'x', zipfile.ZIP_DEFLATED) as archive:
        archive.writestr('index.html', html)
        archive.writestr('valley-cache.js', worker)
        archive.writestr('version.json', json.dumps(dict(version=f'valley-{number}-{sha[:8]}', commit=sha))+'\n')
        for name in ['manifest.webmanifest','troll.png',*sheets.values()]:
            archive.write(name)
        for dest, path in files.items():
            archive.write(path, dest)


if __name__ == '__main__':
    package(*sys.argv[1:])
