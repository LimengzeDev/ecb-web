using System;
using System.Diagnostics;

namespace System.Collections.Concurrent
{
	// Token: 0x020003D2 RID: 978
	internal sealed class SystemThreadingCollection_IProducerConsumerCollectionDebugView<T>
	{
		// Token: 0x060025A2 RID: 9634 RVA: 0x000AECD4 File Offset: 0x000ACED4
		public SystemThreadingCollection_IProducerConsumerCollectionDebugView(IProducerConsumerCollection<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this.m_collection = collection;
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x060025A3 RID: 9635 RVA: 0x000AECF1 File Offset: 0x000ACEF1
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				return this.m_collection.ToArray();
			}
		}

		// Token: 0x04002043 RID: 8259
		private IProducerConsumerCollection<T> m_collection;
	}
}
