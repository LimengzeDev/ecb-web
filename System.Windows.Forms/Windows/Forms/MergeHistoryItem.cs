using System;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x020003D4 RID: 980
	internal class MergeHistoryItem
	{
		// Token: 0x060040F4 RID: 16628 RVA: 0x0011852F File Offset: 0x0011672F
		public MergeHistoryItem(MergeAction mergeAction)
		{
			this.mergeAction = mergeAction;
		}

		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x060040F5 RID: 16629 RVA: 0x0011854C File Offset: 0x0011674C
		public MergeAction MergeAction
		{
			get
			{
				return this.mergeAction;
			}
		}

		// Token: 0x17001037 RID: 4151
		// (get) Token: 0x060040F6 RID: 16630 RVA: 0x00118554 File Offset: 0x00116754
		// (set) Token: 0x060040F7 RID: 16631 RVA: 0x0011855C File Offset: 0x0011675C
		public ToolStripItem TargetItem
		{
			get
			{
				return this.targetItem;
			}
			set
			{
				this.targetItem = value;
			}
		}

		// Token: 0x17001038 RID: 4152
		// (get) Token: 0x060040F8 RID: 16632 RVA: 0x00118565 File Offset: 0x00116765
		// (set) Token: 0x060040F9 RID: 16633 RVA: 0x0011856D File Offset: 0x0011676D
		public int Index
		{
			get
			{
				return this.index;
			}
			set
			{
				this.index = value;
			}
		}

		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x060040FA RID: 16634 RVA: 0x00118576 File Offset: 0x00116776
		// (set) Token: 0x060040FB RID: 16635 RVA: 0x0011857E File Offset: 0x0011677E
		public int PreviousIndex
		{
			get
			{
				return this.previousIndex;
			}
			set
			{
				this.previousIndex = value;
			}
		}

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x060040FC RID: 16636 RVA: 0x00118587 File Offset: 0x00116787
		// (set) Token: 0x060040FD RID: 16637 RVA: 0x0011858F File Offset: 0x0011678F
		public ToolStripItemCollection PreviousIndexCollection
		{
			get
			{
				return this.previousIndexCollection;
			}
			set
			{
				this.previousIndexCollection = value;
			}
		}

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x060040FE RID: 16638 RVA: 0x00118598 File Offset: 0x00116798
		// (set) Token: 0x060040FF RID: 16639 RVA: 0x001185A0 File Offset: 0x001167A0
		public ToolStripItemCollection IndexCollection
		{
			get
			{
				return this.indexCollection;
			}
			set
			{
				this.indexCollection = value;
			}
		}

		// Token: 0x06004100 RID: 16640 RVA: 0x001185AC File Offset: 0x001167AC
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"MergeAction: ",
				this.mergeAction.ToString(),
				" | TargetItem: ",
				(this.TargetItem == null) ? "null" : this.TargetItem.Text,
				" Index: ",
				this.index.ToString(CultureInfo.CurrentCulture)
			});
		}

		// Token: 0x040024EF RID: 9455
		private MergeAction mergeAction;

		// Token: 0x040024F0 RID: 9456
		private ToolStripItem targetItem;

		// Token: 0x040024F1 RID: 9457
		private int index = -1;

		// Token: 0x040024F2 RID: 9458
		private int previousIndex = -1;

		// Token: 0x040024F3 RID: 9459
		private ToolStripItemCollection previousIndexCollection;

		// Token: 0x040024F4 RID: 9460
		private ToolStripItemCollection indexCollection;
	}
}
