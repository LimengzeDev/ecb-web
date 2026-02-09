using System;
using System.Collections;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000076 RID: 118
	internal interface IWrappedCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060005AD RID: 1453
		object UnderlyingCollection { get; }
	}
}
