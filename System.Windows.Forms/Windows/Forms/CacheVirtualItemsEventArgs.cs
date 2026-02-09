using System;

namespace System.Windows.Forms
{
	// Token: 0x02000137 RID: 311
	public class CacheVirtualItemsEventArgs : EventArgs
	{
		// Token: 0x06000988 RID: 2440 RVA: 0x0001CD97 File Offset: 0x0001AF97
		public CacheVirtualItemsEventArgs(int startIndex, int endIndex)
		{
			this.startIndex = startIndex;
			this.endIndex = endIndex;
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x0001CDAD File Offset: 0x0001AFAD
		public int StartIndex
		{
			get
			{
				return this.startIndex;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x0001CDB5 File Offset: 0x0001AFB5
		public int EndIndex
		{
			get
			{
				return this.endIndex;
			}
		}

		// Token: 0x0400069F RID: 1695
		private int startIndex;

		// Token: 0x040006A0 RID: 1696
		private int endIndex;
	}
}
