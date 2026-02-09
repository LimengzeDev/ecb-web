using System;
using System.Collections;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000084 RID: 132
	internal interface IWrappedList : IList, ICollection, IEnumerable
	{
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000632 RID: 1586
		object UnderlyingList { get; }
	}
}
