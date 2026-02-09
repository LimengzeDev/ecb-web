using System;

namespace System.Windows.Forms
{
	// Token: 0x020002D2 RID: 722
	public class ListViewVirtualItemsSelectionRangeChangedEventArgs : EventArgs
	{
		// Token: 0x06002B57 RID: 11095 RVA: 0x000CB0C1 File Offset: 0x000C92C1
		public ListViewVirtualItemsSelectionRangeChangedEventArgs(int startIndex, int endIndex, bool isSelected)
		{
			if (startIndex > endIndex)
			{
				throw new ArgumentException(SR.GetString("ListViewStartIndexCannotBeLargerThanEndIndex"));
			}
			this.startIndex = startIndex;
			this.endIndex = endIndex;
			this.isSelected = isSelected;
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06002B58 RID: 11096 RVA: 0x000CB0F2 File Offset: 0x000C92F2
		public int EndIndex
		{
			get
			{
				return this.endIndex;
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06002B59 RID: 11097 RVA: 0x000CB0FA File Offset: 0x000C92FA
		public bool IsSelected
		{
			get
			{
				return this.isSelected;
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06002B5A RID: 11098 RVA: 0x000CB102 File Offset: 0x000C9302
		public int StartIndex
		{
			get
			{
				return this.startIndex;
			}
		}

		// Token: 0x04001293 RID: 4755
		private int startIndex;

		// Token: 0x04001294 RID: 4756
		private int endIndex;

		// Token: 0x04001295 RID: 4757
		private bool isSelected;
	}
}
