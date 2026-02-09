using System;
using System.Collections;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000079 RID: 121
	internal interface IWrappedDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060005CA RID: 1482
		object UnderlyingDictionary { get; }
	}
}
