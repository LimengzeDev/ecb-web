using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x020003BE RID: 958
	internal sealed class System_DictionaryDebugView<K, V>
	{
		// Token: 0x0600240B RID: 9227 RVA: 0x000A8DEC File Offset: 0x000A6FEC
		public System_DictionaryDebugView(IDictionary<K, V> dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this.dict = dictionary;
		}

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x0600240C RID: 9228 RVA: 0x000A8E0C File Offset: 0x000A700C
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public KeyValuePair<K, V>[] Items
		{
			get
			{
				KeyValuePair<K, V>[] array = new KeyValuePair<K, V>[this.dict.Count];
				this.dict.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04001FE2 RID: 8162
		private IDictionary<K, V> dict;
	}
}
