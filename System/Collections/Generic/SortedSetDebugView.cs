using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x020003CC RID: 972
	internal class SortedSetDebugView<T>
	{
		// Token: 0x06002531 RID: 9521 RVA: 0x000AD3C8 File Offset: 0x000AB5C8
		public SortedSetDebugView(SortedSet<T> set)
		{
			if (set == null)
			{
				throw new ArgumentNullException("set");
			}
			this.set = set;
		}

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06002532 RID: 9522 RVA: 0x000AD3E5 File Offset: 0x000AB5E5
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				return this.set.ToArray();
			}
		}

		// Token: 0x0400202C RID: 8236
		private SortedSet<T> set;
	}
}
