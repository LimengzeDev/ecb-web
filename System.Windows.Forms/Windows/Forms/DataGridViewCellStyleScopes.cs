using System;

namespace System.Windows.Forms
{
	// Token: 0x020001A7 RID: 423
	[Flags]
	public enum DataGridViewCellStyleScopes
	{
		// Token: 0x04000C48 RID: 3144
		None = 0,
		// Token: 0x04000C49 RID: 3145
		Cell = 1,
		// Token: 0x04000C4A RID: 3146
		Column = 2,
		// Token: 0x04000C4B RID: 3147
		Row = 4,
		// Token: 0x04000C4C RID: 3148
		DataGridView = 8,
		// Token: 0x04000C4D RID: 3149
		ColumnHeaders = 16,
		// Token: 0x04000C4E RID: 3150
		RowHeaders = 32,
		// Token: 0x04000C4F RID: 3151
		Rows = 64,
		// Token: 0x04000C50 RID: 3152
		AlternatingRows = 128
	}
}
