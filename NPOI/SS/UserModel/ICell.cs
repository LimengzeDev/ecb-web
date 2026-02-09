using System;
using NPOI.SS.Util;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000348 RID: 840
	public interface ICell
	{
		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06001FE3 RID: 8163
		int ColumnIndex { get; }

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x06001FE4 RID: 8164
		int RowIndex { get; }

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06001FE5 RID: 8165
		ISheet Sheet { get; }

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06001FE6 RID: 8166
		IRow Row { get; }

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06001FE7 RID: 8167
		CellType CellType { get; }

		// Token: 0x06001FE8 RID: 8168
		void SetCellType(CellType cellType);

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06001FE9 RID: 8169
		CellType CachedFormulaResultType { get; }

		// Token: 0x06001FEA RID: 8170
		void SetCellValue(double value);

		// Token: 0x06001FEB RID: 8171
		void SetCellErrorValue(byte value);

		// Token: 0x06001FEC RID: 8172
		void SetCellValue(DateTime value);

		// Token: 0x06001FED RID: 8173
		void SetCellValue(IRichTextString value);

		// Token: 0x06001FEE RID: 8174
		void SetCellValue(string value);

		// Token: 0x06001FEF RID: 8175
		ICell CopyCellTo(int targetIndex);

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06001FF0 RID: 8176
		// (set) Token: 0x06001FF1 RID: 8177
		string CellFormula { get; set; }

		// Token: 0x06001FF2 RID: 8178
		void SetCellFormula(string formula);

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06001FF3 RID: 8179
		double NumericCellValue { get; }

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06001FF4 RID: 8180
		DateTime DateCellValue { get; }

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06001FF5 RID: 8181
		IRichTextString RichStringCellValue { get; }

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06001FF6 RID: 8182
		byte ErrorCellValue { get; }

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06001FF7 RID: 8183
		string StringCellValue { get; }

		// Token: 0x06001FF8 RID: 8184
		void SetCellValue(bool value);

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06001FF9 RID: 8185
		bool BooleanCellValue { get; }

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06001FFA RID: 8186
		// (set) Token: 0x06001FFB RID: 8187
		ICellStyle CellStyle { get; set; }

		// Token: 0x06001FFC RID: 8188
		void SetAsActiveCell();

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06001FFD RID: 8189
		// (set) Token: 0x06001FFE RID: 8190
		IComment CellComment { get; set; }

		// Token: 0x06001FFF RID: 8191
		void RemoveCellComment();

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06002000 RID: 8192
		// (set) Token: 0x06002001 RID: 8193
		IHyperlink Hyperlink { get; set; }

		// Token: 0x06002002 RID: 8194
		void RemoveHyperlink();

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06002003 RID: 8195
		CellRangeAddress ArrayFormulaRange { get; }

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06002004 RID: 8196
		bool IsPartOfArrayFormulaGroup { get; }

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06002005 RID: 8197
		bool IsMergedCell { get; }
	}
}
