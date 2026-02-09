using System;
using System.Collections;
using System.IO;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000132 RID: 306
	public interface Workbook : IDisposable
	{
		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000AA3 RID: 2723
		// (set) Token: 0x06000AA4 RID: 2724
		int ActiveSheetIndex { get; set; }

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000AA5 RID: 2725
		// (set) Token: 0x06000AA6 RID: 2726
		int FirstVisibleTab { get; set; }

		// Token: 0x06000AA7 RID: 2727
		void SetSheetOrder(string sheetname, int pos);

		// Token: 0x06000AA8 RID: 2728
		void SetSelectedTab(int index);

		// Token: 0x06000AA9 RID: 2729
		string GetSheetName(int sheet);

		// Token: 0x06000AAA RID: 2730
		int GetSheetIndex(string name);

		// Token: 0x06000AAB RID: 2731
		int GetSheetIndex(Sheet sheet);

		// Token: 0x06000AAC RID: 2732
		Sheet CreateSheet();

		// Token: 0x06000AAD RID: 2733
		Sheet CreateSheet(string sheetname);

		// Token: 0x06000AAE RID: 2734
		Sheet CloneSheet(int sheetNum);

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000AAF RID: 2735
		int NumberOfSheets { get; }

		// Token: 0x06000AB0 RID: 2736
		Sheet GetSheetAt(int index);

		// Token: 0x06000AB1 RID: 2737
		Sheet GetSheet(string name);

		// Token: 0x06000AB2 RID: 2738
		void RemoveSheetAt(int index);

		// Token: 0x06000AB3 RID: 2739
		void SetRepeatingRowsAndColumns(int sheetIndex, int startColumn, int endColumn, int startRow, int endRow);

		// Token: 0x06000AB4 RID: 2740
		Font CreateFont();

		// Token: 0x06000AB5 RID: 2741
		Font FindFont(short boldWeight, short color, short fontHeight, string name, bool italic, bool strikeout, short typeOffset, byte underline);

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000AB6 RID: 2742
		short NumberOfFonts { get; }

		// Token: 0x06000AB7 RID: 2743
		Font GetFontAt(short idx);

		// Token: 0x06000AB8 RID: 2744
		CellStyle CreateCellStyle();

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000AB9 RID: 2745
		short NumCellStyles { get; }

		// Token: 0x06000ABA RID: 2746
		CellStyle GetCellStyleAt(short idx);

		// Token: 0x06000ABB RID: 2747
		void Write(Stream stream);

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000ABC RID: 2748
		int NumberOfNames { get; }

		// Token: 0x06000ABD RID: 2749
		Name GetName(string name);

		// Token: 0x06000ABE RID: 2750
		Name GetNameAt(int nameIndex);

		// Token: 0x06000ABF RID: 2751
		Name CreateName();

		// Token: 0x06000AC0 RID: 2752
		int GetNameIndex(string name);

		// Token: 0x06000AC1 RID: 2753
		void RemoveName(int index);

		// Token: 0x06000AC2 RID: 2754
		void RemoveName(string name);

		// Token: 0x06000AC3 RID: 2755
		void SetPrintArea(int sheetIndex, string reference);

		// Token: 0x06000AC4 RID: 2756
		void SetPrintArea(int sheetIndex, int startColumn, int endColumn, int startRow, int endRow);

		// Token: 0x06000AC5 RID: 2757
		string GetPrintArea(int sheetIndex);

		// Token: 0x06000AC6 RID: 2758
		void RemovePrintArea(int sheetIndex);

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000AC7 RID: 2759
		// (set) Token: 0x06000AC8 RID: 2760
		MissingCellPolicy MissingCellPolicy { get; set; }

		// Token: 0x06000AC9 RID: 2761
		DataFormat CreateDataFormat();

		// Token: 0x06000ACA RID: 2762
		int AddPicture(byte[] pictureData, PictureType format);

		// Token: 0x06000ACB RID: 2763
		IList GetAllPictures();

		// Token: 0x06000ACC RID: 2764
		CreationHelper GetCreationHelper();

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000ACD RID: 2765
		// (set) Token: 0x06000ACE RID: 2766
		bool IsHidden { get; set; }

		// Token: 0x06000ACF RID: 2767
		bool IsSheetHidden(int sheetIx);

		// Token: 0x06000AD0 RID: 2768
		bool IsSheetVeryHidden(int sheetIx);

		// Token: 0x06000AD1 RID: 2769
		void SetSheetHidden(int sheetIx, bool hidden);

		// Token: 0x06000AD2 RID: 2770
		void SetSheetHidden(int sheetIx, int hidden);
	}
}
