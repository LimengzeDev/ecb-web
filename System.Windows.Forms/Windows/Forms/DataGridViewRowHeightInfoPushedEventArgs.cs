using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000201 RID: 513
	public class DataGridViewRowHeightInfoPushedEventArgs : HandledEventArgs
	{
		// Token: 0x06001F54 RID: 8020 RVA: 0x0009E645 File Offset: 0x0009C845
		internal DataGridViewRowHeightInfoPushedEventArgs(int rowIndex, int height, int minimumHeight) : base(false)
		{
			this.rowIndex = rowIndex;
			this.height = height;
			this.minimumHeight = minimumHeight;
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06001F55 RID: 8021 RVA: 0x0009E663 File Offset: 0x0009C863
		public int Height
		{
			get
			{
				return this.height;
			}
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06001F56 RID: 8022 RVA: 0x0009E66B File Offset: 0x0009C86B
		public int MinimumHeight
		{
			get
			{
				return this.minimumHeight;
			}
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06001F57 RID: 8023 RVA: 0x0009E673 File Offset: 0x0009C873
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x04000D93 RID: 3475
		private int rowIndex;

		// Token: 0x04000D94 RID: 3476
		private int height;

		// Token: 0x04000D95 RID: 3477
		private int minimumHeight;
	}
}
