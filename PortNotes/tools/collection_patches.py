"""usage: collection_patches.py
Hand edits to the games' code inside the collection, applied after assemble.py (which recreates Assets/Games).
Each edit is applied once; running the script again changes nothing."""
import sys, os
sys.path.insert(0, "E:/Claude/.claude/skills/python-safe-scripts/scripts")
import memguard
memguard.limit(max_mb=300, max_seconds=60)

G = 'E:/development/CordyCollection/CordyCollection_Unity/Assets/Games'

SAVE_ON_LEAVE_QUIT = '''	// Cordy Collection: leaving for the game selection saves what the game's own Quit saves.
	[CordyCollection.GameExit]
	private static void SaveOnLeave()
	{
		IEnumerator proc = SaveProgress();
		while (proc.MoveNext())
		{
		}
	}

'''

EDITS = [
    # Cordy 1 showed "the first 4 levels are free, BUY the rest" on a new save: the port is the full game.
    ('Cordy1/Plugins/Assembly-CSharp-firstpass/Bootstrap.cs',
     'if (doNewStuff || !HasPurchasedAnyLevels())',
     'if (doNewStuff || (!PortCompat.GameUnlocked && !HasPurchasedAnyLevels()))'),
    # Cordy 1: leaving for the selection saves like closing the window does.
    ('Cordy1/Plugins/PortCompat/PortCompat.cs',
     '''	// On the way out, the original wrote the saved game''',
     '''	// Cordy Collection: leaving for the game selection saves like closing the window does.
	[CordyCollection.GameExit]
	private static void SaveOnLeave()
	{
#if UNITY_STANDALONE
		Application.quitting -= SaveOnWindowClose;
#endif
		SaveOnWindowClose();
	}

	// On the way out, the original wrote the saved game'''),
    ('Sky/Plugins/Assembly-CSharp-firstpass/QuitGame.cs', '	private static IEnumerator SaveProgress()\n',
     SAVE_ON_LEAVE_QUIT + '	private static IEnumerator SaveProgress()\n'),
    ('Cordy2/Plugins/Assembly-CSharp-firstpass/QuitGame.cs', '	private static IEnumerator SaveProgress()\n',
     SAVE_ON_LEAVE_QUIT + '	private static IEnumerator SaveProgress()\n'),
]

# All three games take their language from PortCompat.LanguageCode(): the language picked in the collection's
# menu comes first (CordyCollection.Lang.GameCode is null for "the system's language").
PICKED_LANGUAGE = '''	public static string LanguageCode()
	{
		string picked = CordyCollection.Lang.GameCode;   // Cordy Collection: the language picked in its menu
		if (picked != null)
		{
			return picked;
		}
'''
for game in ('Cordy1', 'Cordy2', 'Sky'):
    EDITS.append((game + '/Plugins/PortCompat/PortCompat.cs', '''	public static string LanguageCode()
	{
''', PICKED_LANGUAGE))

for rel, old, new in EDITS:
    p = os.path.join(G, rel)
    s = open(p, encoding='utf-8-sig').read()
    if new in s:
        print('already  ', rel)
        continue
    assert s.count(old) == 1, (rel, s.count(old))
    s = s.replace(old, new)
    with open(p, 'w', encoding='utf8', newline='\n') as f:
        f.write(s)
    print('patched  ', rel)
