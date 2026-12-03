using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CordyCollection
{
	// A game keeps a lot in static fields (singletons, "already loaded" flags, caches). Unity only clears
	// those when the application starts, and the games were written to run once per start. So the first time
	// a game is started, the value of every static field of its assembly is recorded, and when the player
	// leaves the game they are all put back. The next start then finds the game as it was the first time.
	public static class StaticState
	{
		private struct Entry
		{
			public FieldInfo Field;
			public object Value;
		}

		private static readonly Dictionary<Assembly, List<Entry>> sSnapshots = new Dictionary<Assembly, List<Entry>>();

		public static void Snapshot(Assembly assembly)
		{
			if (sSnapshots.ContainsKey(assembly))
			{
				return;
			}
			List<Entry> entries = new List<Entry>();
			int failed = 0;
			foreach (Type type in assembly.GetTypes())
			{
				if (type.ContainsGenericParameters)
				{
					continue;
				}
				try
				{
					RuntimeHelpers.RunClassConstructor(type.TypeHandle);
				}
				catch (Exception e)
				{
					failed++;
					Debug.LogWarning("[Collection] static constructor of " + type.FullName + ": " + e.Message);
				}
				foreach (FieldInfo field in type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
				{
					if (field.IsLiteral)
					{
						continue;
					}
					try
					{
						entries.Add(new Entry { Field = field, Value = Copy(field.GetValue(null)) });
					}
					catch (Exception)
					{
						failed++;
					}
				}
			}
			sSnapshots[assembly] = entries;
			Debug.Log("[Collection] recorded " + entries.Count + " static fields of " + assembly.GetName().Name + (failed > 0 ? " (" + failed + " could not be read)" : ""));
		}

		public static void Restore(Assembly assembly)
		{
			List<Entry> entries;
			if (!sSnapshots.TryGetValue(assembly, out entries))
			{
				return;
			}
			int failed = 0;
			foreach (Entry entry in entries)
			{
				try
				{
					if (entry.Field.IsInitOnly)
					{
						// Never give a readonly field a new object: Mono's compiled code keeps the address of the
						// first one, which would then be collected and its memory reused (Cordy 2 read garbage
						// from its scene list when started again). Put the recorded contents back into it.
						RefillInPlace(entry.Field.GetValue(null), entry.Value);
					}
					else
					{
						entry.Field.SetValue(null, Copy(entry.Value));
					}
				}
				catch (Exception)
				{
					failed++;
				}
			}
			Debug.Log("[Collection] restored the static fields of " + assembly.GetName().Name + (failed > 0 ? " (" + failed + " could not be set)" : ""));
		}

		private static void RefillInPlace(object current, object recorded)
		{
			if (current == null || recorded == null || ReferenceEquals(current, recorded))
			{
				return;
			}
			Array array = current as Array;
			if (array != null)
			{
				Array source = (Array)recorded;
				if (source.Length == array.Length)
				{
					Array.Copy(source, array, array.Length);
				}
				return;
			}
			IDictionary dict = current as IDictionary;
			if (dict != null)
			{
				dict.Clear();
				foreach (DictionaryEntry e in (IDictionary)recorded)
				{
					dict[e.Key] = e.Value;
				}
				return;
			}
			IList list = current as IList;
			if (list != null)
			{
				list.Clear();
				foreach (object o in (IEnumerable)recorded)
				{
					list.Add(o);
				}
				return;
			}
			// HashSet<>, Queue<>, Stack<>, LinkedList<>: Clear, then the type's own add method.
			Type type = current.GetType();
			if (!type.IsGenericType)
			{
				return;
			}
			Type def = type.GetGenericTypeDefinition();
			string add = def == typeof(HashSet<>) ? "Add" : def == typeof(Queue<>) ? "Enqueue" : def == typeof(Stack<>) ? "Push" : def == typeof(LinkedList<>) ? "AddLast" : null;
			if (add == null)
			{
				return;
			}
			Type item = type.GetGenericArguments()[0];
			MethodInfo addMethod = type.GetMethod(add, new Type[] { item });
			type.GetMethod("Clear", Type.EmptyTypes).Invoke(current, null);
			IEnumerable items = (IEnumerable)recorded;
			if (def == typeof(Stack<>))
			{
				// enumerating a Stack goes top first; push bottom first
				ArrayList all = new ArrayList();
				foreach (object o in items)
				{
					all.Add(o);
				}
				all.Reverse();
				items = all;
			}
			foreach (object o in items)
			{
				addMethod.Invoke(current, new object[] { o });
			}
		}

		// Collections are copied, so what the game adds to them while playing does not end up in the record.
		private static object Copy(object value)
		{
			if (value == null || value is string || value is UnityEngine.Object || value is Delegate || value is Type)
			{
				return value;
			}
			Type type = value.GetType();
			if (type.IsValueType)
			{
				return value;
			}
			Array array = value as Array;
			if (array != null)
			{
				return array.Clone();
			}
			if (type.IsGenericType)
			{
				Type def = type.GetGenericTypeDefinition();
				if (def == typeof(List<>) || def == typeof(HashSet<>) || def == typeof(Queue<>) || def == typeof(Dictionary<,>) || def == typeof(SortedDictionary<,>) || def == typeof(SortedList<,>) || def == typeof(LinkedList<>))
				{
					return Activator.CreateInstance(type, value);
				}
				if (def == typeof(Stack<>))
				{
					// a Stack built from a Stack comes out upside down
					object reversed = Activator.CreateInstance(type, value);
					return Activator.CreateInstance(type, reversed);
				}
			}
			if (value is ArrayList)
			{
				return new ArrayList((ArrayList)value);
			}
			if (value is Hashtable)
			{
				return new Hashtable((Hashtable)value);
			}
			return value;
		}
	}
}
