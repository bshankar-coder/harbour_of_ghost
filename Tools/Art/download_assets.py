"""Download the pinned CC0 art files; verify their source-provided MD5 hashes."""
import concurrent.futures
import hashlib
import json
from pathlib import Path
import urllib.request

ROOT = Path(__file__).resolve().parents[2]
DEST = ROOT / 'Assets/Art/Harbour'
SOURCES = Path(__file__).parent
JOBS = []

def add(asset, entry, filename):
    JOBS.append((DEST / asset / filename, entry))

for asset in ['Barrel_01', 'wooden_crate_02', 'concrete_road_barrier',
              'asphalt_02', 'concrete_wall_004', 'rusty_corrugated_iron']:
    data = json.loads((SOURCES / (asset + '.json')).read_text(encoding='utf-8-sig'))
    if 'fbx' in data:
        add(asset, data['fbx']['1k']['fbx'], asset + '.fbx')
    channels = {'albedo': 'Diffuse', 'normal': 'nor_gl', 'roughness': 'Rough', 'ao': 'AO'}
    if asset == 'Barrel_01':
        channels = {'albedo': 'oxide_grey_diff', 'normal': 'oxide_grey_nor_gl',
                    'roughness': 'oxide_grey_roughness', 'metal': 'oxide_grey_metallic'}
    for filename, channel in channels.items():
        if channel in data:
            formats = data[channel]['1k']
            ext = 'jpg' if 'jpg' in formats else 'png'
            add(asset, formats[ext], filename + '.' + ext)

def download(job):
    path, entry = job
    path.parent.mkdir(parents=True, exist_ok=True)
    if path.exists() and hashlib.md5(path.read_bytes()).hexdigest() == entry['md5']:
        return
    with urllib.request.urlopen(entry['url'], timeout=120) as response:
        content = response.read()
    if hashlib.md5(content).hexdigest() != entry['md5']:
        raise ValueError('Checksum failed: ' + str(path))
    path.write_bytes(content)
    print(path.relative_to(ROOT), len(content), flush=True)

if __name__ == '__main__':
    with concurrent.futures.ThreadPoolExecutor(max_workers=4) as pool:
        list(pool.map(download, JOBS))
    manifest = [{'path': str(p.relative_to(ROOT)).replace('\\', '/'),
                 'url': e['url'], 'md5': e['md5'], 'bytes': p.stat().st_size} for p, e in JOBS]
    (DEST / 'sources.json').write_text(json.dumps(manifest, indent=2) + '\n')
    print('Verified', len(JOBS), 'files.')
