using System;

public class Storage<S, T> where S : IStorable where T : IStorageIO<S>
{
	public static bool DoesFileExist(string path)
	{
		IStorageIO<S> storageIO = (IStorageIO<S>)System.Activator.CreateInstance(typeof(T));
		return storageIO.DoesFileExist(path);
	}

	public static StorageHandle StartRead(string path, S defaultData, object userData = null)
	{
		IStorageIO<S> storageIO = (IStorageIO<S>)System.Activator.CreateInstance(typeof(T));
		if (!storageIO.DoesFileExist(path))
		{
			return null;
		}
		StorageHandle storageHandle = new StorageHandle();
		storageIO.SetParams(storageHandle, userData);
		storageHandle._SetIOProcess(storageIO.Read(path, defaultData));
		return storageHandle;
	}

	public static StorageHandle StartWrite(string path, S data)
	{
		IStorageIO<S> storageIO = (IStorageIO<S>)System.Activator.CreateInstance(typeof(T));
		StorageHandle storageHandle = new StorageHandle();
		storageIO.SetParams(storageHandle, null);
		storageHandle._SetIOProcess(storageIO.Write(path, data));
		return storageHandle;
	}
}
