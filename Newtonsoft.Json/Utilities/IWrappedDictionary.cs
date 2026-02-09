using System;
using System.Collections;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000CA RID: 202
	internal interface IWrappedDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000972 RID: 2418
		object UnderlyingDictionary { get; }
	}
}
