using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001E1 RID: 481
	public class NumberFormatIndexRecord : StandardRecord
	{
		// Token: 0x0600110A RID: 4362 RVA: 0x0003F6EF File Offset: 0x0003D8EF
		public NumberFormatIndexRecord()
		{
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x0003F6F7 File Offset: 0x0003D8F7
		public NumberFormatIndexRecord(RecordInputStream in1)
		{
			this.field_1_formatIndex = in1.ReadShort();
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x0003F70C File Offset: 0x0003D90C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[IFMT]\n");
			stringBuilder.Append("    .formatIndex          = ").Append("0x").Append(HexDump.ToHex(this.FormatIndex)).Append(" (").Append(this.FormatIndex).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/IFMT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x0003F78E File Offset: 0x0003D98E
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_formatIndex);
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x0003F79C File Offset: 0x0003D99C
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x0600110F RID: 4367 RVA: 0x0003F79F File Offset: 0x0003D99F
		public override short Sid
		{
			get
			{
				return 4174;
			}
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x0003F7A8 File Offset: 0x0003D9A8
		public override object Clone()
		{
			return new NumberFormatIndexRecord
			{
				field_1_formatIndex = this.field_1_formatIndex
			};
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06001111 RID: 4369 RVA: 0x0003F7C8 File Offset: 0x0003D9C8
		// (set) Token: 0x06001112 RID: 4370 RVA: 0x0003F7D0 File Offset: 0x0003D9D0
		public short FormatIndex
		{
			get
			{
				return this.field_1_formatIndex;
			}
			set
			{
				this.field_1_formatIndex = value;
			}
		}

		// Token: 0x040009E2 RID: 2530
		public const short sid = 4174;

		// Token: 0x040009E3 RID: 2531
		private short field_1_formatIndex;
	}
}
