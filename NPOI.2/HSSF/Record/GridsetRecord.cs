using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000104 RID: 260
	public class GridsetRecord : Record
	{
		// Token: 0x06000948 RID: 2376 RVA: 0x00016099 File Offset: 0x00014299
		public GridsetRecord()
		{
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x000160A1 File Offset: 0x000142A1
		public GridsetRecord(RecordInputStream in1)
		{
			this.field_1_gridSet_flag = in1.ReadShort();
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x000160B5 File Offset: 0x000142B5
		// (set) Token: 0x0600094B RID: 2379 RVA: 0x000160C0 File Offset: 0x000142C0
		public bool Gridset
		{
			get
			{
				return this.field_1_gridSet_flag == 1;
			}
			set
			{
				if (value)
				{
					this.field_1_gridSet_flag = 1;
					return;
				}
				this.field_1_gridSet_flag = 0;
			}
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x000160D4 File Offset: 0x000142D4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[GRIDSet]\n");
			stringBuilder.Append("    .gridSet        = ").Append(this.Gridset).Append("\n");
			stringBuilder.Append("[/GRIDSet]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x00016126 File Offset: 0x00014326
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 130);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.field_1_gridSet_flag);
			return this.RecordSize;
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x00016153 File Offset: 0x00014353
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x00016156 File Offset: 0x00014356
		public override short Sid
		{
			get
			{
				return 130;
			}
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00016160 File Offset: 0x00014360
		public override object Clone()
		{
			return new GridsetRecord
			{
				field_1_gridSet_flag = this.field_1_gridSet_flag
			};
		}

		// Token: 0x040003CB RID: 971
		public const short sid = 130;

		// Token: 0x040003CC RID: 972
		public short field_1_gridSet_flag;
	}
}
