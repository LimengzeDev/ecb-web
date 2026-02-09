using System;

namespace System.Collections.Specialized
{
	// Token: 0x020003A7 RID: 935
	public class CollectionsUtil
	{
		// Token: 0x060022E7 RID: 8935 RVA: 0x000A5D39 File Offset: 0x000A3F39
		public static Hashtable CreateCaseInsensitiveHashtable()
		{
			return new Hashtable(StringComparer.CurrentCultureIgnoreCase);
		}

		// Token: 0x060022E8 RID: 8936 RVA: 0x000A5D45 File Offset: 0x000A3F45
		public static Hashtable CreateCaseInsensitiveHashtable(int capacity)
		{
			return new Hashtable(capacity, StringComparer.CurrentCultureIgnoreCase);
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x000A5D52 File Offset: 0x000A3F52
		public static Hashtable CreateCaseInsensitiveHashtable(IDictionary d)
		{
			return new Hashtable(d, StringComparer.CurrentCultureIgnoreCase);
		}

		// Token: 0x060022EA RID: 8938 RVA: 0x000A5D5F File Offset: 0x000A3F5F
		public static SortedList CreateCaseInsensitiveSortedList()
		{
			return new SortedList(CaseInsensitiveComparer.Default);
		}
	}
}
