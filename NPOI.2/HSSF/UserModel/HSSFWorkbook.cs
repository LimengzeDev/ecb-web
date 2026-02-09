using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using NPOI.DDF;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.HSSF.Record.Formula;
using NPOI.POIFS.FileSystem;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000133 RID: 307
	[Serializable]
	public class HSSFWorkbook : POIDocument, Workbook, IDisposable
	{
		// Token: 0x06000AD3 RID: 2771 RVA: 0x00019010 File Offset: 0x00017210
		public override void Dispose()
		{
			if (this.workbook != null)
			{
				this.workbook.Dispose();
			}
			if (this.names != null)
			{
				foreach (HSSFName hssfname in this.names)
				{
					if (hssfname != null)
					{
						hssfname.Dispose();
					}
				}
			}
			if (this._sheets != null)
			{
				foreach (HSSFSheet hssfsheet in this._sheets)
				{
					if (hssfsheet != null)
					{
						hssfsheet.Dispose();
					}
				}
			}
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x000190CC File Offset: 0x000172CC
		public CreationHelper GetCreationHelper()
		{
			return new HSSFCreationHelper(this);
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x000190D4 File Offset: 0x000172D4
		public HSSFWorkbook() : this(InternalWorkbook.CreateWorkbook())
		{
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x000190E1 File Offset: 0x000172E1
		public HSSFWorkbook(InternalWorkbook book)
		{
			this.missingCellPolicy = MissingCellPolicy.RETURN_NULL_AND_BLANK;
			base..ctor(null, null);
			this.workbook = book;
			this._sheets = new List<HSSFSheet>(3);
			this.names = new List<HSSFName>(3);
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00019115 File Offset: 0x00017315
		public HSSFWorkbook(POIFSFileSystem fs) : this(fs, true)
		{
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0001911F File Offset: 0x0001731F
		public HSSFWorkbook(POIFSFileSystem fs, bool preserveNodes) : this(fs.Root, fs, preserveNodes)
		{
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x00019130 File Offset: 0x00017330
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
				directory.GetEntry("Book");
				throw new OldExcelFormatException("The supplied spreadsheet seems to be Excel 5.0/7.0 (BIFF5) format. POI only supports BIFF8 format (from Excel versions 97/2000/XP/2003)");
			}
			catch (FileNotFoundException)
			{
			}
			throw new ArgumentException("The supplied POIFSFileSystem does not contain a BIFF8 'Workbook' entry. Is it really an excel file?");
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x000191A8 File Offset: 0x000173A8
		public HSSFWorkbook(DirectoryNode directory, POIFSFileSystem fs, bool preserveNodes)
		{
			this.missingCellPolicy = MissingCellPolicy.RETURN_NULL_AND_BLANK;
			base..ctor(directory, fs);
			string workbookDirEntryName = HSSFWorkbook.GetWorkbookDirEntryName(directory);
			this.preserveNodes = preserveNodes;
			if (!preserveNodes)
			{
				this.filesystem = null;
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
				InternalSheet sheet = InternalSheet.CreateSheet(recordStream);
				this._sheets.Add(new HSSFSheet(this, sheet));
			}
			for (int i = 0; i < this.workbook.NumNames; i++)
			{
				HSSFName item = new HSSFName(this, this.workbook.GetNameRecord(i));
				this.names.Add(item);
			}
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x000192A6 File Offset: 0x000174A6
		public HSSFWorkbook(Stream s) : this(s, true)
		{
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x000192B0 File Offset: 0x000174B0
		public HSSFWorkbook(Stream s, bool preserveNodes) : this(new POIFSFileSystem(s), preserveNodes)
		{
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x000192BF File Offset: 0x000174BF
		private void SetPropertiesFromWorkbook(InternalWorkbook book)
		{
			this.workbook = book;
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x000192C8 File Offset: 0x000174C8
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
					int sstindex = this.workbook.AddSSTString(new UnicodeString(labelRecord.Value));
					labelSSTRecord.Row = labelRecord.Row;
					labelSSTRecord.Column = labelRecord.Column;
					labelSSTRecord.XFIndex = labelRecord.XFIndex;
					labelSSTRecord.SSTIndex = sstindex;
					records.Insert(i, labelSSTRecord);
				}
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x00019363 File Offset: 0x00017563
		// (set) Token: 0x06000AE0 RID: 2784 RVA: 0x0001936B File Offset: 0x0001756B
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

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00019374 File Offset: 0x00017574
		public void SetSheetOrder(string sheetname, int pos)
		{
			HSSFSheet item = (HSSFSheet)this.GetSheet(sheetname);
			this._sheets.RemoveAt(this.GetSheetIndex(sheetname));
			this._sheets.Insert(pos, item);
			this.workbook.SetSheetOrder(sheetname, pos);
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x000193BC File Offset: 0x000175BC
		private void ValidateSheetIndex(int index)
		{
			int num = this._sheets.Count - 1;
			if (index < 0 || index > num)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Sheet index (",
					index,
					") is out of range (0..",
					num,
					")"
				}));
			}
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x0001947C File Offset: 0x0001767C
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

		// Token: 0x06000AE4 RID: 2788 RVA: 0x000194CC File Offset: 0x000176CC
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

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0001951C File Offset: 0x0001771C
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

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000AE6 RID: 2790 RVA: 0x00019598 File Offset: 0x00017798
		// (set) Token: 0x06000AE7 RID: 2791 RVA: 0x000195AC File Offset: 0x000177AC
		public int ActiveSheetIndex
		{
			get
			{
				return this.workbook.WindowOne.ActiveSheetIndex;
			}
			set
			{
				this.ValidateSheetIndex(value);
				int count = this._sheets.Count;
				for (int i = 0; i < count; i++)
				{
					this.GetSheetAt(i).IsActive = (i == value);
				}
				this.workbook.WindowOne.ActiveSheetIndex = value;
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x000195F9 File Offset: 0x000177F9
		// (set) Token: 0x06000AE9 RID: 2793 RVA: 0x0001960B File Offset: 0x0001780B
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

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000AEA RID: 2794 RVA: 0x0001961E File Offset: 0x0001781E
		[Obsolete("Misleading name - use GetFirstVisibleTab() ")]
		public short DisplayedTab
		{
			get
			{
				return (short)this.FirstVisibleTab;
			}
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00019627 File Offset: 0x00017827
		public void SetSheetName(int sheetIx, string name)
		{
			if (this.workbook.ContainsSheetName(name, sheetIx))
			{
				throw new ArgumentException("The workbook already contains a sheet with this name");
			}
			this.ValidateSheetIndex(sheetIx);
			this.workbook.SetSheetName(sheetIx, name);
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x00019657 File Offset: 0x00017857
		public string GetSheetName(int sheetIx)
		{
			this.ValidateSheetIndex(sheetIx);
			return this.workbook.GetSheetName(sheetIx);
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x0001966C File Offset: 0x0001786C
		public bool IsSheetHidden(int sheetIx)
		{
			this.ValidateSheetIndex(sheetIx);
			return this.workbook.IsSheetHidden(sheetIx);
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x00019681 File Offset: 0x00017881
		public bool IsSheetVeryHidden(int sheetIx)
		{
			this.ValidateSheetIndex(sheetIx);
			return this.workbook.IsSheetVeryHidden(sheetIx);
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00019696 File Offset: 0x00017896
		public void SetSheetHidden(int sheetIx, bool hidden)
		{
			this.ValidateSheetIndex(sheetIx);
			this.workbook.SetSheetHidden(sheetIx, hidden);
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x000196AC File Offset: 0x000178AC
		public void SetSheetHidden(int sheetIx, int hidden)
		{
			this.ValidateSheetIndex(sheetIx);
			this.workbook.SetSheetHidden(sheetIx, hidden);
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x000196C4 File Offset: 0x000178C4
		public int GetSheetIndex(string name)
		{
			return this.workbook.GetSheetIndex(name);
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x000196E0 File Offset: 0x000178E0
		public int GetSheetIndex(Sheet sheet)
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

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00019715 File Offset: 0x00017915
		public int GetExternalSheetIndex(int internalSheetIndex)
		{
			return this.workbook.CheckExternSheet(internalSheetIndex);
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00019724 File Offset: 0x00017924
		public Sheet CreateSheet()
		{
			HSSFSheet hssfsheet = new HSSFSheet(this);
			this._sheets.Add(hssfsheet);
			this.workbook.SetSheetName(this._sheets.Count - 1, "Sheet" + (this._sheets.Count - 1));
			bool flag = this._sheets.Count == 1;
			hssfsheet.IsSelected = flag;
			hssfsheet.IsActive = flag;
			return hssfsheet;
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x00019798 File Offset: 0x00017998
		public Sheet CloneSheet(int sheetIndex)
		{
			this.ValidateSheetIndex(sheetIndex);
			HSSFSheet hssfsheet = this._sheets[sheetIndex];
			string sheetName = this.workbook.GetSheetName(sheetIndex);
			HSSFSheet hssfsheet2 = hssfsheet.CloneSheet(this);
			hssfsheet2.IsSelected = false;
			hssfsheet2.IsActive = false;
			string uniqueSheetName = this.GetUniqueSheetName(sheetName);
			int count = this._sheets.Count;
			this._sheets.Add(hssfsheet2);
			this.workbook.SetSheetName(count, uniqueSheetName);
			int num = this.FindExistingBuiltinNameRecordIdx(sheetIndex, 13);
			if (num >= 0)
			{
				NameRecord nameRecord = this.workbook.GetNameRecord(num);
				int externSheetIndex = this.workbook.CheckExternSheet(count);
				Ptg[] nameDefinition = nameRecord.NameDefinition;
				for (int i = 0; i < nameDefinition.Length; i++)
				{
					Ptg ptg = nameDefinition[i];
					if (ptg is Area3DPtg)
					{
						Area3DPtg area3DPtg = (Area3DPtg)ptg;
						area3DPtg.ExternSheetIndex = externSheetIndex;
					}
					else if (ptg is Ref3DPtg)
					{
						Ref3DPtg ref3DPtg = (Ref3DPtg)ptg;
						ref3DPtg.ExternSheetIndex = externSheetIndex;
					}
					nameDefinition[i] = ptg;
				}
				NameRecord nameRecord2 = this.workbook.CreateBuiltInName(13, count + 1);
				nameRecord2.NameDefinition = nameDefinition;
				nameRecord2.IsHiddenName = true;
				HSSFName item = new HSSFName(this, nameRecord2);
				this.names.Add(item);
				this.workbook.CloneDrawings(hssfsheet2.Sheet);
			}
			return hssfsheet2;
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x000198EC File Offset: 0x00017AEC
		private string GetUniqueSheetName(string srcName)
		{
			int num = 2;
			string text = srcName;
			int num2 = srcName.LastIndexOf('(');
			if (num2 > 0 && srcName.EndsWith(")"))
			{
				string text2 = srcName.Substring(num2 + 1, srcName.Length - num2 - 2);
				try
				{
					num = int.Parse(text2.Trim());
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
				string text3 = num++.ToString();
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

		// Token: 0x06000AF7 RID: 2807 RVA: 0x000199D0 File Offset: 0x00017BD0
		public Sheet CreateSheet(string sheetname)
		{
			if (this.workbook.ContainsSheetName(sheetname, this._sheets.Count))
			{
				throw new ArgumentException("The workbook already contains a sheet of this name");
			}
			HSSFSheet hssfsheet = new HSSFSheet(this);
			this._sheets.Add(hssfsheet);
			this.workbook.SetSheetName(this._sheets.Count - 1, sheetname);
			bool flag = this._sheets.Count == 1;
			hssfsheet.IsSelected = flag;
			hssfsheet.IsActive = flag;
			return hssfsheet;
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x00019A4B File Offset: 0x00017C4B
		public int NumberOfSheets
		{
			get
			{
				return this._sheets.Count;
			}
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00019A58 File Offset: 0x00017C58
		private List<HSSFSheet> GetSheets()
		{
			return this._sheets;
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x00019A60 File Offset: 0x00017C60
		public Sheet GetSheetAt(int index)
		{
			return this._sheets[index];
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00019A70 File Offset: 0x00017C70
		public Sheet GetSheet(string name)
		{
			HSSFSheet result = null;
			for (int i = 0; i < this._sheets.Count; i++)
			{
				string sheetName = this.workbook.GetSheetName(i);
				if (sheetName.Equals(name, StringComparison.InvariantCultureIgnoreCase))
				{
					result = this._sheets[i];
				}
			}
			return result;
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00019ABC File Offset: 0x00017CBC
		public void RemoveSheetAt(int index)
		{
			this.ValidateSheetIndex(index);
			bool isActive = this.GetSheetAt(index).IsActive;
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
			if (isActive)
			{
				this.ActiveSheetIndex = num;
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
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x00019B5C File Offset: 0x00017D5C
		// (set) Token: 0x06000AFE RID: 2814 RVA: 0x00019B80 File Offset: 0x00017D80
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

		// Token: 0x06000AFF RID: 2815 RVA: 0x00019BA8 File Offset: 0x00017DA8
		public void SetRepeatingRowsAndColumns(int sheetIndex, int startColumn, int endColumn, int startRow, int endRow)
		{
			if (startColumn == -1 && endColumn != -1)
			{
				throw new ArgumentException("Invalid column range specification");
			}
			if (startRow == -1 && endRow != -1)
			{
				throw new ArgumentException("Invalid row range specification");
			}
			if (startColumn < -1 || startColumn >= 255)
			{
				throw new ArgumentException("Invalid column range specification");
			}
			if (endColumn < -1 || endColumn >= 255)
			{
				throw new ArgumentException("Invalid column range specification");
			}
			if (startRow < -1 || startRow > 65535)
			{
				throw new ArgumentException("Invalid row range specification");
			}
			if (endRow < -1 || endRow > 65535)
			{
				throw new ArgumentException("Invalid row range specification");
			}
			if (startColumn > endColumn)
			{
				throw new ArgumentException("Invalid column range specification");
			}
			if (startRow > endRow)
			{
				throw new ArgumentException("Invalid row range specification");
			}
			HSSFSheet hssfsheet = (HSSFSheet)this.GetSheetAt(sheetIndex);
			int externalSheetIndex = this.Workbook.CheckExternSheet(sheetIndex);
			bool flag = startColumn != -1 && endColumn != -1 && startRow != -1 && endRow != -1;
			bool flag2 = startColumn == -1 && endColumn == -1 && startRow == -1 && endRow == -1;
			int num = this.FindExistingBuiltinNameRecordIdx(sheetIndex, 7);
			if (flag2)
			{
				if (num >= 0)
				{
					this.workbook.RemoveName(num);
				}
				return;
			}
			NameRecord nameRecord;
			bool flag3;
			if (num < 0)
			{
				nameRecord = this.workbook.CreateBuiltInName(7, sheetIndex + 1);
				flag3 = true;
			}
			else
			{
				nameRecord = this.workbook.GetNameRecord(num);
				flag3 = false;
			}
			ArrayList arrayList = new ArrayList();
			if (flag)
			{
				int subExprLen = 23;
				arrayList.Add(new MemFuncPtg(subExprLen));
			}
			if (startColumn >= 0)
			{
				Area3DPtg value = new Area3DPtg(0, 65535, startColumn, endColumn, false, false, false, false, externalSheetIndex);
				arrayList.Add(value);
			}
			if (startRow >= 0)
			{
				Area3DPtg value2 = new Area3DPtg(startRow, endRow, 0, 255, false, false, false, false, externalSheetIndex);
				arrayList.Add(value2);
			}
			if (flag)
			{
				arrayList.Add(UnionPtg.instance);
			}
			Ptg[] nameDefinition = (Ptg[])arrayList.ToArray(typeof(Ptg));
			nameRecord.NameDefinition = nameDefinition;
			if (flag3)
			{
				HSSFName item = new HSSFName(this, nameRecord);
				this.names.Add(item);
			}
			PrintSetup printSetup = hssfsheet.PrintSetup;
			printSetup.ValidSettings = false;
			hssfsheet.IsActive = true;
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x00019DC0 File Offset: 0x00017FC0
		private int FindExistingBuiltinNameRecordIdx(int sheetIndex, byte builtinCode)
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

		// Token: 0x06000B01 RID: 2817 RVA: 0x00019E1D File Offset: 0x0001801D
		private bool IsRowColHeaderRecord(NameRecord r)
		{
			return r.OptionFlag == 32 && string.Concat('\a').Equals(r.NameText);
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x00019E44 File Offset: 0x00018044
		public Font CreateFont()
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

		// Token: 0x06000B03 RID: 2819 RVA: 0x00019E8C File Offset: 0x0001808C
		public Font FindFont(short boldWeight, short color, short fontHeight, string name, bool italic, bool strikeout, short typeOffset, byte Underline)
		{
			for (short num = 0; num <= this.NumberOfFonts; num += 1)
			{
				if (num != 4)
				{
					Font fontAt = this.GetFontAt(num);
					if (fontAt.Boldweight == boldWeight && fontAt.Color == color && fontAt.FontHeight == fontHeight && fontAt.FontName.Equals(name) && fontAt.IsItalic == italic && fontAt.IsStrikeout == strikeout && fontAt.TypeOffset == typeOffset && fontAt.Underline == Underline)
					{
						return fontAt;
					}
				}
			}
			return null;
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000B04 RID: 2820 RVA: 0x00019F0C File Offset: 0x0001810C
		public short NumberOfFonts
		{
			get
			{
				return (short)this.workbook.NumberOfFontRecords;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000B05 RID: 2821 RVA: 0x00019F1A File Offset: 0x0001811A
		// (set) Token: 0x06000B06 RID: 2822 RVA: 0x00019F2C File Offset: 0x0001812C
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

		// Token: 0x06000B07 RID: 2823 RVA: 0x00019F40 File Offset: 0x00018140
		public Font GetFontAt(short idx)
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

		// Token: 0x06000B08 RID: 2824 RVA: 0x00019FB2 File Offset: 0x000181B2
		public void ResetFontCache()
		{
			this.fonts = new Hashtable();
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x00019FC0 File Offset: 0x000181C0
		public CellStyle CreateCellStyle()
		{
			ExtendedFormatRecord rec = this.workbook.CreateCellXF();
			short index = this.NumCellStyles - 1;
			return new HSSFCellStyle(index, rec, this);
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000B0A RID: 2826 RVA: 0x00019FED File Offset: 0x000181ED
		public short NumCellStyles
		{
			get
			{
				return (short)this.workbook.NumExFormats;
			}
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x00019FFC File Offset: 0x000181FC
		public CellStyle GetCellStyleAt(short idx)
		{
			ExtendedFormatRecord exFormatAt = this.workbook.GetExFormatAt((int)idx);
			return new HSSFCellStyle(idx, exFormatAt, this);
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0001A020 File Offset: 0x00018220
		public override void Write(Stream stream)
		{
			byte[] bytes = this.GetBytes();
			POIFSFileSystem poifsfileSystem = new POIFSFileSystem();
			List<string> list = new List<string>(1);
			MemoryStream memoryStream = new MemoryStream(bytes);
			poifsfileSystem.CreateDocument(memoryStream, "Workbook");
			base.WriteProperties(poifsfileSystem, list);
			if (this.preserveNodes)
			{
				list.Add("Workbook");
				list.Add("WORKBOOK");
				base.CopyNodes(this.filesystem, poifsfileSystem, list);
			}
			poifsfileSystem.WriteFileSystem(stream);
			poifsfileSystem.Dispose();
			memoryStream.Dispose();
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0001A0A0 File Offset: 0x000182A0
		public byte[] GetBytes()
		{
			List<HSSFSheet> sheets = this.GetSheets();
			int count = sheets.Count;
			for (int i = 0; i < count; i++)
			{
				sheets[i].Sheet.Preserialize();
			}
			int num = this.workbook.Size;
			HSSFWorkbook.SheetRecordCollector[] array = new HSSFWorkbook.SheetRecordCollector[count];
			for (int j = 0; j < count; j++)
			{
				this.workbook.SetSheetBof(j, num);
				HSSFWorkbook.SheetRecordCollector sheetRecordCollector = new HSSFWorkbook.SheetRecordCollector();
				sheets[j].Sheet.VisitContainedRecords(sheetRecordCollector, num);
				num += sheetRecordCollector.TotalSize;
				array[j] = sheetRecordCollector;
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

		// Token: 0x06000B0E RID: 2830 RVA: 0x0001A1F3 File Offset: 0x000183F3
		[Obsolete("Do not call this method from your applications. Use the methods available in the HSSFRow to Add string HSSFCells")]
		public int AddSSTString(string str)
		{
			return this.workbook.AddSSTString(new UnicodeString(str));
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0001A206 File Offset: 0x00018406
		[Obsolete("Do not call this method from your applications. Use the methods available in the HSSFRow to Get string HSSFCells")]
		public string GetSSTString(int index)
		{
			return this.workbook.GetSSTString(index).String;
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000B10 RID: 2832 RVA: 0x0001A219 File Offset: 0x00018419
		public InternalWorkbook Workbook
		{
			get
			{
				return this.workbook;
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000B11 RID: 2833 RVA: 0x0001A224 File Offset: 0x00018424
		public int NumberOfNames
		{
			get
			{
				return this.names.Count;
			}
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0001A240 File Offset: 0x00018440
		public Name GetName(string name)
		{
			int nameIndex = this.GetNameIndex(name);
			if (nameIndex < 0)
			{
				return null;
			}
			return this.names[nameIndex];
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x0001A268 File Offset: 0x00018468
		public Name GetNameAt(int index)
		{
			return this.names[index];
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0001A284 File Offset: 0x00018484
		public string GetNameName(int index)
		{
			return this.GetNameAt(index).NameName;
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0001A29F File Offset: 0x0001849F
		public string ResolveNameXText(int reFindex, int definedNameIndex)
		{
			return this.workbook.ResolveNameXText(reFindex, definedNameIndex);
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0001A2B0 File Offset: 0x000184B0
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
			nameRecord.NameDefinition = HSSFFormulaParser.Parse(stringBuilder.ToString(), this, FormulaType.CELL, sheetIndex);
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0001A354 File Offset: 0x00018554
		public void SetPrintArea(int sheetIndex, int startColumn, int endColumn, int startRow, int endRow)
		{
			CellReference cellReference = new CellReference(startRow, startColumn, true, true);
			string text = cellReference.FormatAsString();
			cellReference = new CellReference(endRow, endColumn, true, true);
			text = text + ":" + cellReference.FormatAsString();
			this.SetPrintArea(sheetIndex, text);
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x0001A398 File Offset: 0x00018598
		public string GetPrintArea(int sheetIndex)
		{
			NameRecord specificBuiltinRecord = this.workbook.GetSpecificBuiltinRecord(6, sheetIndex + 1);
			if (specificBuiltinRecord == null)
			{
				return null;
			}
			return HSSFFormulaParser.ToFormulaString(this, specificBuiltinRecord.NameDefinition);
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x0001A3C6 File Offset: 0x000185C6
		public void RemovePrintArea(int sheetIndex)
		{
			this.Workbook.RemoveBuiltinRecord(6, sheetIndex + 1);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0001A3D8 File Offset: 0x000185D8
		public Name CreateName()
		{
			NameRecord name = this.workbook.CreateName();
			HSSFName hssfname = new HSSFName(this, name);
			this.names.Add(hssfname);
			return hssfname;
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0001A408 File Offset: 0x00018608
		public int GetNameIndex(string name)
		{
			int result = -1;
			for (int i = 0; i < this.names.Count; i++)
			{
				string nameName = this.GetNameName(i);
				if (nameName.Equals(name, StringComparison.InvariantCultureIgnoreCase))
				{
					result = i;
					break;
				}
			}
			return result;
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0001A444 File Offset: 0x00018644
		public void RemoveName(int index)
		{
			this.names.RemoveAt(index);
			this.workbook.RemoveName(index);
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0001A45E File Offset: 0x0001865E
		public DataFormat CreateDataFormat()
		{
			if (this.formatter == null)
			{
				this.formatter = new HSSFDataFormat(this.workbook);
			}
			return this.formatter;
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0001A480 File Offset: 0x00018680
		public void RemoveName(string name)
		{
			int nameIndex = this.GetNameIndex(name);
			this.RemoveName(nameIndex);
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x0001A49C File Offset: 0x0001869C
		public HSSFPalette GetCustomPalette()
		{
			return new HSSFPalette(this.workbook.CustomPalette);
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x0001A4B0 File Offset: 0x000186B0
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

		// Token: 0x06000B21 RID: 2849 RVA: 0x0001A514 File Offset: 0x00018714
		public int AddPicture(byte[] pictureData, PictureType format)
		{
			byte[] newUID = this.NewUID;
			EscherBitmapBlip escherBitmapBlip = new EscherBitmapBlip();
			escherBitmapBlip.RecordId = (short)(-4072 + format);
			switch (format)
			{
			case PictureType.EMF:
				escherBitmapBlip.Options = 15680;
				break;
			case PictureType.WMF:
				escherBitmapBlip.Options = 8544;
				break;
			case PictureType.PICT:
				escherBitmapBlip.Options = 21536;
				break;
			case PictureType.JPEG:
				escherBitmapBlip.Options = 18080;
				break;
			case PictureType.PNG:
				escherBitmapBlip.Options = 28160;
				break;
			case PictureType.DIB:
				escherBitmapBlip.Options = 31360;
				break;
			}
			escherBitmapBlip.UID = newUID;
			escherBitmapBlip.Marker = byte.MaxValue;
			escherBitmapBlip.PictureData = pictureData;
			EscherBSERecord escherBSERecord = new EscherBSERecord();
			escherBSERecord.RecordId = -4089;
			escherBSERecord.Options = (short)(PictureType.EMF | format << 4);
			escherBSERecord.BlipTypeMacOS = (byte)format;
			escherBSERecord.BlipTypeWin32 = (byte)format;
			escherBSERecord.UID = newUID;
			escherBSERecord.Tag = 255;
			escherBSERecord.Size = pictureData.Length + 25;
			escherBSERecord.Ref = 1;
			escherBSERecord.Offset = 0;
			escherBSERecord.BlipRecord = escherBitmapBlip;
			return this.workbook.AddBSERecord(escherBSERecord);
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0001A634 File Offset: 0x00018834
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

		// Token: 0x06000B23 RID: 2851 RVA: 0x0001A694 File Offset: 0x00018894
		public HSSFAutoFilter CreateAutoFilter(string formula)
		{
			if (string.IsNullOrEmpty(formula))
			{
				return null;
			}
			return new HSSFAutoFilter(formula, this);
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x0001A6B4 File Offset: 0x000188B4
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

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x0001A718 File Offset: 0x00018918
		public bool IsWriteProtected
		{
			get
			{
				return this.workbook.IsWriteProtected;
			}
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x0001A725 File Offset: 0x00018925
		public void WriteProtectWorkbook(string password, string username)
		{
			this.workbook.WriteProtectWorkbook(password, username);
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x0001A734 File Offset: 0x00018934
		public void UnwriteProtectWorkbook()
		{
			this.workbook.UnwriteProtectWorkbook();
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0001A744 File Offset: 0x00018944
		public IList GetAllEmbeddedObjects()
		{
			List<HSSFObjectData> list = new List<HSSFObjectData>();
			for (int i = 0; i < this.NumberOfSheets; i++)
			{
				this.GetAllEmbeddedObjects(((HSSFSheet)this.GetSheetAt(i)).Sheet.Records, list);
			}
			return list;
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0001A788 File Offset: 0x00018988
		private void GetAllEmbeddedObjects(IList records, IList objects)
		{
			foreach (object obj in records)
			{
				if (obj is ObjRecord)
				{
					foreach (object obj2 in ((ObjRecord)obj).GetSubRecords())
					{
						if (obj2 is EmbeddedObjectRefSubRecord)
						{
							objects.Add(new HSSFObjectData((ObjRecord)obj, this.filesystem));
						}
					}
				}
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000B2A RID: 2858 RVA: 0x0001A7F8 File Offset: 0x000189F8
		public byte[] NewUID
		{
			get
			{
				return new byte[16];
			}
		}

		// Token: 0x04000424 RID: 1060
		private const int MAX_ROW = 65535;

		// Token: 0x04000425 RID: 1061
		private const short MAX_COLUMN = 255;

		// Token: 0x04000426 RID: 1062
		public const int INITIAL_CAPACITY = 3;

		// Token: 0x04000427 RID: 1063
		public const byte ENCODING_COMPRESSED_UNICODE = 0;

		// Token: 0x04000428 RID: 1064
		public const byte ENCODING_UTF_16 = 1;

		// Token: 0x04000429 RID: 1065
		private InternalWorkbook workbook;

		// Token: 0x0400042A RID: 1066
		protected List<HSSFSheet> _sheets;

		// Token: 0x0400042B RID: 1067
		private List<HSSFName> names;

		// Token: 0x0400042C RID: 1068
		private bool preserveNodes;

		// Token: 0x0400042D RID: 1069
		private HSSFDataFormat formatter;

		// Token: 0x0400042E RID: 1070
		private Hashtable fonts;

		// Token: 0x0400042F RID: 1071
		private static string[] WORKBOOK_DIR_ENTRY_NAMES = new string[]
		{
			"Workbook",
			"WORKBOOK"
		};

		// Token: 0x04000430 RID: 1072
		private MissingCellPolicy missingCellPolicy;

		// Token: 0x02000134 RID: 308
		private class SheetRecordCollector : RecordVisitor, IDisposable
		{
			// Token: 0x06000B2C RID: 2860 RVA: 0x0001A83A File Offset: 0x00018A3A
			public SheetRecordCollector()
			{
				this._totalSize = 0;
				this._list = new ArrayList(128);
			}

			// Token: 0x17000362 RID: 866
			// (get) Token: 0x06000B2D RID: 2861 RVA: 0x0001A860 File Offset: 0x00018A60
			public int TotalSize
			{
				get
				{
					return this._totalSize;
				}
			}

			// Token: 0x06000B2E RID: 2862 RVA: 0x0001A868 File Offset: 0x00018A68
			public void VisitRecord(Record r)
			{
				if (r is IndexRecord)
				{
					this._idxIndexRecord = this._list.Count;
				}
				if (r is DefaultColWidthRecord)
				{
					IndexRecord indexRecord = this._list[this._idxIndexRecord] as IndexRecord;
					indexRecord.PosOfDefColWidthRecord = ((DefaultColWidthRecord)r).offsetForFilePointer;
				}
				this._list.Add(r);
				this._totalSize += r.RecordSize;
			}

			// Token: 0x06000B2F RID: 2863 RVA: 0x0001A8E0 File Offset: 0x00018AE0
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

			// Token: 0x06000B30 RID: 2864 RVA: 0x0001A927 File Offset: 0x00018B27
			public void Dispose()
			{
				this._list = null;
			}

			// Token: 0x04000431 RID: 1073
			private ArrayList _list;

			// Token: 0x04000432 RID: 1074
			private int _totalSize;

			// Token: 0x04000433 RID: 1075
			private int _idxIndexRecord = -1;
		}
	}
}
