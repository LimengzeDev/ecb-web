using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000047 RID: 71
	public class AxesUsedRecord : StandardRecord
	{
		// Token: 0x06000161 RID: 353 RVA: 0x00008960 File Offset: 0x00006B60
		public AxesUsedRecord()
		{
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00008968 File Offset: 0x00006B68
		public AxesUsedRecord(RecordInputStream in1)
		{
			this.field_1_numAxis = in1.ReadShort();
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000897C File Offset: 0x00006B7C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[AXISUSED]\n");
			stringBuilder.Append("    .numAxis              = ").Append("0x").Append(HexDump.ToHex(this.NumAxis)).Append(" (").Append(this.NumAxis).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/AXISUSED]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000164 RID: 356 RVA: 0x000089FE File Offset: 0x00006BFE
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_numAxis);
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000165 RID: 357 RVA: 0x00008A0C File Offset: 0x00006C0C
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00008A0F File Offset: 0x00006C0F
		public override short Sid
		{
			get
			{
				return 4166;
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00008A18 File Offset: 0x00006C18
		public override object Clone()
		{
			return new AxesUsedRecord
			{
				field_1_numAxis = this.field_1_numAxis
			};
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00008A38 File Offset: 0x00006C38
		// (set) Token: 0x06000169 RID: 361 RVA: 0x00008A40 File Offset: 0x00006C40
		public short NumAxis
		{
			get
			{
				return this.field_1_numAxis;
			}
			set
			{
				this.field_1_numAxis = value;
			}
		}

		// Token: 0x0400013F RID: 319
		public const short sid = 4166;

		// Token: 0x04000140 RID: 320
		private short field_1_numAxis;
	}
}
