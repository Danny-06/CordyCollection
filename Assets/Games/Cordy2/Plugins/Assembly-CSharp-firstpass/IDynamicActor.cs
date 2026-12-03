using System.Collections.Generic;

public interface IDynamicActor
{
	IEnumerable<string> ListDynamicActions();

	void DoAction(Dispatcher sender, string action);
}
