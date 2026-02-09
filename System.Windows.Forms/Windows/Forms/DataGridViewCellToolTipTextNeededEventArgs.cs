using System;

namespace System.Windows.Forms
{
	// Token: 0x020001A8 RID: 424
	public class DataGridViewCellToolTipTextNeededEventArgs : DataGridViewCellEventArgs
	{
		// Token: 0x06001B68 RID: 7016 RVA: 0x00088988 File Offset: 0x00086B88
		internal DataGridViewCellToolTipTextNeededEventArgs(int columnIndex, int rowIndex, string toolTipText) : base(columnIndex, rowIndex)
		{
			this.toolTipText = toolTipText;
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001B69 RID: 7017 RVA: 0x00088999 File Offset: 0x00086B99
		// (set) Token: 0x06001B6A RID: 7018 RVA: 0x000889A1 File Offset: 0x00086BA1
		public string ToolTipText
		{
			get
			{
				return this.toolTipText;
			}
			set
			{
				this.toolTipText = value;
			}
		}

		// Token: 0x04000C51 RID: 3153
		private string toolTipText;
	}
}
