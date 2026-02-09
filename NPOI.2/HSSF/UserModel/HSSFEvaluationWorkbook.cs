using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.HSSF.Record.Formula;
using NPOI.SS;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200006A RID: 106
	public class HSSFEvaluationWorkbook : FormulaRenderingWorkbook, EvaluationWorkbook, FormulaParsingWorkbook
	{
		// Token: 0x06000346 RID: 838 RVA: 0x000084AB File Offset: 0x000066AB
		public static HSSFEvaluationWorkbook Create(Workbook book)
		{
			if (book == null)
			{
				return null;
			}
			return new HSSFEvaluationWorkbook((HSSFWorkbook)book);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x000084BD File Offset: 0x000066BD
		private HSSFEvaluationWorkbook(HSSFWorkbook book)
		{
			this._uBook = book;
			this._iBook = book.Workbook;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x000084D8 File Offset: 0x000066D8
		public int GetExternalSheetIndex(string sheetName)
		{
			int sheetIndex = this._uBook.GetSheetIndex(sheetName);
			return this._iBook.CheckExternSheet(sheetIndex);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x000084FE File Offset: 0x000066FE
		public int GetExternalSheetIndex(string workbookName, string sheetName)
		{
			return this._iBook.GetExternalSheetIndex(workbookName, sheetName);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000850D File Offset: 0x0000670D
		public NameXPtg GetNameXPtg(string name)
		{
			return this._iBook.GetNameXPtg(name);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000851C File Offset: 0x0000671C
		public EvaluationName GetName(string name, int sheetIndex)
		{
			for (int i = 0; i < this._iBook.NumNames; i++)
			{
				NameRecord nameRecord = this._iBook.GetNameRecord(i);
				if (nameRecord.SheetNumber == sheetIndex + 1 && name.Equals(nameRecord.NameText, StringComparison.InvariantCultureIgnoreCase))
				{
					return new HSSFEvaluationWorkbook.Name(nameRecord, i);
				}
			}
			if (sheetIndex != -1)
			{
				return this.GetName(name, -1);
			}
			return null;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000857C File Offset: 0x0000677C
		public int GetSheetIndex(EvaluationSheet evalSheet)
		{
			HSSFSheet hssfsheet = ((HSSFEvaluationSheet)evalSheet).HSSFSheet;
			return this._uBook.GetSheetIndex(hssfsheet);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x000085A1 File Offset: 0x000067A1
		public int GetSheetIndex(string sheetName)
		{
			return this._uBook.GetSheetIndex(sheetName);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x000085AF File Offset: 0x000067AF
		public string GetSheetName(int sheetIndex)
		{
			return this._uBook.GetSheetName(sheetIndex);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x000085BD File Offset: 0x000067BD
		public EvaluationSheet GetSheet(int sheetIndex)
		{
			return new HSSFEvaluationSheet((HSSFSheet)this._uBook.GetSheetAt(sheetIndex));
		}

		// Token: 0x06000350 RID: 848 RVA: 0x000085D5 File Offset: 0x000067D5
		public int ConvertFromExternSheetIndex(int externSheetIndex)
		{
			return this._iBook.GetSheetIndexFromExternSheetIndex(externSheetIndex);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x000085E3 File Offset: 0x000067E3
		public ExternalSheet GetExternalSheet(int externSheetIndex)
		{
			return this._iBook.GetExternalSheet(externSheetIndex);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x000085F1 File Offset: 0x000067F1
		public string ResolveNameXText(NameXPtg n)
		{
			return this._iBook.ResolveNameXText(n.SheetRefIndex, n.NameIndex);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000860A File Offset: 0x0000680A
		public string GetSheetNameByExternSheet(int externSheetIndex)
		{
			return this._iBook.FindSheetNameFromExternSheet(externSheetIndex);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00008618 File Offset: 0x00006818
		public string GetNameText(NamePtg namePtg)
		{
			return this._iBook.GetNameRecord(namePtg.Index).NameText;
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00008630 File Offset: 0x00006830
		public EvaluationName GetName(NamePtg namePtg)
		{
			int index = namePtg.Index;
			return new HSSFEvaluationWorkbook.Name(this._iBook.GetNameRecord(index), index);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00008658 File Offset: 0x00006858
		public Ptg[] GetFormulaTokens(EvaluationCell evalCell)
		{
			Cell hssfcell = ((HSSFEvaluationCell)evalCell).HSSFCell;
			FormulaRecordAggregate formulaRecordAggregate = (FormulaRecordAggregate)((HSSFCell)hssfcell).CellValueRecord;
			return formulaRecordAggregate.FormulaTokens;
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00008688 File Offset: 0x00006888
		public SpreadsheetVersion GetSpreadsheetVersion()
		{
			return SpreadsheetVersion.EXCEL97;
		}

		// Token: 0x04000192 RID: 402
		private HSSFWorkbook _uBook;

		// Token: 0x04000193 RID: 403
		private InternalWorkbook _iBook;

		// Token: 0x0200006C RID: 108
		private class Name : EvaluationName
		{
			// Token: 0x0600035E RID: 862 RVA: 0x0000868F File Offset: 0x0000688F
			public Name(NameRecord nameRecord, int index)
			{
				this._nameRecord = nameRecord;
				this._index = index;
			}

			// Token: 0x17000132 RID: 306
			// (get) Token: 0x0600035F RID: 863 RVA: 0x000086A5 File Offset: 0x000068A5
			public Ptg[] NameDefinition
			{
				get
				{
					return this._nameRecord.NameDefinition;
				}
			}

			// Token: 0x17000133 RID: 307
			// (get) Token: 0x06000360 RID: 864 RVA: 0x000086B2 File Offset: 0x000068B2
			public string NameText
			{
				get
				{
					return this._nameRecord.NameText;
				}
			}

			// Token: 0x17000134 RID: 308
			// (get) Token: 0x06000361 RID: 865 RVA: 0x000086BF File Offset: 0x000068BF
			public bool HasFormula
			{
				get
				{
					return this._nameRecord.HasFormula;
				}
			}

			// Token: 0x17000135 RID: 309
			// (get) Token: 0x06000362 RID: 866 RVA: 0x000086CC File Offset: 0x000068CC
			public bool IsFunctionName
			{
				get
				{
					return this._nameRecord.IsFunctionName;
				}
			}

			// Token: 0x17000136 RID: 310
			// (get) Token: 0x06000363 RID: 867 RVA: 0x000086D9 File Offset: 0x000068D9
			public bool IsRange
			{
				get
				{
					return this._nameRecord.HasFormula;
				}
			}

			// Token: 0x06000364 RID: 868 RVA: 0x000086E6 File Offset: 0x000068E6
			public NamePtg CreatePtg()
			{
				return new NamePtg(this._index);
			}

			// Token: 0x04000194 RID: 404
			private NameRecord _nameRecord;

			// Token: 0x04000195 RID: 405
			private int _index;
		}
	}
}
