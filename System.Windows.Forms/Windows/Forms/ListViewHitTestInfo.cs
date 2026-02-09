using System;

namespace System.Windows.Forms
{
	// Token: 0x020002C9 RID: 713
	public class ListViewHitTestInfo
	{
		// Token: 0x06002ADB RID: 10971 RVA: 0x000C969E File Offset: 0x000C789E
		public ListViewHitTestInfo(ListViewItem hitItem, ListViewItem.ListViewSubItem hitSubItem, ListViewHitTestLocations hitLocation)
		{
			this.item = hitItem;
			this.subItem = hitSubItem;
			this.loc = hitLocation;
		}

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06002ADC RID: 10972 RVA: 0x000C96BB File Offset: 0x000C78BB
		public ListViewHitTestLocations Location
		{
			get
			{
				return this.loc;
			}
		}

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06002ADD RID: 10973 RVA: 0x000C96C3 File Offset: 0x000C78C3
		public ListViewItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06002ADE RID: 10974 RVA: 0x000C96CB File Offset: 0x000C78CB
		public ListViewItem.ListViewSubItem SubItem
		{
			get
			{
				return this.subItem;
			}
		}

		// Token: 0x04001262 RID: 4706
		private ListViewHitTestLocations loc;

		// Token: 0x04001263 RID: 4707
		private ListViewItem item;

		// Token: 0x04001264 RID: 4708
		private ListViewItem.ListViewSubItem subItem;
	}
}
