"""usage: retag_build.py <build Data folder> <new product name, same length as the old one>
Gives a COPY of a Unity player build its own saved-settings location (registry key) by changing the product
name stored in globalgamemanagers. Test builds then leave the real game's saved data alone."""
import sys, os, struct
sys.path.insert(0, "E:/Claude/.claude/skills/python-safe-scripts/scripts")
import memguard
memguard.limit(max_mb=800, max_seconds=60)

data, new = sys.argv[1], sys.argv[2].encode()
company, product = [l.strip() for l in open(os.path.join(data, 'app.info'), encoding='utf8').read().split('\n')[:2]]
old = product.encode()
assert len(new) == len(old), 'new name must have %d characters' % len(old)


def lstr(b):
    return struct.pack('<I', len(b)) + b + b'\0' * (-len(b) % 4)


p = os.path.join(data, 'globalgamemanagers')
blob = open(p, 'rb').read()
needle = lstr(company.encode()) + lstr(old)
n = blob.count(needle)
assert n == 1, 'company+product found %d times' % n
blob = blob.replace(needle, lstr(company.encode()) + lstr(new))
open(p, 'wb').write(blob)
open(os.path.join(data, 'app.info'), 'w', encoding='utf8').write('%s\n%s' % (company, new.decode()))
print('product name %r -> %r in %s' % (product, new.decode(), p))
