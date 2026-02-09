using System;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000095 RID: 149
	internal class ThenByEnumerable<TElement, TKey, TLastKey> : OrderByEnumerable<TElement, TKey>
	{
		// Token: 0x06000766 RID: 1894 RVA: 0x0001E3C0 File Offset: 0x0001C5C0
		public ThenByEnumerable(OrderByEnumerable<TElement, TLastKey> source, System.Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending) : base(source, keySelector, comparer, descending)
		{
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x0001E3D0 File Offset: 0x0001C5D0
		public OrderByEnumerable<TElement, TLastKey> OrderedSource
		{
			get
			{
				return (OrderByEnumerable<TElement, TLastKey>)this.Source;
			}
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x0001E3F4 File Offset: 0x0001C5F4
		internal override int CompareElements(TElement e1, TElement e2)
		{
			int num = this.OrderedSource.CompareElements(e1, e2);
			int result;
			if (num != 0)
			{
				result = num;
			}
			else
			{
				result = base.CompareElements(e1, e2);
			}
			return result;
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x0001E438 File Offset: 0x0001C638
		internal override IEnumerable<TElement> GetElementsToSort()
		{
			return this.OrderedSource.GetElementsToSort();
		}
	}
}
