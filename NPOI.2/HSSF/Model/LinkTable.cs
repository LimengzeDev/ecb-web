using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Formula;

namespace NPOI.HSSF.Model
{
	// Token: 0x02000278 RID: 632
	internal class LinkTable : IDisposable
	{
		// Token: 0x060016E4 RID: 5860 RVA: 0x0003E296 File Offset: 0x0003C496
		public void Dispose()
		{
			if (this._workbookRecordList != null)
			{
				this._workbookRecordList.Dispose();
			}
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x0003E2AC File Offset: 0x0003C4AC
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

		// Token: 0x060016E6 RID: 5862 RVA: 0x0003E330 File Offset: 0x0003C530
		public LinkTable(List<Record> inputList, int startIndex, WorkbookRecordList workbookRecordList)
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
			while (recordStream.PeekNextClass() == typeof(NameRecord))
			{
				NameRecord item = (NameRecord)recordStream.GetNext();
				this._definedNames.Add(item);
			}
			this._recordCount = recordStream.GetCountRead();
			for (int i = startIndex; i < startIndex + this._recordCount; i++)
			{
				this._workbookRecordList.Records.Add(inputList[i]);
			}
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x0003E444 File Offset: 0x0003C644
		public LinkTable(short numberOfSheets, WorkbookRecordList workbookRecordList)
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

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x060016E8 RID: 5864 RVA: 0x0003E4DE File Offset: 0x0003C6DE
		public int RecordCount
		{
			get
			{
				return this._recordCount;
			}
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x0003E4E8 File Offset: 0x0003C6E8
		public NameRecord GetSpecificBuiltinRecord(byte builtInCode, int sheetNumber)
		{
			foreach (object obj in this._definedNames)
			{
				NameRecord nameRecord = (NameRecord)obj;
				if (nameRecord.BuiltInName == builtInCode && nameRecord.SheetNumber == sheetNumber)
				{
					return nameRecord;
				}
			}
			return null;
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x0003E534 File Offset: 0x0003C734
		public void RemoveBuiltinRecord(byte name, int sheetIndex)
		{
			NameRecord specificBuiltinRecord = this.GetSpecificBuiltinRecord(name, sheetIndex);
			if (specificBuiltinRecord != null)
			{
				this._definedNames.Remove(specificBuiltinRecord);
			}
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x0003E55A File Offset: 0x0003C75A
		public int GetIndexToInternalSheet(int extRefIndex)
		{
			return this._externSheetRecord.GetFirstSheetIndexFromRefIndex(extRefIndex);
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x060016EC RID: 5868 RVA: 0x0003E568 File Offset: 0x0003C768
		public int NumNames
		{
			get
			{
				return this._definedNames.Count;
			}
		}

		// Token: 0x060016ED RID: 5869 RVA: 0x0003E575 File Offset: 0x0003C775
		private int FindRefIndexFromExtBookIndex(int extBookIndex)
		{
			return this._externSheetRecord.FindRefIndexFromExtBookIndex(extBookIndex);
		}

		// Token: 0x060016EE RID: 5870 RVA: 0x0003E584 File Offset: 0x0003C784
		public NameXPtg GetNameXPtg(string name)
		{
			for (int i = 0; i < this._externalBookBlocks.Length; i++)
			{
				int indexOfName = this._externalBookBlocks[i].GetIndexOfName(name);
				if (indexOfName >= 0)
				{
					int num = this.FindRefIndexFromExtBookIndex(i);
					if (num >= 0)
					{
						return new NameXPtg(num, indexOfName);
					}
				}
			}
			return null;
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x0003E5CC File Offset: 0x0003C7CC
		public NameRecord GetNameRecord(int index)
		{
			return this._definedNames[index];
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x0003E5DC File Offset: 0x0003C7DC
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

		// Token: 0x060016F1 RID: 5873 RVA: 0x0003E639 File Offset: 0x0003C839
		public void RemoveName(int namenum)
		{
			this._definedNames.RemoveAt(namenum);
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x0003E647 File Offset: 0x0003C847
		public int GetSheetIndexFromExternSheetIndex(int extRefIndex)
		{
			if (extRefIndex >= this._externSheetRecord.NumOfRefs)
			{
				return -1;
			}
			return this._externSheetRecord.GetFirstSheetIndexFromRefIndex(extRefIndex);
		}

		// Token: 0x060016F3 RID: 5875 RVA: 0x0003E668 File Offset: 0x0003C868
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

		// Token: 0x060016F4 RID: 5876 RVA: 0x0003E6A8 File Offset: 0x0003C8A8
		public int GetExternalSheetIndex(string workbookName, string sheetName)
		{
			SupBookRecord supBookRecord = null;
			int num = -1;
			for (int i = 0; i < this._externalBookBlocks.Length; i++)
			{
				SupBookRecord externalBookRecord = this._externalBookBlocks[i].GetExternalBookRecord();
				if (externalBookRecord.IsExternalReferences && workbookName.Equals(externalBookRecord.URL))
				{
					supBookRecord = externalBookRecord;
					num = i;
					break;
				}
			}
			if (supBookRecord == null)
			{
				throw new NullReferenceException("No external workbook with name '" + workbookName + "'");
			}
			int sheetIndex = LinkTable.GetSheetIndex(supBookRecord.SheetNames, sheetName);
			int refIxForSheet = this._externSheetRecord.GetRefIxForSheet(num, sheetIndex);
			if (refIxForSheet < 0)
			{
				throw new InvalidOperationException(string.Concat(new object[]
				{
					"ExternSheetRecord does not contain combination (",
					num,
					", ",
					sheetIndex,
					")"
				}));
			}
			return refIxForSheet;
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x0003E77C File Offset: 0x0003C97C
		public string[] GetExternalBookAndSheetName(int extRefIndex)
		{
			int extbookIndexFromRefIndex = this._externSheetRecord.GetExtbookIndexFromRefIndex(extRefIndex);
			SupBookRecord externalBookRecord = this._externalBookBlocks[extbookIndexFromRefIndex].GetExternalBookRecord();
			if (!externalBookRecord.IsExternalReferences)
			{
				return null;
			}
			int firstSheetIndexFromRefIndex = this._externSheetRecord.GetFirstSheetIndexFromRefIndex(extRefIndex);
			string text = (string)externalBookRecord.SheetNames.GetValue(firstSheetIndexFromRefIndex);
			return new string[]
			{
				externalBookRecord.URL,
				text
			};
		}

		// Token: 0x060016F6 RID: 5878 RVA: 0x0003E7E8 File Offset: 0x0003C9E8
		public int CheckExternSheet(int sheetIndex)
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
			int refIxForSheet = this._externSheetRecord.GetRefIxForSheet(num, sheetIndex);
			if (refIxForSheet >= 0)
			{
				return refIxForSheet;
			}
			return this._externSheetRecord.AddRef(num, sheetIndex, sheetIndex);
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x0003E858 File Offset: 0x0003CA58
		private int FindFirstRecordLocBySid(short sid)
		{
			int num = 0;
			foreach (object obj in this._workbookRecordList)
			{
				Record record = (Record)obj;
				if (record.Sid == sid)
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x0003E89C File Offset: 0x0003CA9C
		public string ResolveNameXText(int refIndex, int definedNameIndex)
		{
			int extbookIndexFromRefIndex = this._externSheetRecord.GetExtbookIndexFromRefIndex(refIndex);
			return this._externalBookBlocks[extbookIndexFromRefIndex].GetNameText(definedNameIndex);
		}

		// Token: 0x04000A0E RID: 2574
		private LinkTable.ExternalBookBlock[] _externalBookBlocks;

		// Token: 0x04000A0F RID: 2575
		private ExternSheetRecord _externSheetRecord;

		// Token: 0x04000A10 RID: 2576
		private List<NameRecord> _definedNames;

		// Token: 0x04000A11 RID: 2577
		private int _recordCount;

		// Token: 0x04000A12 RID: 2578
		private WorkbookRecordList _workbookRecordList;

		// Token: 0x02000279 RID: 633
		private class CRNBlock
		{
			// Token: 0x060016F9 RID: 5881 RVA: 0x0003E8C4 File Offset: 0x0003CAC4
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

			// Token: 0x060016FA RID: 5882 RVA: 0x0003E91E File Offset: 0x0003CB1E
			public CRNRecord[] GetCrns()
			{
				return (CRNRecord[])this._crns.Clone();
			}

			// Token: 0x04000A13 RID: 2579
			private CRNCountRecord _countRecord;

			// Token: 0x04000A14 RID: 2580
			private CRNRecord[] _crns;
		}

		// Token: 0x0200027A RID: 634
		private class ExternalBookBlock
		{
			// Token: 0x060016FB RID: 5883 RVA: 0x0003E930 File Offset: 0x0003CB30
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

			// Token: 0x060016FC RID: 5884 RVA: 0x0003E9D8 File Offset: 0x0003CBD8
			public ExternalBookBlock(short numberOfSheets)
			{
				this._externalBookRecord = SupBookRecord.CreateInternalReferences(numberOfSheets);
				this._externalNameRecords = new ExternalNameRecord[0];
				this._crnBlocks = new LinkTable.CRNBlock[0];
			}

			// Token: 0x060016FD RID: 5885 RVA: 0x0003EA04 File Offset: 0x0003CC04
			public SupBookRecord GetExternalBookRecord()
			{
				return this._externalBookRecord;
			}

			// Token: 0x060016FE RID: 5886 RVA: 0x0003EA0C File Offset: 0x0003CC0C
			public string GetNameText(int definedNameIndex)
			{
				return this._externalNameRecords[definedNameIndex].Text;
			}

			// Token: 0x060016FF RID: 5887 RVA: 0x0003EA1C File Offset: 0x0003CC1C
			public int GetIndexOfName(string name)
			{
				for (int i = 0; i < this._externalNameRecords.Length; i++)
				{
					if (this._externalNameRecords[i].Text.Equals(name, StringComparison.InvariantCultureIgnoreCase))
					{
						return i;
					}
				}
				return -1;
			}

			// Token: 0x04000A15 RID: 2581
			private SupBookRecord _externalBookRecord;

			// Token: 0x04000A16 RID: 2582
			private ExternalNameRecord[] _externalNameRecords;

			// Token: 0x04000A17 RID: 2583
			private LinkTable.CRNBlock[] _crnBlocks;
		}
	}
}
