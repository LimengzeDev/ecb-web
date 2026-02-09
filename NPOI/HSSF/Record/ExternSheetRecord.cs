using System;
using System.Collections.Generic;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200025C RID: 604
	public class ExternSheetRecord : StandardRecord
	{
		// Token: 0x06001638 RID: 5688 RVA: 0x00050168 File Offset: 0x0004E368
		public ExternSheetRecord()
		{
			this._list = new List<RefSubRecord>();
		}

		// Token: 0x06001639 RID: 5689 RVA: 0x0005017C File Offset: 0x0004E37C
		public ExternSheetRecord(RecordInputStream in1)
		{
			this._list = new List<RefSubRecord>();
			int num = (int)in1.ReadShort();
			for (int i = 0; i < num; i++)
			{
				RefSubRecord item = new RefSubRecord(in1);
				this._list.Add(item);
			}
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x000501C0 File Offset: 0x0004E3C0
		public int AddRef(int extBookIndex, int firstSheetIndex, int lastSheetIndex)
		{
			this._list.Add(new RefSubRecord(extBookIndex, firstSheetIndex, lastSheetIndex));
			return this._list.Count - 1;
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x000501E4 File Offset: 0x0004E3E4
		public int GetRefIxForSheet(int externalBookIndex, int firstSheetIndex, int lastSheetIndex)
		{
			int count = this._list.Count;
			for (int i = 0; i < count; i++)
			{
				RefSubRecord @ref = this.GetRef(i);
				if (@ref.ExtBookIndex == externalBookIndex && @ref.FirstSheetIndex == firstSheetIndex && @ref.LastSheetIndex == lastSheetIndex)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x0600163C RID: 5692 RVA: 0x0005022F File Offset: 0x0004E42F
		public int NumOfREFRecords
		{
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x0600163D RID: 5693 RVA: 0x0005023C File Offset: 0x0004E43C
		public int NumOfRefs
		{
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x00050249 File Offset: 0x0004E449
		public void AddREFRecord(RefSubRecord rec)
		{
			this._list.Add(rec);
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x00050257 File Offset: 0x0004E457
		private RefSubRecord GetRef(int i)
		{
			return this._list[i];
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x00050265 File Offset: 0x0004E465
		[Obsolete]
		public void AdjustIndex(int extRefIndex, int offset)
		{
			this.GetRef(extRefIndex).AdjustIndex(offset);
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x00050274 File Offset: 0x0004E474
		public void RemoveSheet(int sheetIdx)
		{
			int count = this._list.Count;
			int num = -1;
			for (int i = 0; i < count; i++)
			{
				RefSubRecord refSubRecord = this._list[i];
				if (refSubRecord.FirstSheetIndex == sheetIdx && refSubRecord.LastSheetIndex == sheetIdx)
				{
					num = i;
				}
				else if (refSubRecord.FirstSheetIndex > sheetIdx && refSubRecord.LastSheetIndex > sheetIdx)
				{
					this._list[i] = new RefSubRecord(refSubRecord.ExtBookIndex, refSubRecord.FirstSheetIndex - 1, refSubRecord.LastSheetIndex - 1);
				}
			}
			if (num != -1)
			{
				this._list.RemoveAt(num);
			}
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x00050308 File Offset: 0x0004E508
		public int GetExtbookIndexFromRefIndex(int refIndex)
		{
			RefSubRecord @ref = this.GetRef(refIndex);
			return @ref.ExtBookIndex;
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x00050324 File Offset: 0x0004E524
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

		// Token: 0x06001644 RID: 5700 RVA: 0x0005035C File Offset: 0x0004E55C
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

		// Token: 0x06001645 RID: 5701 RVA: 0x000503A7 File Offset: 0x0004E5A7
		public int GetFirstSheetIndexFromRefIndex(int extRefIndex)
		{
			return this.GetRef(extRefIndex).FirstSheetIndex;
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x000503B5 File Offset: 0x0004E5B5
		public int GetLastSheetIndexFromRefIndex(int extRefIndex)
		{
			return this.GetRef(extRefIndex).LastSheetIndex;
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x000503C4 File Offset: 0x0004E5C4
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

		// Token: 0x06001648 RID: 5704 RVA: 0x00050464 File Offset: 0x0004E664
		public override void Serialize(ILittleEndianOutput out1)
		{
			int count = this._list.Count;
			out1.WriteShort(count);
			for (int i = 0; i < count; i++)
			{
				this.GetRef(i).Serialize(out1);
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001649 RID: 5705 RVA: 0x0005049D File Offset: 0x0004E69D
		protected override int DataSize
		{
			get
			{
				return 2 + this._list.Count * 6;
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x0600164A RID: 5706 RVA: 0x000504AE File Offset: 0x0004E6AE
		public override short Sid
		{
			get
			{
				return 23;
			}
		}

		// Token: 0x04000D3D RID: 3389
		public const short sid = 23;

		// Token: 0x04000D3E RID: 3390
		private IList<RefSubRecord> _list;
	}
}
