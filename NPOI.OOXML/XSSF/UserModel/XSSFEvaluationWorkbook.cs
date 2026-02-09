using System;
using System.Collections.Generic;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS;
using NPOI.SS.Formula;
using NPOI.SS.Formula.Functions;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Formula.Udf;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.XSSF.Model;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200005C RID: 92
	public class XSSFEvaluationWorkbook : IFormulaRenderingWorkbook, IEvaluationWorkbook, IFormulaParsingWorkbook
	{
		// Token: 0x060005D4 RID: 1492 RVA: 0x00017183 File Offset: 0x00015383
		public static XSSFEvaluationWorkbook Create(IWorkbook book)
		{
			if (book == null)
			{
				return null;
			}
			return new XSSFEvaluationWorkbook(book);
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00017190 File Offset: 0x00015390
		private XSSFEvaluationWorkbook(IWorkbook book)
		{
			this._uBook = (XSSFWorkbook)book;
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x000171A4 File Offset: 0x000153A4
		private int ConvertFromExternalSheetIndex(int externSheetIndex)
		{
			return externSheetIndex;
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x000171A7 File Offset: 0x000153A7
		public int ConvertFromExternSheetIndex(int externSheetIndex)
		{
			return externSheetIndex;
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x000171AA File Offset: 0x000153AA
		private int ConvertToExternalSheetIndex(int sheetIndex)
		{
			return sheetIndex;
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x000171B0 File Offset: 0x000153B0
		public int GetExternalSheetIndex(string sheetName)
		{
			int sheetIndex = this._uBook.GetSheetIndex(sheetName);
			return this.ConvertToExternalSheetIndex(sheetIndex);
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x000171D4 File Offset: 0x000153D4
		private int ResolveBookIndex(string bookName)
		{
			if (bookName.StartsWith("[") && bookName.EndsWith("]"))
			{
				bookName = bookName.Substring(1, bookName.Length - 2);
			}
			try
			{
				return int.Parse(bookName);
			}
			catch (FormatException)
			{
			}
			List<ExternalLinksTable> externalLinksTable = this._uBook.ExternalLinksTable;
			int num = this.FindExternalLinkIndex(bookName, externalLinksTable);
			if (num != -1)
			{
				return num;
			}
			if (!bookName.StartsWith("'file:///") || !bookName.EndsWith("'"))
			{
				throw new Exception("Book not linked for filename " + bookName);
			}
			string text = bookName.Substring(bookName.LastIndexOf('/') + 1);
			text = text.Substring(0, text.Length - 1);
			num = this.FindExternalLinkIndex(text, externalLinksTable);
			if (num != -1)
			{
				return num;
			}
			ExternalLinksTable item = new XSSFEvaluationWorkbook.FakeExternalLinksTable(text);
			externalLinksTable.Add(item);
			return externalLinksTable.Count;
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x000172BC File Offset: 0x000154BC
		private int FindExternalLinkIndex(string bookName, List<ExternalLinksTable> tables)
		{
			for (int i = 0; i < tables.Count; i++)
			{
				if (tables[i].LinkedFileName.Equals(bookName))
				{
					return i + 1;
				}
			}
			return -1;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x000172F4 File Offset: 0x000154F4
		public IEvaluationName GetName(string name, int sheetIndex)
		{
			for (int i = 0; i < this._uBook.NumberOfNames; i++)
			{
				IName nameAt = this._uBook.GetNameAt(i);
				string nameName = nameAt.NameName;
				int sheetIndex2 = nameAt.SheetIndex;
				if (name.Equals(nameName, StringComparison.CurrentCultureIgnoreCase) && (sheetIndex2 == -1 || sheetIndex2 == sheetIndex))
				{
					return new XSSFEvaluationWorkbook.Name(this._uBook.GetNameAt(i), i, this);
				}
			}
			if (sheetIndex != -1)
			{
				return this.GetName(name, -1);
			}
			return null;
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00017368 File Offset: 0x00015568
		public int GetSheetIndex(IEvaluationSheet EvalSheet)
		{
			XSSFSheet xssfsheet = ((XSSFEvaluationSheet)EvalSheet).GetXSSFSheet();
			return this._uBook.GetSheetIndex(xssfsheet);
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0001738D File Offset: 0x0001558D
		public string GetSheetName(int sheetIndex)
		{
			return this._uBook.GetSheetName(sheetIndex);
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0001739B File Offset: 0x0001559B
		public ExternalName GetExternalName(int externSheetIndex, int externNameIndex)
		{
			throw new InvalidOperationException("HSSF-style external references are not supported for XSSF");
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x000173A8 File Offset: 0x000155A8
		public ExternalName GetExternalName(string nameName, string sheetName, int externalWorkbookNumber)
		{
			if (externalWorkbookNumber > 0)
			{
				int index = externalWorkbookNumber - 1;
				ExternalLinksTable externalLinksTable = this._uBook.ExternalLinksTable[index];
				foreach (IName name in externalLinksTable.DefinedNames)
				{
					if (name.NameName.Equals(nameName))
					{
						int num = name.SheetIndex + 1;
						return new ExternalName(nameName, -1, num);
					}
				}
				throw new ArgumentException("Name '" + nameName + "' not found in reference to " + externalLinksTable.LinkedFileName);
			}
			int nameIndex = this._uBook.GetNameIndex(nameName);
			return new ExternalName(nameName, nameIndex, 0);
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001746C File Offset: 0x0001566C
		public Ptg GetNameXPtg(string name, SheetIdentifier sheet)
		{
			IndexedUDFFinder indexedUDFFinder = (IndexedUDFFinder)this.GetUDFFinder();
			FreeRefFunction freeRefFunction = indexedUDFFinder.FindFunction(name);
			if (freeRefFunction != null)
			{
				return new NameXPxg(null, name);
			}
			if (sheet == null)
			{
				if (this._uBook.GetNameIndex(name) > -1)
				{
					return new NameXPxg(null, name);
				}
				return null;
			}
			else
			{
				if (sheet._sheetIdentifier == null)
				{
					int num = this.ResolveBookIndex(sheet._bookName);
					return new NameXPxg(num, null, name);
				}
				string name2 = sheet._sheetIdentifier.Name;
				if (sheet._bookName != null)
				{
					int num2 = this.ResolveBookIndex(sheet._bookName);
					return new NameXPxg(num2, name2, name);
				}
				return new NameXPxg(name2, name);
			}
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00017508 File Offset: 0x00015708
		public Ptg Get3DReferencePtg(CellReference cell, SheetIdentifier sheet)
		{
			if (sheet._bookName != null)
			{
				int num = this.ResolveBookIndex(sheet._bookName);
				return new Ref3DPxg(num, sheet, cell);
			}
			return new Ref3DPxg(sheet, cell);
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0001753C File Offset: 0x0001573C
		public Ptg Get3DReferencePtg(AreaReference area, SheetIdentifier sheet)
		{
			if (sheet._bookName != null)
			{
				int num = this.ResolveBookIndex(sheet._bookName);
				return new Area3DPxg(num, sheet, area);
			}
			return new Area3DPxg(sheet, area);
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00017570 File Offset: 0x00015770
		public string ResolveNameXText(NameXPtg n)
		{
			int nameIndex = n.NameIndex;
			IndexedUDFFinder indexedUDFFinder = (IndexedUDFFinder)this.GetUDFFinder();
			string text = indexedUDFFinder.GetFunctionName(nameIndex);
			if (text != null)
			{
				return text;
			}
			IName nameAt = this._uBook.GetNameAt(nameIndex);
			if (nameAt != null)
			{
				text = nameAt.NameName;
			}
			return text;
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x000175B7 File Offset: 0x000157B7
		public IEvaluationSheet GetSheet(int sheetIndex)
		{
			return new XSSFEvaluationSheet(this._uBook.GetSheetAt(sheetIndex));
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x000175CA File Offset: 0x000157CA
		public ExternalSheet GetExternalSheet(int externSheetIndex)
		{
			throw new InvalidOperationException("HSSF-style external references are not supported for XSSF");
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x000175D8 File Offset: 0x000157D8
		public ExternalSheet GetExternalSheet(string firstSheetName, string lastSheetName, int externalWorkbookNumber)
		{
			string text;
			if (externalWorkbookNumber > 0)
			{
				int index = externalWorkbookNumber - 1;
				ExternalLinksTable externalLinksTable = this._uBook.ExternalLinksTable[index];
				text = externalLinksTable.LinkedFileName;
			}
			else
			{
				text = null;
			}
			if (lastSheetName == null || firstSheetName.Equals(lastSheetName))
			{
				return new ExternalSheet(text, firstSheetName);
			}
			return new ExternalSheetRange(text, firstSheetName, lastSheetName);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00017626 File Offset: 0x00015826
		public int GetExternalSheetIndex(string workbookName, string sheetName)
		{
			throw new RuntimeException("not implemented yet");
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00017632 File Offset: 0x00015832
		public int GetSheetIndex(string sheetName)
		{
			return this._uBook.GetSheetIndex(sheetName);
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00017640 File Offset: 0x00015840
		public string GetSheetFirstNameByExternSheet(int externSheetIndex)
		{
			int sheetIx = this.ConvertFromExternalSheetIndex(externSheetIndex);
			return this._uBook.GetSheetName(sheetIx);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00017661 File Offset: 0x00015861
		public string GetSheetLastNameByExternSheet(int externSheetIndex)
		{
			return this.GetSheetFirstNameByExternSheet(externSheetIndex);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0001766A File Offset: 0x0001586A
		public string GetNameText(NamePtg namePtg)
		{
			return this._uBook.GetNameAt(namePtg.Index).NameName;
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x00017684 File Offset: 0x00015884
		public IEvaluationName GetName(NamePtg namePtg)
		{
			int index = namePtg.Index;
			return new XSSFEvaluationWorkbook.Name(this._uBook.GetNameAt(index), index, this);
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x000176AC File Offset: 0x000158AC
		public Ptg[] GetFormulaTokens(IEvaluationCell EvalCell)
		{
			XSSFCell xssfcell = ((XSSFEvaluationCell)EvalCell).GetXSSFCell();
			XSSFEvaluationWorkbook xssfevaluationWorkbook = XSSFEvaluationWorkbook.Create(this._uBook);
			return FormulaParser.Parse(xssfcell.CellFormula, xssfevaluationWorkbook, FormulaType.CELL, this._uBook.GetSheetIndex(xssfcell.Sheet));
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x000176EF File Offset: 0x000158EF
		public UDFFinder GetUDFFinder()
		{
			return this._uBook.GetUDFFinder();
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x000176FC File Offset: 0x000158FC
		private string CleanXSSFFormulaText(string text)
		{
			text = text.Replace("\\n", "").Replace("\\r", "");
			return text;
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00017720 File Offset: 0x00015920
		public SpreadsheetVersion GetSpreadsheetVersion()
		{
			return SpreadsheetVersion.EXCEL2007;
		}

		// Token: 0x04000155 RID: 341
		private XSSFWorkbook _uBook;

		// Token: 0x0200005D RID: 93
		private class FakeExternalLinksTable : ExternalLinksTable
		{
			// Token: 0x060005F2 RID: 1522 RVA: 0x00017727 File Offset: 0x00015927
			public FakeExternalLinksTable(string fileName)
			{
				this.fileName = fileName;
			}

			// Token: 0x17000163 RID: 355
			// (get) Token: 0x060005F3 RID: 1523 RVA: 0x00017736 File Offset: 0x00015936
			// (set) Token: 0x060005F4 RID: 1524 RVA: 0x0001773E File Offset: 0x0001593E
			public override string LinkedFileName
			{
				get
				{
					return this.fileName;
				}
				set
				{
					this.fileName = value;
				}
			}

			// Token: 0x04000156 RID: 342
			private string fileName;
		}

		// Token: 0x0200005E RID: 94
		private class Name : IEvaluationName
		{
			// Token: 0x060005F5 RID: 1525 RVA: 0x00017747 File Offset: 0x00015947
			public Name(IName name, int index, IFormulaParsingWorkbook fpBook)
			{
				this._nameRecord = (XSSFName)name;
				this._index = index;
				this._fpBook = fpBook;
			}

			// Token: 0x17000164 RID: 356
			// (get) Token: 0x060005F6 RID: 1526 RVA: 0x00017769 File Offset: 0x00015969
			public Ptg[] NameDefinition
			{
				get
				{
					return FormulaParser.Parse(this._nameRecord.RefersToFormula, this._fpBook, FormulaType.NAMEDRANGE, this._nameRecord.SheetIndex);
				}
			}

			// Token: 0x17000165 RID: 357
			// (get) Token: 0x060005F7 RID: 1527 RVA: 0x0001778D File Offset: 0x0001598D
			public string NameText
			{
				get
				{
					return this._nameRecord.NameName;
				}
			}

			// Token: 0x17000166 RID: 358
			// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0001779C File Offset: 0x0001599C
			public bool HasFormula
			{
				get
				{
					CT_DefinedName ctname = this._nameRecord.GetCTName();
					string value = ctname.Value;
					return !ctname.function && value != null && value.Length > 0;
				}
			}

			// Token: 0x17000167 RID: 359
			// (get) Token: 0x060005F9 RID: 1529 RVA: 0x000177D2 File Offset: 0x000159D2
			public bool IsFunctionName
			{
				get
				{
					return this._nameRecord.IsFunctionName;
				}
			}

			// Token: 0x17000168 RID: 360
			// (get) Token: 0x060005FA RID: 1530 RVA: 0x000177DF File Offset: 0x000159DF
			public bool IsRange
			{
				get
				{
					return this.HasFormula;
				}
			}

			// Token: 0x060005FB RID: 1531 RVA: 0x000177E7 File Offset: 0x000159E7
			public NamePtg CreatePtg()
			{
				return new NamePtg(this._index);
			}

			// Token: 0x04000157 RID: 343
			private XSSFName _nameRecord;

			// Token: 0x04000158 RID: 344
			private int _index;

			// Token: 0x04000159 RID: 345
			private IFormulaParsingWorkbook _fpBook;
		}
	}
}
