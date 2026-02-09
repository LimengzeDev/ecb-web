using System;
using System.Collections;
using System.Collections.Generic;

namespace System
{
	// Token: 0x02000091 RID: 145
	internal interface IOrderedEnumerable<TElement> : IEnumerable<!0>, IEnumerable
	{
		// Token: 0x0600075D RID: 1885
		IOrderedEnumerable<TElement> CreateOrderedEnumerable<TKey>(System.Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending);
	}
}
