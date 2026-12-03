public class Delegates
{
	public delegate void Action();

	public delegate void Action<T>(T obj);

	public delegate void Action<T, T2>(T obj1, T2 obj2);

	public delegate void Action<T, T2, T3>(T obj1, T2 obj2, T3 obj3);

	public delegate void Action<T, T2, T3, T4>(T obj1, T2 obj2, T3 obj3, T4 obj4);

	public delegate R ActionWithReturn<R>();

	public delegate R ActionWithReturn<R, T>(T obj);
}
