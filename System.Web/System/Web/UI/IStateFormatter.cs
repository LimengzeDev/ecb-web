using System;

namespace System.Web.UI
{
	// Token: 0x020002B4 RID: 692
	public interface IStateFormatter
	{
		// Token: 0x06001FC3 RID: 8131
		object Deserialize(string serializedState);

		// Token: 0x06001FC4 RID: 8132
		string Serialize(object state);
	}
}
