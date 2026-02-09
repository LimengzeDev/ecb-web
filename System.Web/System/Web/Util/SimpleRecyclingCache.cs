using System;
using System.Collections;

namespace System.Web.Util
{
	// Token: 0x0200021F RID: 543
	internal class SimpleRecyclingCache
	{
		// Token: 0x06001A1A RID: 6682 RVA: 0x00051B93 File Offset: 0x0004FD93
		internal SimpleRecyclingCache()
		{
			this.CreateHashtable();
		}

		// Token: 0x06001A1B RID: 6683 RVA: 0x00051BA1 File Offset: 0x0004FDA1
		private void CreateHashtable()
		{
			SimpleRecyclingCache._hashtable = new Hashtable(100, StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x17000770 RID: 1904
		internal object this[object key]
		{
			get
			{
				return SimpleRecyclingCache._hashtable[key];
			}
			set
			{
				lock (this)
				{
					if (SimpleRecyclingCache._hashtable.Count >= 100)
					{
						SimpleRecyclingCache._hashtable.Clear();
					}
					SimpleRecyclingCache._hashtable[key] = value;
				}
			}
		}

		// Token: 0x04001812 RID: 6162
		private const int MAX_SIZE = 100;

		// Token: 0x04001813 RID: 6163
		private static Hashtable _hashtable;
	}
}
