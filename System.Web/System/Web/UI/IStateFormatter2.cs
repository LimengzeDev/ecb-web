using System;
using System.Web.Security.Cryptography;

namespace System.Web.UI
{
	// Token: 0x02000234 RID: 564
	internal interface IStateFormatter2 : IStateFormatter
	{
		// Token: 0x06001AA2 RID: 6818
		object Deserialize(string serializedState, Purpose purpose);

		// Token: 0x06001AA3 RID: 6819
		string Serialize(object state, Purpose purpose);
	}
}
