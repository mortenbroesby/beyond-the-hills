"""PR-size signal without running a licensed Unity editor on pull request code."""
from pathlib import Path
import re
import runpy
import subprocess
import sys


def inputs(ref):
    tree = subprocess.check_output(['git','ls-tree','-rlz',ref,'--','Assets'])
    files = {}
    for entry in tree.decode().split('\0'):
        if not entry:
            continue
        attributes, name = entry.split('\t',1)
        if '/Resources/' in name or name.startswith('Assets/Editor/Dusk'):
            files[name] = int(attributes.split()[-1])
    return files


def preview(path):
    meta = Path(str(path)+'.meta')
    if not meta.exists():
        return False
    block = re.search(r'buildTarget: WebGL\n((?:    [^\n]*\n)+)', meta.read_text())
    if not block:
        return False
    size = re.search(r'maxTextureSize: (\d+)',block[1])
    return bool(size and int(size[1]) <= 512 and 'overridden: 1' in block[1])


budget = runpy.run_path(str(Path(__file__).with_name('web-assets.py')))['BUDGET']
base, current = inputs(sys.argv[1]), inputs('HEAD')
print('## Web download review')
print('Tracked Resources and opening backgrounds, source bytes before Unity import. '
      f'The trusted Web export measures gzip and enforces the {budget / 1_000_000:g} MB startup limit.\n')
print(f'{sum(base.values()):,} → {sum(current.values()):,} bytes '
      f'({sum(current.values())-sum(base.values()):+,}).\n')
print('| Changed input or large candidate | Byte delta | Delivery |\n|---|---:|---|')
for name in sorted(base.keys() | current.keys()):
    path = Path(name)
    delta = current.get(name,0) - base.get(name,0)
    image = path.parent == Path('Assets/Resources') and path.suffix in ('.png','.jpg')
    streamed = image and preview(path)
    candidate = image and not streamed and current.get(name,0) >= 1_000_000
    if delta or candidate or streamed:
        label = 'Preview + deferred' if streamed else 'Review pixel dependencies' if candidate else 'Source'
        if streamed and path.stem == 'LanternTitle':
            label = 'Preview + opening download'
        if streamed and Path('Assets/ResidentMaps',path.stem+'.residentmap').exists():
            label = 'Preview + Addressables'
        print(f'| `{path.name}` | {delta:+,} | {label} |')

# An accidental importer reset would otherwise quietly restore a full-size
# resource to Web.data and leave the consumer without its separate sheet.
# StoryArt selects one of five sheets by page at runtime.
consumers = {'Grass','Clover','Nordic','Harvest','Yard','Riverside'}
consumers.update(f'FjordStories{i}' for i in range(5))
for script in Path('Assets/Play').glob('*.cs'):
    consumers.update(re.findall(r'Illustration\("([^"]+)"\s*,',script.read_text()))
enabled = {Path(name).stem for name in current if Path(name).parent == Path('Assets/Resources')
           and Path(name).suffix in ('.png','.jpg') and preview(Path(name))}
if consumers - enabled:
    sys.exit('Missing WebGL preview for ' + ', '.join(sorted(consumers-enabled)))
