using System;
using UnityEngine;

namespace CordyCollection
{
	// Put on a static method of a game: the shell calls it every time that game is started, before its first
	// scene loads. (The ports used [RuntimeInitializeOnLoadMethod] for this, which would run all three games'
	// start-up code when the collection starts.)
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class GameStartAttribute : Attribute
	{
	}

	// Put on a static method of a game: the shell calls it when the player leaves that game for the game
	// selection, while the game is still loaded (for example to save).
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class GameExitAttribute : Attribute
	{
	}

	// One game of the collection; the values come from GameCatalog (generated from the game's own project).
	public sealed class GameInfo
	{
		public string Id;
		public string Assembly;
		public string DisplayName;
		public string OldProductName;     // the product name of the game's own build (for importing its save)
		public bool Portrait;
		public string FirstScene;
		public Vector3 Gravity;
		public float MaxAngularSpeed;
		public float FixedDeltaTime;
		public float MaximumDeltaTime;
		public int StandaloneQuality;
		public int MobileQuality;
		public uint[] LayerCollisions;   // row i, bit j set: layers i and j collide
	}
}
