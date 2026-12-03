"""usage: assemble.py [--force | --settings-only]
Builds the game part of CordyCollection_Unity from the three finished ports (they are only read):
  Assets/Games/<Id>/   each game's Assets (without its Editor folder), with
    - every GUID replaced by a new one derived from the game id (the three rips share many GUIDs),
    - Resources moved one folder down (Resources/<Id>/...) so the games' resource paths cannot clash,
    - shader names that more than one game uses prefixed with "<Id>/",
    - game code patched so scenes, saves, resources, shaders, quitting, the back key, input and start-up
      hooks go through small per-game helpers (Assets/Games/<Id>/Collection/*.cs, generated here),
    - its own assembly definition (<Id>Game), so the games' same-named classes do not collide.
  ProjectSettings: tags, input axes, quality levels and the scene list merged; Packages copied.
  Assets/Collection/Scripts/GameCatalog.cs: per-game data the shell needs (generated).
--force deletes and rebuilds Assets/Games and the generated files (all of them are this script's output)."""
import sys, os, re, shutil, subprocess, hashlib, json, struct
sys.path.insert(0, "E:/Claude/.claude/skills/python-safe-scripts/scripts")
import memguard
memguard.limit(max_mb=2500, max_seconds=3000)

DST = 'E:/development/CordyCollection/CordyCollection_Unity'
# id, source project, assembly, display name, old product name (save import), portrait
GAMES = [
    ('Sky', 'E:/development/CordySky/CordySky_Unity', 'CordySkyGame', 'Cordy Sky', 'Cordy Sky', True),
    ('Cordy1', 'E:/development/Cordy/Cordy_Unity', 'Cordy1Game', 'Cordy', 'Cordy', False),
    ('Cordy2', 'E:/development/Cordy2/Cordy2_Unity', 'Cordy2Game', 'Cordy 2', 'Cordy 2', False),
]
force = '--force' in sys.argv
settings_only = '--settings-only' in sys.argv  # steps 6-9 only, on an existing Assets/Games
GAMES_DIR = os.path.join(DST, 'Assets', 'Games')


def newguid(gid, old):
    return hashlib.md5(('CordyCollection/%s/%s' % (gid, old)).encode()).hexdigest()


def folder_meta(path, gid_seed):
    with open(path + '.meta', 'w', encoding='utf8', newline='\n') as f:
        f.write('fileFormatVersion: 2\nguid: %s\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n'
                '  userData: \n  assetBundleName: \n  assetBundleVariant: \n' % hashlib.md5(gid_seed.encode()).hexdigest())


def write(path, text):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, 'w', encoding='utf8', newline='\n') as f:
        f.write(text)


if not settings_only:
    # ---------------------------------------------------------------- 0. checks
    for gid, src, *_ in GAMES:
        assert os.path.isdir(os.path.join(src, 'Assets')), src
    if os.path.exists(GAMES_DIR):
        if not force:
            sys.exit('Assets/Games exists; use --force to rebuild it')
        shutil.rmtree(GAMES_DIR)
    os.makedirs(GAMES_DIR)
    folder_meta(GAMES_DIR, 'CordyCollection/GamesFolder')

    # ---------------------------------------------------------------- 1. copy
    for gid, src, *_ in GAMES:
        dst = os.path.join(GAMES_DIR, gid)
        r = subprocess.run(['robocopy', os.path.join(src, 'Assets').replace('/', '\\'), dst.replace('/', '\\'), '/E', '/MT:16',
                            '/NFL', '/NDL', '/NJH', '/NJS', '/NP', '/XD', os.path.join(src, 'Assets', 'Editor').replace('/', '\\')],
                           capture_output=True, text=True, timeout=1800)
        assert r.returncode < 8, r.stdout + r.stderr
        folder_meta(dst, 'CordyCollection/Games/' + gid)
        for drop in ['link.xml', 'Plugins/PortCompat/PortWindow.cs']:
            for p in (os.path.join(dst, drop), os.path.join(dst, drop) + '.meta'):
                if os.path.exists(p):
                    os.remove(p)
        print(gid, 'copied', flush=True)

    # ---------------------------------------------------------------- 2. new GUIDs
    GUID_RE = re.compile(rb'guid: ([0-9a-f]{32})')
    guidmaps = {}
    for gid, *_ in GAMES:
        root = os.path.join(GAMES_DIR, gid)
        gmap = {}
        for dp, dn, fn in os.walk(root):
            for f in fn:
                if f.endswith('.meta'):
                    with open(os.path.join(dp, f), 'rb') as fh:
                        m = re.search(rb'^guid: ([0-9a-f]{32})', fh.read(400), re.M)
                    if m:
                        gmap[m.group(1)] = newguid(gid, m.group(1).decode()).encode()
        guidmaps[gid] = gmap
        changed = 0
        for dp, dn, fn in os.walk(root):
            for f in fn:
                p = os.path.join(dp, f)
                with open(p, 'rb') as fh:
                    head = fh.read(5)
                if not (f.endswith('.meta') or head == b'%YAML'):
                    continue
                with open(p, 'rb') as fh:
                    data = fh.read()
                new = GUID_RE.sub(lambda m: b'guid: ' + gmap.get(m.group(1), m.group(1)), data)
                if new != data:
                    with open(p, 'wb') as fh:
                        fh.write(new)
                    changed += 1
        print(gid, len(gmap), 'guids,', changed, 'files rewritten', flush=True)

    # ---------------------------------------------------------------- 3. Resources one level down
    for gid, *_ in GAMES:
        res = os.path.join(GAMES_DIR, gid, 'Resources')
        if not os.path.isdir(res):
            continue
        inner = os.path.join(res, gid)
        os.makedirs(inner)
        for name in os.listdir(res):
            if name != gid:
                shutil.move(os.path.join(res, name), os.path.join(inner, name))
        folder_meta(inner, 'CordyCollection/Resources/' + gid)

    # ---------------------------------------------------------------- 4. shader names
    SHADER_RE = re.compile(r'^(\s*Shader\s+")([^"]+)(")', re.M)
    names = {}
    for gid, *_ in GAMES:
        for dp, dn, fn in os.walk(os.path.join(GAMES_DIR, gid)):
            for f in fn:
                if f.endswith('.shader'):
                    with open(os.path.join(dp, f), encoding='utf8', errors='replace') as fh:
                        m = SHADER_RE.search(fh.read())
                    if m:
                        names.setdefault(m.group(2), set()).add(gid)
    shared = {n for n, g in names.items() if len(g) > 1}
    renamed = 0
    for gid, *_ in GAMES:
        for dp, dn, fn in os.walk(os.path.join(GAMES_DIR, gid)):
            for f in fn:
                if f.endswith('.shader'):
                    p = os.path.join(dp, f)
                    with open(p, encoding='utf8', errors='replace') as fh:
                        text = fh.read()
                    m = SHADER_RE.search(text)
                    if m and m.group(2) in shared:
                        text = text[:m.start(2)] + gid + '/' + text[m.start(2):]
                        write(p, text)
                        renamed += 1
    print(len(shared), 'shared shader names,', renamed, 'shaders renamed', flush=True)

    # ---------------------------------------------------------------- 5. code patches
    INPUT_MEMBERS = r'(GetKeyDown|GetKeyUp|GetKey|GetMouseButtonDown|GetMouseButtonUp|GetMouseButton|GetAxisRaw|GetAxis|GetButtonDown|GetButtonUp|GetButton|anyKeyDown|anyKey|touchCount|GetTouch|touches)\b'
    COMMON = [  # (pattern, replacement) for every game .cs file
        (r'\[RuntimeInitializeOnLoadMethod(\([^)]*\))?\]', '[CordyCollection.GameStart]'),
        (r'\bApplication\.LoadLevelAdditiveAsync\(', 'GameScope.LoadLevelAdditiveAsync('),
        (r'\bApplication\.LoadLevelAdditive\(', 'GameScope.LoadLevelAdditive('),
        (r'\bApplication\.LoadLevelAsync\(', 'GameScope.LoadLevelAsync('),
        (r'\bApplication\.LoadLevel\(', 'GameScope.LoadLevel('),
        (r'\bApplication\.loadedLevel\b', 'GameScope.LoadedLevel'),
        (r'\bApplication\.levelCount\b', 'GameScope.LevelCount'),
        (r'\bPlayerPrefs\.', 'ScopedPrefs.'),
        (r'\bApplication\.persistentDataPath\b', 'GameScope.DataPath'),
        (r'(?<![\w.])Resources\.(Load|LoadAsync|LoadAll)\b', r'GameResources.\1'),
        (r'\bShader\.Find\(', 'GameScope.FindShader('),
        (r'\bQualitySettings\.names\b', 'GameScope.QualityNames'),
    ]
    GAME_ONLY = [  # not in the port's own test tools (DevTools)
        (r'\bApplication\.Quit\(\)', 'GameScope.Quit()'),
        (r'\bKeyCode\.Escape\b', 'GameScope.BackKey'),
        (r'\bUnityEngine\.Input\.' + INPUT_MEMBERS, r'GameInput.\1'),
        (r'(?<![\w.])Input\.' + INPUT_MEMBERS, r'GameInput.\1'),
    ]
    counts = {}
    for gid, *_ in GAMES:
        root = os.path.join(GAMES_DIR, gid)
        for dp, dn, fn in os.walk(root):
            for f in fn:
                if not f.endswith('.cs'):
                    continue
                p = os.path.join(dp, f)
                with open(p, encoding='utf-8-sig') as fh:
                    text = fh.read()
                orig = text
                rules = COMMON + ([] if os.sep + 'DevTools' in p or '/DevTools' in p else GAME_ONLY)
                for pat, rep in rules:
                    text, n = re.subn(pat, rep, text)
                    if n:
                        counts[(gid, pat)] = counts.get((gid, pat), 0) + n
                if text != orig:
                    write(p, text)
    for (gid, pat), n in sorted(counts.items()):
        print('  %-7s %4d  %s' % (gid, n, pat[:70]))

# ---------------------------------------------------------------- 6. settings of each game
def setting(text, key):
    m = re.search(r'^\s*' + re.escape(key) + r':\s*(.*)$', text, re.M)
    return m.group(1).strip() if m else None


def read(p):
    with open(p, encoding='utf8') as fh:
        return fh.read()


def matrix(hexstr):
    b = bytes.fromhex(hexstr)
    return [struct.unpack_from('<I', b, i * 4)[0] for i in range(32)]


catalog = []
for gid, src, asm, display, oldprod, portrait in GAMES:
    ps = os.path.join(src, 'ProjectSettings')
    dyn, tim = read(os.path.join(ps, 'DynamicsManager.asset')), read(os.path.join(ps, 'TimeManager.asset'))
    grav = re.search(r'm_Gravity: \{x: ([-\d.e]+), y: ([-\d.e]+), z: ([-\d.e]+)\}', dyn).groups()
    scenes = re.findall(r'path: (Assets/\S+\.unity)', read(os.path.join(ps, 'EditorBuildSettings.asset')))
    scenes = ['Assets/Games/%s/%s' % (gid, s[len('Assets/'):]) for s in scenes]
    for s in scenes:
        assert os.path.exists(os.path.join(DST, s)), s
    catalog.append(dict(id=gid, asm=asm, display=display, oldprod=oldprod, portrait=portrait, scenes=scenes,
                        gravity=grav, maxang=setting(dyn, 'm_MaxAngularVelocity'),
                        matrix=matrix(setting(dyn, 'm_LayerCollisionMatrix')),
                        fixed=setting(tim, 'Fixed Timestep'), maxdt=setting(tim, 'Maximum Allowed Timestep')))

# quality levels: Cordy 1's six as they are, then Sky's and Cordy 2's with the game id in front
QUAL_SPLIT = re.compile(r'(?=^  - serializedVersion: \d+\n    name: )', re.M)


def quality_blocks(gid, src):
    t = read(os.path.join(src, 'ProjectSettings', 'QualitySettings.asset'))
    body = t[t.index('m_QualitySettings:') + len('m_QualitySettings:\n'):]
    end = re.search(r'^  m_', body, re.M)
    blocks = [b for b in QUAL_SPLIT.split(body[:end.start()]) if b.strip()]
    return t, blocks


base_q, c1_blocks = quality_blocks('Cordy1', GAMES[1][1])
all_blocks, qnames = list(c1_blocks), [re.search(r'name: (.*)', b).group(1) for b in c1_blocks]
for gid, src, *_ in (GAMES[0], GAMES[2]):
    _, blocks = quality_blocks(gid, src)
    for b in blocks:
        name = re.search(r'name: (.*)', b).group(1)
        all_blocks.append(b.replace('name: ' + name, 'name: %s %s' % (gid, name), 1))
        qnames.append('%s %s' % (gid, name))
start = base_q.index('m_QualitySettings:\n') + len('m_QualitySettings:\n')
end = start + re.search(r'^  m_', base_q[start:], re.M).start()
quality_asset = base_q[:start] + ''.join(all_blocks) + base_q[end:]

# ---------------------------------------------------------------- 7. generated per-game helpers
HELPER_NOTE = '// Generated by PortNotes/tools/assemble.py for the Cordy Collection. Do not edit; edit the script.\n'
for c in catalog:
    gid = c['id']
    gdir = os.path.join(GAMES_DIR, gid, 'Collection')
    os.makedirs(gdir, exist_ok=True)
    folder_meta(gdir, 'CordyCollection/Games/%s/Collection' % gid)
    scenes_cs = ',\n\t\t'.join('"%s"' % s for s in c['scenes'])
    own_quality = [q for q in qnames if q.startswith(gid + ' ')]
    write(os.path.join(gdir, 'GameScope.cs'), HELPER_NOTE + '''using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// Everything in %(display)s that used to be global to the whole application goes through here, so it only
// reaches this game's own scenes, save folder, shaders and quality levels inside the collection.
public static class GameScope
{
	public const string Id = "%(id)s";

	// The back key (Escape, Android's back button) belongs to the collection: it asks whether to leave
	// the game. The game's own uses of it were replaced by this key, which is never pressed.
	public const KeyCode BackKey = KeyCode.None;

	private static readonly string[] sScenes =
	{
		%(scenes)s
	};

	private static string ScenePath(string name)
	{
		for (int i = 0; i < sScenes.Length; i++)
		{
			// plain string work, no System.IO.Path (it throws on odd characters)
			string path = sScenes[i];
			int slash = path.LastIndexOf('/') + 1;
			int dot = path.EndsWith(".unity") ? path.Length - 6 : path.Length;
			if (dot > slash && string.CompareOrdinal(path, slash, name, 0, dot - slash) == 0 && name != null && name.Length == dot - slash)
			{
				return path;
			}
		}
		Debug.LogError("[Collection] " + Id + " has no scene named " + Describe(name));
		return name;
	}

	private static string Describe(string s)
	{
		if (s == null)
		{
			return "(null)";
		}
		System.Text.StringBuilder b = new System.Text.StringBuilder().Append('"');
		foreach (char c in s)
		{
			if (c < ' ' || c > '~') b.Append("U+").Append(((int)c).ToString("x4")); else b.Append(c);
		}
		return b.Append('"').ToString();
	}

	public static void LoadLevel(string name)
	{
		SceneManager.LoadScene(ScenePath(name));
	}

	public static void LoadLevel(int index)
	{
		SceneManager.LoadScene(sScenes[index]);
	}

	public static AsyncOperation LoadLevelAsync(string name)
	{
		return SceneManager.LoadSceneAsync(ScenePath(name));
	}

	public static void LoadLevelAdditive(string name)
	{
		SceneManager.LoadScene(ScenePath(name), LoadSceneMode.Additive);
	}

	public static AsyncOperation LoadLevelAdditiveAsync(string name)
	{
		return SceneManager.LoadSceneAsync(ScenePath(name), LoadSceneMode.Additive);
	}

	public static int LoadedLevel
	{
		get
		{
			string path = SceneManager.GetActiveScene().path;
			for (int i = 0; i < sScenes.Length; i++)
			{
				if (sScenes[i] == path)
				{
					return i;
				}
			}
			return -1;
		}
	}

	public static int LevelCount
	{
		get { return sScenes.Length; }
	}

	// The game's own folder in the collection's save folder (next to the game on Windows,
	// Documents/Cordy Collection on Android; see CordyCollection.SaveStore).
	public static string DataPath
	{
		get { return CordyCollection.SaveStore.GameFolder(Id); }
	}

	// Shader names that more than one game uses were given this game's id in front.
	public static Shader FindShader(string name)
	{
		Shader shader = Shader.Find(Id + "/" + name);
		return shader != null ? shader : Shader.Find(name);
	}

	// The quality levels of all three games are in one list. This game sees its own under their old names
	// and the others' as "-", so it can only pick its own.
	public static string[] QualityNames
	{
		get
		{
			string[] names = (string[])QualitySettings.names.Clone();
			for (int i = 0; i < names.Length; i++)
			{
				names[i] = %(qualexpr)s;
			}
			return names;
		}
	}

	// The game's own "quit" goes back to the game selection instead of closing the application.
	public static void Quit()
	{
		CordyCollection.Shell.ExitToSelector();
	}
}
''' % dict(display=c['display'], id=gid, scenes=scenes_cs,
           qualexpr=('names[i].StartsWith(Id + " ") ? names[i].Substring(Id.Length + 1) : "-"') if own_quality
           else '(names[i].IndexOf(\' \') < 0) ? names[i] : "-"'))
    write(os.path.join(gdir, 'ScopedPrefs.cs'), HELPER_NOTE + '''using CordyCollection;

// What the game used PlayerPrefs for, kept in this game's own settings file in the collection's save folder
// (SaveStore), so the save lives next to the game instead of in the registry.
public static class ScopedPrefs
{
	private static SaveStore S { get { return SaveStore.For(GameScope.Id); } }

	public static int GetInt(string key) { return S.GetInt(key, 0); }
	public static int GetInt(string key, int defaultValue) { return S.GetInt(key, defaultValue); }
	public static void SetInt(string key, int value) { S.SetInt(key, value); }
	public static float GetFloat(string key) { return S.GetFloat(key, 0f); }
	public static float GetFloat(string key, float defaultValue) { return S.GetFloat(key, defaultValue); }
	public static void SetFloat(string key, float value) { S.SetFloat(key, value); }
	public static string GetString(string key) { return S.GetString(key, ""); }
	public static string GetString(string key, string defaultValue) { return S.GetString(key, defaultValue); }
	public static void SetString(string key, string value) { S.SetString(key, value); }
	public static bool HasKey(string key) { return S.HasKey(key); }
	public static void DeleteKey(string key) { S.DeleteKey(key); }
	public static void Save() { S.Save(); }

	// Only this game's settings.
	public static void DeleteAll() { S.DeleteAll(); }
}
''')
    write(os.path.join(gdir, 'GameResources.cs'), HELPER_NOTE + '''using System;
using UnityEngine;
using Object = UnityEngine.Object;

// The game's Resources folder is Resources/<Id>/ in the collection.
public static class GameResources
{
	private static string P(string path)
	{
		return GameScope.Id + "/" + path.TrimStart('/');
	}

	public static Object Load(string path) { return Resources.Load(P(path)); }
	public static Object Load(string path, Type type) { return Resources.Load(P(path), type); }
	public static T Load<T>(string path) where T : Object { return Resources.Load<T>(P(path)); }
	public static ResourceRequest LoadAsync(string path) { return Resources.LoadAsync(P(path)); }
	public static ResourceRequest LoadAsync(string path, Type type) { return Resources.LoadAsync(P(path), type); }
	public static ResourceRequest LoadAsync<T>(string path) where T : Object { return Resources.LoadAsync<T>(P(path)); }
	public static Object[] LoadAll(string path) { return Resources.LoadAll(P(path)); }
	public static Object[] LoadAll(string path, Type type) { return Resources.LoadAll(P(path), type); }
	public static T[] LoadAll<T>(string path) where T : Object { return Resources.LoadAll<T>(P(path)); }
}
''')
    write(os.path.join(gdir, 'GameInput.cs'), HELPER_NOTE + '''using UnityEngine;

// Input as the game sees it: nothing while the collection's "leave the game?" dialog is open.
public static class GameInput
{
	private static bool Blocked
	{
		get { return CordyCollection.Shell.InputBlocked; }
	}

	public static bool GetKey(KeyCode key) { return !Blocked && Input.GetKey(key); }
	public static bool GetKey(string name) { return !Blocked && Input.GetKey(name); }
	public static bool GetKeyDown(KeyCode key) { return !Blocked && Input.GetKeyDown(key); }
	public static bool GetKeyDown(string name) { return !Blocked && Input.GetKeyDown(name); }
	public static bool GetKeyUp(KeyCode key) { return !Blocked && Input.GetKeyUp(key); }
	public static bool GetKeyUp(string name) { return !Blocked && Input.GetKeyUp(name); }
	public static bool GetMouseButton(int button) { return !Blocked && Input.GetMouseButton(button); }
	public static bool GetMouseButtonDown(int button) { return !Blocked && Input.GetMouseButtonDown(button); }
	public static bool GetMouseButtonUp(int button) { return !Blocked && Input.GetMouseButtonUp(button); }
	public static float GetAxis(string name) { return Blocked ? 0f : Input.GetAxis(name); }
	public static float GetAxisRaw(string name) { return Blocked ? 0f : Input.GetAxisRaw(name); }
	public static bool GetButton(string name) { return !Blocked && Input.GetButton(name); }
	public static bool GetButtonDown(string name) { return !Blocked && Input.GetButtonDown(name); }
	public static bool GetButtonUp(string name) { return !Blocked && Input.GetButtonUp(name); }
	public static bool anyKey { get { return !Blocked && Input.anyKey; } }
	public static bool anyKeyDown { get { return !Blocked && Input.anyKeyDown; } }
	public static int touchCount { get { return Blocked ? 0 : Input.touchCount; } }
	public static Touch GetTouch(int index) { return Input.GetTouch(index); }
	public static Touch[] touches { get { return Blocked ? new Touch[0] : Input.touches; } }
}
''')
    asmdef = dict(name=c['asm'], rootNamespace='', references=['CordyCollection'], includePlatforms=[], excludePlatforms=[],
                  allowUnsafeCode=False, overrideReferences=False, precompiledReferences=[], autoReferenced=False,
                  defineConstraints=[], versionDefines=[], noEngineReferences=False)
    write(os.path.join(GAMES_DIR, gid, c['asm'] + '.asmdef'), json.dumps(asmdef, indent=4) + '\n')

# ---------------------------------------------------------------- 8. catalog for the shell
def f(v):
    return repr(float(v)).replace('e', 'E') + 'f'


entries = []
for c in catalog:
    own_q = [i for i, q in enumerate(qnames) if q.startswith(c['id'] + ' ')]
    simple = [i for i in own_q if qnames[i].endswith(' Simple')]
    entries.append('''		new GameInfo
		{
			Id = "%s", Assembly = "%s", DisplayName = "%s", OldProductName = "%s", Portrait = %s,
			FirstScene = "%s",
			Gravity = new Vector3(%s, %s, %s), MaxAngularSpeed = %s, FixedDeltaTime = %s, MaximumDeltaTime = %s,
			StandaloneQuality = %d, MobileQuality = %d,
			LayerCollisions = new uint[] { %s },
		}''' % (c['id'], c['asm'], c['display'], c['oldprod'], 'true' if c['portrait'] else 'false', c['scenes'][0],
              f(c['gravity'][0]), f(c['gravity'][1]), f(c['gravity'][2]), f(c['maxang']), f(c['fixed']), f(c['maxdt']),
              simple[0] if simple else qnames.index('Fantastic'), simple[0] if simple else qnames.index('Simple'),
              ', '.join('0x%08Xu' % m for m in c['matrix'])))
write(os.path.join(DST, 'Assets', 'Collection', 'Scripts', 'GameCatalog.cs'), HELPER_NOTE + '''using UnityEngine;

namespace CordyCollection
{
	// What the shell needs to know about each game: where it starts and the project settings it was made
	// with (they differed between the three games, so they are applied when the game starts).
	public static class GameCatalog
	{
		public static readonly GameInfo[] Games =
		{
%s
		};

		public static GameInfo Find(string id)
		{
			foreach (GameInfo g in Games)
			{
				if (g.Id == id)
				{
					return g;
				}
			}
			return null;
		}
	}
}
''' % ',\n'.join(entries))

# ---------------------------------------------------------------- 9. project settings
os.makedirs(os.path.join(DST, 'ProjectSettings'), exist_ok=True)
os.makedirs(os.path.join(DST, 'Packages'), exist_ok=True)
base = 'E:/development/Cordy2/Cordy2_Unity'
for name in os.listdir(os.path.join(base, 'ProjectSettings')):
    shutil.copy(os.path.join(base, 'ProjectSettings', name), os.path.join(DST, 'ProjectSettings', name))
shutil.copy(os.path.join(base, 'Packages', 'manifest.json'), os.path.join(DST, 'Packages', 'manifest.json'))
write(os.path.join(DST, 'ProjectSettings', 'QualitySettings.asset'), quality_asset)

# tags: Cordy 2's, plus the ones only Cordy 1 / Sky have
tm = read(os.path.join(DST, 'ProjectSettings', 'TagManager.asset'))
LAYERS = re.compile(r'^  (layers:|Builtin Layer 0:)', re.M)
have = re.findall(r'^  - (.*)$', tm[tm.index('tags:'):LAYERS.search(tm).start()], re.M)
extra = []
for gid, src, *_ in GAMES:
    t = read(os.path.join(src, 'ProjectSettings', 'TagManager.asset'))
    for tag in re.findall(r'^  - (.*)$', t[t.index('tags:'):LAYERS.search(t).start()], re.M):
        if tag.strip() and tag not in have and tag not in extra:
            extra.append(tag)
last = LAYERS.search(tm).start()
tm = tm[:last] + ''.join('  - %s\n' % t for t in extra) + tm[last:]
write(os.path.join(DST, 'ProjectSettings', 'TagManager.asset'), tm)

# input axes: Cordy 2's, plus every axis of the others that is not already there word for word
AX_SPLIT = re.compile(r'(?=^  - serializedVersion: \d+\n    m_Name: )', re.M)
im = read(os.path.join(DST, 'ProjectSettings', 'InputManager.asset'))
head, axes = im[:im.index('m_Axes:\n') + len('m_Axes:\n')], im[im.index('m_Axes:\n') + len('m_Axes:\n'):]
blocks = [b for b in AX_SPLIT.split(axes) if b.strip()]
for gid, src, *_ in (GAMES[0], GAMES[1]):
    t = read(os.path.join(src, 'ProjectSettings', 'InputManager.asset'))
    for b in AX_SPLIT.split(t[t.index('m_Axes:\n') + len('m_Axes:\n'):]):
        if b.strip() and b not in blocks:
            blocks.append(b)
write(os.path.join(DST, 'ProjectSettings', 'InputManager.asset'), head + ''.join(b if b.endswith('\n') else b + '\n' for b in blocks))

# scene list: the selector first, then every game's scenes
sel = 'Assets/Collection/Scenes/Selector.unity'
lines = ['EditorBuildSettings:', '  m_ObjectHideFlags: 0', '  serializedVersion: 2', '  m_Scenes:']
for path in [sel] + [s for c in catalog for s in c['scenes']]:
    meta = os.path.join(DST, path + '.meta')
    guid = ''
    if os.path.exists(meta):
        guid = re.search(r'^guid: (\w+)', read(meta), re.M).group(1)
    lines += ['  - enabled: 1', '    path: ' + path, '    guid: ' + (guid or '00000000000000000000000000000000')]
lines += ['  m_configObjects: {}']
write(os.path.join(DST, 'ProjectSettings', 'EditorBuildSettings.asset'), '%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n--- !u!1045 &1\n' + '\n'.join(lines) + '\n')

# link.xml: no game code may be stripped (signals and saves find members by name)
write(os.path.join(DST, 'Assets', 'link.xml'), '''<!-- The games find methods and fields by name at runtime (signals, save data), and the collection shell
     reads and restores their static fields when a game is left, so none of their code may be stripped. -->
<linker>
%s  <assembly fullname="CordyCollection" preserve="all"/>
</linker>
''' % ''.join('  <assembly fullname="%s" preserve="all"/>\n' % c['asm'] for c in catalog))
print('quality levels:', qnames)
print('extra tags:', extra)
print('scenes:', sum(len(c['scenes']) for c in catalog) + 1)
print('done')
