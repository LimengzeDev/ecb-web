using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using NPOI.DDF;
using NPOI.HPSF;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.POIFS.FileSystem;
using NPOI.SS.Formula;
using NPOI.SS.Formula.Udf;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000170 RID: 368
	[Serializable]
	public class HSSFWorkbook : POIDocument, IWorkbook
	{
		// Token: 0x06000AB8 RID: 2744 RVA: 0x00028FC1 File Offset: 0x000271C1
		public ICreationHelper GetCreationHelper()
		{
			return new HSSFCreationHelper(this);
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00028FC9 File Offset: 0x000271C9
		public static HSSFWorkbook Create(InternalWorkbook book)
		{
			return new HSSFWorkbook(book);
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00028FD1 File Offset: 0x000271D1
		public HSSFWorkbook() : this(InternalWorkbook.CreateWorkbook())
		{
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00028FE0 File Offset: 0x000271E0
		public HSSFWorkbook(InternalWorkbook book)
		{
			this.missingCellPolicy = MissingCellPolicy.RETURN_NULL_AND_BLANK;
			this._udfFinder = new IndexedUDFFinder(new UDFFinder[]
			{
				UDFFinder.DEFAULT
			});
			base..ctor(null);
			this.workbook = book;
			this._sheets = new List<HSSFSheet>(3);
			this.names = new List<HSSFName>(3);
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00029039 File Offset: 0x00027239
		public HSSFWorkbook(POIFSFileSystem fs) : this(fs, true)
		{
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00029043 File Offset: 0x00027243
		public HSSFWorkbook(POIFSFileSystem fs, bool preserveNodes) : this(fs.Root, fs, preserveNodes)
		{
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00029054 File Offset: 0x00027254
		private static string GetWorkbookDirEntryName(DirectoryNode directory)
		{
			foreach (string text in HSSFWorkbook.WORKBOOK_DIR_ENTRY_NAMES)
			{
				try
				{
					directory.GetEntry(text);
					return text;
				}
				catch (FileNotFoundException)
				{
				}
			}
			try
			{
				directory.GetEntry("EncryptedPackage");
				throw new EncryptedDocumentException("The supplied spreadsheet seems to be an Encrypted .xlsx file. It must be decrypted before use by XSSF, it cannot be used by HSSF");
			}
			catch (FileNotFoundException)
			{
			}
			try
			{
				directory.GetEntry("Book");
				throw new OldExcelFormatException("The supplied spreadsheet seems to be Excel 5.0/7.0 (BIFF5) format. POI only supports BIFF8 format (from Excel versions 97/2000/XP/2003)");
			}
			catch (FileNotFoundException)
			{
			}
			throw new ArgumentException("The supplied POIFSFileSystem does not contain a BIFF8 'Workbook' entry. Is it really an excel file?");
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x000290F0 File Offset: 0x000272F0
		public HSSFWorkbook(DirectoryNode directory, POIFSFileSystem fs, bool preserveNodes) : this(directory, preserveNodes)
		{
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x000290FC File Offset: 0x000272FC
		public HSSFWorkbook(DirectoryNode directory, bool preserveNodes)
		{
			this.missingCellPolicy = MissingCellPolicy.RETURN_NULL_AND_BLANK;
			this._udfFinder = new IndexedUDFFinder(new UDFFinder[]
			{
				UDFFinder.DEFAULT
			});
			base..ctor(directory);
			string workbookDirEntryName = HSSFWorkbook.GetWorkbookDirEntryName(directory);
			this.preserveNodes = preserveNodes;
			if (!preserveNodes)
			{
				this.directory = null;
			}
			this._sheets = new List<HSSFSheet>(3);
			this.names = new List<HSSFName>(3);
			Stream @in = directory.CreatePOIFSDocumentReader(workbookDirEntryName);
			List<Record> list = RecordFactory.CreateRecords(@in);
			this.workbook = InternalWorkbook.CreateWorkbook(list);
			this.SetPropertiesFromWorkbook(this.workbook);
			int numRecords = this.workbook.NumRecords;
			this.ConvertLabelRecords(list, numRecords);
			RecordStream recordStream = new RecordStream(list, numRecords);
			while (recordStream.HasNext())
			{
				try
				{
					InternalSheet sheet = InternalSheet.CreateSheet(recordStream);
					this._sheets.Add(new HSSFSheet(this, sheet));
				}
				catch (UnsupportedBOFType unsupportedBOFType)
				{
					Console.WriteLine("Unsupported BOF found of type " + unsupportedBOFType.Type);
				}
			}
			for (int i = 0; i < this.workbook.NumNames; i++)
			{
				NameRecord nameRecord = this.workbook.GetNameRecord(i);
				HSSFName item = new HSSFName(this, this.workbook.GetNameRecord(i), this.workbook.GetNameCommentRecord(nameRecord));
				this.names.Add(item);
			}
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00029260 File Offset: 0x00027460
		public HSSFWorkbook(Stream s) : this(s, true)
		{
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x0002926A File Offset: 0x0002746A
		public HSSFWorkbook(Stream s, bool preserveNodes) : this(new POIFSFileSystem(s), preserveNodes)
		{
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00029279 File Offset: 0x00027479
		private void SetPropertiesFromWorkbook(InternalWorkbook book)
		{
			this.workbook = book;
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00029284 File Offset: 0x00027484
		private void ConvertLabelRecords(IList records, int offset)
		{
			for (int i = offset; i < records.Count; i++)
			{
				Record record = (Record)records[i];
				if (record.Sid == 516)
				{
					LabelRecord labelRecord = (LabelRecord)record;
					records.RemoveAt(i);
					LabelSSTRecord labelSSTRecord = new LabelSSTRecord();
					int sstindex = this.workbook.AddSSTString(new NPOI.HSSF.Record.UnicodeString(labelRecord.Value));
					labelSSTRecord.Row = labelRecord.Row;
					labelSSTRecord.Column = labelRecord.Column;
					labelSSTRecord.XFIndex = labelRecord.XFIndex;
					labelSSTRecord.SSTIndex = sstindex;
					records.Insert(i, labelSSTRecord);
				}
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x0002931F File Offset: 0x0002751F
		// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x00029327 File Offset: 0x00027527
		public MissingCellPolicy MissingCellPolicy
		{
			get
			{
				return this.missingCellPolicy;
			}
			set
			{
				this.missingCellPolicy = value;
			}
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x00029330 File Offset: 0x00027530
		public void SetSheetOrder(string sheetname, int pos)
		{
			int sheetIndex = this.GetSheetIndex(sheetname);
			HSSFSheet item = (HSSFSheet)this.GetSheet(sheetname);
			this._sheets.RemoveAt(sheetIndex);
			this._sheets.Insert(pos, item);
			this.workbook.SetSheetOrder(sheetname, pos);
			FormulaShifter shifter = FormulaShifter.CreateForSheetShift(sheetIndex, pos);
			foreach (HSSFSheet hssfsheet in this._sheets)
			{
				hssfsheet.Sheet.UpdateFormulasAfterCellShift(shifter, -1);
			}
			this.workbook.UpdateNamesAfterCellShift(shifter);
			int activeSheetIndex = this.ActiveSheetIndex;
			if (activeSheetIndex == sheetIndex)
			{
				this.SetActiveSheet(pos);
				return;
			}
			if (activeSheetIndex >= sheetIndex || activeSheetIndex >= pos)
			{
				if (activeSheetIndex > sheetIndex && activeSheetIndex > pos)
				{
					return;
				}
				if (pos > sheetIndex)
				{
					this.SetActiveSheet(activeSheetIndex - 1);
					return;
				}
				this.SetActiveSheet(activeSheetIndex + 1);
			}
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0002941C File Offset: 0x0002761C
		private void ValidateSheetIndex(int index)
		{
			int num = this._sheets.Count - 1;
			if (index < 0 || index > num)
			{
				string text = "(0.." + num + ")";
				if (num == -1)
				{
					text = "(no sheets)";
				}
				throw new ArgumentException(string.Concat(new object[]
				{
					"Sheet index (",
					index,
					") is out of range ",
					text
				}));
			}
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x000294EC File Offset: 0x000276EC
		public void InsertChartRecord()
		{
			int index = this.workbook.FindFirstRecordLocBySid(252);
			byte[] data = new byte[]
			{
				15,
				0,
				0,
				240,
				82,
				0,
				0,
				0,
				0,
				0,
				6,
				240,
				24,
				0,
				0,
				0,
				1,
				8,
				0,
				0,
				2,
				0,
				0,
				0,
				2,
				0,
				0,
				0,
				1,
				0,
				0,
				0,
				1,
				0,
				0,
				0,
				3,
				0,
				0,
				0,
				51,
				0,
				11,
				240,
				18,
				0,
				0,
				0,
				191,
				0,
				8,
				0,
				8,
				0,
				129,
				1,
				9,
				0,
				0,
				8,
				192,
				1,
				64,
				0,
				0,
				8,
				64,
				0,
				30,
				241,
				16,
				0,
				0,
				0,
				13,
				0,
				0,
				8,
				12,
				0,
				0,
				8,
				23,
				0,
				0,
				8,
				247,
				0,
				0,
				16
			};
			UnknownRecord value = new UnknownRecord(235, data);
			this.workbook.Records.Insert(index, value);
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x0002953C File Offset: 0x0002773C
		public void SetSelectedTab(int index)
		{
			this.ValidateSheetIndex(index);
			int count = this._sheets.Count;
			for (int i = 0; i < count; i++)
			{
				this.GetSheetAt(i).IsSelected = (i == index);
			}
			this.workbook.WindowOne.NumSelectedTabs = 1;
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0002958C File Offset: 0x0002778C
		public void SetSelectedTabs(int[] indexes)
		{
			for (int i = 0; i < indexes.Length; i++)
			{
				this.ValidateSheetIndex(indexes[i]);
			}
			int count = this._sheets.Count;
			for (int j = 0; j < count; j++)
			{
				bool isSelected = false;
				for (int k = 0; k < indexes.Length; k++)
				{
					if (indexes[k] == j)
					{
						isSelected = true;
						break;
					}
				}
				this.GetSheetAt(j).IsSelected = isSelected;
			}
			this.workbook.WindowOne.NumSelectedTabs = (short)indexes.Length;
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000ACC RID: 2764 RVA: 0x00029608 File Offset: 0x00027808
		public int ActiveSheetIndex
		{
			get
			{
				return this.workbook.WindowOne.ActiveSheetIndex;
			}
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0002961C File Offset: 0x0002781C
		public void SetActiveSheet(int index)
		{
			this.ValidateSheetIndex(index);
			int count = this._sheets.Count;
			for (int i = 0; i < count; i++)
			{
				this.GetSheetAt(i).SetActive(i == index);
			}
			this.workbook.WindowOne.ActiveSheetIndex = index;
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000ACE RID: 2766 RVA: 0x00029669 File Offset: 0x00027869
		// (set) Token: 0x06000ACF RID: 2767 RVA: 0x0002967B File Offset: 0x0002787B
		public int FirstVisibleTab
		{
			get
			{
				return this.workbook.WindowOne.FirstVisibleTab;
			}
			set
			{
				this.workbook.WindowOne.FirstVisibleTab = value;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x0002968E File Offset: 0x0002788E
		[Obsolete("Misleading name - use GetFirstVisibleTab() ")]
		public short DisplayedTab
		{
			get
			{
				return (short)this.FirstVisibleTab;
			}
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00029697 File Offset: 0x00027897
		public void SetSheetName(int sheetIx, string name)
		{
			if (name == null)
			{
				throw new ArgumentException("sheetName must not be null");
			}
			if (this.workbook.ContainsSheetName(name, sheetIx))
			{
				throw new ArgumentException("The workbook already contains a sheet with this name");
			}
			this.ValidateSheetIndex(sheetIx);
			this.workbook.SetSheetName(sheetIx, name);
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x000296D5 File Offset: 0x000278D5
		public string GetSheetName(int sheetIx)
		{
			this.ValidateSheetIndex(sheetIx);
			return this.workbook.GetSheetName(sheetIx);
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x000296EA File Offset: 0x000278EA
		public bool IsSheetHidden(int sheetIx)
		{
			this.ValidateSheetIndex(sheetIx);
			return this.workbook.IsSheetHidden(sheetIx);
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x000296FF File Offset: 0x000278FF
		public bool IsSheetVeryHidden(int sheetIx)
		{
			this.ValidateSheetIndex(sheetIx);
			return this.workbook.IsSheetVeryHidden(sheetIx);
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x00029714 File Offset: 0x00027914
		public void SetSheetHidden(int sheetIx, SheetState hidden)
		{
			this.ValidateSheetIndex(sheetIx);
			WorkbookUtil.ValidateSheetState(hidden);
			this.workbook.SetSheetHidden(sheetIx, (int)hidden);
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00029730 File Offset: 0x00027930
		public void SetSheetHidden(int sheetIx, int hidden)
		{
			this.ValidateSheetIndex(sheetIx);
			this.workbook.SetSheetHidden(sheetIx, hidden);
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00029746 File Offset: 0x00027946
		public void SetSheetHidden(int sheetIx, bool hidden)
		{
			this.ValidateSheetIndex(sheetIx);
			this.workbook.SetSheetHidden(sheetIx, hidden);
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0002975C File Offset: 0x0002795C
		public int GetSheetIndex(string name)
		{
			return this.workbook.GetSheetIndex(name);
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0002976C File Offset: 0x0002796C
		public int GetSheetIndex(ISheet sheet)
		{
			for (int i = 0; i < this._sheets.Count; i++)
			{
				if (this._sheets[i] == sheet)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x000297A1 File Offset: 0x000279A1
		public int GetExternalSheetIndex(int internalSheetIndex)
		{
			return this.workbook.CheckExternSheet(internalSheetIndex);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x000297B0 File Offset: 0x000279B0
		public ISheet CreateSheet()
		{
			HSSFSheet hssfsheet = new HSSFSheet(this);
			this._sheets.Add(hssfsheet);
			this.workbook.SetSheetName(this._sheets.Count - 1, "Sheet" + (this._sheets.Count - 1));
			bool flag = this._sheets.Count == 1;
			hssfsheet.IsSelected = flag;
			hssfsheet.IsActive = flag;
			return hssfsheet;
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x00029824 File Offset: 0x00027A24
		public ISheet CloneSheet(int sheetIndex)
		{
			this.ValidateSheetIndex(sheetIndex);
			HSSFSheet hssfsheet = this._sheets[sheetIndex];
			string sheetName = this.workbook.GetSheetName(sheetIndex);
			ISheet sheet = hssfsheet.CloneSheet(this);
			sheet.IsSelected = false;
			sheet.IsActive = false;
			string uniqueSheetName = this.GetUniqueSheetName(sheetName);
			int count = this._sheets.Count;
			this._sheets.Add((HSSFSheet)sheet);
			this.workbook.SetSheetName(count, uniqueSheetName);
			int num = this.FindExistingBuiltinNameRecordIdx(sheetIndex, 13);
			if (num != -1)
			{
				NameRecord name = this.workbook.CloneFilter(num, count);
				HSSFName item = new HSSFName(this, name);
				this.names.Add(item);
			}
			return sheet;
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x000298D8 File Offset: 0x00027AD8
		private string GetUniqueSheetName(string srcName)
		{
			int num = 2;
			string text = srcName;
			int num2 = srcName.LastIndexOf('(');
			if (num2 > 0 && srcName.EndsWith(")", StringComparison.Ordinal))
			{
				string text2 = srcName.Substring(num2 + 1, srcName.Length - num2 - 2);
				try
				{
					num = int.Parse(text2.Trim(), CultureInfo.InvariantCulture);
					num++;
					text = srcName.Substring(0, num2).Trim();
				}
				catch (FormatException)
				{
				}
			}
			string text4;
			do
			{
				string text3 = num++.ToString(CultureInfo.CurrentCulture);
				if (text.Length + text3.Length + 2 < 31)
				{
					text4 = text + " (" + text3 + ")";
				}
				else
				{
					text4 = text.Substring(0, 31 - text3.Length - 2) + "(" + text3 + ")";
				}
			}
			while (this.workbook.GetSheetIndex(text4) != -1);
			return text4;
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x000299C8 File Offset: 0x00027BC8
		public ISheet CreateSheet(string sheetname)
		{
			if (sheetname == null)
			{
				throw new ArgumentException("sheetName must not be null");
			}
			if (this.workbook.ContainsSheetName(sheetname, this._sheets.Count))
			{
				throw new ArgumentException("The workbook already contains a sheet of this name");
			}
			HSSFSheet hssfsheet = new HSSFSheet(this);
			this.workbook.SetSheetName(this._sheets.Count, sheetname);
			this._sheets.Add(hssfsheet);
			bool flag = this._sheets.Count == 1;
			hssfsheet.IsSelected = flag;
			hssfsheet.IsActive = flag;
			return hssfsheet;
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x00029A4F File Offset: 0x00027C4F
		public int NumberOfSheets
		{
			get
			{
				return this._sheets.Count;
			}
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x00029A5C File Offset: 0x00027C5C
		private List<HSSFSheet> GetSheets()
		{
			return this._sheets;
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00029A64 File Offset: 0x00027C64
		public ISheet GetSheetAt(int index)
		{
			return this._sheets[index];
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x00029A74 File Offset: 0x00027C74
		public ISheet GetSheet(string name)
		{
			HSSFSheet result = null;
			for (int i = 0; i < this._sheets.Count; i++)
			{
				string sheetName = this.workbook.GetSheetName(i);
				if (sheetName.Equals(name, StringComparison.OrdinalIgnoreCase))
				{
					result = this._sheets[i];
					break;
				}
			}
			return result;
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x00029AC0 File Offset: 0x00027CC0
		public void RemoveSheetAt(int index)
		{
			this.ValidateSheetIndex(index);
			bool isSelected = this.GetSheetAt(index).IsSelected;
			this._sheets.RemoveAt(index);
			this.workbook.RemoveSheet(index);
			int count = this._sheets.Count;
			if (count < 1)
			{
				return;
			}
			int num = index;
			if (num >= count)
			{
				num = count - 1;
			}
			if (isSelected)
			{
				bool flag = false;
				for (int i = 0; i < count; i++)
				{
					if (this.GetSheetAt(i).IsSelected)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					this.SetSelectedTab(num);
				}
			}
			int activeSheetIndex = this.ActiveSheetIndex;
			if (activeSheetIndex == index)
			{
				this.SetActiveSheet(num);
				return;
			}
			if (activeSheetIndex > index)
			{
				this.SetActiveSheet(activeSheetIndex - 1);
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x00029B6C File Offset: 0x00027D6C
		// (set) Token: 0x06000AE5 RID: 2789 RVA: 0x00029B90 File Offset: 0x00027D90
		public bool BackupFlag
		{
			get
			{
				BackupRecord backupRecord = this.workbook.BackupRecord;
				return backupRecord.Backup != 0;
			}
			set
			{
				BackupRecord backupRecord = this.workbook.BackupRecord;
				backupRecord.Backup = (value ? 1 : 0);
			}
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x00029BB8 File Offset: 0x00027DB8
		[Obsolete("use HSSFSheet#setRepeatingRows(CellRangeAddress) or HSSFSheet#setRepeatingColumns(CellRangeAddress)")]
		public void SetRepeatingRowsAndColumns(int sheetIndex, int startColumn, int endColumn, int startRow, int endRow)
		{
			HSSFSheet hssfsheet = (HSSFSheet)this.GetSheetAt(sheetIndex);
			CellRangeAddress repeatingRows = null;
			CellRangeAddress repeatingColumns = null;
			if (startRow != -1)
			{
				repeatingRows = new CellRangeAddress(startRow, endRow, -1, -1);
			}
			if (startColumn != -1)
			{
				repeatingColumns = new CellRangeAddress(-1, -1, startColumn, endColumn);
			}
			hssfsheet.RepeatingRows = repeatingRows;
			hssfsheet.RepeatingColumns = repeatingColumns;
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00029C04 File Offset: 0x00027E04
		internal int FindExistingBuiltinNameRecordIdx(int sheetIndex, byte builtinCode)
		{
			for (int i = 0; i < this.names.Count; i++)
			{
				NameRecord nameRecord = this.workbook.GetNameRecord(i);
				if (nameRecord == null)
				{
					throw new InvalidOperationException("Unable to find all defined names to iterate over");
				}
				if (nameRecord.IsBuiltInName && nameRecord.BuiltInName == builtinCode && nameRecord.SheetNumber - 1 == sheetIndex)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x00029C64 File Offset: 0x00027E64
		internal HSSFName CreateBuiltInName(byte builtinCode, int sheetIndex)
		{
			NameRecord name = this.workbook.CreateBuiltInName(builtinCode, sheetIndex + 1);
			HSSFName hssfname = new HSSFName(this, name, null);
			this.names.Add(hssfname);
			return hssfname;
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x00029C98 File Offset: 0x00027E98
		internal HSSFName GetBuiltInName(byte builtinCode, int sheetIndex)
		{
			int num = this.FindExistingBuiltinNameRecordIdx(sheetIndex, builtinCode);
			if (num < 0)
			{
				return null;
			}
			return this.names[num];
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x00029CC0 File Offset: 0x00027EC0
		private bool IsRowColHeaderRecord(NameRecord r)
		{
			return r.OptionFlag == 32 && string.Concat('\a').Equals(r.NameText);
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00029CE4 File Offset: 0x00027EE4
		public IFont CreateFont()
		{
			this.workbook.CreateNewFont();
			short num = this.NumberOfFonts - 1;
			if (num > 3)
			{
				num += 1;
			}
			if (num == 32767)
			{
				throw new ArgumentException("Maximum number of fonts was exceeded");
			}
			return this.GetFontAt(num);
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x00029D2C File Offset: 0x00027F2C
		public IFont FindFont(short boldWeight, short color, short fontHeight, string name, bool italic, bool strikeout, FontSuperScript typeOffset, FontUnderlineType underline)
		{
			for (short num = 0; num <= this.NumberOfFonts; num += 1)
			{
				if (num != 4)
				{
					IFont fontAt = this.GetFontAt(num);
					if (fontAt.Boldweight == boldWeight && fontAt.Color == color && fontAt.FontHeight == (double)fontHeight && fontAt.FontName.Equals(name) && fontAt.IsItalic == italic && fontAt.IsStrikeout == strikeout && fontAt.TypeOffset == typeOffset && fontAt.Underline == underline)
					{
						return fontAt;
					}
				}
			}
			return null;
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x00029DAD File Offset: 0x00027FAD
		public short NumberOfFonts
		{
			get
			{
				return (short)this.workbook.NumberOfFontRecords;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000AEE RID: 2798 RVA: 0x00029DBB File Offset: 0x00027FBB
		// (set) Token: 0x06000AEF RID: 2799 RVA: 0x00029DCD File Offset: 0x00027FCD
		public bool IsHidden
		{
			get
			{
				return this.workbook.WindowOne.Hidden;
			}
			set
			{
				this.workbook.WindowOne.Hidden = value;
			}
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x00029DE0 File Offset: 0x00027FE0
		public IFont GetFontAt(short idx)
		{
			if (this.fonts == null)
			{
				this.fonts = new Hashtable();
			}
			if (this.fonts.ContainsKey(idx))
			{
				return (HSSFFont)this.fonts[idx];
			}
			FontRecord fontRecordAt = this.workbook.GetFontRecordAt((int)idx);
			HSSFFont hssffont = new HSSFFont(idx, fontRecordAt);
			this.fonts[idx] = hssffont;
			return hssffont;
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x00029E52 File Offset: 0x00028052
		public void ResetFontCache()
		{
			this.fonts = new Hashtable();
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x00029E60 File Offset: 0x00028060
		public ICellStyle CreateCellStyle()
		{
			if (this.workbook.NumExFormats == 4030)
			{
				throw new InvalidOperationException("The maximum number of cell styles was exceeded. You can define up to 4000 styles in a .xls workbook");
			}
			ExtendedFormatRecord rec = this.workbook.CreateCellXF();
			short index = this.NumCellStyles - 1;
			return new HSSFCellStyle(index, rec, this);
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x00029EAA File Offset: 0x000280AA
		public short NumCellStyles
		{
			get
			{
				return (short)this.workbook.NumExFormats;
			}
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00029EB8 File Offset: 0x000280B8
		public ICellStyle GetCellStyleAt(short idx)
		{
			ExtendedFormatRecord exFormatAt = this.workbook.GetExFormatAt((int)idx);
			return new HSSFCellStyle(idx, exFormatAt, this);
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x00029EDC File Offset: 0x000280DC
		public void Close()
		{
			if (this.directory != null && this.directory.NFileSystem != null)
			{
				this.directory.NFileSystem.Close();
				this.directory = null;
			}
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00029F0C File Offset: 0x0002810C
		public override void Write(Stream stream)
		{
			byte[] bytes = this.GetBytes();
			POIFSFileSystem poifsfileSystem = new POIFSFileSystem();
			if (base.DocumentSummaryInformation == null)
			{
				base.DocumentSummaryInformation = PropertySetFactory.CreateDocumentSummaryInformation();
			}
			CustomProperties customProperties = base.DocumentSummaryInformation.CustomProperties;
			if (customProperties == null)
			{
				customProperties = new CustomProperties();
			}
			customProperties.Put("Generator", "NPOI");
			customProperties.Put("Generator Version", Assembly.GetExecutingAssembly().GetName().Version.ToString(3));
			base.DocumentSummaryInformation.CustomProperties = customProperties;
			if (base.SummaryInformation == null)
			{
				base.SummaryInformation = PropertySetFactory.CreateSummaryInformation();
			}
			base.SummaryInformation.ApplicationName = "NPOI";
			List<string> list = new List<string>(1);
			using (MemoryStream memoryStream = new MemoryStream(bytes))
			{
				poifsfileSystem.CreateDocument(memoryStream, "Workbook");
				base.WriteProperties(poifsfileSystem, list);
				if (this.preserveNodes)
				{
					list.AddRange(HSSFWorkbook.WORKBOOK_DIR_ENTRY_NAMES);
					EntryUtils.CopyNodes(new FilteringDirectoryNode(this.directory, list), new FilteringDirectoryNode(poifsfileSystem.Root, list));
					poifsfileSystem.Root.StorageClsid = this.directory.StorageClsid;
				}
				poifsfileSystem.WriteFileSystem(stream);
			}
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x0002A044 File Offset: 0x00028244
		public byte[] GetBytes()
		{
			List<HSSFSheet> sheets = this.GetSheets();
			int count = sheets.Count;
			this.workbook.PreSerialize();
			for (int i = 0; i < count; i++)
			{
				sheets[i].Sheet.Preserialize();
				sheets[i].PreSerialize();
			}
			int num = this.workbook.Size;
			HSSFWorkbook.SheetRecordCollector[] array = new HSSFWorkbook.SheetRecordCollector[count];
			for (int j = 0; j < count; j++)
			{
				this.workbook.SetSheetBof(j, num);
				using (HSSFWorkbook.SheetRecordCollector sheetRecordCollector = new HSSFWorkbook.SheetRecordCollector())
				{
					sheets[j].Sheet.VisitContainedRecords(sheetRecordCollector, num);
					num += sheetRecordCollector.TotalSize;
					array[j] = sheetRecordCollector;
				}
			}
			byte[] array2 = new byte[num];
			int num2 = this.workbook.Serialize(0, array2);
			for (int k = 0; k < count; k++)
			{
				HSSFWorkbook.SheetRecordCollector sheetRecordCollector2 = array[k];
				int num3 = sheetRecordCollector2.Serialize(num2, array2);
				if (num3 != sheetRecordCollector2.TotalSize)
				{
					throw new InvalidOperationException(string.Concat(new object[]
					{
						"Actual serialized sheet size (",
						num3,
						") differs from pre-calculated size (",
						sheetRecordCollector2.TotalSize,
						") for sheet (",
						k,
						")"
					}));
				}
				num2 += num3;
				sheetRecordCollector2.Dispose();
			}
			return array2;
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x0002A1CC File Offset: 0x000283CC
		[Obsolete("Do not call this method from your applications. Use the methods available in the HSSFRow to Add string HSSFCells")]
		public int AddSSTString(string str)
		{
			return this.workbook.AddSSTString(new NPOI.HSSF.Record.UnicodeString(str));
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x0002A1DF File Offset: 0x000283DF
		[Obsolete("Do not call this method from your applications. Use the methods available in the HSSFRow to Get string HSSFCells")]
		public string GetSSTString(int index)
		{
			return this.workbook.GetSSTString(index).String;
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x0002A1F4 File Offset: 0x000283F4
		public void AddToolPack(UDFFinder toopack)
		{
			AggregatingUDFFinder aggregatingUDFFinder = (AggregatingUDFFinder)this._udfFinder;
			aggregatingUDFFinder.Add(toopack);
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x0002A214 File Offset: 0x00028414
		internal UDFFinder GetUDFFinder()
		{
			return this._udfFinder;
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000AFC RID: 2812 RVA: 0x0002A21C File Offset: 0x0002841C
		public InternalWorkbook Workbook
		{
			get
			{
				return this.workbook;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x0002A224 File Offset: 0x00028424
		public int NumberOfNames
		{
			get
			{
				return this.names.Count;
			}
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0002A240 File Offset: 0x00028440
		public IName GetName(string name)
		{
			int nameIndex = this.GetNameIndex(name);
			if (nameIndex < 0)
			{
				return null;
			}
			return this.names[nameIndex];
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x0002A268 File Offset: 0x00028468
		public IName GetNameAt(int nameIndex)
		{
			int count = this.names.Count;
			if (count < 1)
			{
				throw new InvalidOperationException("There are no defined names in this workbook");
			}
			if (nameIndex < 0 || nameIndex > count)
			{
				throw new ArgumentOutOfRangeException(string.Concat(new object[]
				{
					"Specified name index ",
					nameIndex,
					" is outside the allowable range (0..",
					count - 1,
					")."
				}));
			}
			return this.names[nameIndex];
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x0002A2E8 File Offset: 0x000284E8
		public string GetNameName(int index)
		{
			return this.GetNameAt(index).NameName;
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x0002A303 File Offset: 0x00028503
		public NameRecord GetNameRecord(int nameIndex)
		{
			return this.Workbook.GetNameRecord(nameIndex);
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x0002A311 File Offset: 0x00028511
		public string ResolveNameXText(int reFindex, int definedNameIndex)
		{
			return this.workbook.ResolveNameXText(reFindex, definedNameIndex);
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0002A320 File Offset: 0x00028520
		public void SetPrintArea(int sheetIndex, string reference)
		{
			NameRecord nameRecord = this.workbook.GetSpecificBuiltinRecord(6, sheetIndex + 1);
			if (nameRecord == null)
			{
				nameRecord = this.workbook.CreateBuiltInName(6, sheetIndex + 1);
			}
			string[] array = reference.Split(new char[]
			{
				','
			});
			StringBuilder stringBuilder = new StringBuilder(32);
			for (int i = 0; i < array.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(",");
				}
				SheetNameFormatter.AppendFormat(stringBuilder, this.GetSheetName(sheetIndex));
				stringBuilder.Append("!");
				stringBuilder.Append(array[i]);
			}
			nameRecord.NameDefinition = HSSFFormulaParser.Parse(stringBuilder.ToString(), this, FormulaType.NamedRange, sheetIndex);
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0002A3C4 File Offset: 0x000285C4
		public void SetPrintArea(int sheetIndex, int startColumn, int endColumn, int startRow, int endRow)
		{
			CellReference cellReference = new CellReference(startRow, startColumn, true, true);
			string text = cellReference.FormatAsString();
			cellReference = new CellReference(endRow, endColumn, true, true);
			text = text + ":" + cellReference.FormatAsString();
			this.SetPrintArea(sheetIndex, text);
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0002A408 File Offset: 0x00028608
		public string GetPrintArea(int sheetIndex)
		{
			NameRecord specificBuiltinRecord = this.workbook.GetSpecificBuiltinRecord(6, sheetIndex + 1);
			if (specificBuiltinRecord == null)
			{
				return null;
			}
			return HSSFFormulaParser.ToFormulaString(this, specificBuiltinRecord.NameDefinition);
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0002A436 File Offset: 0x00028636
		public void RemovePrintArea(int sheetIndex)
		{
			this.Workbook.RemoveBuiltinRecord(6, sheetIndex + 1);
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0002A448 File Offset: 0x00028648
		public IName CreateName()
		{
			NameRecord name = this.workbook.CreateName();
			HSSFName hssfname = new HSSFName(this, name);
			this.names.Add(hssfname);
			return hssfname;
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0002A478 File Offset: 0x00028678
		public int GetNameIndex(string name)
		{
			int result = -1;
			for (int i = 0; i < this.names.Count; i++)
			{
				string nameName = this.GetNameName(i);
				if (nameName.Equals(name, StringComparison.OrdinalIgnoreCase))
				{
					result = i;
					break;
				}
			}
			return result;
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0002A4B4 File Offset: 0x000286B4
		public int GetNameIndex(HSSFName name)
		{
			for (int i = 0; i < this.names.Count; i++)
			{
				if (name == this.names[i])
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x0002A4E9 File Offset: 0x000286E9
		public void RemoveName(int index)
		{
			this.names.RemoveAt(index);
			this.workbook.RemoveName(index);
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0002A503 File Offset: 0x00028703
		public IDataFormat CreateDataFormat()
		{
			if (this.formatter == null)
			{
				this.formatter = new HSSFDataFormat(this.workbook);
			}
			return this.formatter;
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0002A524 File Offset: 0x00028724
		public void RemoveName(string name)
		{
			int nameIndex = this.GetNameIndex(name);
			this.RemoveName(nameIndex);
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0002A540 File Offset: 0x00028740
		public void RemoveName(HSSFName name)
		{
			int nameIndex = this.GetNameIndex(name);
			this.RemoveName(nameIndex);
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0002A55C File Offset: 0x0002875C
		public HSSFPalette GetCustomPalette()
		{
			return new HSSFPalette(this.workbook.CustomPalette);
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0002A570 File Offset: 0x00028770
		public void DumpDrawingGroupRecords(bool fat)
		{
			DrawingGroupRecord drawingGroupRecord = (DrawingGroupRecord)this.workbook.FindFirstRecordBySid(235);
			drawingGroupRecord.Decode();
			IList escherRecords = drawingGroupRecord.EscherRecords;
			foreach (object obj in escherRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				if (fat)
				{
					Console.WriteLine(escherRecord.ToString());
				}
				else
				{
					escherRecord.Display(0);
				}
			}
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0002A5D4 File Offset: 0x000287D4
		internal void InitDrawings()
		{
			DrawingManager2 drawingManager = this.workbook.FindDrawingGroup();
			if (drawingManager != null)
			{
				for (int i = 0; i < this.NumberOfSheets; i++)
				{
					IDrawing drawingPatriarch = this.GetSheetAt(i).DrawingPatriarch;
				}
				return;
			}
			this.workbook.CreateDrawingGroup();
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0002A61C File Offset: 0x0002881C
		public int AddPicture(byte[] pictureData, PictureType format)
		{
			this.InitDrawings();
			byte[] uid;
			using (MD5 md = MD5.Create())
			{
				uid = md.ComputeHash(pictureData);
			}
			EscherBlipRecord escherBlipRecord;
			switch (format)
			{
			case PictureType.EMF:
			{
				EscherMetafileBlip escherMetafileBlip = new EscherMetafileBlip();
				escherBlipRecord = escherMetafileBlip;
				escherMetafileBlip.UID = uid;
				escherMetafileBlip.SetPictureData(pictureData);
				escherMetafileBlip.Filter = 254;
				int compressedSize = escherMetafileBlip.CompressedSize;
				break;
			}
			case PictureType.WMF:
			{
				if (LittleEndian.GetInt(pictureData) == -1698247209)
				{
					byte[] array = new byte[pictureData.Length - 22];
					System.Array.Copy(pictureData, 22, array, 0, pictureData.Length - 22);
					pictureData = array;
				}
				EscherMetafileBlip escherMetafileBlip = new EscherMetafileBlip();
				escherBlipRecord = escherMetafileBlip;
				escherMetafileBlip.UID = uid;
				escherMetafileBlip.SetPictureData(pictureData);
				escherMetafileBlip.Filter = 254;
				int compressedSize2 = escherMetafileBlip.CompressedSize;
				break;
			}
			default:
			{
				EscherBitmapBlip escherBitmapBlip = new EscherBitmapBlip();
				escherBlipRecord = escherBitmapBlip;
				escherBitmapBlip.UID = uid;
				escherBitmapBlip.Marker = byte.MaxValue;
				escherBitmapBlip.PictureData = pictureData;
				break;
			}
			}
			escherBlipRecord.RecordId = (short)(-4072 + format);
			switch (format)
			{
			case PictureType.EMF:
				escherBlipRecord.Options = 15680;
				break;
			case PictureType.WMF:
				escherBlipRecord.Options = 8544;
				break;
			case PictureType.PICT:
				escherBlipRecord.Options = 21536;
				break;
			case PictureType.JPEG:
				escherBlipRecord.Options = 18080;
				break;
			case PictureType.PNG:
				escherBlipRecord.Options = 28160;
				break;
			case PictureType.DIB:
				escherBlipRecord.Options = 31360;
				break;
			}
			EscherBSERecord escherBSERecord = new EscherBSERecord();
			escherBSERecord.RecordId = -4089;
			escherBSERecord.Options = (short)(PictureType.EMF | format << 4);
			escherBSERecord.BlipTypeMacOS = (byte)format;
			escherBSERecord.BlipTypeWin32 = (byte)format;
			escherBSERecord.UID = uid;
			escherBSERecord.Tag = 255;
			escherBSERecord.Size = pictureData.Length + 25;
			escherBSERecord.Ref = 0;
			escherBSERecord.Offset = 0;
			escherBSERecord.BlipRecord = escherBlipRecord;
			return this.workbook.AddBSERecord(escherBSERecord);
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0002A81C File Offset: 0x00028A1C
		public IList GetAllPictures()
		{
			List<HSSFPictureData> list = new List<HSSFPictureData>();
			foreach (object obj in this.workbook.Records)
			{
				if (obj is AbstractEscherHolderRecord)
				{
					((AbstractEscherHolderRecord)obj).Decode();
					IList escherRecords = ((AbstractEscherHolderRecord)obj).EscherRecords;
					this.SearchForPictures(escherRecords, list);
				}
			}
			return list;
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x0002A87C File Offset: 0x00028A7C
		private void SearchForPictures(IList escherRecords, List<HSSFPictureData> pictures)
		{
			foreach (object obj in escherRecords)
			{
				if (obj is EscherRecord)
				{
					EscherRecord escherRecord = (EscherRecord)obj;
					if (escherRecord is EscherBSERecord)
					{
						EscherBlipRecord blipRecord = ((EscherBSERecord)escherRecord).BlipRecord;
						if (blipRecord != null)
						{
							pictures.Add(new HSSFPictureData(blipRecord));
						}
					}
					this.SearchForPictures(escherRecord.ChildRecords, pictures);
				}
			}
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0002A8E0 File Offset: 0x00028AE0
		protected static Dictionary<string, ClassID> GetOleMap()
		{
			Dictionary<string, ClassID> dictionary = new Dictionary<string, ClassID>();
			dictionary.Add("PowerPoint Document", ClassID.PPT_SHOW);
			foreach (string key in HSSFWorkbook.WORKBOOK_DIR_ENTRY_NAMES)
			{
				dictionary.Add(key, ClassID.XLS_WORKBOOK);
			}
			return dictionary;
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0002A928 File Offset: 0x00028B28
		public int AddOlePackage(POIFSFileSystem poiData, string label, string fileName, string command)
		{
			DirectoryNode root = poiData.Root;
			Dictionary<string, ClassID> oleMap = HSSFWorkbook.GetOleMap();
			foreach (KeyValuePair<string, ClassID> keyValuePair in oleMap)
			{
				if (root.HasEntry(keyValuePair.Key))
				{
					root.StorageClsid = keyValuePair.Value;
					break;
				}
			}
			MemoryStream memoryStream = new MemoryStream();
			poiData.WriteFileSystem(memoryStream);
			return this.AddOlePackage(memoryStream.ToArray(), label, fileName, command);
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0002A9B8 File Offset: 0x00028BB8
		public int AddOlePackage(byte[] oleData, string label, string fileName, string command)
		{
			if (this.directory == null)
			{
				this.directory = new POIFSFileSystem().Root;
				this.preserveNodes = true;
			}
			int num = 0;
			DirectoryEntry directoryEntry = null;
			do
			{
				string name = "MBD" + HexDump.ToHex(++num);
				if (!this.directory.HasEntry(name))
				{
					directoryEntry = this.directory.CreateDirectory(name);
					directoryEntry.StorageClsid = ClassID.OLE10_PACKAGE;
				}
			}
			while (directoryEntry == null);
			byte[] array = new byte[20];
			array[0] = 1;
			array[3] = 2;
			byte[] buffer = array;
			directoryEntry.CreateDocument("\u0001Ole", new MemoryStream(buffer));
			Ole10Native ole10Native = new Ole10Native(label, fileName, command, oleData);
			MemoryStream memoryStream = new MemoryStream();
			ole10Native.WriteOut(memoryStream);
			directoryEntry.CreateDocument(Ole10Native.OLE10_NATIVE, new MemoryStream(memoryStream.ToArray()));
			return num;
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0002AA83 File Offset: 0x00028C83
		public int LinkExternalWorkbook(string name, IWorkbook workbook)
		{
			return this.workbook.LinkExternalWorkbook(name, workbook);
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000B18 RID: 2840 RVA: 0x0002AA92 File Offset: 0x00028C92
		public bool IsWriteProtected
		{
			get
			{
				return this.workbook.IsWriteProtected;
			}
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x0002AA9F File Offset: 0x00028C9F
		public void WriteProtectWorkbook(string password, string username)
		{
			this.workbook.WriteProtectWorkbook(password, username);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0002AAAE File Offset: 0x00028CAE
		public void UnwriteProtectWorkbook()
		{
			this.workbook.UnwriteProtectWorkbook();
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0002AABC File Offset: 0x00028CBC
		public IList<HSSFObjectData> GetAllEmbeddedObjects()
		{
			List<HSSFObjectData> list = new List<HSSFObjectData>();
			for (int i = 0; i < this.NumberOfSheets; i++)
			{
				this.GetAllEmbeddedObjects((HSSFSheet)this.GetSheetAt(i), list);
			}
			return list;
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0002AAF4 File Offset: 0x00028CF4
		private void GetAllEmbeddedObjects(HSSFSheet sheet, List<HSSFObjectData> objects)
		{
			HSSFPatriarch hssfpatriarch = sheet.DrawingPatriarch as HSSFPatriarch;
			if (hssfpatriarch == null)
			{
				return;
			}
			this.GetAllEmbeddedObjects(hssfpatriarch, objects);
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0002AB1C File Offset: 0x00028D1C
		private void GetAllEmbeddedObjects(HSSFShapeContainer parent, List<HSSFObjectData> objects)
		{
			foreach (HSSFShape hssfshape in parent.Children)
			{
				if (hssfshape is HSSFObjectData)
				{
					objects.Add((HSSFObjectData)hssfshape);
				}
				else if (hssfshape is HSSFShapeContainer)
				{
					this.GetAllEmbeddedObjects((HSSFShapeContainer)hssfshape, objects);
				}
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000B1E RID: 2846 RVA: 0x0002AB90 File Offset: 0x00028D90
		public byte[] NewUID
		{
			get
			{
				return new byte[16];
			}
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x0002ABA6 File Offset: 0x00028DA6
		public IEnumerator GetEnumerator()
		{
			return this._sheets.GetEnumerator();
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x0002ABDC File Offset: 0x00028DDC
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x0002ABB8 File Offset: 0x00028DB8
		public bool ForceFormulaRecalculation
		{
			get
			{
				InternalWorkbook internalWorkbook = this.Workbook;
				RecalcIdRecord recalcIdRecord = (RecalcIdRecord)internalWorkbook.FindFirstRecordBySid(449);
				return recalcIdRecord != null && recalcIdRecord.EngineId != 0;
			}
			set
			{
				InternalWorkbook internalWorkbook = this.Workbook;
				RecalcIdRecord recalcId = internalWorkbook.RecalcId;
				recalcId.EngineId = 0;
			}
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0002AC12 File Offset: 0x00028E12
		public bool ChangeExternalReference(string oldUrl, string newUrl)
		{
			return this.workbook.ChangeExternalReference(oldUrl, newUrl);
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x0002AC21 File Offset: 0x00028E21
		public DirectoryNode RootDirectory
		{
			get
			{
				return this.directory;
			}
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x0002AC29 File Offset: 0x00028E29
		public int IndexOf(ISheet item)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x0002AC30 File Offset: 0x00028E30
		public void Insert(int index, ISheet item)
		{
			this._sheets.Insert(index, (HSSFSheet)item);
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x0002AC44 File Offset: 0x00028E44
		public void RemoveAt(int index)
		{
			this._sheets.RemoveAt(index);
		}

		// Token: 0x17000317 RID: 791
		public ISheet this[int index]
		{
			get
			{
				return this.GetSheetAt(index);
			}
			set
			{
				if (this._sheets[index] != null)
				{
					this._sheets[index] = (HSSFSheet)value;
					return;
				}
				this._sheets.Insert(index, (HSSFSheet)value);
			}
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0002AC90 File Offset: 0x00028E90
		public void Add(ISheet item)
		{
			this._sheets.Add((HSSFSheet)item);
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0002ACA3 File Offset: 0x00028EA3
		public void Clear()
		{
			this._sheets.Clear();
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0002ACB0 File Offset: 0x00028EB0
		public bool Contains(ISheet item)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0002ACB7 File Offset: 0x00028EB7
		public void CopyTo(ISheet[] array, int arrayIndex)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x0002ACBE File Offset: 0x00028EBE
		public int Count
		{
			get
			{
				return this.NumberOfSheets;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000B2E RID: 2862 RVA: 0x0002ACC6 File Offset: 0x00028EC6
		public bool IsReadOnly
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0002ACCD File Offset: 0x00028ECD
		public bool Remove(ISheet item)
		{
			return this._sheets.Remove((HSSFSheet)item);
		}

		// Token: 0x0400077D RID: 1917
		private const int MAX_STYLES = 4030;

		// Token: 0x0400077E RID: 1918
		public const int INITIAL_CAPACITY = 3;

		// Token: 0x0400077F RID: 1919
		public const byte ENCODING_COMPRESSED_UNICODE = 0;

		// Token: 0x04000780 RID: 1920
		public const byte ENCODING_UTF_16 = 1;

		// Token: 0x04000781 RID: 1921
		private InternalWorkbook workbook;

		// Token: 0x04000782 RID: 1922
		protected List<HSSFSheet> _sheets;

		// Token: 0x04000783 RID: 1923
		private List<HSSFName> names;

		// Token: 0x04000784 RID: 1924
		private bool preserveNodes;

		// Token: 0x04000785 RID: 1925
		private HSSFDataFormat formatter;

		// Token: 0x04000786 RID: 1926
		private Hashtable fonts;

		// Token: 0x04000787 RID: 1927
		private static readonly string[] WORKBOOK_DIR_ENTRY_NAMES = new string[]
		{
			"Workbook",
			"WORKBOOK",
			"BOOK"
		};

		// Token: 0x04000788 RID: 1928
		[NonSerialized]
		private MissingCellPolicy missingCellPolicy;

		// Token: 0x04000789 RID: 1929
		[NonSerialized]
		private UDFFinder _udfFinder;

		// Token: 0x02000171 RID: 369
		private class SheetRecordCollector : RecordVisitor, IDisposable
		{
			// Token: 0x06000B31 RID: 2865 RVA: 0x0002AD12 File Offset: 0x00028F12
			public SheetRecordCollector()
			{
				this._totalSize = 0;
				this._list = new ArrayList(128);
			}

			// Token: 0x1700031A RID: 794
			// (get) Token: 0x06000B32 RID: 2866 RVA: 0x0002AD31 File Offset: 0x00028F31
			public int TotalSize
			{
				get
				{
					return this._totalSize;
				}
			}

			// Token: 0x06000B33 RID: 2867 RVA: 0x0002AD39 File Offset: 0x00028F39
			public void VisitRecord(Record r)
			{
				this._list.Add(r);
				this._totalSize += r.RecordSize;
			}

			// Token: 0x06000B34 RID: 2868 RVA: 0x0002AD5C File Offset: 0x00028F5C
			public int Serialize(int offset, byte[] data)
			{
				int num = 0;
				int count = this._list.Count;
				for (int i = 0; i < count; i++)
				{
					Record record = (Record)this._list[i];
					num += record.Serialize(offset + num, data);
				}
				return num;
			}

			// Token: 0x06000B35 RID: 2869 RVA: 0x0002ADA3 File Offset: 0x00028FA3
			public void Dispose()
			{
			}

			// Token: 0x0400078A RID: 1930
			private ArrayList _list;

			// Token: 0x0400078B RID: 1931
			private int _totalSize;
		}
	}
}
