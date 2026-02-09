using System;

namespace System.Windows.Forms
{
	// Token: 0x020001FD RID: 509
	public class DataGridViewRowErrorTextNeededEventArgs : EventArgs
	{
		// Token: 0x06001F2B RID: 7979 RVA: 0x0009CF05 File Offset: 0x0009B105
		internal DataGridViewRowErrorTextNeededEventArgs(int rowIndex, string errorText)
		{
			this.rowIndex = rowIndex;
			this.errorText = errorText;
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06001F2C RID: 7980 RVA: 0x0009CF1B File Offset: 0x0009B11B
		// (set) Token: 0x06001F2D RID: 7981 RVA: 0x0009CF23 File Offset: 0x0009B123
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

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06001F2E RID: 7982 RVA: 0x0009CF2C File Offset: 0x0009B12C
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x04000D7D RID: 3453
		private int rowIndex;

		// Token: 0x04000D7E RID: 3454
		private string errorText;
	}
}
