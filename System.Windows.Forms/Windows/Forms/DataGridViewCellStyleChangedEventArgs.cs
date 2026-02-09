using System;

namespace System.Windows.Forms
{
	// Token: 0x020001A3 RID: 419
	internal class DataGridViewCellStyleChangedEventArgs : EventArgs
	{
		// Token: 0x06001B5E RID: 7006 RVA: 0x000888D3 File Offset: 0x00086AD3
		internal DataGridViewCellStyleChangedEventArgs()
		{
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06001B5F RID: 7007 RVA: 0x000888DB File Offset: 0x00086ADB
		// (set) Token: 0x06001B60 RID: 7008 RVA: 0x000888E3 File Offset: 0x00086AE3
		internal bool ChangeAffectsPreferredSize
		{
			get
			{
				return this.changeAffectsPreferredSize;
			}
			set
			{
				this.changeAffectsPreferredSize = value;
			}
		}

		// Token: 0x04000C40 RID: 3136
		private bool changeAffectsPreferredSize;
	}
}
