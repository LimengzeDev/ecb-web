using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200020A RID: 522
	public class PrecisionRecord : Record
	{
		// Token: 0x060012C0 RID: 4800 RVA: 0x00030811 File Offset: 0x0002EA11
		public PrecisionRecord()
		{
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x00030819 File Offset: 0x0002EA19
		public PrecisionRecord(RecordInputStream in1)
		{
			this.field_1_precision = in1.ReadShort();
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x060012C2 RID: 4802 RVA: 0x0003082D File Offset: 0x0002EA2D
		// (set) Token: 0x060012C3 RID: 4803 RVA: 0x00030838 File Offset: 0x0002EA38
		public bool FullPrecision
		{
			get
			{
				return this.field_1_precision == 1;
			}
			set
			{
				if (value)
				{
					this.field_1_precision = 1;
					return;
				}
				this.field_1_precision = 0;
			}
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x0003084C File Offset: 0x0002EA4C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PRECISION]\n");
			stringBuilder.Append("    .precision       = ").Append(this.FullPrecision).Append("\n");
			stringBuilder.Append("[/PRECISION]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x0003089E File Offset: 0x0002EA9E
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 14);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.field_1_precision);
			return this.RecordSize;
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x060012C6 RID: 4806 RVA: 0x000308C8 File Offset: 0x0002EAC8
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x060012C7 RID: 4807 RVA: 0x000308CB File Offset: 0x0002EACB
		public override short Sid
		{
			get
			{
				return 14;
			}
		}

		// Token: 0x04000859 RID: 2137
		public const short sid = 14;

		// Token: 0x0400085A RID: 2138
		public short field_1_precision;
	}
}
