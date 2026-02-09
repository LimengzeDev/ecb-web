using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using NPOI.HSSF.Record;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000187 RID: 391
	public class LinkTable
	{
		// Token: 0x06000BB4 RID: 2996 RVA: 0x0002D078 File Offset: 0x0002B278
		private static ExternSheetRecord ReadExtSheetRecord(RecordStream rs)
		{
			List<ExternSheetRecord> list = new List<ExternSheetRecord>(2);
			while (rs.PeekNextClass() == typeof(ExternSheetRecord))
			{
				list.Add((ExternSheetRecord)rs.GetNext());
			}
			int count = list.Count;
			if (count < 1)
			{
				throw new Exception("Expected an EXTERNSHEET record but got (" + rs.PeekNextClass().Name + ")");
			}
			if (count == 1)
			{
				return list[0];
			}
			ExternSheetRecord[] esrs = new ExternSheetRecord[count];
			esrs = list.ToArray();
			return ExternSheetRecord.Combine(esrs);
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0002D104 File Offset: 0x0002B304
		public LinkTable(List<Record> inputList, int startIndex, WorkbookRecordList workbookRecordList, Dictionary<string, NameCommentRecord> commentRecords)
		{
			this._workbookRecordList = workbookRecordList;
			RecordStream recordStream = new RecordStream(inputList, startIndex);
			ArrayList arrayList = new ArrayList();
			while (recordStream.PeekNextClass() == typeof(SupBookRecord))
			{
				arrayList.Add(new LinkTable.ExternalBookBlock(recordStream));
			}
			this._externalBookBlocks = (LinkTable.ExternalBookBlock[])arrayList.ToArray(typeof(LinkTable.ExternalBookBlock));
			arrayList.Clear();
			if (this._externalBookBlocks.Length > 0)
			{
				if (recordStream.PeekNextClass() != typeof(ExternSheetRecord))
				{
					this._externSheetRecord = null;
				}
				else
				{
					this._externSheetRecord = LinkTable.ReadExtSheetRecord(recordStream);
				}
			}
			else
			{
				this._externSheetRecord = null;
			}
			this._definedNames = new List<NameRecord>();
			for (;;)
			{
				Type left = recordStream.PeekNextClass();
				if (left == typeof(NameRecord))
				{
					NameRecord item = (NameRecord)recordStream.GetNext();
					this._definedNames.Add(item);
				}
				else
				{
					if (!(left == typeof(NameCommentRecord)))
					{
						break;
					}
					NameCommentRecord nameCommentRecord = (NameCommentRecord)recordStream.GetNext();
					commentRecords[nameCommentRecord.NameText] = nameCommentRecord;
				}
			}
			this._recordCount = recordStream.GetCountRead();
			for (int i = startIndex; i < startIndex + this._recordCount; i++)
			{
				this._workbookRecordList.Records.Add(inputList[i]);
			}
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x0002D260 File Offset: 0x0002B460
		public LinkTable(int numberOfSheets, WorkbookRecordList workbookRecordList)
		{
			this._workbookRecordList = workbookRecordList;
			this._definedNames = new List<NameRecord>();
			this._externalBookBlocks = new LinkTable.ExternalBookBlock[]
			{
				new LinkTable.ExternalBookBlock(numberOfSheets)
			};
			this._externSheetRecord = new ExternSheetRecord();
			this._recordCount = 2;
			SupBookRecord externalBookRecord = this._externalBookBlocks[0].GetExternalBookRecord();
			int num = this.FindFirstRecordLocBySid(140);
			if (num < 0)
			{
				throw new Exception("CountryRecord not found");
			}
			this._workbookRecordList.Add(num + 1, this._externSheetRecord);
			this._workbookRecordList.Add(num + 1, externalBookRecord);
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x0002D2FA File Offset: 0x0002B4FA
		public int RecordCount
		{
			get
			{
				return this._recordCount;
			}
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x0002D304 File Offset: 0x0002B504
		public NameRecord GetSpecificBuiltinRecord(byte builtInCode, int sheetNumber)
		{
			foreach (NameRecord nameRecord in this._definedNames)
			{
				if (nameRecord.BuiltInName == builtInCode && nameRecord.SheetNumber == sheetNumber)
				{
					return nameRecord;
				}
			}
			return null;
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x0002D348 File Offset: 0x0002B548
		public void RemoveBuiltinRecord(byte name, int sheetIndex)
		{
			NameRecord specificBuiltinRecord = this.GetSpecificBuiltinRecord(name, sheetIndex);
			if (specificBuiltinRecord != null)
			{
				this._definedNames.Remove(specificBuiltinRecord);
			}
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0002D36E File Offset: 0x0002B56E
		public int GetFirstInternalSheetIndexForExtIndex(int extRefIndex)
		{
			if (extRefIndex >= this._externSheetRecord.NumOfRefs || extRefIndex < 0)
			{
				return -1;
			}
			return this._externSheetRecord.GetFirstSheetIndexFromRefIndex(extRefIndex);
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0002D390 File Offset: 0x0002B590
		public int GetLastInternalSheetIndexForExtIndex(int extRefIndex)
		{
			if (extRefIndex >= this._externSheetRecord.NumOfRefs || extRefIndex < 0)
			{
				return -1;
			}
			return this._externSheetRecord.GetLastSheetIndexFromRefIndex(extRefIndex);
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0002D3B2 File Offset: 0x0002B5B2
		[Obsolete]
		public void UpdateIndexToInternalSheet(int extRefIndex, int offset)
		{
			this._externSheetRecord.AdjustIndex(extRefIndex, offset);
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0002D3C1 File Offset: 0x0002B5C1
		public void RemoveSheet(int sheetIdx)
		{
			this._externSheetRecord.RemoveSheet(sheetIdx);
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000BBE RID: 3006 RVA: 0x0002D3CF File Offset: 0x0002B5CF
		public int NumNames
		{
			get
			{
				return this._definedNames.Count;
			}
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x0002D3DC File Offset: 0x0002B5DC
		private int ExtendExternalBookBlocks(LinkTable.ExternalBookBlock newBlock)
		{
			LinkTable.ExternalBookBlock[] array = new LinkTable.ExternalBookBlock[this._externalBookBlocks.Length + 1];
			Array.Copy(this._externalBookBlocks, 0, array, 0, this._externalBookBlocks.Length);
			array[array.Length - 1] = newBlock;
			this._externalBookBlocks = array;
			return this._externalBookBlocks.Length - 1;
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0002D428 File Offset: 0x0002B628
		private int FindRefIndexFromExtBookIndex(int extBookIndex)
		{
			return this._externSheetRecord.FindRefIndexFromExtBookIndex(extBookIndex);
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0002D438 File Offset: 0x0002B638
		public NameXPtg GetNameXPtg(string name, int sheetRefIndex)
		{
			for (int i = 0; i < this._externalBookBlocks.Length; i++)
			{
				int indexOfName = this._externalBookBlocks[i].GetIndexOfName(name);
				if (indexOfName >= 0)
				{
					int num = this.FindRefIndexFromExtBookIndex(i);
					if (num >= 0 && (sheetRefIndex == -1 || num == sheetRefIndex))
					{
						return new NameXPtg(num, indexOfName);
					}
				}
			}
			return null;
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0002D488 File Offset: 0x0002B688
		public NameRecord GetNameRecord(int index)
		{
			return this._definedNames[index];
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x0002D498 File Offset: 0x0002B698
		public void AddName(NameRecord name)
		{
			this._definedNames.Add(name);
			int num = this.FindFirstRecordLocBySid(23);
			if (num == -1)
			{
				num = this.FindFirstRecordLocBySid(430);
			}
			if (num == -1)
			{
				num = this.FindFirstRecordLocBySid(140);
			}
			int count = this._definedNames.Count;
			this._workbookRecordList.Add(num + count, name);
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0002D4F8 File Offset: 0x0002B6F8
		public NameXPtg AddNameXPtg(string name)
		{
			int externalBookIndex = -1;
			LinkTable.ExternalBookBlock externalBookBlock = null;
			for (int i = 0; i < this._externalBookBlocks.Length; i++)
			{
				SupBookRecord externalBookRecord = this._externalBookBlocks[i].GetExternalBookRecord();
				if (externalBookRecord.IsAddInFunctions)
				{
					externalBookBlock = this._externalBookBlocks[i];
					externalBookIndex = i;
					break;
				}
			}
			if (externalBookBlock == null)
			{
				externalBookBlock = new LinkTable.ExternalBookBlock();
				externalBookIndex = this.ExtendExternalBookBlocks(externalBookBlock);
				int pos = this.FindFirstRecordLocBySid(23);
				this._workbookRecordList.Add(pos, externalBookBlock.GetExternalBookRecord());
				this._externSheetRecord.AddRef(this._externalBookBlocks.Length - 1, -2, -2);
			}
			ExternalNameRecord externalNameRecord = new ExternalNameRecord();
			externalNameRecord.Text = name;
			externalNameRecord.SetParsedExpression(new Ptg[]
			{
				ErrPtg.REF_INVALID
			});
			int nameIndex = externalBookBlock.AddExternalName(externalNameRecord);
			int num = 0;
			foreach (object obj in this._workbookRecordList)
			{
				Record record = (Record)obj;
				if (record is SupBookRecord && ((SupBookRecord)record).IsAddInFunctions)
				{
					break;
				}
				num++;
			}
			int numberOfNames = externalBookBlock.NumberOfNames;
			this._workbookRecordList.Add(num + numberOfNames, externalNameRecord);
			int num2 = -2;
			int refIxForSheet = this._externSheetRecord.GetRefIxForSheet(externalBookIndex, num2, num2);
			return new NameXPtg(refIxForSheet, nameIndex);
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0002D639 File Offset: 0x0002B839
		public void RemoveName(int namenum)
		{
			this._definedNames.RemoveAt(namenum);
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0002D648 File Offset: 0x0002B848
		private static int GetSheetIndex(string[] sheetNames, string sheetName)
		{
			for (int i = 0; i < sheetNames.Length; i++)
			{
				if (sheetNames[i].Equals(sheetName))
				{
					return i;
				}
			}
			throw new InvalidOperationException("External workbook does not contain sheet '" + sheetName + "'");
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0002D688 File Offset: 0x0002B888
		private int GetExternalWorkbookIndex(string workbookName)
		{
			for (int i = 0; i < this._externalBookBlocks.Length; i++)
			{
				SupBookRecord externalBookRecord = this._externalBookBlocks[i].GetExternalBookRecord();
				if (externalBookRecord.IsExternalReferences && workbookName.Equals(externalBookRecord.URL))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0002D6D0 File Offset: 0x0002B8D0
		public int LinkExternalWorkbook(string name, IWorkbook externalWorkbook)
		{
			int num = this.GetExternalWorkbookIndex(name);
			if (num != -1)
			{
				return num;
			}
			string[] array = new string[externalWorkbook.NumberOfSheets];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = externalWorkbook.GetSheetName(i);
			}
			string url = "\0" + name;
			LinkTable.ExternalBookBlock externalBookBlock = new LinkTable.ExternalBookBlock(url, array);
			num = this.ExtendExternalBookBlocks(externalBookBlock);
			int num2 = this.FindFirstRecordLocBySid(23);
			if (num2 == -1)
			{
				num2 = this._workbookRecordList.Count;
			}
			this._workbookRecordList.Add(num2, externalBookBlock.GetExternalBookRecord());
			for (int j = 0; j < array.Length; j++)
			{
				this._externSheetRecord.AddRef(num, j, j);
			}
			return num;
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0002D784 File Offset: 0x0002B984
		public int GetExternalSheetIndex(string workbookName, string firstSheetName, string lastSheetName)
		{
			int externalWorkbookIndex = this.GetExternalWorkbookIndex(workbookName);
			if (externalWorkbookIndex == -1)
			{
				throw new RuntimeException("No external workbook with name '" + workbookName + "'");
			}
			SupBookRecord externalBookRecord = this._externalBookBlocks[externalWorkbookIndex].GetExternalBookRecord();
			int sheetIndex = LinkTable.GetSheetIndex(externalBookRecord.SheetNames, firstSheetName);
			int sheetIndex2 = LinkTable.GetSheetIndex(externalBookRecord.SheetNames, lastSheetName);
			int num = this._externSheetRecord.GetRefIxForSheet(externalWorkbookIndex, sheetIndex, sheetIndex2);
			if (num < 0)
			{
				num = this._externSheetRecord.AddRef(externalWorkbookIndex, sheetIndex, sheetIndex2);
			}
			return num;
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x0002D804 File Offset: 0x0002BA04
		public string[] GetExternalBookAndSheetName(int extRefIndex)
		{
			int extbookIndexFromRefIndex = this._externSheetRecord.GetExtbookIndexFromRefIndex(extRefIndex);
			SupBookRecord externalBookRecord = this._externalBookBlocks[extbookIndexFromRefIndex].GetExternalBookRecord();
			if (!externalBookRecord.IsExternalReferences)
			{
				return null;
			}
			int firstSheetIndexFromRefIndex = this._externSheetRecord.GetFirstSheetIndexFromRefIndex(extRefIndex);
			int lastSheetIndexFromRefIndex = this._externSheetRecord.GetLastSheetIndexFromRefIndex(extRefIndex);
			string text = null;
			string text2 = null;
			if (firstSheetIndexFromRefIndex >= 0)
			{
				text = externalBookRecord.SheetNames[firstSheetIndexFromRefIndex];
			}
			if (lastSheetIndexFromRefIndex >= 0)
			{
				text2 = externalBookRecord.SheetNames[lastSheetIndexFromRefIndex];
			}
			if (firstSheetIndexFromRefIndex == lastSheetIndexFromRefIndex)
			{
				return new string[]
				{
					externalBookRecord.URL,
					text
				};
			}
			return new string[]
			{
				externalBookRecord.URL,
				text,
				text2
			};
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x0002D8B1 File Offset: 0x0002BAB1
		public int CheckExternSheet(int sheetIndex)
		{
			return this.CheckExternSheet(sheetIndex, sheetIndex);
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x0002D8BC File Offset: 0x0002BABC
		public int CheckExternSheet(int firstSheetIndex, int lastSheetIndex)
		{
			int num = -1;
			for (int i = 0; i < this._externalBookBlocks.Length; i++)
			{
				SupBookRecord externalBookRecord = this._externalBookBlocks[i].GetExternalBookRecord();
				if (externalBookRecord.IsInternalReferences)
				{
					num = i;
					break;
				}
			}
			if (num < 0)
			{
				throw new InvalidOperationException("Could not find 'internal references' EXTERNALBOOK");
			}
			int refIxForSheet = this._externSheetRecord.GetRefIxForSheet(num, firstSheetIndex, lastSheetIndex);
			if (refIxForSheet >= 0)
			{
				return refIxForSheet;
			}
			return this._externSheetRecord.AddRef(num, firstSheetIndex, lastSheetIndex);
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0002D92C File Offset: 0x0002BB2C
		private int FindFirstRecordLocBySid(short sid)
		{
			int num = 0;
			foreach (Record record in this._workbookRecordList)
			{
				if (record.Sid == sid)
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x0002D968 File Offset: 0x0002BB68
		public string ResolveNameXText(int refIndex, int definedNameIndex, InternalWorkbook workbook)
		{
			int extbookIndexFromRefIndex = this._externSheetRecord.GetExtbookIndexFromRefIndex(refIndex);
			int firstSheetIndexFromRefIndex = this._externSheetRecord.GetFirstSheetIndexFromRefIndex(refIndex);
			if (firstSheetIndexFromRefIndex == -1)
			{
				throw new RuntimeException("Referenced sheet could not be found");
			}
			LinkTable.ExternalBookBlock externalBookBlock = this._externalBookBlocks[extbookIndexFromRefIndex];
			if (externalBookBlock._externalNameRecords.Length > definedNameIndex)
			{
				return this._externalBookBlocks[extbookIndexFromRefIndex].GetNameText(definedNameIndex);
			}
			if (firstSheetIndexFromRefIndex == -2)
			{
				NameRecord nameRecord = this.GetNameRecord(definedNameIndex);
				int sheetNumber = nameRecord.SheetNumber;
				StringBuilder stringBuilder = new StringBuilder();
				if (sheetNumber > 0)
				{
					string sheetName = workbook.GetSheetName(sheetNumber - 1);
					SheetNameFormatter.AppendFormat(stringBuilder, sheetName);
					stringBuilder.Append("!");
				}
				stringBuilder.Append(nameRecord.NameText);
				return stringBuilder.ToString();
			}
			throw new IndexOutOfRangeException(string.Concat(new object[]
			{
				"Ext Book Index relative but beyond the supported length, was ",
				extbookIndexFromRefIndex,
				" but maximum is ",
				this._externalBookBlocks.Length
			}));
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x0002DA5C File Offset: 0x0002BC5C
		public int ResolveNameXIx(int refIndex, int definedNameIndex)
		{
			int extbookIndexFromRefIndex = this._externSheetRecord.GetExtbookIndexFromRefIndex(refIndex);
			return this._externalBookBlocks[extbookIndexFromRefIndex].GetNameIx(definedNameIndex);
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x0002DA84 File Offset: 0x0002BC84
		public bool ChangeExternalReference(string oldUrl, string newUrl)
		{
			foreach (LinkTable.ExternalBookBlock externalBookBlock in this._externalBookBlocks)
			{
				SupBookRecord externalBookRecord = externalBookBlock.GetExternalBookRecord();
				if (externalBookRecord.IsExternalReferences && externalBookRecord.URL.Equals(oldUrl))
				{
					externalBookRecord.URL = newUrl;
					return true;
				}
			}
			return false;
		}

		// Token: 0x040007BE RID: 1982
		private LinkTable.ExternalBookBlock[] _externalBookBlocks;

		// Token: 0x040007BF RID: 1983
		private ExternSheetRecord _externSheetRecord;

		// Token: 0x040007C0 RID: 1984
		private List<NameRecord> _definedNames;

		// Token: 0x040007C1 RID: 1985
		private int _recordCount;

		// Token: 0x040007C2 RID: 1986
		private WorkbookRecordList _workbookRecordList;

		// Token: 0x02000188 RID: 392
		private class CRNBlock
		{
			// Token: 0x06000BD1 RID: 3025 RVA: 0x0002DADC File Offset: 0x0002BCDC
			public CRNBlock(RecordStream rs)
			{
				this._countRecord = (CRNCountRecord)rs.GetNext();
				int numberOfCRNs = this._countRecord.NumberOfCRNs;
				CRNRecord[] array = new CRNRecord[numberOfCRNs];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = (CRNRecord)rs.GetNext();
				}
				this._crns = array;
			}

			// Token: 0x06000BD2 RID: 3026 RVA: 0x0002DB36 File Offset: 0x0002BD36
			public CRNRecord[] GetCrns()
			{
				return (CRNRecord[])this._crns.Clone();
			}

			// Token: 0x040007C3 RID: 1987
			private CRNCountRecord _countRecord;

			// Token: 0x040007C4 RID: 1988
			private CRNRecord[] _crns;
		}

		// Token: 0x02000189 RID: 393
		private class ExternalBookBlock
		{
			// Token: 0x06000BD3 RID: 3027 RVA: 0x0002DB48 File Offset: 0x0002BD48
			public ExternalBookBlock()
			{
				this._externalBookRecord = SupBookRecord.CreateAddInFunctions();
				this._externalNameRecords = new ExternalNameRecord[0];
				this._crnBlocks = new LinkTable.CRNBlock[0];
			}

			// Token: 0x06000BD4 RID: 3028 RVA: 0x0002DB74 File Offset: 0x0002BD74
			public ExternalBookBlock(RecordStream rs)
			{
				this._externalBookRecord = (SupBookRecord)rs.GetNext();
				ArrayList arrayList = new ArrayList();
				while (rs.PeekNextClass() == typeof(ExternalNameRecord))
				{
					arrayList.Add(rs.GetNext());
				}
				this._externalNameRecords = (ExternalNameRecord[])arrayList.ToArray(typeof(ExternalNameRecord));
				arrayList.Clear();
				while (rs.PeekNextClass() == typeof(CRNCountRecord))
				{
					arrayList.Add(new LinkTable.CRNBlock(rs));
				}
				this._crnBlocks = (LinkTable.CRNBlock[])arrayList.ToArray(typeof(LinkTable.CRNBlock));
			}

			// Token: 0x06000BD5 RID: 3029 RVA: 0x0002DC26 File Offset: 0x0002BE26
			public ExternalBookBlock(string url, string[] sheetNames)
			{
				this._externalBookRecord = SupBookRecord.CreateExternalReferences(url, sheetNames);
				this._crnBlocks = new LinkTable.CRNBlock[0];
			}

			// Token: 0x06000BD6 RID: 3030 RVA: 0x0002DC47 File Offset: 0x0002BE47
			public ExternalBookBlock(int numberOfSheets)
			{
				this._externalBookRecord = SupBookRecord.CreateInternalReferences((short)numberOfSheets);
				this._externalNameRecords = new ExternalNameRecord[0];
				this._crnBlocks = new LinkTable.CRNBlock[0];
			}

			// Token: 0x1700033E RID: 830
			// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x0002DC74 File Offset: 0x0002BE74
			public int NumberOfNames
			{
				get
				{
					return this._externalNameRecords.Length;
				}
			}

			// Token: 0x06000BD8 RID: 3032 RVA: 0x0002DC80 File Offset: 0x0002BE80
			public int AddExternalName(ExternalNameRecord rec)
			{
				ExternalNameRecord[] array = new ExternalNameRecord[this._externalNameRecords.Length + 1];
				Array.Copy(this._externalNameRecords, 0, array, 0, this._externalNameRecords.Length);
				array[array.Length - 1] = rec;
				this._externalNameRecords = array;
				return this._externalNameRecords.Length - 1;
			}

			// Token: 0x06000BD9 RID: 3033 RVA: 0x0002DCCC File Offset: 0x0002BECC
			public SupBookRecord GetExternalBookRecord()
			{
				return this._externalBookRecord;
			}

			// Token: 0x06000BDA RID: 3034 RVA: 0x0002DCD4 File Offset: 0x0002BED4
			public string GetNameText(int definedNameIndex)
			{
				return this._externalNameRecords[definedNameIndex].Text;
			}

			// Token: 0x06000BDB RID: 3035 RVA: 0x0002DCE4 File Offset: 0x0002BEE4
			public int GetIndexOfName(string name)
			{
				for (int i = 0; i < this._externalNameRecords.Length; i++)
				{
					if (this._externalNameRecords[i].Text.Equals(name, StringComparison.OrdinalIgnoreCase))
					{
						return i;
					}
				}
				return -1;
			}

			// Token: 0x06000BDC RID: 3036 RVA: 0x0002DD1D File Offset: 0x0002BF1D
			public int GetNameIx(int definedNameIndex)
			{
				return (int)this._externalNameRecords[definedNameIndex].Ix;
			}

			// Token: 0x040007C5 RID: 1989
			private SupBookRecord _externalBookRecord;

			// Token: 0x040007C6 RID: 1990
			internal ExternalNameRecord[] _externalNameRecords;

			// Token: 0x040007C7 RID: 1991
			private LinkTable.CRNBlock[] _crnBlocks;
		}
	}
}
