using System;

namespace System.Windows.Forms
{
	// Token: 0x020001F3 RID: 499
	internal class DataGridViewIntLinkedListElement
	{
		// Token: 0x06001E30 RID: 7728 RVA: 0x00095F45 File Offset: 0x00094145
		public DataGridViewIntLinkedListElement(int integer)
		{
			this.integer = integer;
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06001E31 RID: 7729 RVA: 0x00095F54 File Offset: 0x00094154
		// (set) Token: 0x06001E32 RID: 7730 RVA: 0x00095F5C File Offset: 0x0009415C
		public int Int
		{
			get
			{
				return this.integer;
			}
			set
			{
				this.integer = value;
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06001E33 RID: 7731 RVA: 0x00095F65 File Offset: 0x00094165
		// (set) Token: 0x06001E34 RID: 7732 RVA: 0x00095F6D File Offset: 0x0009416D
		public DataGridViewIntLinkedListElement Next
		{
			get
			{
				return this.next;
			}
			set
			{
				this.next = value;
			}
		}

		// Token: 0x04000D48 RID: 3400
		private int integer;

		// Token: 0x04000D49 RID: 3401
		private DataGridViewIntLinkedListElement next;
	}
}
