using System;
using System.Collections;
using System.Collections.Generic;

// Added during the port. A few level scripts (Maze, Maze02, Maze03, PlanetCore, Hub03) were written in
// UnityScript. Their decompiled coroutines are built on two small base classes from the UnityScript/Boo
// runtime (Boo.Lang.dll), which modern Unity no longer ships. These are stand-ins with the same behaviour.
namespace Boo.Lang
{
	public abstract class GenericGenerator<T> : IEnumerable<T>
	{
		public abstract IEnumerator<T> GetEnumerator();

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public override string ToString()
		{
			return string.Format("generator({0})", typeof(T));
		}
	}

	public abstract class GenericGeneratorEnumerator<T> : IEnumerator<T>
	{
		protected T _current;

		public int _state;

		public T Current
		{
			get { return _current; }
		}

		object IEnumerator.Current
		{
			get { return _current; }
		}

		public virtual void Dispose()
		{
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}

		public abstract bool MoveNext();

		protected bool Yield(int state, T value)
		{
			_state = state;
			_current = value;
			return true;
		}

		protected bool YieldDefault(int state)
		{
			_state = state;
			_current = default(T);
			return true;
		}
	}
}
