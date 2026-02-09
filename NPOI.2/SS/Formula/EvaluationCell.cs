using System;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula
{
	// Token: 0x02000010 RID: 16
	public interface EvaluationCell
	{
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000090 RID: 144
		EvaluationSheet Sheet { get; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000091 RID: 145
		int RowIndex { get; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000092 RID: 146
		int ColumnIndex { get; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000093 RID: 147
		CellType CellType { get; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000094 RID: 148
		double NumericCellValue { get; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000095 RID: 149
		string StringCellValue { get; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000096 RID: 150
		bool BooleanCellValue { get; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000097 RID: 151
		int ErrorCellValue { get; }
	}
}
