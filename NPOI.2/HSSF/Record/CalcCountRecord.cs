using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000D5 RID: 213
	public class CalcCountRecord : Record
	{
		// Token: 0x060006EA RID: 1770 RVA: 0x00010079 File Offset: 0x0000E279
		public CalcCountRecord()
		{
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00010081 File Offset: 0x0000E281
		public CalcCountRecord(RecordInputStream in1)
		{
			this.field_1_iterations = in1.ReadShort();
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x00010095 File Offset: 0x0000E295
		// (set) Token: 0x060006ED RID: 1773 RVA: 0x0001009D File Offset: 0x0000E29D
		public short Iterations
		{
			get
			{
				return this.field_1_iterations;
			}
			set
			{
				this.field_1_iterations = value;
			}
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x000100A8 File Offset: 0x0000E2A8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[CALCCOUNT]\n");
			stringBuilder.Append("    .iterations     = ").Append(StringUtil.ToHexString(this.Iterations)).Append("\n");
			stringBuilder.Append("[/CALCCOUNT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x000100FF File Offset: 0x0000E2FF
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 12);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.Iterations);
			return this.RecordSize;
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x00010129 File Offset: 0x0000E329
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x0001012C File Offset: 0x0000E32C
		public override short Sid
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00010130 File Offset: 0x0000E330
		public override object Clone()
		{
			return new CalcCountRecord
			{
				field_1_iterations = this.field_1_iterations
			};
		}

		// Token: 0x04000317 RID: 791
		public const short sid = 12;

		// Token: 0x04000318 RID: 792
		private short field_1_iterations;
	}
}
