using System;

namespace System.Windows.Forms
{
	// Token: 0x020001A0 RID: 416
	public class DataGridViewCellParsingEventArgs : ConvertEventArgs
	{
		// Token: 0x06001B1D RID: 6941 RVA: 0x00087791 File Offset: 0x00085991
		public DataGridViewCellParsingEventArgs(int rowIndex, int columnIndex, object value, Type desiredType, DataGridViewCellStyle inheritedCellStyle) : base(value, desiredType)
		{
			this.rowIndex = rowIndex;
			this.columnIndex = columnIndex;
			this.inheritedCellStyle = inheritedCellStyle;
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001B1E RID: 6942 RVA: 0x000877B2 File Offset: 0x000859B2
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001B1F RID: 6943 RVA: 0x000877BA File Offset: 0x000859BA
		public int ColumnIndex
		{
			get
			{
				return this.columnIndex;
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001B20 RID: 6944 RVA: 0x000877C2 File Offset: 0x000859C2
		// (set) Token: 0x06001B21 RID: 6945 RVA: 0x000877CA File Offset: 0x000859CA
		public DataGridViewCellStyle InheritedCellStyle
		{
			get
			{
				return this.inheritedCellStyle;
			}
			set
			{
				this.inheritedCellStyle = value;
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001B22 RID: 6946 RVA: 0x000877D3 File Offset: 0x000859D3
		// (set) Token: 0x06001B23 RID: 6947 RVA: 0x000877DB File Offset: 0x000859DB
		public bool ParsingApplied
		{
			get
			{
				return this.parsingApplied;
			}
			set
			{
				this.parsingApplied = value;
			}
		}

		// Token: 0x04000C29 RID: 3113
		private int rowIndex;

		// Token: 0x04000C2A RID: 3114
		private int columnIndex;

		// Token: 0x04000C2B RID: 3115
		private DataGridViewCellStyle inheritedCellStyle;

		// Token: 0x04000C2C RID: 3116
		private bool parsingApplied;
	}
}
