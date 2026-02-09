using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000295 RID: 661
	public class PrecisionRecord : StandardRecord
	{
		// Token: 0x060018B2 RID: 6322 RVA: 0x000579F0 File Offset: 0x00055BF0
		public PrecisionRecord()
		{
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x000579F8 File Offset: 0x00055BF8
		public PrecisionRecord(RecordInputStream in1)
		{
			this.field_1_precision = in1.ReadShort();
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x060018B4 RID: 6324 RVA: 0x00057A0C File Offset: 0x00055C0C
		// (set) Token: 0x060018B5 RID: 6325 RVA: 0x00057A17 File Offset: 0x00055C17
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

		// Token: 0x060018B6 RID: 6326 RVA: 0x00057A2C File Offset: 0x00055C2C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PRECISION]\n");
			stringBuilder.Append("    .precision       = ").Append(this.FullPrecision).Append("\n");
			stringBuilder.Append("[/PRECISION]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x00057A7E File Offset: 0x00055C7E
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_precision);
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x060018B8 RID: 6328 RVA: 0x00057A8C File Offset: 0x00055C8C
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x00057A8F File Offset: 0x00055C8F
		public override short Sid
		{
			get
			{
				return 14;
			}
		}

		// Token: 0x04000E83 RID: 3715
		public const short sid = 14;

		// Token: 0x04000E84 RID: 3716
		public short field_1_precision;
	}
}
