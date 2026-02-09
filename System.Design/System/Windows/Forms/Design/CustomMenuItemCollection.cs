using System;
using System.Collections;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002B2 RID: 690
	internal class CustomMenuItemCollection : CollectionBase
	{
		// Token: 0x06001B69 RID: 7017 RVA: 0x00057989 File Offset: 0x00055B89
		public int Add(ToolStripItem value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06001B6A RID: 7018 RVA: 0x000A25F0 File Offset: 0x000A07F0
		public void AddRange(ToolStripItem[] value)
		{
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x06001B6B RID: 7019 RVA: 0x00003937 File Offset: 0x00001B37
		public virtual void RefreshItems()
		{
		}
	}
}
