using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x0200029D RID: 669
	[ComVisible(true)]
	public class ItemDragEventArgs : EventArgs
	{
		// Token: 0x06002703 RID: 9987 RVA: 0x000B795E File Offset: 0x000B5B5E
		public ItemDragEventArgs(MouseButtons button)
		{
			this.button = button;
			this.item = null;
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x000B7974 File Offset: 0x000B5B74
		public ItemDragEventArgs(MouseButtons button, object item)
		{
			this.button = button;
			this.item = item;
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06002705 RID: 9989 RVA: 0x000B798A File Offset: 0x000B5B8A
		public MouseButtons Button
		{
			get
			{
				return this.button;
			}
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06002706 RID: 9990 RVA: 0x000B7992 File Offset: 0x000B5B92
		public object Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x04001078 RID: 4216
		private readonly MouseButtons button;

		// Token: 0x04001079 RID: 4217
		private readonly object item;
	}
}
