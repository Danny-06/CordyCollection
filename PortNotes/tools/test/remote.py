"""usage: remote.py <folder> <timeout seconds> <command> [<command> ...]
Sends commands to a game started with -devremote <folder>, waits until they are done, prints the answers."""
import sys, os, time
sys.path.insert(0, "E:/Claude/.claude/skills/python-safe-scripts/scripts")
import memguard
memguard.limit(max_mb=300, max_seconds=900)

folder, timeout, cmds = sys.argv[1], float(sys.argv[2]), sys.argv[3:]
out = os.path.join(folder, 'out.txt')
ack = os.path.join(folder, 'ack.txt')
before = os.path.getsize(out) if os.path.exists(out) else 0
ident = str(int(time.time() * 1000))
tmp = os.path.join(folder, 'cmd.tmp')
open(tmp, 'w', encoding='utf8').write('id %s\n%s\n' % (ident, '\n'.join(cmds)))
os.replace(tmp, os.path.join(folder, 'cmd.txt'))
end = time.time() + timeout
done = False
while time.time() < end:
    if os.path.exists(ack):
        try:
            if open(ack).read().strip() == ident:
                done = True
                break
        except OSError:
            pass
    time.sleep(0.1)
time.sleep(0.15)   # let a screenshot file reach the disk
if os.path.exists(out):
    with open(out, encoding='utf8', errors='replace') as f:
        f.seek(before)
        print(f.read().rstrip(), flush=True)
if not done:
    print('TIMEOUT: commands not acknowledged after %.0fs' % timeout, flush=True)
    sys.exit(2)
