using System;
using System.Collections.Generic;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002AC RID: 684
	internal class ContextMenuStripGroup
	{
		// Token: 0x06001AC2 RID: 6850 RVA: 0x0009C3BE File Offset: 0x0009A5BE
		public ContextMenuStripGroup(string name)
		{
			this.name = name;
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001AC3 RID: 6851 RVA: 0x0009C3CD File Offset: 0x0009A5CD
		public List<ToolStripItem> Items
		{
			get
			{
				if (this.items == null)
				{
					this.items = new List<ToolStripItem>();
				}
				return this.items;
			}
		}

		// Token: 0x0400160C RID: 5644
		private List<ToolStripItem> items;

		// Token: 0x0400160D RID: 5645
		private string name;
	}
}
