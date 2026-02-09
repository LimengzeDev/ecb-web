using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x020001A9 RID: 425
	public class DataGridViewCellValidatingEventArgs : CancelEventArgs
	{
		// Token: 0x06001B6B RID: 7019 RVA: 0x000889AA File Offset: 0x00086BAA
		internal DataGridViewCellValidatingEventArgs(int columnIndex, int rowIndex, object formattedValue)
		{
			this.rowIndex = rowIndex;
			this.columnIndex = columnIndex;
			this.formattedValue = formattedValue;
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001B6C RID: 7020 RVA: 0x000889C7 File Offset: 0x00086BC7
		public int ColumnIndex
		{
			get
			{
				return this.columnIndex;
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001B6D RID: 7021 RVA: 0x000889CF File Offset: 0x00086BCF
		public object FormattedValue
		{
			get
			{
				return this.formattedValue;
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001B6E RID: 7022 RVA: 0x000889D7 File Offset: 0x00086BD7
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x04000C52 RID: 3154
		private int rowIndex;

		// Token: 0x04000C53 RID: 3155
		private int columnIndex;

		// Token: 0x04000C54 RID: 3156
		private object formattedValue;
	}
}
