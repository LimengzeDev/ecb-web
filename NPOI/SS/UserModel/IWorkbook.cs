using System;
using System.Collections;
using System.IO;
using NPOI.SS.Formula.Udf;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200016F RID: 367
	public interface IWorkbook
	{
		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000A83 RID: 2691
		int ActiveSheetIndex { get; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000A84 RID: 2692
		// (set) Token: 0x06000A85 RID: 2693
		int FirstVisibleTab { get; set; }

		// Token: 0x06000A86 RID: 2694
		void SetSheetOrder(string sheetname, int pos);

		// Token: 0x06000A87 RID: 2695
		void SetSelectedTab(int index);

		// Token: 0x06000A88 RID: 2696
		void SetActiveSheet(int sheetIndex);

		// Token: 0x06000A89 RID: 2697
		string GetSheetName(int sheet);

		// Token: 0x06000A8A RID: 2698
		void SetSheetName(int sheet, string name);

		// Token: 0x06000A8B RID: 2699
		int GetSheetIndex(string name);

		// Token: 0x06000A8C RID: 2700
		int GetSheetIndex(ISheet sheet);

		// Token: 0x06000A8D RID: 2701
		ISheet CreateSheet();

		// Token: 0x06000A8E RID: 2702
		ISheet CreateSheet(string sheetname);

		// Token: 0x06000A8F RID: 2703
		ISheet CloneSheet(int sheetNum);

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000A90 RID: 2704
		int NumberOfSheets { get; }

		// Token: 0x06000A91 RID: 2705
		ISheet GetSheetAt(int index);

		// Token: 0x06000A92 RID: 2706
		ISheet GetSheet(string name);

		// Token: 0x06000A93 RID: 2707
		void RemoveSheetAt(int index);

		// Token: 0x06000A94 RID: 2708
		IEnumerator GetEnumerator();

		// Token: 0x06000A95 RID: 2709
		[Obsolete("use Sheet#setRepeatingRows(CellRangeAddress) or Sheet#setRepeatingColumns(CellRangeAddress)")]
		void SetRepeatingRowsAndColumns(int sheetIndex, int startColumn, int endColumn, int startRow, int endRow);

		// Token: 0x06000A96 RID: 2710
		IFont CreateFont();

		// Token: 0x06000A97 RID: 2711
		IFont FindFont(short boldWeight, short color, short fontHeight, string name, bool italic, bool strikeout, FontSuperScript typeOffset, FontUnderlineType underline);

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000A98 RID: 2712
		short NumberOfFonts { get; }

		// Token: 0x06000A99 RID: 2713
		IFont GetFontAt(short idx);

		// Token: 0x06000A9A RID: 2714
		ICellStyle CreateCellStyle();

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000A9B RID: 2715
		short NumCellStyles { get; }

		// Token: 0x06000A9C RID: 2716
		ICellStyle GetCellStyleAt(short idx);

		// Token: 0x06000A9D RID: 2717
		void Write(Stream stream);

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000A9E RID: 2718
		int NumberOfNames { get; }

		// Token: 0x06000A9F RID: 2719
		IName GetName(string name);

		// Token: 0x06000AA0 RID: 2720
		IName GetNameAt(int nameIndex);

		// Token: 0x06000AA1 RID: 2721
		IName CreateName();

		// Token: 0x06000AA2 RID: 2722
		int GetNameIndex(string name);

		// Token: 0x06000AA3 RID: 2723
		void RemoveName(int index);

		// Token: 0x06000AA4 RID: 2724
		void RemoveName(string name);

		// Token: 0x06000AA5 RID: 2725
		int LinkExternalWorkbook(string name, IWorkbook workbook);

		// Token: 0x06000AA6 RID: 2726
		void SetPrintArea(int sheetIndex, string reference);

		// Token: 0x06000AA7 RID: 2727
		void SetPrintArea(int sheetIndex, int startColumn, int endColumn, int startRow, int endRow);

		// Token: 0x06000AA8 RID: 2728
		string GetPrintArea(int sheetIndex);

		// Token: 0x06000AA9 RID: 2729
		void RemovePrintArea(int sheetIndex);

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000AAA RID: 2730
		// (set) Token: 0x06000AAB RID: 2731
		MissingCellPolicy MissingCellPolicy { get; set; }

		// Token: 0x06000AAC RID: 2732
		IDataFormat CreateDataFormat();

		// Token: 0x06000AAD RID: 2733
		int AddPicture(byte[] pictureData, PictureType format);

		// Token: 0x06000AAE RID: 2734
		IList GetAllPictures();

		// Token: 0x06000AAF RID: 2735
		ICreationHelper GetCreationHelper();

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000AB0 RID: 2736
		// (set) Token: 0x06000AB1 RID: 2737
		bool IsHidden { get; set; }

		// Token: 0x06000AB2 RID: 2738
		bool IsSheetHidden(int sheetIx);

		// Token: 0x06000AB3 RID: 2739
		bool IsSheetVeryHidden(int sheetIx);

		// Token: 0x06000AB4 RID: 2740
		void SetSheetHidden(int sheetIx, SheetState hidden);

		// Token: 0x06000AB5 RID: 2741
		void SetSheetHidden(int sheetIx, int hidden);

		// Token: 0x06000AB6 RID: 2742
		void AddToolPack(UDFFinder toopack);

		// Token: 0x06000AB7 RID: 2743
		void Close();
	}
}
