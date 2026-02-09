using System;
using System.Collections;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000094 RID: 148
	public class ExternSheetRecord : Record
	{
		// Token: 0x06000444 RID: 1092 RVA: 0x0000AA3F File Offset: 0x00008C3F
		public ExternSheetRecord()
		{
			this._list = new ArrayList();
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0000AA54 File Offset: 0x00008C54
		public ExternSheetRecord(RecordInputStream in1)
		{
			this._list = new ArrayList();
			int num = (int)in1.ReadShort();
			for (int i = 0; i < num; i++)
			{
				RefSubRecord value = new RefSubRecord(in1);
				this._list.Add(value);
			}
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0000AA99 File Offset: 0x00008C99
		public int AddRef(int extBookIndex, int firstSheetIndex, int lastSheetIndex)
		{
			this._list.Add(new RefSubRecord(extBookIndex, firstSheetIndex, lastSheetIndex));
			return this._list.Count - 1;
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0000AABC File Offset: 0x00008CBC
		public int GetRefIxForSheet(int externalBookIndex, int sheetIndex)
		{
			int count = this._list.Count;
			for (int i = 0; i < count; i++)
			{
				RefSubRecord @ref = this.GetRef(i);
				if (@ref.ExtBookIndex == externalBookIndex && @ref.FirstSheetIndex == sheetIndex && @ref.LastSheetIndex == sheetIndex)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x0000AB07 File Offset: 0x00008D07
		public int NumOfREFRecords
		{
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x0000AB14 File Offset: 0x00008D14
		public int NumOfRefs
		{
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0000AB21 File Offset: 0x00008D21
		public void AddREFRecord(RefSubRecord rec)
		{
			this._list.Add(rec);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0000AB30 File Offset: 0x00008D30
		private RefSubRecord GetRef(int i)
		{
			return (RefSubRecord)this._list[i];
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0000AB43 File Offset: 0x00008D43
		public int GetExtbookIndexFromRefIndex(int refIndex)
		{
			return this.GetRef(refIndex).ExtBookIndex;
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0000AB54 File Offset: 0x00008D54
		public int FindRefIndexFromExtBookIndex(int extBookIndex)
		{
			int count = this._list.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.GetRef(i).ExtBookIndex == extBookIndex)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0000AB8C File Offset: 0x00008D8C
		public static ExternSheetRecord Combine(ExternSheetRecord[] esrs)
		{
			ExternSheetRecord externSheetRecord = new ExternSheetRecord();
			foreach (ExternSheetRecord externSheetRecord2 in esrs)
			{
				int numOfREFRecords = externSheetRecord2.NumOfREFRecords;
				for (int j = 0; j < numOfREFRecords; j++)
				{
					externSheetRecord.AddREFRecord(externSheetRecord2.GetRef(j));
				}
			}
			return externSheetRecord;
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0000ABD7 File Offset: 0x00008DD7
		public int GetFirstSheetIndexFromRefIndex(int extRefIndex)
		{
			return this.GetRef(extRefIndex).FirstSheetIndex;
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0000ABE5 File Offset: 0x00008DE5
		private int DataSize
		{
			get
			{
				return 2 + this._list.Count * 6;
			}
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0000ABF8 File Offset: 0x00008DF8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			int count = this._list.Count;
			stringBuilder.Append("[EXTERNSHEET]\n");
			stringBuilder.Append("   numOfRefs     = ").Append(count).Append("\n");
			for (int i = 0; i < count; i++)
			{
				stringBuilder.Append("refrec         #").Append(i).Append(": ");
				stringBuilder.Append(this.GetRef(i).ToString());
				stringBuilder.Append('\n');
			}
			stringBuilder.Append("[/EXTERNSHEET]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0000AC98 File Offset: 0x00008E98
		public override int Serialize(int offset, byte[] data)
		{
			int dataSize = this.DataSize;
			int count = this._list.Count;
			LittleEndian.PutShort(data, offset, 23);
			LittleEndian.PutUShort(data, 2 + offset, dataSize);
			LittleEndian.PutUShort(data, 4 + offset, count);
			int num = 6;
			for (int i = 0; i < count; i++)
			{
				this.GetRef(i).Serialize(offset + num, data);
				num += 6;
			}
			return dataSize + 4;
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x0000ACFA File Offset: 0x00008EFA
		public override int RecordSize
		{
			get
			{
				return 4 + this.DataSize;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x0000AD04 File Offset: 0x00008F04
		public override short Sid
		{
			get
			{
				return 23;
			}
		}

		// Token: 0x040001F6 RID: 502
		public const short sid = 23;

		// Token: 0x040001F7 RID: 503
		private IList _list;
	}
}
