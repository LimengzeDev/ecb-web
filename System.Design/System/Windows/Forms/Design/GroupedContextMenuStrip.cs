using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002EA RID: 746
	internal class GroupedContextMenuStrip : ContextMenuStrip
	{
		// Token: 0x1700066A RID: 1642
		// (set) Token: 0x06001E00 RID: 7680 RVA: 0x000B63EE File Offset: 0x000B45EE
		public bool Populated
		{
			set
			{
				this.populated = value;
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06001E02 RID: 7682 RVA: 0x000B63FF File Offset: 0x000B45FF
		public ContextMenuStripGroupCollection Groups
		{
			get
			{
				if (this.groups == null)
				{
					this.groups = new ContextMenuStripGroupCollection();
				}
				return this.groups;
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06001E03 RID: 7683 RVA: 0x000B641A File Offset: 0x000B461A
		public StringCollection GroupOrdering
		{
			get
			{
				if (this.groupOrdering == null)
				{
					this.groupOrdering = new StringCollection();
				}
				return this.groupOrdering;
			}
		}

		// Token: 0x06001E04 RID: 7684 RVA: 0x000B6438 File Offset: 0x000B4638
		public void Populate()
		{
			this.Items.Clear();
			foreach (string key in this.GroupOrdering)
			{
				if (this.groups.ContainsKey(key))
				{
					List<ToolStripItem> items = this.groups[key].Items;
					if (this.Items.Count > 0 && items.Count > 0)
					{
						this.Items.Add(new ToolStripSeparator());
					}
					foreach (ToolStripItem value in items)
					{
						this.Items.Add(value);
					}
				}
			}
			this.populated = true;
		}

		// Token: 0x06001E05 RID: 7685 RVA: 0x000B6530 File Offset: 0x000B4730
		protected override void OnOpening(CancelEventArgs e)
		{
			base.SuspendLayout();
			if (!this.populated)
			{
				this.Populate();
			}
			this.RefreshItems();
			base.ResumeLayout(true);
			base.PerformLayout();
			e.Cancel = (this.Items.Count == 0);
			base.OnOpening(e);
		}

		// Token: 0x06001E06 RID: 7686 RVA: 0x00003937 File Offset: 0x00001B37
		public virtual void RefreshItems()
		{
		}

		// Token: 0x040017B2 RID: 6066
		private StringCollection groupOrdering;

		// Token: 0x040017B3 RID: 6067
		private ContextMenuStripGroupCollection groups;

		// Token: 0x040017B4 RID: 6068
		private bool populated;
	}
}
