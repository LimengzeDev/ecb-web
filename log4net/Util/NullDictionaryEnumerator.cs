using System;
using System.Collections;

namespace log4net.Util
{
	// Token: 0x020000F1 RID: 241
	public sealed class NullDictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		// Token: 0x06000751 RID: 1873 RVA: 0x0001CE38 File Offset: 0x0001BE38
		private NullDictionaryEnumerator()
		{
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x0001CE44 File Offset: 0x0001BE44
		public static NullDictionaryEnumerator Instance
		{
			get
			{
				return NullDictionaryEnumerator.s_instance;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x0001CE5B File Offset: 0x0001BE5B
		public object Current
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x0001CE64 File Offset: 0x0001BE64
		public bool MoveNext()
		{
			return false;
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0001CE77 File Offset: 0x0001BE77
		public void Reset()
		{
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x0001CE7A File Offset: 0x0001BE7A
		public object Key
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x0001CE82 File Offset: 0x0001BE82
		public object Value
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x0001CE8A File Offset: 0x0001BE8A
		public DictionaryEntry Entry
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x040002BC RID: 700
		private static readonly NullDictionaryEnumerator s_instance = new NullDictionaryEnumerator();
	}
}
