using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020000F5 RID: 245
	public interface Cell
	{
		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000871 RID: 2161
		// (set) Token: 0x06000872 RID: 2162
		int ColumnIndex { get; set; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000873 RID: 2163
		int RowIndex { get; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000874 RID: 2164
		Sheet Sheet { get; }

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000875 RID: 2165
		Row Row { get; }

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000876 RID: 2166
		CellType CellType { get; }

		// Token: 0x06000877 RID: 2167
		void SetCellType(CellType cellType);

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000878 RID: 2168
		CellType CachedFormulaResultType { get; }

		// Token: 0x06000879 RID: 2169
		void SetCellValue(double value);

		// Token: 0x0600087A RID: 2170
		void SetCellErrorValue(byte value);

		// Token: 0x0600087B RID: 2171
		void SetCellValue(DateTime value);

		// Token: 0x0600087C RID: 2172
		void SetCellValue(RichTextString value);

		// Token: 0x0600087D RID: 2173
		void SetCellValue(string value);

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x0600087E RID: 2174
		// (set) Token: 0x0600087F RID: 2175
		string CellFormula { get; set; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000880 RID: 2176
		double NumericCellValue { get; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000881 RID: 2177
		DateTime DateCellValue { get; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000882 RID: 2178
		RichTextString RichStringCellValue { get; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000883 RID: 2179
		byte ErrorCellValue { get; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000884 RID: 2180
		string StringCellValue { get; }

		// Token: 0x06000885 RID: 2181
		void SetCellValue(bool value);

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000886 RID: 2182
		// (set) Token: 0x06000887 RID: 2183
		byte CellErrorValue { get; set; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000888 RID: 2184
		bool BooleanCellValue { get; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000889 RID: 2185
		// (set) Token: 0x0600088A RID: 2186
		CellStyle CellStyle { get; set; }

		// Token: 0x0600088B RID: 2187
		void SetAsActiveCell();

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x0600088C RID: 2188
		// (set) Token: 0x0600088D RID: 2189
		Comment CellComment { get; set; }

		// Token: 0x0600088E RID: 2190
		void RemoveCellComment();

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x0600088F RID: 2191
		// (set) Token: 0x06000890 RID: 2192
		Hyperlink Hyperlink { get; set; }
	}
}
