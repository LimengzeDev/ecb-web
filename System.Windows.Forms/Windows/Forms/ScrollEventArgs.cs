using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000349 RID: 841
	[ComVisible(true)]
	public class ScrollEventArgs : EventArgs
	{
		// Token: 0x060034EE RID: 13550 RVA: 0x000F1DFE File Offset: 0x000EFFFE
		public ScrollEventArgs(ScrollEventType type, int newValue)
		{
			this.type = type;
			this.newValue = newValue;
		}

		// Token: 0x060034EF RID: 13551 RVA: 0x000F1E1B File Offset: 0x000F001B
		public ScrollEventArgs(ScrollEventType type, int newValue, ScrollOrientation scroll)
		{
			this.type = type;
			this.newValue = newValue;
			this.scrollOrientation = scroll;
		}

		// Token: 0x060034F0 RID: 13552 RVA: 0x000F1E3F File Offset: 0x000F003F
		public ScrollEventArgs(ScrollEventType type, int oldValue, int newValue)
		{
			this.type = type;
			this.newValue = newValue;
			this.oldValue = oldValue;
		}

		// Token: 0x060034F1 RID: 13553 RVA: 0x000F1E63 File Offset: 0x000F0063
		public ScrollEventArgs(ScrollEventType type, int oldValue, int newValue, ScrollOrientation scroll)
		{
			this.type = type;
			this.newValue = newValue;
			this.scrollOrientation = scroll;
			this.oldValue = oldValue;
		}

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x060034F2 RID: 13554 RVA: 0x000F1E8F File Offset: 0x000F008F
		public ScrollOrientation ScrollOrientation
		{
			get
			{
				return this.scrollOrientation;
			}
		}

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x060034F3 RID: 13555 RVA: 0x000F1E97 File Offset: 0x000F0097
		public ScrollEventType Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x060034F4 RID: 13556 RVA: 0x000F1E9F File Offset: 0x000F009F
		// (set) Token: 0x060034F5 RID: 13557 RVA: 0x000F1EA7 File Offset: 0x000F00A7
		public int NewValue
		{
			get
			{
				return this.newValue;
			}
			set
			{
				this.newValue = value;
			}
		}

		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x060034F6 RID: 13558 RVA: 0x000F1EB0 File Offset: 0x000F00B0
		public int OldValue
		{
			get
			{
				return this.oldValue;
			}
		}

		// Token: 0x0400207A RID: 8314
		private readonly ScrollEventType type;

		// Token: 0x0400207B RID: 8315
		private int newValue;

		// Token: 0x0400207C RID: 8316
		private ScrollOrientation scrollOrientation;

		// Token: 0x0400207D RID: 8317
		private int oldValue = -1;
	}
}
