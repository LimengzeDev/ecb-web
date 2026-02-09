using System;

namespace System.Windows.Forms
{
	// Token: 0x02000198 RID: 408
	public class DataGridViewCellErrorTextNeededEventArgs : DataGridViewCellEventArgs
	{
		// Token: 0x06001AE8 RID: 6888 RVA: 0x00086F57 File Offset: 0x00085157
		internal DataGridViewCellErrorTextNeededEventArgs(int columnIndex, int rowIndex, string errorText) : base(columnIndex, rowIndex)
		{
			this.errorText = errorText;
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001AE9 RID: 6889 RVA: 0x00086F68 File Offset: 0x00085168
		// (set) Token: 0x06001AEA RID: 6890 RVA: 0x00086F70 File Offset: 0x00085170
		public string ErrorText
		{
			get
			{
				return this.errorText;
			}
			set
			{
				this.errorText = value;
			}
		}

		// Token: 0x04000C0A RID: 3082
		private string errorText;
	}
}
