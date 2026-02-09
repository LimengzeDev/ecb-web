using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Linq
{
	// Token: 0x020000A0 RID: 160
	internal class Grouping<TKey, TElement> : ReadOnlyCollection<TElement>, IGrouping<TKey, TElement>, IEnumerable<!1>, IEnumerable
	{
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x0001E654 File Offset: 0x0001C854
		internal IList<TElement> InnerList
		{
			get
			{
				return base.Items;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x0001E674 File Offset: 0x0001C874
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x0001E694 File Offset: 0x0001C894
		public TKey Key { get; private set; }

		// Token: 0x06000798 RID: 1944 RVA: 0x0001E6A0 File Offset: 0x0001C8A0
		public Grouping(TKey key) : base(new List<TElement>())
		{
			this.Key = key;
		}
	}
}
