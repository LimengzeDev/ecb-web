using System;

namespace System.Windows.Forms
{
	// Token: 0x020001A4 RID: 420
	public class DataGridViewCellStyleContentChangedEventArgs : EventArgs
	{
		// Token: 0x06001B61 RID: 7009 RVA: 0x000888EC File Offset: 0x00086AEC
		internal DataGridViewCellStyleContentChangedEventArgs(DataGridViewCellStyle dataGridViewCellStyle, bool changeAffectsPreferredSize)
		{
			this.dataGridViewCellStyle = dataGridViewCellStyle;
			this.changeAffectsPreferredSize = changeAffectsPreferredSize;
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06001B62 RID: 7010 RVA: 0x00088902 File Offset: 0x00086B02
		public DataGridViewCellStyle CellStyle
		{
			get
			{
				return this.dataGridViewCellStyle;
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06001B63 RID: 7011 RVA: 0x0008890A File Offset: 0x00086B0A
		public DataGridViewCellStyleScopes CellStyleScope
		{
			get
			{
				return this.dataGridViewCellStyle.Scope;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001B64 RID: 7012 RVA: 0x00088917 File Offset: 0x00086B17
		internal bool ChangeAffectsPreferredSize
		{
			get
			{
				return this.changeAffectsPreferredSize;
			}
		}

		// Token: 0x04000C41 RID: 3137
		private DataGridViewCellStyle dataGridViewCellStyle;

		// Token: 0x04000C42 RID: 3138
		private bool changeAffectsPreferredSize;
	}
}
