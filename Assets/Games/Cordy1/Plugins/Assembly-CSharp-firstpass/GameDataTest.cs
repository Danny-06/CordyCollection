using UnityEngine;

public class GameDataTest : MonoBehaviour
{
	public class Sub : IStorable
	{
		public int subA;

		public float subB;

		public void InitializeData(object userdata, int arrayIndex)
		{
			subA = 33;
			subB = 4.2f;
		}

		public void Print()
		{
			Debug.Log("   subA:" + subA);
			Debug.Log("   subB:" + subB);
		}
	}

	public class Elem : IStorable
	{
		public string name;

		public int data;

		public void InitializeData(object userdata, int arrayIndex)
		{
			switch (arrayIndex)
			{
			case 0:
				name = "Mon";
				break;
			case 1:
				name = "Tue";
				break;
			case 2:
				name = "Wed";
				break;
			default:
				name = "unknown";
				break;
			}
			data = arrayIndex;
		}

		public void Print()
		{
			Debug.Log("elem: " + name + ":" + data);
		}
	}

	public class Test : IStorable
	{
		public int a;

		public float b;

		public bool c;

		public string d;

		public IStorable[] array;

		public Sub sub = new Sub();

		public void Print()
		{
			Debug.Log("a: " + a);
			Debug.Log("b: " + b);
			Debug.Log("c: " + c);
			Debug.Log("d: " + d);
			for (int i = 0; i < array.Length; i++)
			{
				((Elem)array[i]).Print();
			}
			sub.Print();
		}

		public void InitializeData(object userdata, int arrayIndex)
		{
			a = 3;
			b = 20.1f;
			c = true;
			d = "Hello World";
			Elem[] array = new Elem[3];
			for (int i = 0; i < 3; i++)
			{
				array[i] = new Elem();
				array[i].InitializeData(null, i);
			}
			this.array = array;
			sub.InitializeData(null, -1);
		}
	}

	public interface Dict
	{
		string[] Keys { get; }
	}

	private void Start()
	{
		if (Storage<Test, EncryptedIO<Test>>.DoesFileExist("test.dat"))
		{
			Debug.Log("yes");
		}
		else
		{
			Debug.Log("no");
		}
		Test test = new Test();
		test.InitializeData(null, -1);
		StorageHandle storageHandle = Storage<Test, EncryptedIO<Test>>.StartWrite("test.dat", test);
		while (storageHandle.MoveNext())
		{
		}
		if (Storage<Test, EncryptedIO<Test>>.DoesFileExist("test.dat"))
		{
			Debug.Log("yes");
		}
		else
		{
			Debug.Log("no");
		}
		Test test2 = new Test();
		test2.array = new Elem[1];
		test2.array[0] = new Elem();
		storageHandle = Storage<Test, EncryptedIO<Test>>.StartRead("test.dat", test2);
		while (storageHandle.MoveNext())
		{
		}
		test2.Print();
		Debug.Log("-------------");
		Test test3 = new Test();
		test3.InitializeData(null, -1);
		StorageHandle storageHandle2 = Storage<Test, PlayerPrefIO<Test>>.StartWrite("test.dat", test3);
		while (storageHandle2.MoveNext())
		{
		}
		if (Storage<Test, PlayerPrefIO<Test>>.DoesFileExist("test.dat"))
		{
			Debug.Log("yes");
		}
		else
		{
			Debug.Log("no");
		}
		Test test4 = new Test();
		test4.array = new Elem[1];
		test4.array[0] = new Elem();
		storageHandle2 = Storage<Test, PlayerPrefIO<Test>>.StartRead("test.dat", test4);
		while (storageHandle2.MoveNext())
		{
		}
		test4.Print();
		Debug.Log("-------------");
	}
}
