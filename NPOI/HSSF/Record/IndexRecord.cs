using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000273 RID: 627
	public class IndexRecord : StandardRecord
	{
		// Token: 0x0600176C RID: 5996 RVA: 0x00053804 File Offset: 0x00051A04
		public IndexRecord()
		{
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x0005380C File Offset: 0x00051A0C
		public IndexRecord(RecordInputStream in1)
		{
			this.field_1_zero = in1.ReadInt();
			if (this.field_1_zero != 0)
			{
				throw new RecordFormatException("Expected zero for field 1 but got " + this.field_1_zero);
			}
			this.field_2_first_row = in1.ReadInt();
			this.field_3_last_row_add1 = in1.ReadInt();
			this.field_4_zero = in1.ReadInt();
			int num = in1.Remaining / 4;
			this.field_5_dbcells = new IntList(num);
			for (int i = 0; i < num; i++)
			{
				this.field_5_dbcells.Add(in1.ReadInt());
			}
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x000538A5 File Offset: 0x00051AA5
		public void AddDbcell(int cell)
		{
			if (this.field_5_dbcells == null)
			{
				this.field_5_dbcells = new IntList();
			}
			this.field_5_dbcells.Add(cell);
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x000538C7 File Offset: 0x00051AC7
		public void SetDbcell(int cell, int value)
		{
			this.field_5_dbcells.Set(cell, value);
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06001770 RID: 6000 RVA: 0x000538D7 File Offset: 0x00051AD7
		// (set) Token: 0x06001771 RID: 6001 RVA: 0x000538DF File Offset: 0x00051ADF
		public int FirstRow
		{
			get
			{
				return this.field_2_first_row;
			}
			set
			{
				this.field_2_first_row = value;
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06001772 RID: 6002 RVA: 0x000538E8 File Offset: 0x00051AE8
		// (set) Token: 0x06001773 RID: 6003 RVA: 0x000538F0 File Offset: 0x00051AF0
		public int LastRowAdd1
		{
			get
			{
				return this.field_3_last_row_add1;
			}
			set
			{
				this.field_3_last_row_add1 = value;
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06001774 RID: 6004 RVA: 0x000538F9 File Offset: 0x00051AF9
		public int NumDbcells
		{
			get
			{
				if (this.field_5_dbcells == null)
				{
					return 0;
				}
				return this.field_5_dbcells.Count;
			}
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x00053910 File Offset: 0x00051B10
		public int GetDbcellAt(int cellnum)
		{
			return this.field_5_dbcells.Get(cellnum);
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x00053920 File Offset: 0x00051B20
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[INDEX]\n");
			stringBuilder.Append("    .firstrow       = ").Append(StringUtil.ToHexString(this.FirstRow)).Append("\n");
			stringBuilder.Append("    .lastrowadd1    = ").Append(StringUtil.ToHexString(this.LastRowAdd1)).Append("\n");
			for (int i = 0; i < this.NumDbcells; i++)
			{
				stringBuilder.Append("    .dbcell_" + i + "       = ").Append(StringUtil.ToHexString(this.GetDbcellAt(i))).Append("\n");
			}
			stringBuilder.Append("[/INDEX]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x000539E8 File Offset: 0x00051BE8
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(0);
			out1.WriteInt(this.FirstRow);
			out1.WriteInt(this.LastRowAdd1);
			out1.WriteInt(this.field_4_zero);
			for (int i = 0; i < this.NumDbcells; i++)
			{
				out1.WriteInt(this.GetDbcellAt(i));
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06001778 RID: 6008 RVA: 0x00053A3E File Offset: 0x00051C3E
		protected override int DataSize
		{
			get
			{
				return 16 + this.NumDbcells * 4;
			}
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x00053A4B File Offset: 0x00051C4B
		public static int GetRecordSizeForBlockCount(int blockCount)
		{
			return 20 + 4 * blockCount;
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x0600177A RID: 6010 RVA: 0x00053A53 File Offset: 0x00051C53
		public override short Sid
		{
			get
			{
				return 523;
			}
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x00053A5C File Offset: 0x00051C5C
		public override object Clone()
		{
			IndexRecord indexRecord = new IndexRecord();
			indexRecord.field_1_zero = this.field_1_zero;
			indexRecord.field_2_first_row = this.field_2_first_row;
			indexRecord.field_3_last_row_add1 = this.field_3_last_row_add1;
			indexRecord.field_4_zero = this.field_4_zero;
			indexRecord.field_5_dbcells = new IntList();
			indexRecord.field_5_dbcells.AddAll(this.field_5_dbcells);
			return indexRecord;
		}

		// Token: 0x04000DBE RID: 3518
		public const short sid = 523;

		// Token: 0x04000DBF RID: 3519
		public int field_1_zero;

		// Token: 0x04000DC0 RID: 3520
		public int field_2_first_row;

		// Token: 0x04000DC1 RID: 3521
		public int field_3_last_row_add1;

		// Token: 0x04000DC2 RID: 3522
		public int field_4_zero;

		// Token: 0x04000DC3 RID: 3523
		public IntList field_5_dbcells;
	}
}
