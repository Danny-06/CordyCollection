"""usage: font_export.py <FontAtlas prefab> <out json>
Writes the glyph table of one of the games' FontAtlas prefabs as JSON (for the collection's menu text)."""
import sys, json, re
sys.path.insert(0, "E:/Claude/.claude/skills/python-safe-scripts/scripts")
import memguard
memguard.limit(max_mb=300, max_seconds=60)
src, out = sys.argv[1], sys.argv[2]
text = open(src, encoding='utf8').read()
font = {'fontSize': int(re.search(r'^  fontSize: (\d+)', text, re.M).group(1)),
        'ascent': float(re.search(r'^  ascent: ([\d.]+)', text, re.M).group(1)), 'glyphs': []}
cur = None
for line in text[text.index('  glyphs:'):].split('\n')[1:]:
    m = re.match(r'^  - letter: (.*)$', line)
    if m:
        v = m.group(1)
        if v.startswith("'"):
            v = v[1:-1].replace("''", "'")
        elif v.startswith('"'):
            v = json.loads(v)
        cur = {'letter': v}
        font['glyphs'].append(cur)
        continue
    m = re.match(r'^    (\w+): ([-\d.e]+)$', line)
    if m and cur is not None:
        cur[m.group(1)] = float(m.group(2))
        continue
    if not line.startswith('    '):
        break
json.dump(font, open(out, 'w', encoding='utf8'), ensure_ascii=False)
letters = ''.join(g['letter'] for g in font['glyphs'])
print(len(font['glyphs']), 'glyphs;', 'missing:', [c for c in 'ÁÉÍÓÚÑÜ¿¡áéíóúñü?!.,:-' if c not in letters])
