using System;

namespace System.Windows.Forms
{
	// Token: 0x020001C2 RID: 450
	public class DataGridViewEditingControlShowingEventArgs : EventArgs
	{
		// Token: 0x06001D2A RID: 7466 RVA: 0x000938A2 File Offset: 0x00091AA2
		public DataGridViewEditingControlShowingEventArgs(Control control, DataGridViewCellStyle cellStyle)
		{
			this.control = control;
			this.cellStyle = cellStyle;
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06001D2B RID: 7467 RVA: 0x000938B8 File Offset: 0x00091AB8
		// (set) Token: 0x06001D2C RID: 7468 RVA: 0x000938C0 File Offset: 0x00091AC0
		public DataGridViewCellStyle CellStyle
		{
			get
			{
				return this.cellStyle;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.cellStyle = value;
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06001D2D RID: 7469 RVA: 0x000938D7 File Offset: 0x00091AD7
		public Control Control
		{
			get
			{
				return this.control;
			}
		}

		// Token: 0x04000CFB RID: 3323
		private Control control;

		// Token: 0x04000CFC RID: 3324
		private DataGridViewCellStyle cellStyle;
	}
}
