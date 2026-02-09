using System;
using System.Diagnostics;

namespace System.Collections.Concurrent
{
	// Token: 0x020003D0 RID: 976
	internal sealed class SystemThreadingCollections_BlockingCollectionDebugView<T>
	{
		// Token: 0x0600257F RID: 9599 RVA: 0x000AE3AC File Offset: 0x000AC5AC
		public SystemThreadingCollections_BlockingCollectionDebugView(BlockingCollection<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this.m_blockingCollection = collection;
		}

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06002580 RID: 9600 RVA: 0x000AE3C9 File Offset: 0x000AC5C9
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				return this.m_blockingCollection.ToArray();
			}
		}

		// Token: 0x0400203D RID: 8253
		private BlockingCollection<T> m_blockingCollection;
	}
}
