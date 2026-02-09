using System;
using System.Collections.Generic;

namespace System.Web.Http.Filters
{
	// Token: 0x02000064 RID: 100
	internal sealed class FilterInfoComparer : IComparer<FilterInfo>
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000991D File Offset: 0x00007B1D
		public static FilterInfoComparer Instance
		{
			get
			{
				return FilterInfoComparer._instance;
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00009924 File Offset: 0x00007B24
		public int Compare(FilterInfo x, FilterInfo y)
		{
			if (x == null && y == null)
			{
				return 0;
			}
			if (x == null)
			{
				return -1;
			}
			if (y == null)
			{
				return 1;
			}
			return x.Scope - y.Scope;
		}

		// Token: 0x0400009E RID: 158
		private static readonly FilterInfoComparer _instance = new FilterInfoComparer();
	}
}
