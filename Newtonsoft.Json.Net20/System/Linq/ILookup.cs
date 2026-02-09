using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000090 RID: 144
	internal interface ILookup<TKey, TElement> : IEnumerable<IGrouping<TKey, TElement>>, IEnumerable
	{
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600075A RID: 1882
		int Count { get; }

		// Token: 0x0600075B RID: 1883
		bool Contains(TKey key);

		// Token: 0x17000129 RID: 297
		IEnumerable<TElement> this[TKey key]
		{
			get;
		}
	}
}
