using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x020003BF RID: 959
	internal sealed class System_DictionaryKeyCollectionDebugView<TKey, TValue>
	{
		// Token: 0x0600240D RID: 9229 RVA: 0x000A8E38 File Offset: 0x000A7038
		public System_DictionaryKeyCollectionDebugView(ICollection<TKey> collection)
		{
			if (collection == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.collection);
			}
			this.collection = collection;
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x0600240E RID: 9230 RVA: 0x000A8E50 File Offset: 0x000A7050
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public TKey[] Items
		{
			get
			{
				TKey[] array = new TKey[this.collection.Count];
				this.collection.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04001FE3 RID: 8163
		private ICollection<TKey> collection;
	}
}
