using System;
using System.Collections;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000C7 RID: 199
	internal interface IWrappedCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000954 RID: 2388
		object UnderlyingCollection { get; }
	}
}
