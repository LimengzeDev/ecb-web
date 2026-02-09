using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x020003BB RID: 955
	internal sealed class System_CollectionDebugView<T>
	{
		// Token: 0x06002405 RID: 9221 RVA: 0x000A8D4E File Offset: 0x000A6F4E
		public System_CollectionDebugView(ICollection<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this.collection = collection;
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06002406 RID: 9222 RVA: 0x000A8D6C File Offset: 0x000A6F6C
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				T[] array = new T[this.collection.Count];
				this.collection.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04001FDF RID: 8159
		private ICollection<T> collection;
	}
}
