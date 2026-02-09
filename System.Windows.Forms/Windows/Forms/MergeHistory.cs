using System;
using System.Collections.Generic;

namespace System.Windows.Forms
{
	// Token: 0x020003D3 RID: 979
	internal class MergeHistory
	{
		// Token: 0x060040F1 RID: 16625 RVA: 0x001184FD File Offset: 0x001166FD
		public MergeHistory(ToolStrip mergedToolStrip)
		{
			this.mergedToolStrip = mergedToolStrip;
		}

		// Token: 0x17001034 RID: 4148
		// (get) Token: 0x060040F2 RID: 16626 RVA: 0x0011850C File Offset: 0x0011670C
		public Stack<MergeHistoryItem> MergeHistoryItemsStack
		{
			get
			{
				if (this.mergeHistoryItemsStack == null)
				{
					this.mergeHistoryItemsStack = new Stack<MergeHistoryItem>();
				}
				return this.mergeHistoryItemsStack;
			}
		}

		// Token: 0x17001035 RID: 4149
		// (get) Token: 0x060040F3 RID: 16627 RVA: 0x00118527 File Offset: 0x00116727
		public ToolStrip MergedToolStrip
		{
			get
			{
				return this.mergedToolStrip;
			}
		}

		// Token: 0x040024ED RID: 9453
		private Stack<MergeHistoryItem> mergeHistoryItemsStack;

		// Token: 0x040024EE RID: 9454
		private ToolStrip mergedToolStrip;
	}
}
