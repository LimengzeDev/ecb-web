using System;
using System.Collections;

namespace log4net.Util
{
	// Token: 0x020000E5 RID: 229
	[Serializable]
	public sealed class EmptyCollection : ICollection, IEnumerable
	{
		// Token: 0x060006BF RID: 1727 RVA: 0x0001B14C File Offset: 0x0001A14C
		private EmptyCollection()
		{
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x0001B158 File Offset: 0x0001A158
		public static EmptyCollection Instance
		{
			get
			{
				return EmptyCollection.s_instance;
			}
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0001B16F File Offset: 0x0001A16F
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x0001B174 File Offset: 0x0001A174
		public bool IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x0001B188 File Offset: 0x0001A188
		public int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x0001B19C File Offset: 0x0001A19C
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0001B1B0 File Offset: 0x0001A1B0
		public IEnumerator GetEnumerator()
		{
			return NullEnumerator.Instance;
		}

		// Token: 0x0400029E RID: 670
		private static readonly EmptyCollection s_instance = new EmptyCollection();
	}
}
