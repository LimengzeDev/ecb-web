using System;
using System.Collections;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000D4 RID: 212
	internal interface IWrappedList : IList, ICollection, IEnumerable
	{
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060009CD RID: 2509
		object UnderlyingList { get; }
	}
}
