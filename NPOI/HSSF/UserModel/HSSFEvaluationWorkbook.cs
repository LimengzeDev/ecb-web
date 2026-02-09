using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.SS;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Formula.Udf;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200035E RID: 862
	public class HSSFEvaluationWorkbook : IFormulaRenderingWorkbook, IEvaluationWorkbook, IFormulaParsingWorkbook
	{
		// Token: 0x06002195 RID: 8597 RVA: 0x00071311 File Offset: 0x0006F511
		public static HSSFEvaluationWorkbook Create(IWorkbook book)
		{
			if (book == null)
			{
				return null;
			}
			return new HSSFEvaluationWorkbook((HSSFWorkbook)book);
		}

		// Token: 0x06002196 RID: 8598 RVA: 0x00071323 File Offset: 0x0006F523
		private HSSFEvaluationWorkbook(HSSFWorkbook book)
		{
			this._uBook = book;
			this._iBook = book.Workbook;
		}

		// Token: 0x06002197 RID: 8599 RVA: 0x00071340 File Offset: 0x0006F540
		public int GetExternalSheetIndex(string sheetName)
		{
			int sheetIndex = this._uBook.GetSheetIndex(sheetName);
			return this._iBook.CheckExternSheet(sheetIndex);
		}

		// Token: 0x06002198 RID: 8600 RVA: 0x00071366 File Offset: 0x0006F566
		public int GetExternalSheetIndex(string workbookName, string sheetName)
		{
			return this._iBook.GetExternalSheetIndex(workbookName, sheetName);
		}

		// Token: 0x06002199 RID: 8601 RVA: 0x00071375 File Offset: 0x0006F575
		public ExternalName GetExternalName(int externSheetIndex, int externNameIndex)
		{
			return this._iBook.GetExternalName(externSheetIndex, externNameIndex);
		}

		// Token: 0x0600219A RID: 8602 RVA: 0x00071384 File Offset: 0x0006F584
		public ExternalName GetExternalName(string nameName, string sheetName, int externalWorkbookNumber)
		{
			throw new InvalidOperationException("XSSF-style external names are not supported for HSSF");
		}

		// Token: 0x0600219B RID: 8603 RVA: 0x00071390 File Offset: 0x0006F590
		public Ptg Get3DReferencePtg(CellReference cr, SheetIdentifier sheet)
		{
			int sheetExtIx = this.GetSheetExtIx(sheet);
			return new Ref3DPtg(cr, sheetExtIx);
		}

		// Token: 0x0600219C RID: 8604 RVA: 0x000713AC File Offset: 0x0006F5AC
		public Ptg Get3DReferencePtg(AreaReference areaRef, SheetIdentifier sheet)
		{
			int sheetExtIx = this.GetSheetExtIx(sheet);
			return new Area3DPtg(areaRef, sheetExtIx);
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x000713C8 File Offset: 0x0006F5C8
		public Ptg GetNameXPtg(string name, SheetIdentifier sheet)
		{
			int sheetExtIx = this.GetSheetExtIx(sheet);
			return this._iBook.GetNameXPtg(name, sheetExtIx, this._uBook.GetUDFFinder());
		}

		// Token: 0x0600219E RID: 8606 RVA: 0x000713F8 File Offset: 0x0006F5F8
		public IEvaluationName GetName(string name, int sheetIndex)
		{
			for (int i = 0; i < this._iBook.NumNames; i++)
			{
				NameRecord nameRecord = this._iBook.GetNameRecord(i);
				if (nameRecord.SheetNumber == sheetIndex + 1 && name.Equals(nameRecord.NameText, StringComparison.OrdinalIgnoreCase))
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

		// Token: 0x0600219F RID: 8607 RVA: 0x00071458 File Offset: 0x0006F658
		public int GetSheetIndex(IEvaluationSheet evalSheet)
		{
			HSSFSheet hssfsheet = ((HSSFEvaluationSheet)evalSheet).HSSFSheet;
			return this._uBook.GetSheetIndex(hssfsheet);
		}

		// Token: 0x060021A0 RID: 8608 RVA: 0x0007147D File Offset: 0x0006F67D
		public int GetSheetIndex(string sheetName)
		{
			return this._uBook.GetSheetIndex(sheetName);
		}

		// Token: 0x060021A1 RID: 8609 RVA: 0x0007148B File Offset: 0x0006F68B
		public string GetSheetName(int sheetIndex)
		{
			return this._uBook.GetSheetName(sheetIndex);
		}

		// Token: 0x060021A2 RID: 8610 RVA: 0x00071499 File Offset: 0x0006F699
		public IEvaluationSheet GetSheet(int sheetIndex)
		{
			return new HSSFEvaluationSheet((HSSFSheet)this._uBook.GetSheetAt(sheetIndex));
		}

		// Token: 0x060021A3 RID: 8611 RVA: 0x000714B1 File Offset: 0x0006F6B1
		public int ConvertFromExternSheetIndex(int externSheetIndex)
		{
			return this._iBook.GetFirstSheetIndexFromExternSheetIndex(externSheetIndex);
		}

		// Token: 0x060021A4 RID: 8612 RVA: 0x000714C0 File Offset: 0x0006F6C0
		public ExternalSheet GetExternalSheet(int externSheetIndex)
		{
			ExternalSheet externalSheet = this._iBook.GetExternalSheet(externSheetIndex);
			if (externalSheet == null)
			{
				int num = this.ConvertFromExternSheetIndex(externSheetIndex);
				if (num == -1)
				{
					return null;
				}
				if (num == -2)
				{
					return null;
				}
				string sheetName = this.GetSheetName(num);
				int lastSheetIndexFromExternSheetIndex = this._iBook.GetLastSheetIndexFromExternSheetIndex(externSheetIndex);
				if (lastSheetIndexFromExternSheetIndex == num)
				{
					externalSheet = new ExternalSheet(null, sheetName);
				}
				else
				{
					string sheetName2 = this.GetSheetName(lastSheetIndexFromExternSheetIndex);
					externalSheet = new ExternalSheetRange(null, sheetName, sheetName2);
				}
			}
			return externalSheet;
		}

		// Token: 0x060021A5 RID: 8613 RVA: 0x00071529 File Offset: 0x0006F729
		public ExternalSheet GetExternalSheet(string firstSheetName, string lastSheetName, int externalWorkbookNumber)
		{
			throw new InvalidOperationException("XSSF-style external references are not supported for HSSF");
		}

		// Token: 0x060021A6 RID: 8614 RVA: 0x00071535 File Offset: 0x0006F735
		public string ResolveNameXText(NameXPtg n)
		{
			return this._iBook.ResolveNameXText(n.SheetRefIndex, n.NameIndex);
		}

		// Token: 0x060021A7 RID: 8615 RVA: 0x0007154E File Offset: 0x0006F74E
		public string GetSheetFirstNameByExternSheet(int externSheetIndex)
		{
			return this._iBook.FindSheetFirstNameFromExternSheet(externSheetIndex);
		}

		// Token: 0x060021A8 RID: 8616 RVA: 0x0007155C File Offset: 0x0006F75C
		public string GetSheetLastNameByExternSheet(int externSheetIndex)
		{
			return this._iBook.FindSheetLastNameFromExternSheet(externSheetIndex);
		}

		// Token: 0x060021A9 RID: 8617 RVA: 0x0007156A File Offset: 0x0006F76A
		public string GetNameText(NamePtg namePtg)
		{
			return this._iBook.GetNameRecord(namePtg.Index).NameText;
		}

		// Token: 0x060021AA RID: 8618 RVA: 0x00071584 File Offset: 0x0006F784
		public IEvaluationName GetName(NamePtg namePtg)
		{
			int index = namePtg.Index;
			return new HSSFEvaluationWorkbook.Name(this._iBook.GetNameRecord(index), index);
		}

		// Token: 0x060021AB RID: 8619 RVA: 0x000715AC File Offset: 0x0006F7AC
		public Ptg[] GetFormulaTokens(IEvaluationCell evalCell)
		{
			ICell hssfcell = ((HSSFEvaluationCell)evalCell).HSSFCell;
			FormulaRecordAggregate formulaRecordAggregate = (FormulaRecordAggregate)((HSSFCell)hssfcell).CellValueRecord;
			return formulaRecordAggregate.FormulaTokens;
		}

		// Token: 0x060021AC RID: 8620 RVA: 0x000715DC File Offset: 0x0006F7DC
		public UDFFinder GetUDFFinder()
		{
			return this._uBook.GetUDFFinder();
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x000715EC File Offset: 0x0006F7EC
		private int GetSheetExtIx(SheetIdentifier sheetIden)
		{
			int result;
			if (sheetIden == null)
			{
				result = -1;
			}
			else
			{
				string bookName = sheetIden.BookName;
				string name = sheetIden.SheetId.Name;
				string text = name;
				if (sheetIden is SheetRangeIdentifier)
				{
					text = ((SheetRangeIdentifier)sheetIden).LastSheetIdentifier.Name;
				}
				if (bookName == null)
				{
					int sheetIndex = this._uBook.GetSheetIndex(name);
					int sheetIndex2 = this._uBook.GetSheetIndex(text);
					result = (int)this._iBook.checkExternSheet(sheetIndex, sheetIndex2);
				}
				else
				{
					result = this._iBook.GetExternalSheetIndex(bookName, name, text);
				}
			}
			return result;
		}

		// Token: 0x060021AE RID: 8622 RVA: 0x0007166F File Offset: 0x0006F86F
		public SpreadsheetVersion GetSpreadsheetVersion()
		{
			return SpreadsheetVersion.EXCEL97;
		}

		// Token: 0x040011A1 RID: 4513
		private static POILogger logger = POILogFactory.GetLogger(typeof(HSSFEvaluationWorkbook));

		// Token: 0x040011A2 RID: 4514
		private HSSFWorkbook _uBook;

		// Token: 0x040011A3 RID: 4515
		private InternalWorkbook _iBook;

		// Token: 0x02000360 RID: 864
		private class Name : IEvaluationName
		{
			// Token: 0x060021B6 RID: 8630 RVA: 0x0007168C File Offset: 0x0006F88C
			public Name(NameRecord nameRecord, int index)
			{
				this._nameRecord = nameRecord;
				this._index = index;
			}

			// Token: 0x17000A0F RID: 2575
			// (get) Token: 0x060021B7 RID: 8631 RVA: 0x000716A2 File Offset: 0x0006F8A2
			public Ptg[] NameDefinition
			{
				get
				{
					return this._nameRecord.NameDefinition;
				}
			}

			// Token: 0x17000A10 RID: 2576
			// (get) Token: 0x060021B8 RID: 8632 RVA: 0x000716AF File Offset: 0x0006F8AF
			public string NameText
			{
				get
				{
					return this._nameRecord.NameText;
				}
			}

			// Token: 0x17000A11 RID: 2577
			// (get) Token: 0x060021B9 RID: 8633 RVA: 0x000716BC File Offset: 0x0006F8BC
			public bool HasFormula
			{
				get
				{
					return this._nameRecord.HasFormula;
				}
			}

			// Token: 0x17000A12 RID: 2578
			// (get) Token: 0x060021BA RID: 8634 RVA: 0x000716C9 File Offset: 0x0006F8C9
			public bool IsFunctionName
			{
				get
				{
					return this._nameRecord.IsFunctionName;
				}
			}

			// Token: 0x17000A13 RID: 2579
			// (get) Token: 0x060021BB RID: 8635 RVA: 0x000716D6 File Offset: 0x0006F8D6
			public bool IsRange
			{
				get
				{
					return this._nameRecord.HasFormula;
				}
			}

			// Token: 0x060021BC RID: 8636 RVA: 0x000716E3 File Offset: 0x0006F8E3
			public NamePtg CreatePtg()
			{
				return new NamePtg(this._index);
			}

			// Token: 0x040011A4 RID: 4516
			private NameRecord _nameRecord;

			// Token: 0x040011A5 RID: 4517
			private int _index;
		}
	}
}
