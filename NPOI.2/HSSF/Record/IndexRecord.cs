using System;
using System.Collections.Generic;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000353 RID: 851
	public class IndexRecord : Record
	{
		// Token: 0x06001FD6 RID: 8150 RVA: 0x0005C6A6 File Offset: 0x0005A8A6
		public IndexRecord()
		{
		}

		// Token: 0x06001FD7 RID: 8151 RVA: 0x0005C6B0 File Offset: 0x0005A8B0
		public IndexRecord(RecordInputStream in1)
		{
			this.field_5_dbcells = new List<int>(IndexRecord.DBCELL_CAPACITY);
			this.field_1_zero = in1.ReadInt();
			this.field_2_first_row = in1.ReadInt();
			this.field_3_last_row_add1 = in1.ReadInt();
			this.field_4_ibXF = in1.ReadInt();
			while (in1.Remaining > 0)
			{
				this.field_5_dbcells.Add(in1.ReadInt());
			}
		}

		// Token: 0x06001FD8 RID: 8152 RVA: 0x0005C71F File Offset: 0x0005A91F
		public void AddDbcell(int cell)
		{
			if (this.field_5_dbcells == null)
			{
				this.field_5_dbcells = new List<int>();
			}
			this.field_5_dbcells.Add(cell);
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x0005C740 File Offset: 0x0005A940
		public void SetDbcell(int cell, int value)
		{
			this.field_5_dbcells[cell] = value;
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06001FDA RID: 8154 RVA: 0x0005C74F File Offset: 0x0005A94F
		// (set) Token: 0x06001FDB RID: 8155 RVA: 0x0005C757 File Offset: 0x0005A957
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

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06001FDC RID: 8156 RVA: 0x0005C760 File Offset: 0x0005A960
		// (set) Token: 0x06001FDD RID: 8157 RVA: 0x0005C768 File Offset: 0x0005A968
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

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x06001FDE RID: 8158 RVA: 0x0005C771 File Offset: 0x0005A971
		// (set) Token: 0x06001FDF RID: 8159 RVA: 0x0005C779 File Offset: 0x0005A979
		public int PosOfDefColWidthRecord
		{
			get
			{
				return this.field_4_ibXF;
			}
			set
			{
				this.field_4_ibXF = value;
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06001FE0 RID: 8160 RVA: 0x0005C782 File Offset: 0x0005A982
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

		// Token: 0x06001FE1 RID: 8161 RVA: 0x0005C799 File Offset: 0x0005A999
		public int GetDbcellAt(int cellnum)
		{
			return this.field_5_dbcells[cellnum];
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x0005C7A8 File Offset: 0x0005A9A8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[INDEX]\n");
			stringBuilder.Append("    .firstrow       = ").Append(StringUtil.ToHexString(this.FirstRow)).Append("\n");
			stringBuilder.Append("    .lastrowAdd1    = ").Append(StringUtil.ToHexString(this.LastRowAdd1)).Append("\n");
			for (int i = 0; i < this.NumDbcells; i++)
			{
				stringBuilder.Append("    .dbcell_" + i + "       = ").Append(StringUtil.ToHexString(this.GetDbcellAt(i))).Append("\n");
			}
			stringBuilder.Append("[/INDEX]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x0005C870 File Offset: 0x0005AA70
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 523);
			LittleEndian.PutShort(data, 2 + offset, (short)(16 + this.NumDbcells * 4));
			LittleEndian.PutInt(data, 4 + offset, 0);
			LittleEndian.PutInt(data, 8 + offset, this.field_2_first_row);
			LittleEndian.PutInt(data, 12 + offset, this.field_3_last_row_add1);
			LittleEndian.PutInt(data, 16 + offset, this.field_4_ibXF);
			for (int i = 0; i < this.NumDbcells; i++)
			{
				LittleEndian.PutInt(data, i * 4 + 20 + offset, this.GetDbcellAt(i));
			}
			return this.RecordSize;
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06001FE4 RID: 8164 RVA: 0x0005C903 File Offset: 0x0005AB03
		public override int RecordSize
		{
			get
			{
				return 20 + this.NumDbcells * 4;
			}
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x0005C910 File Offset: 0x0005AB10
		public static int GetRecordSizeForBlockCount(int blockCount)
		{
			return 20 + 4 * blockCount;
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06001FE6 RID: 8166 RVA: 0x0005C918 File Offset: 0x0005AB18
		public override short Sid
		{
			get
			{
				return 523;
			}
		}

		// Token: 0x06001FE7 RID: 8167 RVA: 0x0005C920 File Offset: 0x0005AB20
		public override object Clone()
		{
			IndexRecord indexRecord = new IndexRecord();
			indexRecord.field_1_zero = this.field_1_zero;
			indexRecord.field_2_first_row = this.field_2_first_row;
			indexRecord.field_3_last_row_add1 = this.field_3_last_row_add1;
			indexRecord.field_4_ibXF = this.field_4_ibXF;
			indexRecord.field_5_dbcells = new List<int>();
			indexRecord.field_5_dbcells.AddRange(this.field_5_dbcells);
			return indexRecord;
		}

		// Token: 0x04000F6D RID: 3949
		public const short sid = 523;

		// Token: 0x04000F6E RID: 3950
		public static int DBCELL_CAPACITY = 30;

		// Token: 0x04000F6F RID: 3951
		public int field_1_zero;

		// Token: 0x04000F70 RID: 3952
		public int field_2_first_row;

		// Token: 0x04000F71 RID: 3953
		public int field_3_last_row_add1;

		// Token: 0x04000F72 RID: 3954
		public int field_4_ibXF;

		// Token: 0x04000F73 RID: 3955
		public List<int> field_5_dbcells;
	}
}
