"""Restore the selected MIT Rocketbox assets, verifying Git blob hashes.
TGA textures are downsampled to 1K PNG using only the Python standard library.
"""
import concurrent.futures
import hashlib
import json
from pathlib import Path
import struct
import urllib.parse
import urllib.request
import zlib

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[2]
DEST = ROOT / 'Assets/Art/Characters'
TREE = json.loads((HERE / 'rocketbox-tree.json').read_text(encoding='utf-8-sig'))['tree']
BASE = 'https://raw.githubusercontent.com/microsoft/Microsoft-Rocketbox/master/'
MODELS = {'Male_Adult_17', 'Male_Adult_11', 'Business_Male_06', 'Female_Adult_07'}
CLIPS = {'m_idle_neutral_01.max.fbx': 'Idle.fbx', 'm_walk_neutral_01.max.fbx': 'Walk.fbx',
         'm_run_neutral_01.max.fbx': 'Run.fbx', 'f_idle_breathe_01.max.fbx': 'FemaleIdle.fbx'}

def png_from_tga(data):
    ident, cmap, kind = data[0:3]
    width, height, bits, flags = struct.unpack_from('<HHBB', data, 12)
    if cmap or kind not in (2, 10) or bits not in (24, 32):
        raise ValueError('Unsupported TGA layout')
    channels = bits // 8
    source = data[18 + ident:]
    if kind == 10:
        decoded = bytearray()
        offset = 0
        while len(decoded) < width * height * channels:
            packet = source[offset]; offset += 1
            count = (packet & 127) + 1
            size = channels if packet & 128 else count * channels
            values = source[offset:offset + size]; offset += size
            decoded.extend(values * count if packet & 128 else values)
        source = decoded
    step = max(1, width // 1024)
    out_w, out_h = width // step, height // step
    rows = bytearray()
    for y in range(out_h):
        rows.append(0)
        sy = y * step if flags & 32 else height - 1 - y * step
        for x in range(out_w):
            sx = width - 1 - x * step if flags & 16 else x * step
            index = (sy * width + sx) * channels
            b, g, r = source[index:index + 3]
            rows.extend((r, g, b))
            if channels == 4:
                rows.append(source[index + 3])
    def chunk(name, content):
        return struct.pack('>I', len(content)) + name + content + struct.pack('>I', zlib.crc32(name + content))
    header = struct.pack('>IIBBBBB', out_w, out_h, 8, 6 if channels == 4 else 2, 0, 0, 0)
    return b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', header) + chunk(b'IDAT', zlib.compress(rows, 7)) + chunk(b'IEND', b'')

jobs = []
for entry in TREE:
    path = entry['path']
    parts = path.split('/')
    if len(parts) >= 5 and parts[0:2] == ['Assets', 'Avatars'] and parts[3] in MODELS:
        if path.endswith('/Export/' + parts[3] + '.fbx'):
            jobs.append((entry, DEST / parts[3] / (parts[3] + '.fbx')))
        elif '/Textures/' in path and path.endswith(('_color.tga', '_normal.tga')):
            jobs.append((entry, DEST / parts[3] / 'Textures' / (Path(path).stem + '.png')))
    if '/all_animations_max_motextr_static/' in path or '/all_animations_max_motextr_xy/' in path:
        if parts[-1] in CLIPS:
            jobs.append((entry, DEST / 'Animations' / CLIPS[parts[-1]]))
    if path == 'LICENSE.md':
        jobs.append((entry, DEST / 'LICENSE.md'))

def fetch(job):
    entry, dest = job
    url = BASE + urllib.parse.quote(entry['path'])
    with urllib.request.urlopen(url, timeout=120) as response:
        content = response.read()
    blob = b'blob ' + str(len(content)).encode() + b'\0' + content
    if hashlib.sha1(blob).hexdigest() != entry['sha']:
        raise ValueError('Source hash mismatch: ' + entry['path'])
    output = png_from_tga(content) if entry['path'].endswith('.tga') else content
    dest.parent.mkdir(parents=True, exist_ok=True)
    dest.write_bytes(output)
    print(dest.relative_to(ROOT), len(output), flush=True)
    return {'source': url, 'git_blob_sha1': entry['sha'], 'source_bytes': len(content),
            'path': str(dest.relative_to(ROOT)).replace('\\', '/'),
            'sha256': hashlib.sha256(output).hexdigest()}

if __name__ == '__main__':
    with concurrent.futures.ThreadPoolExecutor(max_workers=4) as pool:
        results = list(pool.map(fetch, jobs))
    (DEST / 'sources.json').write_text(json.dumps(results, indent=2) + '\n')
    print('Verified', len(results), 'character files.')
