using System;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x0200002C RID: 44
	public class TabSeparator : TabItem
	{
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000D88C File Offset: 0x0000C88C
		internal override bool Active
		{
			get
			{
				TabStrip parentTabStrip = base.ParentTabStrip;
				if (parentTabStrip == null)
				{
					return false;
				}
				int num = parentTabStrip.Items.IndexOf(this);
				if (num > 0)
				{
					TabItem tabItem = parentTabStrip.Items[num - 1];
					if (tabItem != null && tabItem is Tab && ((Tab)tabItem).Active)
					{
						return true;
					}
				}
				if (num < parentTabStrip.Items.Count - 1)
				{
					TabItem tabItem2 = parentTabStrip.Items[num + 1];
					if (tabItem2 != null && tabItem2 is Tab && ((Tab)tabItem2).Active)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x0000D91C File Offset: 0x0000C91C
		protected override string UpLevelTag
		{
			get
			{
				return "TabSeparator";
			}
		}
	}
}
