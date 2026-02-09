using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x020003C0 RID: 960
	internal sealed class System_DictionaryValueCollectionDebugView<TKey, TValue>
	{
		// Token: 0x0600240F RID: 9231 RVA: 0x000A8E7C File Offset: 0x000A707C
		public System_DictionaryValueCollectionDebugView(ICollection<TValue> collection)
		{
			if (collection == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.collection);
			}
			this.collection = collection;
		}

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x06002410 RID: 9232 RVA: 0x000A8E94 File Offset: 0x000A7094
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public TValue[] Items
		{
			get
			{
				TValue[] array = new TValue[this.collection.Count];
				this.collection.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04001FE4 RID: 8164
		private ICollection<TValue> collection;
	}
}
